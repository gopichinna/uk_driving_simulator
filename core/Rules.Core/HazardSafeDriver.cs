#nullable enable
using System;
using System.Collections.Generic;

namespace LToLocal.Rules
{
    /// <summary>
    /// The filmed driver in a real hazard perception test is careful: the car slows for the hazard and never hits anybody. The scripted player paths in our clips run at a steady
    /// speed along a line the hazard crosses, so replayed as written the car drives through the child or the cyclist. This keeps the same line but re-times the car: it looks ahead
    /// (up to 3 s) for anyone who will be on its line, brakes to keep a safe gap (matching the speed of someone riding or driving ahead), and speeds up again once the way is clear.
    /// </summary>
    public static class HazardSafeDriver
    {
        private const double Dt = 0.1, LateralM = 2.3, StopMarginM = 7.0, ComfortBrake = 3.5, MaxBrake = 6.0, MaxAccel = 2.0;
        private static readonly double[] LookAheadS = { 0, 0.8, 1.6, 2.4, 3.2 };

        /// <summary>
        /// Oncoming road users (facing the opposite way to the car) keep to their own side of the road, which is the car's right in Great Britain. Some clips script them down the car's own
        /// line, which would put them in the car's lane; they are moved sideways by <see cref="OncomingOffsetM"/>.
        /// </summary>
        public static void KeepOncomingOnTheirOwnSide(HazardClip clip)
        {
            if (clip.Player.Count < 2) return;
            double playerHeading = clip.Player[0].HeadingRad;
            foreach (var actor in clip.Actors)
            {
                if (actor.Keys.Count < 2 || actor.Kind == "pedestrian") continue;
                var mid = actor.Keys[actor.Keys.Count / 2];
                if (Math.Abs(LToLocal.Sim.LaneGraph.Angle(mid.HeadingRad - playerHeading)) < 2.1) continue;   // not facing us (more than about 120 degrees round)
                double nearest = double.MaxValue;
                foreach (var k in actor.Keys)
                    for (double t = 0; t <= clip.DurationS; t += 0.5)
                    {
                        var p = HazardClip.At(clip.Player, t);
                        nearest = Math.Min(nearest, Dist(p.X, p.Z, k.X, k.Z));
                    }
                if (nearest > 2.0) continue;
                double rx = Math.Cos(playerHeading), rz = -Math.Sin(playerHeading);                          // the car's right
                for (int i = 0; i < actor.Keys.Count; i++) { var k = actor.Keys[i]; k.X += rx * OncomingOffsetM; k.Z += rz * OncomingOffsetM; actor.Keys[i] = k; }
            }
        }

        public const double OncomingOffsetM = 3.2;

        /// <summary>A path that ends less than half its length from where it started has looped back on itself (three Coventry clips do).</summary>
        public static bool PathIsUsable(IReadOnlyList<HazardClip.Key> p)
        {
            if (p.Count < 2) return false;
            double len = 0;
            for (int i = 1; i < p.Count; i++) len += Dist(p[i - 1].X, p[i - 1].Z, p[i].X, p[i].Z);
            double net = Dist(p[0].X, p[0].Z, p[p.Count - 1].X, p[p.Count - 1].Z);
            return len > 1 && net / len >= 0.5;
        }

        public static List<HazardClip.Key> Careful(HazardClip clip)
        {
            KeepOncomingOnTheirOwnSide(clip);
            var player = clip.Player;
            if (player.Count < 2 || clip.Actors.Count == 0) return player;
            double end = Math.Max(clip.DurationS, player[player.Count - 1].T);
            int n = (int)Math.Ceiling(end / Dt) + 1;

            // The line the car follows, sampled every 0.1 s of the original timing, with arc length and the original speed along it.
            var path = new List<HazardClip.Key>(n);
            var arc = new List<double>(n);
            for (int i = 0; i < n; i++)
            {
                var k = HazardClip.At(player, i * Dt);
                path.Add(k);
                arc.Add(i == 0 ? 0 : arc[i - 1] + Dist(path[i - 1].X, path[i - 1].Z, k.X, k.Z));
            }
            double total = arc[n - 1];
            var v0 = new double[n];
            for (int i = 0; i < n; i++)
            {
                int a = Math.Max(0, i - 3), b = Math.Min(n - 1, i + 3);
                v0[i] = b > a ? (arc[b] - arc[a]) / ((b - a) * Dt) : 0;
            }

            var keys = new List<HazardClip.Key>(n);
            double s = 0, v = v0[0];
            for (int step = 0; step < n; step++)
            {
                double t = step * Dt;
                var here = PathAt(path, arc, v0, s, out double vOrig);
                double limit = vOrig;
                foreach (var actor in clip.Actors)
                {
                    if (actor.Keys.Count == 0) continue;
                    bool parked = IsParked(actor);
                    foreach (double tau in LookAheadS)
                    {
                        var q = HazardClip.At(actor.Keys, t + tau);
                        var q2 = HazardClip.At(actor.Keys, t + tau + 0.2);
                        if (!Nearest(path, arc, q.X, q.Z, s - 3, s + 120, out double sq, out double lateral, out double tx, out double tz)) continue;
                        if (lateral > (parked ? ParkedLateralM : LateralM) || sq < s - 1.0) continue;   // a parked vehicle beside the road is passed, not waited behind
                        double gap = sq - s - StopMarginM;
                        double vSigned = ((q2.X - q.X) * tx + (q2.Z - q.Z) * tz) / 0.2;               // positive: moving the same way as us
                        double vAlong = Math.Max(0, vSigned);
                        if (vSigned < -1) gap -= 3 * -vSigned;                                         // coming towards us: leave extra room for the closing speed
                        double allowed = vAlong + Math.Sqrt(2 * ComfortBrake * Math.Max(0, gap));
                        if (allowed < limit) limit = allowed;
                    }
                }
                if (limit < v) v = Math.Max(limit, v - MaxBrake * Dt);
                else v = Math.Min(limit, v + MaxAccel * Dt);
                keys.Add(new HazardClip.Key { T = t, X = here.X, Z = here.Z, HeadingRad = here.HeadingRad, SpeedMps = v, Indicator = here.Indicator });
                s = Math.Min(total, s + v * Dt);
            }
            return keys;
        }

        private const double ParkedLateralM = 1.3;

        private static bool IsParked(HazardClip.Actor a)
        {
            var first = a.Keys[0];
            foreach (var k in a.Keys) if (Dist(first.X, first.Z, k.X, k.Z) > 1.5) return false;
            return true;
        }

        private static double Dist(double ax, double az, double bx, double bz) => Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az));

        private static HazardClip.Key PathAt(List<HazardClip.Key> path, List<double> arc, double[] v0, double s, out double vOrig)
        {
            int hi = 1;
            while (hi < arc.Count - 1 && arc[hi] < s) hi++;
            int lo = hi - 1;
            double span = arc[hi] - arc[lo];
            double f = span < 1e-9 ? 0 : Math.Clamp((s - arc[lo]) / span, 0, 1);
            vOrig = v0[lo] + (v0[hi] - v0[lo]) * f;
            var a = path[lo]; var b = path[hi];
            return new HazardClip.Key
            {
                X = a.X + (b.X - a.X) * f, Z = a.Z + (b.Z - a.Z) * f,
                HeadingRad = a.HeadingRad + LToLocal.Sim.LaneGraph.Angle(b.HeadingRad - a.HeadingRad) * f, Indicator = f < 0.5 ? a.Indicator : b.Indicator,
            };
        }

        /// <summary>The closest point of the line (between arc lengths <paramref name="from"/> and <paramref name="to"/>) to a position: its arc length, how far off the line it is, and the line's direction there.</summary>
        private static bool Nearest(List<HazardClip.Key> path, List<double> arc, double x, double z, double from, double to, out double sAt, out double lateral, out double tx, out double tz)
        {
            sAt = 0; lateral = double.MaxValue; tx = 0; tz = 1;
            bool found = false;
            for (int i = 1; i < path.Count; i++)
            {
                if (arc[i] < from) continue;
                if (arc[i - 1] > to) break;
                double ax = path[i - 1].X, az = path[i - 1].Z, bx = path[i].X, bz = path[i].Z;
                double dx = bx - ax, dz = bz - az, len2 = dx * dx + dz * dz;
                if (len2 < 1e-9) continue;
                double f = Math.Clamp(((x - ax) * dx + (z - az) * dz) / len2, 0, 1);
                double d = Dist(x, z, ax + dx * f, az + dz * f);
                if (d < lateral) { lateral = d; sAt = arc[i - 1] + (arc[i] - arc[i - 1]) * f; double len = Math.Sqrt(len2); tx = dx / len; tz = dz / len; found = true; }
            }
            return found;
        }
    }
}
