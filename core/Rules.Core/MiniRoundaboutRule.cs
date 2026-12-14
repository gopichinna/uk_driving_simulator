using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// GB.RBT.MINI (rules 188 and 192): go round the painted centre of a mini-roundabout, and approach it slowly. Judged once each time
    /// you drive through one (from within <see cref="ApproachM"/> of the centre until you are clear of it):
    ///   serious: you drove straight over the middle (the car's centre came within <see cref="SeriousCentreM"/> of it);
    ///   minor:   your car's body touched the painted disc (nearer than disc radius + half the car's width), or you arrived faster than
    ///            <see cref="ApproachMph"/> with other traffic within <see cref="TrafficM"/> of the mini-roundabout.
    /// Giving way to the right is judged by the give-way rule at the entry lines; signalling is not judged on mini-roundabouts yet.
    /// Thresholds are PROPOSED values pending ADI review. Rule 188 gives no speed: <see cref="ApproachMph"/> is the game's own proxy for a
    /// slow approach (docs/02-rules-catalogue.md, Game thresholds) and is never shown to players as a Highway Code figure.
    /// </summary>
    public sealed class MiniRoundaboutRule
    {
        public const string RuleId = "GB.RBT.MINI";
        private const string Source = "Highway Code rule 188";

        private sealed class Visit { public double MinDist = double.MaxValue, EntryMph; public bool Traffic; public double EntryTime; }

        private readonly List<(Vec2 centre, double diameterM)> _minis;
        private readonly Visit?[] _visits;

        public double LeaveM = 8, ApproachM = 15, ApproachMph = 20, TrafficM = 25, SeriousCentreM = 0.8, CarHalfWidthM = 0.9;

        public MiniRoundaboutRule(IEnumerable<(Vec2 centre, double diameterM)> minis)
        {
            _minis = new List<(Vec2, double)>(minis);
            _visits = new Visit?[_minis.Count];
        }

        public void Reset() => Array.Clear(_visits, 0, _visits.Length);

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            Vec2 c = CarBody.Centre(f.Ego);
            for (int i = 0; i < _minis.Count; i++)
            {
                var (centre, dia) = _minis[i];
                double d = (centre - c).Length;
                var v = _visits[i];
                if (v != null && v.MinDist < LeaveM && d > LeaveM)                // it has been through, and is now clear of it
                {
                    _visits[i] = null;
                    Judge(f.Time, v, dia, output);
                    continue;
                }
                if (d <= ApproachM)
                {
                    if (v == null) { v = _visits[i] = new Visit { EntryMph = f.Ego.SpeedMph, EntryTime = f.Time }; }
                    v.MinDist = Math.Min(v.MinDist, d);
                    if (!v.Traffic) foreach (var u in users) if ((u.Position - centre).Length <= TrafficM) { v.Traffic = true; break; }
                }
                else if (v != null) _visits[i] = null;                            // only came near, never through
            }
        }

        private void Judge(double time, Visit v, double dia, List<RuleEvent> output)
        {
            if (v.MinDist > dia / 2 + 6) return; // only passed near it (a road beside it), not through it
            double discGap = v.MinDist - CarHalfWidthM - dia / 2; // negative: the car's body was over the painted disc
            if (v.MinDist < SeriousCentreM)
            {
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, time,
                    "You drove straight over the middle of the mini-roundabout. Go round the painted circle, and give way to traffic from the right.", Source));
                return;
            }
            if (discGap < 0)
            {
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Driving, time,
                    "You clipped the painted circle in the middle of the mini-roundabout. Keep your wheels off it unless you are in a very long vehicle.", Source));
                return;
            }
            if (v.Traffic && v.EntryMph > ApproachMph)
            {
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Driving, time,
                    $"You came into the mini-roundabout at {Math.Round(v.EntryMph):0} mph with other traffic about. There is little room, so approach slowly.", Source));
                return;
            }
            output.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, time,
                "You went round the mini-roundabout the right way and at a sensible speed.", Source));
        }
    }
}
