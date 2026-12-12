using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// Horses (Highway Code rule 215): slow down to a maximum of 10 mph, pass wide and slowly leaving at least 2 metres, and do not sound the horn or rev the engine.
    /// Passing is judged when the overtake is complete; the horn is judged the moment it is pressed.
    /// </summary>
    public sealed class HorsePassingRule
    {
        public const string RuleId = "GB.VRU.PASS_HORSE";
        private const string Source = "Highway Code rule 215";
        private const double CarHalfWidth = 0.9, HorseHalfWidth = 0.4;
        private const double AlongsideHalfLength = (4.3 + 2.6) / 2 + 0.5;
        public double MaxPassMph = 10, RequiredClearanceM = 2.0, HornRangeM = 60;

        private sealed class PassState { public double MinClearance = double.MaxValue, MaxSpeedMph; public bool EnteredFromBehind; }

        private readonly Dictionary<int, PassState> _passing = new Dictionary<int, PassState>();
        private readonly List<int> _done = new List<int>();
        private double _lastGoodTime = double.NegativeInfinity, _lastHornTime = double.NegativeInfinity;

        public void Reset() { _passing.Clear(); _lastGoodTime = _lastHornTime = double.NegativeInfinity; }

        /// <summary>Call when the horn is pressed.</summary>
        public void OnHorn(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            if (f.Time - _lastHornTime < 3) return;
            var me = new Vec2(f.Ego.X, f.Ego.Z);
            foreach (var u in users)
                if (u.IsHorse && (u.Position - me).Length < HornRangeM)
                {
                    _lastHornTime = f.Time;
                    output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time, "You sounded your horn near a horse. It can frighten the horse. Wait and pass slowly.", Source));
                    return;
                }
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, List<RuleEvent> output)
        {
            var me = new Vec2(f.Ego.X, f.Ego.Z);
            _done.Clear();
            foreach (var id in _passing.Keys) _done.Add(id);
            foreach (var u in users)
            {
                if (!u.IsHorse) continue;
                if (Math.Cos(f.Ego.Heading - u.Heading) < 0.5) continue;   // not travelling the same way
                Vec2 fwd = Vec2.FromHeading(u.Heading), d = me - u.Position;
                double along = d.Dot(fwd), lateral = Math.Abs(d.Dot(fwd.LeftNormal));
                bool alongside = Math.Abs(along) < AlongsideHalfLength && lateral < 5.0;
                if (_passing.TryGetValue(u.Id, out var st))
                {
                    _done.Remove(u.Id);
                    if (alongside)
                    {
                        st.MinClearance = Math.Min(st.MinClearance, lateral - CarHalfWidth - HorseHalfWidth);
                        st.MaxSpeedMph = Math.Max(st.MaxSpeedMph, f.Ego.SpeedMph);
                        continue;
                    }
                    _passing.Remove(u.Id);
                    if (along > 0 && st.EnteredFromBehind) Judge(f, st, output);
                }
                else if (alongside)
                {
                    _done.Remove(u.Id);
                    _passing[u.Id] = new PassState { MinClearance = lateral - CarHalfWidth - HorseHalfWidth, MaxSpeedMph = f.Ego.SpeedMph, EnteredFromBehind = along < 0 };
                }
            }
            foreach (int id in _done) _passing.Remove(id);
        }

        private void Judge(in DriverFrame f, PassState st, List<RuleEvent> output)
        {
            double c = Math.Max(0, st.MinClearance);
            if (st.MinClearance < 1.0 || st.MaxSpeedMph > MaxPassMph * 2)
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Dangerous, f.Time,
                    $"Far too close or too fast for a horse: {c:0.0} m at {st.MaxSpeedMph:0} mph. Slow to 10 mph or less and leave at least 2 m.", Source));
            else if (st.MinClearance < RequiredClearanceM || st.MaxSpeedMph > MaxPassMph + 2)
                output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, Severity.Serious, f.Time,
                    $"You passed the horse with {c:0.0} m at {st.MaxSpeedMph:0} mph. Slow to 10 mph or less and leave at least 2 m.", Source));
            else if (f.Time - _lastGoodTime > 20)
            {
                _lastGoodTime = f.Time;
                output.Add(new RuleEvent(RuleId, RuleOutcome.GoodPractice, Severity.None, f.Time, "Good: you passed the horse slowly and gave it plenty of room.", Source));
            }
        }
    }
}
