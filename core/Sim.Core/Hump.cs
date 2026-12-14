using System;
using System.Collections.Generic;

namespace LToLocal.Sim
{
    /// <summary>A road hump (speed hump): a low raised strip across the whole carriageway. Heading is the direction of the road, as in <see cref="CarState"/>.</summary>
    public readonly struct Hump
    {
        public Hump(Vec2 centre, double heading, double lengthM, double widthM, double heightM)
        {
            Centre = centre; Heading = heading; LengthM = lengthM; WidthM = widthM; HeightM = heightM;
        }

        public Vec2 Centre { get; }
        public double Heading { get; }
        /// <summary>Along the road.</summary>
        public double LengthM { get; }
        /// <summary>Across the road.</summary>
        public double WidthM { get; }
        public double HeightM { get; }

        public bool Contains(Vec2 p)
        {
            Vec2 d = p - Centre, f = Vec2.FromHeading(Heading), l = f.LeftNormal;
            return Math.Abs(d.Dot(f)) <= LengthM / 2 && Math.Abs(d.Dot(l)) <= WidthM / 2;
        }

        /// <summary>How high the surface is at a point: zero off the hump, rising smoothly to <see cref="HeightM"/> at the middle (a flat-topped round hump).</summary>
        public double HeightAt(Vec2 p)
        {
            if (!Contains(p)) return 0;
            double along = Math.Abs((p - Centre).Dot(Vec2.FromHeading(Heading))) / (LengthM / 2);   // 0 middle .. 1 edge
            double t = Math.Min(1, (1 - along) * 2.2);                                              // a flat top across the middle
            return HeightM * (t * t * (3 - 2 * t));
        }

        public static double HeightAt(IReadOnlyList<Hump> humps, Vec2 p)
        {
            double h = 0;
            for (int i = 0; i < humps.Count; i++) h = Math.Max(h, humps[i].HeightAt(p));
            return h;
        }
    }
}
