using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// GB.PARK.ZIGZAG (rules 191 and 243): never stop on the zig-zag lines beside a crossing, except to give way to someone using it or because traffic
    /// ahead has stopped. Keeping still (under 0.3 m/s) inside the zig-zag area for 2 s is a minor fault and for more than 3 s is serious.
    /// Thresholds follow docs/specs/next-rules-6.md (ASSUMPTIONs pending ADI review).
    /// </summary>
    public sealed class ZigZagParkingRule
    {
        public const string RuleId = "GB.PARK.ZIGZAG";
        private const string Source = "Highway Code rules 191 and 243";
        public double MinorAfterS = 2.0, SeriousAfterS = 3.0, PersonM = 14, QueueAheadM = 9;

        private readonly List<Vec2[]> _zones;
        private double _since = double.NaN;
        private Severity _reported = Severity.None;

        public ZigZagParkingRule(List<Vec2[]> zones) => _zones = zones;

        public void Reset()
        {
            _since = double.NaN; _reported = Severity.None;
        }

        public void OnFrame(in DriverFrame f, IReadOnlyList<RoadUser> users, IReadOnlyList<Pedestrian> people, List<RuleEvent> output)
        {
            var me = CarBody.Centre(f.Ego);
            bool inside = false;
            foreach (var z in _zones) if (Geo2.PointInPolygon(me, z)) inside = true;
            if (!inside || f.Ego.SpeedMps >= 0.3) { _since = double.NaN; if (!inside) _reported = Severity.None; return; }

            // Giving way: someone waiting at or on the crossing nearby, or a vehicle stopped just ahead of you.
            var fwd = Vec2.FromHeading(f.Ego.Heading);
            bool excused = false;
            foreach (var p in people) if (p.State != PedState.Walking && (p.Position - me).Length <= PersonM) excused = true;
            foreach (var u in users)
            {
                double ahead = (u.Position - me).Dot(fwd), side = Math.Abs((u.Position - me).Dot(fwd.LeftNormal));
                if (ahead > 0 && ahead <= QueueAheadM && side < 2.5 && u.SpeedMps < 0.5) excused = true;
            }
            if (excused) { _since = double.NaN; return; }

            if (double.IsNaN(_since)) _since = f.Time;
            double still = f.Time - _since;
            Severity s = still > SeriousAfterS ? Severity.Serious : still >= MinorAfterS ? Severity.Driving : Severity.None;
            if (s <= _reported) return;
            _reported = s;
            output.Add(new RuleEvent(RuleId, RuleOutcome.Violation, s, f.Time,
                "You stopped on the zig-zag lines by a crossing. Never stop or park here, except to let people cross.", Source));
        }
    }
}
