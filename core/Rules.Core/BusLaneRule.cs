using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// GB.BUS.LANE_HOURS (rule 141): do not drive in a bus lane while it is in use. Judged by how long you stay in it: 1.5 s is a minor fault,
    /// 4 s or 30 m is serious, and holding up traffic behind you in the lane (someone braking hard, 1.5 m/s² or more, within 30 m) is serious
    /// at once. Not judged within 20 m of a junction (you may be turning into the side road) or while signalling left. Lanes with no hours in
    /// the data count as always in use. Thresholds follow docs/specs/r60-rule-specs.md (ASSUMPTIONs pending ADI review).
    /// </summary>
    public sealed class BusLaneRule
    {
        public const string RuleId = "GB.BUS.LANE_HOURS";
        private const string Source = "Highway Code rule 141";
        public double MinorAfterS = 1.5, SeriousAfterS = 4.0, SeriousAfterM = 30, JunctionM = 20, BehindM = 30, BrakingMps2 = 1.5;

        private readonly Func<Vec2, bool> _inLane;
        private readonly IReadOnlyList<Vec2> _junctions;
        private double _since = double.NaN, _metres;
        private Vec2 _last;
        private Severity _reported = Severity.None;

        public BusLaneRule(Func<Vec2, bool> inBusLane, IReadOnlyList<Vec2>? junctions = null)
        {
            _inLane = inBusLane;
            _junctions = junctions ?? Array.Empty<Vec2>();
        }

        /// <summary>True while the car is in the bus lane (for the HUD hint).</summary>
        public bool InLane { get; private set; }

        public void Reset()
        {
            _since = double.NaN; _metres = 0; _reported = Severity.None; InLane = false;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            var pos = CarBody.Centre(f.Ego);
            bool exempt = f.Indicator < 0; // signalling left: turning into a side road
            foreach (var j in _junctions) if ((j - pos).Length < JunctionM) exempt = true;
            InLane = _inLane(pos);
            if (exempt || !InLane)
            {
                _since = double.NaN; _metres = 0;
                if (!exempt) _reported = Severity.None;
                return;
            }
            if (double.IsNaN(_since)) { _since = f.Time; _last = pos; _metres = 0; }
            else { _metres += (pos - _last).Length; _last = pos; }
            double inside = f.Time - _since;

            Severity s = Severity.None;
            string why = "";
            if (inside >= SeriousAfterS || _metres > SeriousAfterM) { s = Severity.Serious; why = "You drove a long way in a bus lane."; }
            else if (inside >= MinorAfterS) { s = Severity.Driving; why = "You drove in a bus lane."; }

            var fwd = Vec2.FromHeading(f.Ego.Heading);
            foreach (var u in users)
            {
                double along = (u.Position - pos).Dot(fwd);
                if (along < 0 && along > -BehindM && _inLane(u.Position) && u.LastAccelMps2 <= -BrakingMps2 && inside >= 0.5)
                { s = Severity.Serious; why = "A vehicle behind you in the bus lane had to brake."; }
            }
            if (s <= _reported) return;
            _reported = s;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, s, f.Time,
                why + " Keep out of the red bus lane while it is in use. You may cross it only to turn left into a side road.", Source));
        }
    }
}
