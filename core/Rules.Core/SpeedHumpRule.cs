using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// Road humps (Highway Code rule 153, traffic-calming measures: slow down on the approach and keep your speed down). Each hump is judged once as you drive over it:
    /// up to 15 mph is good practice, up to 25 mph is a minor fault, faster is serious (the car would be thrown about).
    /// </summary>
    public sealed class SpeedHumpRule
    {
        public const string RuleId = "GB.CALM.SPEED_HUMPS";
        private const string Source = "Highway Code rule 153";

        public double GoodMph = 15, MinorMph = 25;

        private readonly IReadOnlyList<Hump> _humps;
        private readonly HashSet<int> _over = new HashSet<int>();

        public SpeedHumpRule(IReadOnlyList<Hump> humps) { _humps = humps; }

        public void Reset() => _over.Clear();

        public void OnFrame(in DriverFrame f, List<RuleEvent> events)
        {
            var p = new Vec2(f.Ego.X, f.Ego.Z);
            for (int i = 0; i < _humps.Count; i++)
            {
                bool on = _humps[i].Contains(p);
                if (!on) { if ((_humps[i].Centre - p).Length > 12) _over.Remove(i); continue; }   // away again: ready for the next time
                if (!_over.Add(i)) continue;
                double mph = f.Ego.SpeedMph;
                if (mph <= GoodMph)
                    events.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time, "Good: you slowed down for the speed hump.", Source));
                else
                    events.Add(new RuleEvent(RuleId, RuleOutcome.Violation, mph > MinorMph ? Severity.Serious : Severity.Driving, f.Time,
                        $"You went over a speed hump at {mph:0} mph. Slow down to about 10 to 15 mph before the hump.", Source));
            }
        }
    }
}
