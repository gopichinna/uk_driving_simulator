using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// GB.POS.DUAL_KEEP_LEFT (rule 137): on a dual carriageway, drive in the left-hand lane unless you are overtaking. Judged on roads with
    /// two or more lanes your way and a limit of at least <see cref="MinLimitMph"/>: staying in a lane that is not the nearside lane for
    /// more than <see cref="AfterS"/> seconds, with no slower traffic ahead in the nearside lane to overtake, is a driving fault, and a serious one if faster traffic is held up close behind you for 3 s.
    /// Not judged while indicating, going slowly, or within <see cref="JunctionM"/> of a junction (you may be getting in lane).
    /// Thresholds are PROPOSED values pending ADI review.
    /// </summary>
    public sealed class DualKeepLeftRule
    {
        public const string RuleId = "GB.POS.DUAL_KEEP_LEFT";
        private const string Source = "Highway Code rule 137";

        private readonly LaneGraph _g;
        private readonly int _nearsideSign; // +1: the nearside is on the car's left (UK), -1: on its right
        private readonly Dictionary<int, List<int>> _groups = new Dictionary<int, List<int>>();
        private double _since = double.NaN;
        private bool _reported, _reportedSerious;
        private double _holdSince = double.NaN;

        /// <summary>Links with a climbing or overtaking lane (from dual_carriageways.json): the lane layout there is not a plain keep-left road, so they are not judged.</summary>
        public HashSet<string> SkipLinks { get; } = new HashSet<string>();

        public double MinLimitMph = 40, AfterS = 6, SeriousAfterS = 6, HoldUpM = 40, ClearAheadM = 40, JunctionM = 120, MinSpeedMps = 8;

        public DualKeepLeftRule(LaneGraph graph, DrivingSide side = DrivingSide.Left)
        {
            _g = graph;
            _nearsideSign = side == DrivingSide.Left ? 1 : -1;
        }

        public void Reset()
        {
            _since = double.NaN;
            _reported = _reportedSerious = false;
            _holdSince = double.NaN;
        }

        private List<int> Members(int group)
        {
            if (_groups.Count == 0)
                foreach (var s in _g.Segments)
                    if (s.Kind == SegmentKind.Lane && s.Group >= 0)
                    {
                        if (!_groups.TryGetValue(s.Group, out var l)) _groups[s.Group] = l = new List<int>();
                        l.Add(s.Id);
                    }
            return _groups.TryGetValue(group, out var m) ? m : new List<int>();
        }

        /// <summary>How many lanes lie nearer the nearside than this one (0 = the nearside lane), or -1 if it is not a multi-lane road.</summary>
        public int LaneIndex(Segment seg, double s)
        {
            var members = Members(seg.Group);
            if (members.Count < 2) return -1;
            var (p, h) = seg.Path.Sample(s);
            Vec2 left = Vec2.FromHeading(h).LeftNormal * _nearsideSign;
            double mine = 0;
            int index = 0;
            foreach (int id in members)
            {
                var m = _g.Segments[id];
                if (m.Id == seg.Id) continue;
                double off = (m.Path.Sample(Math.Min(m.Length, s * m.Length / Math.Max(seg.Length, 1e-6))).pos - p).Dot(left);
                if (off > mine + 0.5) index++;
            }
            return index;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            var pos = CarBody.Centre(f.Ego);
            var seg = _g.Nearest(pos, out double s, out double d, lanesOnly: true);
            if (seg == null || d > 2.5 || seg.Group < 0 || seg.SpeedLimitMph < MinLimitMph || SkipLinks.Contains(seg.SourceId)) { Reset(); return; }
            int index = LaneIndex(seg, s);
            if (index <= 0) { Reset(); return; }                                    // nearside lane, or not a multi-lane road
            if (seg.EndNode >= 0 && seg.Length - s < JunctionM) { _since = double.NaN; return; }
            if (f.Ego.SpeedMps < MinSpeedMps || f.Indicator != 0) { _since = double.NaN; return; }

            // Slower traffic ahead in a lane nearer the nearside: you are overtaking, so you are fine.
            Vec2 fwd = Vec2.FromHeading(f.Ego.Heading), left = fwd.LeftNormal * _nearsideSign;
            foreach (var u in users)
            {
                Vec2 rel = u.Position - pos;
                double ahead = rel.Dot(fwd), side = rel.Dot(left);
                if (ahead > 0 && ahead <= ClearAheadM && side > 1.5 && side < index * 3.6 + 1.8) { _since = double.NaN; return; }
            }

            if (double.IsNaN(_since)) _since = f.Time;
            double inLane = f.Time - _since;

            // Faster traffic close behind in your lane (within 40 m, going at least 0.5 m/s faster): you are holding it up.
            bool holdingUp = false;
            foreach (var u in users)
            {
                Vec2 rel = u.Position - pos;
                double ahead = rel.Dot(fwd), side = Math.Abs(rel.Dot(left));
                if (ahead < 0 && ahead > -HoldUpM && side < 1.8 && u.SpeedMps > f.Ego.SpeedMps + 0.5) holdingUp = true;
            }
            if (holdingUp) { if (double.IsNaN(_holdSince)) _holdSince = f.Time; } else _holdSince = double.NaN;
            bool serious = inLane > SeriousAfterS && !double.IsNaN(_holdSince) && f.Time - _holdSince >= 3;

            if (serious && !_reportedSerious)
            {
                _reportedSerious = _reported = true;
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                    "You stayed in the right-hand lane with faster traffic close behind you. Move left when it is safe: the right lane is for overtaking.", Source));
                return;
            }
            if (_reported || inLane <= AfterS) return;
            _reported = true;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Driving, f.Time,
                "Move back into the left-hand lane. On a dual carriageway, stay in the left lane unless you are overtaking.", Source));
        }
    }
}
