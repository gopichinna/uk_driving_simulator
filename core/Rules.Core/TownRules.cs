using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>A painted line across a lane, crossed by traffic travelling along <see cref="Heading"/>.</summary>
    public sealed class LaneLine
    {
        public LaneLine(Vec2 a, Vec2 b, double heading)
        {
            A = a;
            B = b;
            Heading = heading;
        }

        public Vec2 A { get; }
        public Vec2 B { get; }
        public double Heading { get; }
        public Vec2 Mid => (A + B) * 0.5;

        /// <summary>Line across a lane at a point, for traffic heading along the lane.</summary>
        public static LaneLine Across(Vec2 p, double heading, double halfWidth = 1.8)
        {
            Vec2 l = Vec2.FromHeading(heading).LeftNormal;
            return new LaneLine(p + l * halfWidth, p - l * halfWidth, heading);
        }

        /// <summary>Did a point move across this line (forwards) between two frames?</summary>
        public bool CrossedBy(Vec2 from, Vec2 to) =>
            (to - from).Dot(Vec2.FromHeading(Heading)) > 0 && Geo2.SegmentIntersect(from, to, A, B, out _, out _);

        /// <summary>Distance to the line along its heading (+ = still before it), and the sideways offset.</summary>
        public (double along, double lateral) Measure(Vec2 p)
        {
            Vec2 f = Vec2.FromHeading(Heading), d = Mid - p;
            return (d.Dot(f), Math.Abs(d.Dot(f.LeftNormal)));
        }
    }

    /// <summary>The player car's footprint (4.3 m × 1.8 m), centred on its state position.</summary>
    public static class CarBody
    {
        public const double HalfLength = 2.15, HalfWidth = 0.9;
        public static Vec2 Front(in CarState s) => new Vec2(s.X, s.Z) + Vec2.FromHeading(s.Heading) * HalfLength;
        public static Vec2 Centre(in CarState s) => new Vec2(s.X, s.Z);

        /// <summary>Gap between a point and the car's body (0 if touching).</summary>
        public static double Clearance(in CarState s, Vec2 p)
        {
            Vec2 f = Vec2.FromHeading(s.Heading), c = Centre(s), d = p - c;
            double along = Math.Max(-HalfLength, Math.Min(HalfLength, d.Dot(f)));
            Vec2 nearest = c + f * along;
            return Math.Max(0, (p - nearest).Length - HalfWidth);
        }
    }

    /// <summary>
    /// GB.TL.RED (rules 175–176), GB.TL.RED_AMBER, GB.TL.AMBER (rule 175) and GB.TL.ASL (rule 178).
    /// With an advanced stop line, drivers must stop at the first line on amber or red; if they were already
    /// past it when the light turned red, they must stop at the second.
    /// </summary>
    public sealed class TrafficLightRule
    {
        public const string RedId = "GB.TL.RED", RedAmberId = "GB.TL.RED_AMBER", AmberId = "GB.TL.AMBER", AslId = "GB.TL.ASL";

        public sealed class Approach
        {
            public Approach(int group, LaneLine stopLine, LaneLine? advancedLine, Vec2 junctionCentre)
            {
                Group = group;
                StopLine = stopLine;
                AdvancedLine = advancedLine;
                JunctionCentre = junctionCentre;
            }

            public int Group { get; }
            /// <summary>Where motor vehicles stop.</summary>
            public LaneLine StopLine { get; }
            /// <summary>The second line, at the front of the cycle box (or null).</summary>
            public LaneLine? AdvancedLine { get; }
            public Vec2 JunctionCentre { get; }
            internal bool CouldStopAtAmber;
            internal bool PraisedThisRed;
        }

        private readonly List<Approach> _approaches;
        private readonly Dictionary<int, LightState> _last = new Dictionary<int, LightState>();
        private Vec2 _prevFront;
        private bool _hasPrev;

        public TrafficLightRule(List<Approach> approaches) => _approaches = approaches;

        public double ComfortDecelMps2 = 3.0;

        public void Reset()
        {
            _last.Clear();
            _hasPrev = false;
            foreach (var a in _approaches) { a.CouldStopAtAmber = false; a.PraisedThisRed = false; }
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<LightState> lights, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Vec2 front = CarBody.Front(f.Ego);
            foreach (var a in _approaches)
            {
                var light = lights[a.Group];
                _last.TryGetValue(a.Group, out var before);
                if (light == LightState.Amber && before == LightState.Green)
                {
                    var (along, lateral) = a.StopLine.Measure(front);
                    double v = f.Ego.SpeedMps;
                    a.CouldStopAtAmber = along > 0 && along < 90 && lateral < 2.5 && Aligned(f.Ego, a.StopLine)
                                         && v > 1.0 && along >= v * v / (2 * ComfortDecelMps2) + 0.5;
                }
                if (light == LightState.Green) a.CouldStopAtAmber = false;
                if (light != LightState.Red) a.PraisedThisRed = false;

                if (_hasPrev && a.StopLine.CrossedBy(_prevFront, front))
                {
                    if (light == LightState.Red || light == LightState.RedAmber)
                    {
                        if (a.AdvancedLine != null)
                            output.Add(new RuleEvent(AslId, RuleOutcome.Violation, Severity.Serious, f.Time,
                                "You crossed the first stop line on a red light. The box ahead is for cyclists. Stop at the first line.",
                                "Highway Code rule 178"));
                        else ReportRed(a, light, f, users, output);
                    }
                    else if (light == LightState.Amber && a.CouldStopAtAmber)
                    {
                        output.Add(new RuleEvent(AmberId, RuleOutcome.Violation, Severity.Driving, f.Time,
                            "The light turned amber when you could still stop safely. Amber means stop.",
                            "Highway Code rule 175"));
                        a.CouldStopAtAmber = false;
                    }
                }

                if (_hasPrev && a.AdvancedLine != null && a.AdvancedLine.CrossedBy(_prevFront, front)
                    && (light == LightState.Red || light == LightState.RedAmber))
                    ReportRed(a, light, f, users, output);

                if (light == LightState.Red && !a.PraisedThisRed && f.Ego.SpeedMps < 0.3)
                {
                    var (along, lateral) = a.StopLine.Measure(front);
                    if (along >= -0.2 && along < 6 && lateral < 2.0 && Aligned(f.Ego, a.StopLine))
                    {
                        a.PraisedThisRed = true;
                        output.Add(new RuleEvent(RedId, RuleOutcome.GoodPractice, Severity.None, f.Time,
                            a.AdvancedLine != null ? "Good: you stopped at the first line and left the cycle box clear." : "Good: you stopped at the line on red.",
                            a.AdvancedLine != null ? "Highway Code rule 178" : "Highway Code rule 175"));
                    }
                }
            }
            foreach (var a in _approaches) _last[a.Group] = lights[a.Group];
            _prevFront = front;
            _hasPrev = true;
        }

        private static void ReportRed(Approach a, LightState light, in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            bool crossTraffic = false;
            foreach (var u in users)
            {
                if (u.SpeedMps < 1.0 || (u.Position - a.JunctionCentre).Length > 18) continue;
                double c = Math.Abs(Math.Cos(u.Heading - a.StopLine.Heading));
                if (c < 0.7) crossTraffic = true;
            }
            if (light == LightState.RedAmber)
                output.Add(new RuleEvent(RedAmberId, RuleOutcome.Violation, crossTraffic ? Severity.Dangerous : Severity.Serious, f.Time,
                    "You went on red and amber. Red and amber together still mean stop. Wait for green.",
                    "Highway Code: light signals controlling traffic"));
            else
                output.Add(new RuleEvent(RedId, RuleOutcome.Violation, crossTraffic ? Severity.Dangerous : Severity.Serious, f.Time,
                    crossTraffic ? "You drove through a red light into crossing traffic. Red means stop behind the white line."
                                 : "You drove through a red light. Red means stop behind the white line.",
                    "Highway Code rules 175 and 176"));
        }

        private static bool Aligned(in CarState s, LaneLine l) => Math.Cos(s.Heading - l.Heading) > 0.7;
    }

    /// <summary>
    /// GB.JCT.GIVE_WAY (rule 172): at a give-way line, give way to traffic on the major road. Judged by the outcome:
    /// after you cross the line, did anyone with priority have to slow down or brake hard for you?
    /// </summary>
    public sealed class GiveWayRule
    {
        public const string RuleId = "GB.JCT.GIVE_WAY";
        private const string Source = "Highway Code rule 172";

        public sealed class Line
        {
            public Line(LaneLine line, Vec2 junctionCentre)
            {
                Paint = line;
                JunctionCentre = junctionCentre;
            }

            public LaneLine Paint { get; }
            public Vec2 JunctionCentre { get; }
        }

        private readonly List<Line> _lines;
        private Vec2 _prevFront;
        private bool _hasPrev;
        private Line? _active;
        private double _since;
        private Severity _reported;
        private double _maxDecel;

        public GiveWayRule(List<Line> lines) => _lines = lines;

        public double MinorDecelMps2 = 1.5, SeriousDecelMps2 = 3.0, DangerousDecelMps2 = 6.0;
        public double WindowS = 10;

        public void Reset()
        {
            _hasPrev = false;
            _active = null;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Vec2 front = CarBody.Front(f.Ego);
            if (_hasPrev && _active == null)
                foreach (var l in _lines)
                    if (l.Paint.CrossedBy(_prevFront, front))
                    {
                        _active = l;
                        _since = f.Time;
                        _reported = Severity.None;
                        _maxDecel = 0;
                    }
            _prevFront = front;
            _hasPrev = true;
            if (_active == null) return;

            bool contact = false;
            string who = "a car";
            foreach (var u in users)
            {
                if (u.BrakingForPlayer && -u.LastAccelMps2 > _maxDecel) { _maxDecel = -u.LastAccelMps2; who = u.IsCyclist ? "a cyclist" : "a car"; }
                if (CarBody.Clearance(f.Ego, u.Position) < 0.3 && (u.Position - _active.JunctionCentre).Length < 25) contact = true;
            }

            if ((contact || _maxDecel >= DangerousDecelMps2) && _reported < Severity.Dangerous)
            {
                _reported = Severity.Dangerous;
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Dangerous, f.Time,
                    $"You pulled out in front of {who} and it nearly hit you. At a give-way line, wait for a safe gap.", Source));
            }
            else if (_maxDecel >= SeriousDecelMps2 && _reported < Severity.Serious)
            {
                _reported = Severity.Serious;
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                    $"You pulled out and {who} had to brake hard. Traffic on the main road goes first.", Source));
            }

            bool over = (CarBody.Centre(f.Ego) - _active.JunctionCentre).Length > 30 || f.Time - _since > WindowS;
            if (over)
            {
                if (_reported == Severity.None && _maxDecel >= MinorDecelMps2)
                    output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Driving, f.Time,
                        $"You pulled out and {who} had to slow down for you. Wait for a bigger gap.", Source));
                _active = null;
            }
        }
    }

    /// <summary>
    /// GB.JCT.STOP_SIGN (rule 171): at a STOP line you must stop completely behind the line, even if the road looks clear.
    /// Judged when the front of the car crosses the line: did it come to a halt (below <see cref="StoppedMps"/>) in the
    /// last <see cref="ApproachM"/> metres before it, with the front still behind the line?
    /// </summary>
    public sealed class StopSignRule
    {
        public const string RuleId = "GB.JCT.STOP_SIGN";
        private const string Source = "Highway Code rule 171";

        private readonly List<LaneLine> _lines;
        private Vec2 _prevFront;
        private bool _hasPrev;
        private readonly Dictionary<LaneLine, bool> _stopped = new Dictionary<LaneLine, bool>();

        public StopSignRule(List<LaneLine> lines) => _lines = lines;

        public double StoppedMps = 0.2, ApproachM = 6;

        public void Reset()
        {
            _hasPrev = false;
            _stopped.Clear();
        }

        public void OnFrame(in DriverFrame f, List<RuleEvent> output)
        {
            Vec2 front = CarBody.Front(f.Ego);
            foreach (var l in _lines)
            {
                var (along, lateral) = l.Measure(front);
                bool aligned = Math.Cos(f.Ego.Heading - l.Heading) > 0.7;
                if (aligned && lateral < 2.5 && along > 0 && along <= ApproachM && f.Ego.SpeedMps < StoppedMps)
                    _stopped[l] = true;
                if (_hasPrev && l.CrossedBy(_prevFront, front))
                {
                    bool stopped = _stopped.TryGetValue(l, out var b) && b;
                    _stopped[l] = false;
                    if (stopped)
                        output.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time,
                            "You stopped completely at the STOP line before you moved on.", Source));
                    else
                        output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                            "You did not stop at the STOP line. At a STOP sign, stop completely behind the line, even if the road looks clear.", Source));
                }
            }
            _prevFront = front;
            _hasPrev = true;
        }
    }

    /// <summary>
    /// GB.SCH.SLOW (rule 208): slow down near schools. The school zone starts <see cref="ApproachM"/> before a school warning sign and
    /// ends <see cref="PastM"/> after it, on the road the sign is on, for traffic going the way the sign faces. Inside it, doing more than
    /// <see cref="LimitMph"/> (ASSUMPTION pending ADI review: rule 208 says only "drive very slowly", so this is the game's own
    /// proxy, listed under Game thresholds in docs/02-rules-catalogue.md; messages never quote it as a Highway Code figure) for <see cref="SustainS"/> seconds is a driving fault, or serious if anyone
    /// on foot is within <see cref="PeopleM"/> of the car. Passing through at or below the limit earns good-practice feedback once per zone.
    /// Without sign headings (older tests and maps) a zone is a circle of <see cref="RadiusM"/> around the sign instead.
    /// </summary>
    public sealed class SchoolSlowRule
    {
        public const string RuleId = "GB.SCH.SLOW";
        private const string Source = "Highway Code rule 208";

        private readonly List<Vec2> _zones;
        private readonly List<double>? _headings;
        private readonly List<(double approach, double past)>? _extents;
        private int _active = -1;
        private double _overSince = double.NaN;
        private Severity _reported;
        private bool _everOver;

        /// <param name="zoneExtents">Per sign: metres before the sign where the zone starts and metres after it where it ends (from the sign data); defaults when null.</param>
        public SchoolSlowRule(List<Vec2> zoneCentres, List<double>? signHeadingsRad = null, List<(double approach, double past)>? zoneExtents = null)
        {
            _zones = zoneCentres;
            _extents = zoneExtents != null && zoneExtents.Count == zoneCentres.Count ? zoneExtents : null;
            _headings = signHeadingsRad != null && signHeadingsRad.Count == zoneCentres.Count ? signHeadingsRad : null;
        }

        public double RadiusM = 100, LimitMph = 20, SustainS = 1.5, PeopleM = 15;
        public double ApproachM = 90, PastM = 30, HalfWidthM = 14, HeadingToleranceRad = 1.05;

        /// <summary>True while you are inside a school zone (the game shows a hint).</summary>
        public bool InZone => _active >= 0;

        public void Reset()
        {
            _active = -1;
            _overSince = double.NaN;
            _reported = Severity.None;
            _everOver = false;
        }

        private bool Inside(int i, in CarState ego, Vec2 c)
        {
            if (_headings == null) return (_zones[i] - c).Length <= RadiusM;
            double h = _headings[i];
            if (Math.Abs(LaneGraph.Angle(ego.Heading - h)) > HeadingToleranceRad) return false; // going the other way, or across
            Vec2 dir = Vec2.FromHeading(h), d = c - _zones[i];
            double along = d.Dot(dir), side = Math.Abs(d.Dot(dir.LeftNormal));
            double before = _extents?[i].approach ?? ApproachM, after = _extents?[i].past ?? PastM;
            return along >= -before && along <= after && side <= HalfWidthM;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<Pedestrian> people, List<RuleEvent> output)
        {
            Vec2 c = CarBody.Centre(f.Ego);
            int inside = -1;
            for (int i = 0; i < _zones.Count; i++)
                if (Inside(i, f.Ego, c)) { inside = i; break; }

            if (inside != _active)
            {
                if (_active >= 0 && !_everOver)
                    output.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time,
                        "You kept your speed down near the school. Children can step out without warning.", Source));
                _active = inside;
                _overSince = double.NaN;
                _reported = Severity.None;
                _everOver = false;
            }
            if (_active < 0) return;

            if (f.Ego.SpeedMph <= LimitMph) { _overSince = double.NaN; return; }
            _everOver = true;
            if (double.IsNaN(_overSince)) _overSince = f.Time;
            if (f.Time - _overSince < SustainS) return;

            bool people15 = false;
            foreach (var p in people) if ((p.Position - c).Length <= PeopleM) { people15 = true; break; }
            Severity sev = people15 ? Severity.Serious : Severity.Driving;
            if (sev <= _reported) return;
            _reported = sev;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, sev, f.Time,
                people15
                    ? $"You were doing {Math.Round(f.Ego.SpeedMph):0} mph with people close by near a school. Slow right down."
                    : $"You were doing {Math.Round(f.Ego.SpeedMph):0} mph near a school. Slow down. Children may step out.",
                Source));
        }
    }

    /// <summary>
    /// GB.JCT.TURN_NEAR (rules 103 and 182): signal left in good time before you turn left at a junction. Judged when
    /// the car has turned left by more than <see cref="TurnRad"/> inside a junction: the left indicator must have been
    /// on for at least <see cref="SignalLeadS"/> seconds before the turn started. A fault is serious if a cyclist (or other
    /// road user) was on the nearside within <see cref="NearsideAheadM"/> ahead when the turn began, because the signal is
    /// for them. Position before the turn is covered by GB.POS.KEEP_LEFT. Thresholds are ASSUMPTIONs pending ADI review.
    /// </summary>
    public sealed class LeftTurnSignalRule
    {
        public const string RuleId = "GB.JCT.TURN_NEAR";
        private const string Source = "Highway Code rule 103";

        private readonly List<Vec2> _junctions;
        private readonly int _leftSign;
        private double _leftSince = double.NaN;
        private bool _inside;
        private double _entryHeading, _turnStartTime = double.NaN, _leftOnFor;
        private bool _judged, _roadUserOnInside, _tookTurn;

        /// <summary>
        /// With a lane graph, only a real turn counts: the car must have driven a turning connector (a turn off one road onto another),
        /// not just followed a road that bends through a junction. Without one (tests, fixtures), any turn counts.
        /// </summary>
        public LaneGraph? Graph;
        public TurnKind TurnKindJudged = TurnKind.Near;
        public LeftTurnSignalRule(List<Vec2> junctionCentres, DrivingSide side = DrivingSide.Left)
        {
            _junctions = junctionCentres;
            _leftSign = side == DrivingSide.Left ? -1 : 1; // world direction of a turn "to the nearside"
        }

        public double RadiusM = 14, TurnRad = 0.7, TurnStartRad = 0.17, SignalLeadS = 2.0, NearsideAheadM = 25, NearsideWidthM = 4.5;

        public void Reset()
        {
            _leftSince = double.NaN;
            _inside = false;
            _judged = false;
            _turnStartTime = double.NaN;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            if (f.Indicator == _leftSign) { if (double.IsNaN(_leftSince)) _leftSince = f.Time; }
            else _leftSince = double.NaN;

            Vec2 c = CarBody.Centre(f.Ego);
            bool inside = false;
            foreach (var j in _junctions) if ((j - c).Length <= RadiusM) { inside = true; break; }

            if (inside && !_inside)
            {
                _entryHeading = f.Ego.Heading;
                _judged = false;
                _tookTurn = Graph == null;
                _turnStartTime = double.NaN;
            }
            _inside = inside;
            if (!inside || _judged) return;
            if (!_tookTurn)
            {
                var near = Graph!.Nearest(c, out _, out double nd);
                if (near != null && nd < 2.5 && near.Kind == SegmentKind.Connector && near.Turn == TurnKindJudged) _tookTurn = true;
            }

            double turned = LaneGraph.Angle(f.Ego.Heading - _entryHeading) * _leftSign; // > 0 = turned toward the nearside
            if (double.IsNaN(_turnStartTime) && turned > TurnStartRad)
            {
                _turnStartTime = f.Time;
                _leftOnFor = double.IsNaN(_leftSince) ? 0 : f.Time - _leftSince;
                _roadUserOnInside = false;
                Vec2 fwd = Vec2.FromHeading(_entryHeading);
                foreach (var u in users)
                {
                    Vec2 d = u.Position - c;
                    double ahead = d.Dot(fwd), side = d.Dot(fwd.LeftNormal) * (_leftSign == -1 ? 1 : -1); // + = on the nearside
                    if (ahead > -3 && ahead < NearsideAheadM && side > -0.5 && side < NearsideWidthM) { _roadUserOnInside = true; break; }
                }
            }
            if (turned < TurnRad) return;
            if (!_tookTurn) return; // followed a bend in the road, not a turn

            _judged = true;
            if (_leftOnFor >= SignalLeadS)
                output.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time,
                    "You signalled left in good time before you turned.", Source));
            else
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, _roadUserOnInside ? Severity.Serious : Severity.Driving, f.Time,
                    _roadUserOnInside
                        ? "You turned left without a clear signal while someone was on your inside. Signal early so they know."
                        : _leftOnFor <= 0
                            ? "You turned left without signalling. Signal early so others know what you plan to do."
                            : "You signalled left too late. Signal at least two seconds before you turn.", Source));
        }
    }

    /// <summary>
    /// GB.JCT.TURN_FAR_GAP (rule 180): when you turn right across the road, wait for a safe gap in oncoming traffic.
    /// Judged from the moment the car has turned <see cref="TurnStartRad"/> to the offside inside a junction until it
    /// leaves: an oncoming vehicle that would reach the car within <see cref="SeriousTtcS"/> seconds, or that had to brake
    /// for it, is a serious fault, and dangerous at <see cref="DangerousTtcS"/> seconds or a hard stop.
    /// Thresholds are ASSUMPTIONs pending ADI review.
    /// </summary>
    public sealed class RightTurnGapRule
    {
        public const string RuleId = "GB.JCT.TURN_FAR_GAP";
        private const string Source = "Highway Code rule 180";

        private readonly List<Vec2> _junctions;
        private readonly int _rightSign;
        private bool _inside, _turning, _sawOncoming, _committedJudged, _tookTurn;

        /// <summary>With a lane graph, only a real right turn (a turning connector) is judged, not a road that bends right through a junction.</summary>
        public LaneGraph? Graph;
        private double _entryHeading;
        private Severity _reported;

        public RightTurnGapRule(List<Vec2> junctionCentres, DrivingSide side = DrivingSide.Left)
        {
            _junctions = junctionCentres;
            _rightSign = side == DrivingSide.Left ? 1 : -1; // the offside turn: right in the UK
        }

        public double RadiusM = 14, TurnStartRad = 0.35, LookAheadM = 70, SeriousTtcS = 3.5, DangerousTtcS = 1.5,
            SeriousDecelMps2 = 2.0, DangerousDecelMps2 = 4.0;

        public void Reset()
        {
            _inside = _turning = _sawOncoming = false;
            _reported = Severity.None;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Vec2 c = CarBody.Centre(f.Ego);
            bool inside = false;
            foreach (var j in _junctions) if ((j - c).Length <= RadiusM) { inside = true; break; }

            if (inside && !_inside) { _entryHeading = f.Ego.Heading; _turning = _sawOncoming = _committedJudged = false; _reported = Severity.None; _tookTurn = Graph == null; }
            if (inside && !_tookTurn)
            {
                var near = Graph!.Nearest(c, out _, out double nd);
                if (near != null && nd < 2.5 && near.Kind == SegmentKind.Connector && near.Turn == TurnKind.Far) _tookTurn = true;
            }
            bool leaving = _inside && !inside;
            _inside = inside;

            if (inside)
            {
                double turned = LaneGraph.Angle(f.Ego.Heading - _entryHeading) * _rightSign;
                if (!_turning && turned > TurnStartRad && _tookTurn) _turning = true;
                if (_turning) Judge(f, c, users, output);
            }
            else if (leaving && _turning)
            {
                if (_reported == Severity.None && _sawOncoming)
                    output.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time,
                        "You waited for a safe gap in the oncoming traffic before you turned right.", Source));
                _turning = false;
            }
        }

        private void Judge(in DriverFrame f, Vec2 car, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Vec2 approach = Vec2.FromHeading(_entryHeading);
            double worstTtc = double.MaxValue, worstDecel = 0;
            bool atCommitment = !_committedJudged; // the gap is judged once, when the turn is committed; after that only real braking counts
            _committedJudged = true;
            foreach (var u in users)
            {
                Vec2 d = u.Position - car;
                double ahead = d.Dot(approach), side = Math.Abs(d.Dot(approach.LeftNormal));
                bool oncoming = Math.Cos(u.Heading - (_entryHeading + Math.PI)) > 0.7;
                if (!oncoming || ahead <= 0 || ahead > LookAheadM || side > 6) continue;
                _sawOncoming = true;
                double ttc = Math.Max(0, ahead - u.LengthM / 2 - CarBody.HalfLength) / Math.Max(u.SpeedMps, 0.5);
                if (atCommitment && ttc < worstTtc) worstTtc = ttc;
                if (u.BrakingForPlayer && -u.LastAccelMps2 > worstDecel) worstDecel = -u.LastAccelMps2;
            }

            Severity sev = worstTtc < DangerousTtcS || worstDecel >= DangerousDecelMps2 ? Severity.Dangerous
                         : worstTtc < SeriousTtcS || worstDecel >= SeriousDecelMps2 ? Severity.Serious
                         : Severity.None;
            if (sev <= _reported) return;
            _reported = sev;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, sev, f.Time,
                sev == Severity.Dangerous
                    ? "You turned right across oncoming traffic and almost caused a crash. Wait until the road is clear."
                    : "You turned right too close to oncoming traffic. Wait for a bigger gap.", Source));
        }
    }

    /// <summary>
    /// GB.XNG.ZEBRA (rule 195) and GB.JCT.H2_PEDESTRIANS (rules H2, 170): give way to people waiting at a zebra or
    /// waiting to cross a side road you turn into or out of; you must stop once someone is on a zebra.
    /// </summary>
    public sealed class PedestrianCrossingRule
    {
        public const string ZebraId = "GB.XNG.ZEBRA", H2Id = "GB.JCT.H2_PEDESTRIANS";

        private readonly List<CrossingArea> _areas;
        private readonly HashSet<int> _inside = new HashSet<int>();
        private readonly HashSet<int> _dangerReported = new HashSet<int>();
        private readonly HashSet<int> _praised = new HashSet<int>();

        public PedestrianCrossingRule(List<CrossingArea> areas) => _areas = areas;

        public void Reset()
        {
            _inside.Clear();
            _dangerReported.Clear();
            _praised.Clear();
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<Pedestrian> people, List<RuleEvent> output)
        {
            Vec2 front = CarBody.Front(f.Ego);
            foreach (var area in _areas)
            {
                if (area.Kind == CrossingKind.Other) continue; // light-controlled crossings are judged by the signals
                bool zebra = area.Kind == CrossingKind.Zebra;
                bool on = false, waiting = false;
                double minClear = double.MaxValue;
                foreach (var p in people)
                {
                    if (p.Crossing != area.Id) continue;
                    if (p.State == PedState.Crossing) { on = true; minClear = Math.Min(minClear, CarBody.Clearance(f.Ego, p.Position)); }
                    else if (p.State == PedState.Waiting) waiting = true;
                }

                bool inside = Geo2.PointInPolygon(front, area.Polygon) || Geo2.PointInPolygon(CarBody.Centre(f.Ego), area.Polygon);
                bool entered = inside && !_inside.Contains(area.Id);
                if (inside) _inside.Add(area.Id);
                else if (_inside.Remove(area.Id)) _dangerReported.Remove(area.Id);

                if (entered)
                {
                    _praised.Remove(area.Id);
                    if (on)
                        output.Add(new RuleEvent(zebra ? ZebraId : H2Id, RuleOutcome.Violation, Severity.Serious, f.Time,
                            zebra ? "Someone was on the zebra crossing. You must stop and let them cross."
                                  : "Someone was crossing the side road. Give way to people crossing where you turn.",
                            zebra ? "Highway Code rule 195" : "Highway Code rules H2 and 170"));
                    else if (waiting && f.Ego.SpeedMph > 5)
                        output.Add(new RuleEvent(zebra ? ZebraId : H2Id, RuleOutcome.Violation, Severity.Driving, f.Time,
                            zebra ? "Someone was waiting at the zebra crossing. Slow down and let them cross."
                                  : "Someone was waiting to cross the side road. Give way to them when you turn.",
                            zebra ? "Highway Code rule 195" : "Highway Code rules H2 and 170"));
                }

                if (inside && on && minClear < 1.0 && f.Ego.SpeedMph > 10 && _dangerReported.Add(area.Id))
                    output.Add(new RuleEvent(zebra ? ZebraId : H2Id, RuleOutcome.Violation, Severity.Dangerous, f.Time,
                        "You drove very close to a person who was crossing. Stop and wait until they are across.",
                        zebra ? "Highway Code rule 195" : "Highway Code rules H2 and 170"));

                // Praise for stopping before the crossing while someone is on it or waiting.
                if (!inside && (on || waiting) && f.Ego.SpeedMps < 0.5 && !_praised.Contains(area.Id) && Near(front, area.Polygon, 10))
                {
                    _praised.Add(area.Id);
                    output.Add(new RuleEvent(zebra ? ZebraId : H2Id, RuleOutcome.GoodPractice, Severity.None, f.Time,
                        "Good: you stopped and let people cross.", zebra ? "Highway Code rule 195" : "Highway Code rule H2"));
                }
            }
        }

        private static bool Near(Vec2 p, Vec2[] poly, double within)
        {
            Vec2 c = new Vec2(0, 0);
            foreach (var v in poly) c = c + v;
            c = c * (1.0 / poly.Length);
            return (p - c).Length < within;
        }
    }

    /// <summary>GB.XNG.ZIGZAG_OVERTAKE (rule 191): don't overtake the moving vehicle nearest a crossing, or one stopped to give way, on the zig-zags.</summary>
    public sealed class ZigZagOvertakeRule
    {
        public const string RuleId = "GB.XNG.ZIGZAG_OVERTAKE";
        private readonly List<Vec2[]> _zones;
        private readonly Dictionary<int, double> _along = new Dictionary<int, double>();
        private readonly HashSet<int> _reported = new HashSet<int>();

        public ZigZagOvertakeRule(List<Vec2[]> zones) => _zones = zones;

        public void Reset()
        {
            _along.Clear();
            _reported.Clear();
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Vec2 me = CarBody.Centre(f.Ego), fwd = Vec2.FromHeading(f.Ego.Heading);
            bool inZone = false;
            foreach (var z in _zones) if (Geo2.PointInPolygon(me, z)) inZone = true;

            foreach (var u in users)
            {
                Vec2 d = u.Position - me;
                double along = d.Dot(fwd), lateral = Math.Abs(d.Dot(fwd.LeftNormal));
                bool sameWay = Math.Cos(u.Heading - f.Ego.Heading) > 0.8;
                if (!sameWay || lateral > 6 || Math.Abs(along) > 30) { _along.Remove(u.Id); continue; }

                if (_along.TryGetValue(u.Id, out double before) && before > 0.5 && along <= 0.5)
                {
                    bool theirZone = false;
                    foreach (var z in _zones) if (Geo2.PointInPolygon(u.Position, z)) theirZone = true;
                    if ((inZone || theirZone) && _reported.Add(u.Id))
                        output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                            $"You overtook {(u.IsCyclist ? "a cyclist" : "a car")} on the zig-zag lines by a crossing. Never overtake here.",
                            "Highway Code rule 191"));
                }
                _along[u.Id] = along;
            }
        }
    }

    /// <summary>
    /// GB.JCT.BOX (rule 174): don't enter a yellow box unless your exit is clear. You may wait in it when turning
    /// across traffic (right in the UK) and only oncoming traffic, or others waiting to turn, stop you.
    /// </summary>
    public sealed class BoxJunctionRule
    {
        public const string RuleId = "GB.JCT.BOX";
        private readonly List<Vec2[]> _boxes;
        private readonly DrivingSide _side;
        private int _inBox = -1;
        private double _entryHeading, _stoppedSince = double.NaN;
        private bool _reported;

        public BoxJunctionRule(List<Vec2[]> boxes, DrivingSide side)
        {
            _boxes = boxes;
            _side = side;
        }

        public double StoppedForS = 2.0;

        public void Reset()
        {
            _inBox = -1;
            _stoppedSince = double.NaN;
            _reported = false;
        }

        public void OnFrame(in DriverFrame f, List<RuleEvent> output)
        {
            Vec2 me = CarBody.Centre(f.Ego);
            int box = -1;
            for (int i = 0; i < _boxes.Count; i++) if (Geo2.PointInPolygon(me, _boxes[i])) box = i;

            if (box != _inBox)
            {
                _inBox = box;
                _entryHeading = f.Ego.Heading;
                _stoppedSince = double.NaN;
                _reported = false;
            }
            if (box < 0) return;

            if (f.Ego.SpeedMps > 0.5) { _stoppedSince = double.NaN; return; }
            if (double.IsNaN(_stoppedSince)) _stoppedSince = f.Time;
            if (_reported || f.Time - _stoppedSince < StoppedForS) return;

            // Far turn: right in left-hand traffic. Indicator +1 = right.
            int farDir = _side == DrivingSide.Left ? 1 : -1;
            double turned = LaneGraph.Angle(f.Ego.Heading - _entryHeading) * farDir; // > 0 = turned toward the far side
            bool turningFar = f.Indicator == farDir || turned > 0.35;
            if (turningFar) return;

            _reported = true;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                "You stopped in the yellow box. Only go in when your exit is clear.", "Highway Code rule 174"));
        }
    }

    /// <summary>All town-junction rules, built from a lane graph.</summary>
    public sealed class TownRules
    {
        public TownRules(LaneGraph g, DrivingSide side = DrivingSide.Left, IEnumerable<string>? ringLinkIds = null,
            RoundaboutLaneData? roundaboutLanes = null, Func<int, (string link, int lane)?>? approachLaneOf = null,
            Func<string, bool>? linkHasPavement = null, IReadOnlyList<(Vec2 centre, double diameterM)>? miniRoundabouts = null)
        {
            var approaches = new List<TrafficLightRule.Approach>();
            var giveWays = new List<GiveWayRule.Line>();
            var stops = new List<LaneLine>();
            var junctions = new List<Vec2>();
            var conn = new int[g.Nodes.Count];
            foreach (var s in g.Segments) if (s.Kind == SegmentKind.Connector && s.Node >= 0) conn[s.Node]++;
            // Nodes on or at a roundabout ring are judged by PackRoundaboutRule, not as ordinary turns (every bend round the ring is a "turn").
            var ringIds = new HashSet<string>(ringLinkIds ?? Array.Empty<string>());
            var ringNodes = new HashSet<int>();
            foreach (var c in g.Segments)
            {
                if (c.Kind != SegmentKind.Connector || c.Node < 0 || c.FromLane < 0 || c.ToLane < 0) continue;
                if (ringIds.Contains(g.Segments[c.FromLane].SourceId) || ringIds.Contains(g.Segments[c.ToLane].SourceId)) ringNodes.Add(c.Node);
            }
            // Mini-roundabouts are roundabouts too: a turn through one is not an ordinary left or right turn.
            bool IsMini(Vec2 p) { if (miniRoundabouts != null) foreach (var m in miniRoundabouts) if ((m.centre - p).Length < 8) return true; return false; }
            for (int i = 0; i < g.Nodes.Count; i++) if ((g.Nodes[i].Signalised || conn[i] > 2) && !ringNodes.Contains(i) && !IsMini(g.Nodes[i].Centre)) junctions.Add(g.Nodes[i].Centre);
            TurnJunctionCount = junctions.Count;
            foreach (var s in g.Segments)
            {
                if (s.Kind != SegmentKind.Lane || s.EndNode < 0) continue;
                Vec2 centre = g.Nodes[s.EndNode].Centre;
                var (pEnd, hEnd) = s.Path.Sample(s.Length);
                if (s.EndControl == LineControl.Signals)
                {
                    var (pStop, hStop) = s.Path.Sample(s.StopLineS);
                    approaches.Add(new TrafficLightRule.Approach(s.SignalGroup, LaneLine.Across(pStop, hStop),
                        s.HasAdvancedStopLine ? LaneLine.Across(pEnd, hEnd) : null, centre));
                }
                else if (s.EndControl == LineControl.GiveWay && s.Confidence >= 0.7)
                    giveWays.Add(new GiveWayRule.Line(LaneLine.Across(pEnd, hEnd), centre));
                else if (s.EndControl == LineControl.Stop && s.Confidence >= 0.7)
                    stops.Add(LaneLine.Across(pEnd, hEnd));
            }
            var boxes = new List<Vec2[]>();
            foreach (var n in g.Nodes) if (n.Box != null) boxes.Add(n.Box);

            Lights = new TrafficLightRule(approaches);
            GiveWay = new GiveWayRule(giveWays);
            StopSign = new StopSignRule(stops);
            LeftTurn = new LeftTurnSignalRule(junctions, side) { Graph = g };
            RightTurnGap = new RightTurnGapRule(junctions, side) { Graph = g };
            DualKeepLeft = new DualKeepLeftRule(g, side);
            _laneGraph = g;
            MiniRoundabout = new MiniRoundaboutRule(miniRoundabouts ?? new List<(Vec2, double)>());
            Roundabout = new PackRoundaboutRule(g, ringLinkIds ?? Array.Empty<string>(), side) { LaneData = roundaboutLanes, ApproachLaneOf = approachLaneOf };
            PedestrianPassing = new PedestrianPassingRule
            {
                // Someone is "in the road" when they stand within a lane's width of a lane centreline; the road runs the way that lane runs.
                RoadHeadingAt = p =>
                {
                    var seg = g.Nearest(p, out double s, out double d, lanesOnly: true);
                    if (seg == null || d > 1.75) return null;
                    // On a road with pavements, a person drawn in the lane is a simulation artefact (their route runs over the road):
                    // they belong on the pavement, so nobody is "walking in the road" there.
                    if (linkHasPavement != null && linkHasPavement(seg.SourceId)) return null;
                    return seg.Path.Sample(s).heading;
                },
            };
            Crossings = new PedestrianCrossingRule(g.CrossingAreas);
            ZigZags = new ZigZagOvertakeRule(g.ZigZags);
            ZigZagParking = new ZigZagParkingRule(g.ZigZags);
            Box = new BoxJunctionRule(boxes, side);
        }

        public TrafficLightRule Lights { get; }
        public GiveWayRule GiveWay { get; }
        public StopSignRule StopSign { get; }
        public LeftTurnSignalRule LeftTurn { get; }
        /// <summary>How many junctions the ordinary left and right turn rules watch (roundabouts and mini-roundabouts are left out).</summary>
        public int TurnJunctionCount { get; }
        public RightTurnGapRule RightTurnGap { get; }
        public PackRoundaboutRule Roundabout { get; }
        private readonly LaneGraph _laneGraph;
        public DualKeepLeftRule DualKeepLeft { get; }
        /// <summary>Set when the map has bus lanes (see <see cref="SetBusLanes"/>).</summary>
        public BusLaneRule? BusLane { get; private set; }
        public LightCrossingRule? LightCrossings { get; private set; }
        public LightCrossingSet? CrossingSet { get; private set; }

        /// <summary>Judges the signalled crossings (pelican, puffin, toucan): stopping at the line on red. The same set drives the lights the game draws.</summary>
        public void SetLightCrossings(LightCrossingSet set)
        {
            CrossingSet = set;
            LightCrossings = set.Count == 0 ? null : new LightCrossingRule(set.Lines, set.Headings, set.Phase);
        }

        public CycleLaneRule? CycleSolid { get; private set; }
        public CycleLaneRule? CycleBroken { get; private set; }

        /// <summary>
        /// Judges the cycle lanes: each is a strip of the given width on the kerb side of the lane edge of the listed lane segment. The car is "in"
        /// one when its body crosses the lane edge while heading roughly along the lane.
        /// </summary>
        public void SetCycleLanes(IEnumerable<(int laneSegmentId, double widthM, bool mandatory)> lanes, double laneWidthM)
        {
            var solid = new List<(PathPolyline path, double w)>();
            var broken = new List<(PathPolyline path, double w)>();
            foreach (var (id, w, mandatory) in lanes) (mandatory ? solid : broken).Add((_laneGraph.Segments[id].Path, w));
            Func<List<(PathPolyline path, double w)>, Func<CarState, double>> make = list => car =>
            {
                var c = CarBody.Centre(car);
                foreach (var (path, w) in list)
                {
                    var (s, _, d) = path.Project(c);
                    if (d > 4 || s <= 0.5 || s >= path.Length - 0.5) continue;
                    var (p, h) = path.Sample(s);
                    if (Math.Abs(LaneGraph.Angle(car.Heading - h)) > 0.6) continue;           // turning or crossing, not driving along it
                    double lateral = (c - p).Dot(Vec2.FromHeading(h).LeftNormal);          // + is towards the kerb
                    double bodyEdge = lateral + 0.9;                                         // the car's kerb-side edge
                    if (bodyEdge > laneWidthM / 2 && lateral - 0.9 < laneWidthM / 2 + w) return bodyEdge - laneWidthM / 2;
                }
                return 0;
            };
            CycleSolid = solid.Count == 0 ? null : new CycleLaneRule(true, make(solid));
            CycleBroken = broken.Count == 0 ? null : new CycleLaneRule(false, make(broken));
        }

        /// <summary>Judges driving in the given lane segments (the bus lanes of the map): the car is "in" one when its centre is within 1.6 m of the lane's line.</summary>
        public void SetBusLanes(IEnumerable<int> laneSegmentIds)
        {
            var paths = new List<PathPolyline>();
            foreach (var id in laneSegmentIds) paths.Add(_laneGraph.Segments[id].Path);
            BusLane = paths.Count == 0 ? null : new BusLaneRule(p => { foreach (var path in paths) if (path.Project(p).Item3 <= 1.6) return true; return false; });
        }
        public MiniRoundaboutRule MiniRoundabout { get; }
        public PedestrianPassingRule PedestrianPassing { get; }
        public PedestrianCrossingRule Crossings { get; }
        public ZigZagOvertakeRule ZigZags { get; }
        public ZigZagParkingRule ZigZagParking { get; }
        public BoxJunctionRule Box { get; }

        public void Reset()
        {
            Lights.Reset();
            GiveWay.Reset();
            StopSign.Reset();
            LeftTurn.Reset();
            RightTurnGap.Reset();
            Roundabout.Reset();
            DualKeepLeft.Reset();
            BusLane?.Reset();
            CycleSolid?.Reset();
            LightCrossings?.Reset();
            CycleBroken?.Reset();
            MiniRoundabout.Reset();
            PedestrianPassing.Reset();
            Crossings.Reset();
            ZigZags.Reset();
            ZigZagParking.Reset();
            Box.Reset();
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<LightState> lights, IReadOnlyList<Pedestrian> people,
            IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Lights.OnFrame(f, lights, users, output);
            GiveWay.OnFrame(f, users, output);
            StopSign.OnFrame(f, output);
            LeftTurn.OnFrame(f, users, output);
            RightTurnGap.OnFrame(f, users, output);
            Roundabout.OnFrame(f, output);
            DualKeepLeft.OnFrame(f, users, output);
            BusLane?.OnFrame(f, users, output);
            CycleSolid?.OnFrame(f, users, output);
            LightCrossings?.OnFrame(f, people, output);
            CycleBroken?.OnFrame(f, users, output);
            MiniRoundabout.OnFrame(f, users, output);
            PedestrianPassing.OnFrame(f, people, output);
            Crossings.OnFrame(f, people, output);
            ZigZags.OnFrame(f, users, output);
            ZigZagParking.OnFrame(f, users, people, output);
            Box.OnFrame(f, output);
        }
    }
}
