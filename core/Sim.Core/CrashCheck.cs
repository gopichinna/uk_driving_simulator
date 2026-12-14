using System;

namespace LToLocal.Sim
{
    /// <summary>Crash checks: the player's car is a rectangle, other cars and bikes are rectangles, people are small circles.</summary>
    public static class CrashCheck
    {
        public const double CarLengthM = 4.2, CarWidthM = 1.8;

        /// <summary>Do two rectangles (centre, heading as in <see cref="CarState"/>, length along the heading, width across) overlap?</summary>
        public static bool BoxesOverlap(Vec2 ap, double ah, double al, double aw, Vec2 bp, double bh, double bl, double bw)
        {
            Vec2 af = new Vec2(Math.Sin(ah), Math.Cos(ah)), ar = new Vec2(af.Z, -af.X);
            Vec2 bf = new Vec2(Math.Sin(bh), Math.Cos(bh)), br = new Vec2(bf.Z, -bf.X);
            Vec2 d = bp - ap;
            foreach (var axis in new[] { af, ar, bf, br })
            {
                double ra = al / 2 * Math.Abs(af.Dot(axis)) + aw / 2 * Math.Abs(ar.Dot(axis));
                double rb = bl / 2 * Math.Abs(bf.Dot(axis)) + bw / 2 * Math.Abs(br.Dot(axis));
                if (Math.Abs(d.Dot(axis)) > ra + rb) return false;
            }
            return true;
        }

        /// <summary>Does a person (a circle of <paramref name="radius"/>) touch the rectangle?</summary>
        public static bool BoxHitsCircle(Vec2 bp, double bh, double bl, double bw, Vec2 c, double radius)
        {
            Vec2 f = new Vec2(Math.Sin(bh), Math.Cos(bh)), r = new Vec2(f.Z, -f.X);
            Vec2 d = c - bp;
            double x = Math.Abs(d.Dot(r)), y = Math.Abs(d.Dot(f));
            double dx = Math.Max(0, x - bw / 2), dy = Math.Max(0, y - bl / 2);
            return dx * dx + dy * dy <= radius * radius;
        }
    }
}
