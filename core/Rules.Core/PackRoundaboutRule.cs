using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// Roundabout judging for road-pack maps (Coventry, the ring-road practice area, Queslett, and any city with roundabouts),
    /// where roundabouts are ordinary lanes in a lane graph. The older hand-built roundabout courses have their own
    /// <see cref="RoundaboutRule"/>. Giving way to the right is judged by <see cref="GiveWayRule"/>, which already
    /// covers the entry lines of these roundabouts. This rule adds, judged by outcome when you leave the roundabout:
    ///  GB.RBT.SIGNAL_APPROACH – left for a left exit, right for exits past 12 o'clock, none for straight on (rule 186)
    ///  GB.RBT.SIGNAL_EXIT     – signal left after passing the exit before yours (rule 186), for every exit but the first
    ///  GB.RBT.WRONG_WAY       – circulate clockwise in the UK (rules 185–186)
    /// The exit number is the number of exits you pass on the ring plus one (counted from the lane graph), so it works for roundabouts
    /// with any number of arms at any angles.
    ///  GB.RBT.APPROACH_LANE   – use the entry lane that serves your exit (rule 186), when the pack's roundabout_lanes.json says which
    ///                           lane serves which exit; lane arrows that are only guessed from UK defaults are judged the same way.
    /// Staying in lane on the ring is not judged yet.
    /// Thresholds are PROPOSED values pending ADI review.
    /// </summary>
    public sealed class PackRoundaboutRule
    {
        private const string Src185 = "Highway Code rule 185";
        private const string Src186 = "Highway Code rule 186";

        private readonly LaneGraph _g;
        private readonly HashSet<string> _ring;
        private readonly int _leftSign;
        private int _lastApproachSeg = -1, _approachSeg = -1, _lastRingSeg = -1, _firstExitSeg = -1;
        /// <summary>Which exits each entry lane serves (optional).</summary>
        public RoundaboutLaneData? LaneData;
        /// <summary>Maps a lane segment to its source link and lane number (0 = nearside); needed with <see cref="LaneData"/>.</summary>
        public Func<int, (string link, int lane)?>? ApproachLaneOf;
        private readonly HashSet<int> _exitNodes = new HashSet<int>();   // nodes where a ring lane has a connector out to a non-ring lane
        private readonly HashSet<int> _passedNodes = new HashSet<int>();
        private string _lastRingLink = "";
        private int _lastRingEndNode = -1;
        /// <summary>The exit number (1 = first exit) of the last roundabout you left; 0 before any.</summary>
        public int LastExitNumber { get; private set; }

        private readonly List<(double t, int ind)> _history = new List<(double, int)>();
        private bool _visit;
        private double _offDist, _lastOnRingTime;
        private double _entryTime, _prevHeading, _turned, _wrongWaySince = double.NaN;
        private double _approachLeftS, _approachRightS;
        private readonly List<double> _leftOnRing = new List<double>();
        private bool _wrongWayReported;
        private double _prevTime = double.NaN;

        /// <summary>Seconds before entering the roundabout that count as "approaching".</summary>
        public double ApproachWindowS = 6.0, MinSignalS = 1.0, ExitWindowS = 5.0, MinExitSignalS = 0.8, WrongWayAfterS = 1.0;
        public double ExitMeasureM = 10.0, MaxLaneDistM = 4.0, MinVisitS = 1.0, MinVisitTurnRad = 0.3;

        public PackRoundaboutRule(LaneGraph graph, IEnumerable<string> ringLinkIds, DrivingSide side = DrivingSide.Left)
        {
            _g = graph;
            _ring = new HashSet<string>(ringLinkIds);
            _leftSign = side == DrivingSide.Left ? -1 : 1;
            foreach (var c in graph.Segments)
            {
                if (c.Kind != SegmentKind.Connector || c.FromLane < 0 || c.ToLane < 0) continue;
                if (_ring.Contains(graph.Segments[c.FromLane].SourceId) && !_ring.Contains(graph.Segments[c.ToLane].SourceId)) _exitNodes.Add(c.Node);
            }
        }

        public bool HasRoundabouts => _ring.Count > 0;

        /// <summary>True while you are on a roundabout ring (the game shows a hint).</summary>
        public bool OnRoundabout => _visit && _onRingNow;
        private bool _onRingNow;

        public void Reset()
        {
            _history.Clear();
            _leftOnRing.Clear();
            _visit = false;
            _wrongWaySince = double.NaN;
            _wrongWayReported = false;
            _passedNodes.Clear();
            _lastRingLink = "";
            _prevTime = double.NaN;
        }

        public void OnFrame(in DriverFrame f, List<RuleEvent> output)
        {
            if (_ring.Count == 0) return;
            double dt = double.IsNaN(_prevTime) ? 0 : f.Time - _prevTime;
            _prevTime = f.Time;
            _history.Add((f.Time, f.Indicator));
            while (_history.Count > 0 && f.Time - _history[0].t > 12) _history.RemoveAt(0);

            var pos = CarBody.Centre(f.Ego);
            var seg = _g.Nearest(pos, out double s, out double dist, lanesOnly: true);
            bool onRing = seg != null && dist <= MaxLaneDistM && _ring.Contains(seg.SourceId);
            _onRingNow = onRing;

            if (!_visit && seg != null && dist <= MaxLaneDistM && !onRing) _lastApproachSeg = seg.Id;

            if (onRing && !_visit)
            {
                _visit = true;
                _approachSeg = _lastApproachSeg;
                _entryTime = f.Time;
                _prevHeading = f.Ego.Heading;
                _turned = 0;
                _leftOnRing.Clear();
                _passedNodes.Clear();
                _lastRingLink = seg!.SourceId;
                _lastRingEndNode = seg.EndNode;
                _lastRingSeg = seg.Id;
                _firstExitSeg = -1;
                _wrongWaySince = double.NaN;
                _wrongWayReported = false;
                (_approachLeftS, _approachRightS) = SignalTime(f.Time - ApproachWindowS, f.Time + 0.5);
            }
            if (!_visit) return;

            if (onRing)
            {
                _offDist = 0;
                _lastOnRingTime = f.Time;
                _lastRingSeg = seg!.Id;
                _firstExitSeg = -1;
                // Passing from one ring link to the next means we have gone past the node between them; an exit there is an exit passed.
                if (seg!.SourceId != _lastRingLink)
                {
                    if (_lastRingEndNode >= 0 && _exitNodes.Contains(_lastRingEndNode)) _passedNodes.Add(_lastRingEndNode);
                    _lastRingLink = seg.SourceId;
                }
                _lastRingEndNode = seg.EndNode;
                _turned += Math.Abs(LaneGraph.Angle(f.Ego.Heading - _prevHeading));
                _prevHeading = f.Ego.Heading;
                if (f.Indicator == _leftSign) _leftOnRing.Add(f.Time);

                // Wrong way round: heading against the lane's direction for a moment.
                var (_, laneHeading) = seg.Path.Sample(s);
                bool against = Math.Cos(f.Ego.Heading - laneHeading) < -0.3 && f.Ego.SpeedMps > 1.0;
                if (!against) _wrongWaySince = double.NaN;
                else if (double.IsNaN(_wrongWaySince)) _wrongWaySince = f.Time;
                else if (!_wrongWayReported && f.Time - _wrongWaySince > WrongWayAfterS)
                {
                    _wrongWayReported = true;
                    output.Add(new RuleEvent(RoundaboutRule.RuleWrongWay, RuleOutcome.Violation, Severity.Dangerous, f.Time,
                        "You are going the wrong way round the roundabout. In the UK, go clockwise and give way to traffic from the right.", Src185));
                }
                return;
            }

            // Off the ring: the visit ends once we are well clear of it. Brief gaps (a neighbouring lane being nearer) do not end it.
            if (_firstExitSeg < 0 && seg != null && dist <= MaxLaneDistM) _firstExitSeg = seg.Id; // the lane we left by
            _offDist += f.Ego.SpeedMps * dt;
            if (_offDist >= ExitMeasureM || f.Time - _lastOnRingTime > 4.0)
            {
                _visit = false;
                Leave(f, output, _lastOnRingTime);
            }
        }

        private void Leave(in DriverFrame f, List<RuleEvent> output, double leftRingAt)
        {
            double time = f.Time;
            if (_wrongWayReported || leftRingAt - _entryTime < MinVisitS || _turned < MinVisitTurnRad) return; // only brushed the ring

            int exits = _passedNodes.Count + 1; // exit number: the exits passed, plus the one taken
            LastExitNumber = exits;
            int n = exits >= 3 ? 3 : exits;     // 1 = first (left), 2 = second (ahead), 3 = third or later (right)
            string exitName = n == 1 ? "first exit (left)" : n == 2 ? "second exit (straight on)" : exits == 3 ? "third exit (right)" : $"exit number {exits} (right)";
            bool fault = false;

            if (n == 1 && _approachLeftS < MinSignalS) Fault(RoundaboutRule.RuleSignalApproach, "Signal left as you approach when taking the first exit.");
            else if (n == 3 && _approachRightS < MinSignalS) Fault(RoundaboutRule.RuleSignalApproach, "Signal right as you approach when taking an exit to the right.");
            else if (n == 2 && _approachRightS >= MinSignalS) Fault(RoundaboutRule.RuleSignalApproach, "Don't signal right when going straight on. Drivers waiting may think you're going round.");

            if (n >= 2)
            {
                double leftFor = 0;
                foreach (double t in _leftOnRing) if (t >= leftRingAt - ExitWindowS) leftFor += 0.02;
                if (leftFor < MinExitSignalS)
                    Fault(RoundaboutRule.RuleSignalExit, "Signal left after you pass the exit before the one you want, so waiting drivers know you're leaving.");
            }

            CheckApproachLane(exits, exitName, time, output, ref fault);
            CheckStayInLane(time, output, ref fault);

            if (!fault)
                output.Add(new RuleEvent(RoundaboutRule.RuleSignalExit, RuleOutcome.GoodPractice, Severity.None, time,
                    $"Good roundabout: you signalled correctly for the {exitName}.", Src186));

            void Fault(string id, string message)
            {
                fault = true;
                output.Add(new RuleEvent(id, RuleOutcome.Violation, Severity.Driving, time, message, Src186));
            }
        }

        /// <summary>GB.RBT.STAY_IN_LANE (rule 186): leave by the exit lane that your ring lane feeds, not by cutting across.</summary>
        private void CheckStayInLane(double time, List<RuleEvent> output, ref bool fault)
        {
            if (LaneData == null || ApproachLaneOf == null || _lastRingSeg < 0 || _firstExitSeg < 0) return;
            var ringInfo = ApproachLaneOf(_lastRingSeg);
            var exitInfo = ApproachLaneOf(_firstExitSeg);
            if (ringInfo == null || exitInfo == null) return;
            var exit = LaneData.ExitByLink(exitInfo.Value.link);
            if (exit == null || exit.FromRingLanes.Count < 2) return;            // a single exit lane: nothing to choose
            if (!exit.FromRingLanes.TryGetValue(exitInfo.Value.lane, out var feeds)) return;
            int ringLane = ringInfo.Value.lane;
            if (feeds.Contains(ringLane)) return;
            bool someoneFeedsFromOurLane = false;
            foreach (var kv in exit.FromRingLanes) if (kv.Value.Contains(ringLane)) someoneFeedsFromOurLane = true;
            if (!someoneFeedsFromOurLane) return;                                // the data does not say where our lane goes
            fault = true;
            output.Add(new RuleEvent(RoundaboutRule.RuleStayInLane, RuleOutcome.Violation, Severity.Driving, time,
                ringLane == 0
                    ? "Stay in your lane as you leave. From the outer lane, use the left-hand exit lane."
                    : "Stay in your lane as you leave. From the inner lane, use the right-hand exit lane: cutting across to the left lane puts you in front of outer-lane traffic.", Src186));
        }

        private void CheckApproachLane(int exits, string exitName, double time, List<RuleEvent> output, ref bool fault)
        {
            if (LaneData == null || ApproachLaneOf == null || _approachSeg < 0) return;
            var info = ApproachLaneOf(_approachSeg);
            if (info == null) return;
            var arm = LaneData.ArmByLink(info.Value.link);
            if (arm == null || arm.Lanes.Count < 2 || exits > arm.ExitCount) return;
            var used = arm.Lanes.Find(l => l.Lane == info.Value.lane);
            if (used == null || used.ServesExits.Contains(exits)) return;
            int wanted = RoundaboutLaneData.LaneFor(arm, exits);
            if (wanted < 0) return;
            string side = wanted == 0 ? "left" : wanted == arm.Lanes.Count - 1 ? "right" : "middle";
            fault = true;
            output.Add(new RuleEvent(RoundaboutRule.RuleApproachLane, RuleOutcome.Violation, Severity.Driving, time,
                $"For the {exitName}, approach in the {side} lane. Follow the lane arrows.", Src186));
        }

        /// <summary>Seconds the left and right indicators were on within a time range (from the stored history).</summary>
        private (double left, double right) SignalTime(double from, double to)
        {
            double l = 0, r = 0;
            for (int i = 0; i < _history.Count; i++)
            {
                double t0 = _history[i].t, t1 = i + 1 < _history.Count ? _history[i + 1].t : to;
                double a = Math.Max(t0, from), b = Math.Min(t1, to);
                if (b <= a) continue;
                if (_history[i].ind == -1) l += b - a;
                else if (_history[i].ind == 1) r += b - a;
            }
            // Indicators are -1 left, +1 right in world terms (not nearside/offside).
            return _leftSign == -1 ? (l, r) : (r, l);
        }
    }
}
