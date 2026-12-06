#nullable enable
using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// Notices when you drive up to a sign you could learn from: a sign placed in the world (position, the direction of traffic it faces) comes within <see cref="WithinM"/> ahead of you.
    /// Each sign is reported once, and not more often than every <see cref="GapS"/> seconds, so the game can show its card ("You are passing: Roundabout ahead. What it means...").
    /// </summary>
    public sealed class SignSpotter
    {
        public struct Placed { public Vec2 At; public double Heading; public string SignId; }

        private readonly List<Placed> _signs = new List<Placed>();
        private readonly HashSet<int> _reported = new HashSet<int>();
        private double _lastAt = double.NegativeInfinity;
        public double WithinM = 32, MinAheadM = 6, SideM = 9, GapS = 4;

        public SignSpotter(IEnumerable<Placed> signs) => _signs.AddRange(signs);

        public int Count => _signs.Count;

        public void Reset() { _reported.Clear(); _lastAt = double.NegativeInfinity; }

        /// <summary>The id of a sign you have just come up to, or null.</summary>
        public string? Update(in CarState player, double time)
        {
            if (time - _lastAt < GapS || player.SpeedMps < 1) return null;
            var pos = new Vec2(player.X, player.Z);
            var fwd = Vec2.FromHeading(player.Heading);
            int best = -1; double bestAhead = double.MaxValue;
            for (int i = 0; i < _signs.Count; i++)
            {
                if (_reported.Contains(i)) continue;
                var s = _signs[i];
                if (Math.Abs(LaneGraph.Angle(player.Heading - s.Heading)) > 0.7) continue;      // it faces the way you are going
                var rel = s.At - pos;
                double ahead = rel.Dot(fwd), side = Math.Abs(rel.Dot(fwd.LeftNormal));
                if (ahead < MinAheadM || ahead > WithinM || side > SideM) continue;
                if (ahead < bestAhead) { bestAhead = ahead; best = i; }
            }
            if (best < 0) return null;
            _reported.Add(best);
            _lastAt = time;
            return _signs[best].SignId;
        }
    }
}
