using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// GB.VRU.PASS_PEDESTRIAN (rule 163): when you pass someone walking in the road, slow down and leave plenty of room.
    /// Judged once, when a pedestrian in the carriageway has gone past (they were ahead within <see cref="WindowM"/>, then behind):
    ///   dangerous: less than <see cref="DangerousGapM"/> clearance, or faster than <see cref="DangerousMph"/>;
    ///   serious:   less than <see cref="MinGapM"/> clearance;
    ///   minor:     clearance fine but faster than <see cref="SlowMph"/>.
    /// Only people walking along the carriageway count; people crossing it (even at a side road) are left to the crossing rules, and people on the pavement are not judged (<see cref="RoadHeadingAt"/> says who is in the road and which way it runs). Thresholds are PROPOSED values
    /// pending ADI review. Rule 163 says only "at a low speed" and "at least 2 metres": <see cref="SlowMph"/> and <see cref="DangerousMph"/>
    /// are the game's own measurable proxy for "low speed" (docs/02-rules-catalogue.md, Game thresholds) and are never shown to players
    /// as a Highway Code figure. The 2 m gap is the Code's own figure.
    /// </summary>
    public sealed class PedestrianPassingRule
    {
        public const string RuleId = "GB.VRU.PASS_PEDESTRIAN";
        private const string Source = "Highway Code rule 163";

        private sealed class Pass { public bool SawAhead, Alongside; public double MinClear = double.MaxValue, MaxMph; }

        private readonly Dictionary<int, Pass> _passes = new Dictionary<int, Pass>();
        private readonly List<int> _seen = new List<int>();

        /// <summary>
        /// The direction the road runs at this point if the point is in the carriageway, or null if it is not (on the pavement, say).
        /// Left unset, everyone counts as walking along the road, as in the replay fixtures. A road pack uses the lane graph.
        /// </summary>
        public Func<Vec2, double?>? RoadHeadingAt;

        /// <summary>A person whose walking direction is within this angle (cosine) of the road's direction is walking along it.</summary>
        public double AlongTolerance = 0.75;

        public double LateralM = 7, WindowM = 10, MinGapM = 2.0, DangerousGapM = 1.0, SlowMph = 20, DangerousMph = 30;

        public void Reset() => _passes.Clear();

        public void OnFrame(in DriverFrame f, IReadOnlyList<Pedestrian> people, List<RuleEvent> output)
        {
            Vec2 fwd = Vec2.FromHeading(f.Ego.Heading), centre = CarBody.Centre(f.Ego);
            _seen.Clear();
            foreach (var p in people)
            {
                if (p.State == PedState.Crossing) continue; // marked crossings are covered by the crossing rules
                if (RoadHeadingAt != null)
                {
                    double? road = RoadHeadingAt(p.Position);
                    if (road == null) continue;                                      // on the pavement
                    if (Math.Abs(Math.Cos(p.Heading - road.Value)) < AlongTolerance) continue; // crossing the road, not walking along it
                }
                Vec2 rel = p.Position - centre;
                double along = rel.Dot(fwd);
                if (Math.Abs(rel.Dot(fwd.LeftNormal)) > LateralM) continue; // somewhere else entirely (another street), not beside our car
                _seen.Add(p.Id);
                if (!_passes.TryGetValue(p.Id, out var ps)) { ps = new Pass(); _passes[p.Id] = ps; }

                if (along > 0 && along <= WindowM) ps.SawAhead = true;
                if (Math.Abs(along) <= WindowM)
                {
                    ps.Alongside = true;
                    ps.MinClear = Math.Min(ps.MinClear, CarBody.Clearance(f.Ego, p.Position));
                    ps.MaxMph = Math.Max(ps.MaxMph, f.Ego.SpeedMph);
                }
                else if (along < -WindowM && ps.SawAhead && ps.Alongside)
                {
                    Judge(f, ps, output);
                    _passes.Remove(p.Id);
                }
            }
            // Forget people who are no longer around (walked off the road or out of range).
            var gone = new List<int>();
            foreach (var id in _passes.Keys) if (!_seen.Contains(id)) gone.Add(id);
            foreach (var id in gone) _passes.Remove(id);
        }

        private void Judge(in DriverFrame f, Pass ps, List<RuleEvent> output)
        {
            Severity sev = ps.MinClear < DangerousGapM || ps.MaxMph > DangerousMph ? Severity.Dangerous
                         : ps.MinClear < MinGapM ? Severity.Serious
                         : ps.MaxMph > SlowMph ? Severity.Driving
                         : Severity.None;
            if (sev == Severity.None)
            {
                output.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time,
                    "You passed the person in the road slowly and gave them plenty of room.", Source));
                return;
            }
            string msg = ps.MinClear < MinGapM
                ? $"You passed someone in the road with only about {ps.MinClear:0.0} m of room. Leave at least 2 metres and slow down."
                : $"You passed someone in the road at {Math.Round(ps.MaxMph):0} mph. Pass them at a low speed and give them plenty of room.";
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, sev, f.Time, msg, Source));
        }
    }
}
