using System;
using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    /// <summary>A developing hazard in a clip: it starts to develop at <see cref="WindowStartS"/> and becomes a hazard you must already have noticed by <see cref="WindowEndS"/>.</summary>
    public sealed class HazardWindow
    {
        public string Id = "";
        public double WindowStartS, WindowEndS;
        public string Explanation = "";
        /// <summary>Optional: a short tip shown if the learner asks for a hint ("Watch the pavement behind the parked van").</summary>
        public string Hint = "";
        /// <summary>Optional: the id of the actor that is the hazard, so the game can point at it. When empty the game picks the road user that moves most during the window.</summary>
        public string ActorId = "";
    }

    /// <summary>The result for one hazard.</summary>
    public sealed class HazardResult
    {
        public string HazardId = "";
        public int Points;               // 0 to MaxPoints
        public double? TapAtS;           // the tap that was scored, if any
        public string Note = "";
    }

    /// <summary>
    /// Hazard awareness scoring, in the way the real hazard perception test is described: tap when you see a hazard developing. The window is split into five equal parts and
    /// an early tap scores 5, a late one 1, a tap before the window or after it scores nothing, and tapping all the time (or in a pattern) scores nothing for the clip.
    /// The pass mark is a fraction of the total (the real test: 44 of 75). All numbers are public so the content spec (R79.1) can set them.
    /// </summary>
    public static class HazardScoring
    {
        public const int MaxPoints = 5;
        public static int MaxTapsBase = 8, MaxTapsPerHazard = 2;   // more taps than 8 + 2 per hazard in a clip is treated as tapping at random (10 for one hazard, 12 for two); R81.5 raised this from 6 / 9
        public static double PatternWithinS = 1.0;      // three taps inside this many seconds is a pattern, not a response (a double tap and a correction is not)
        public static int RhythmMinTaps = 5;            // this many taps or more at near-constant spacing is a metronome, not a response (R81.5)
        public static double RhythmMaxSpreadS = 0.35;   // "near-constant": the standard deviation of the gaps between taps is below this
        public static int MaxTapsFor(int hazardCount) => MaxTapsBase + MaxTapsPerHazard * Math.Max(1, hazardCount);
        /// <summary>True when there are <see cref="RhythmMinTaps"/> or more taps (sorted) whose gaps hardly vary: steady, regular tapping.</summary>
        public static bool IsRhythmic(IReadOnlyList<double> sorted)
        {
            if (sorted.Count < RhythmMinTaps) return false;
            var gaps = new List<double>();
            for (int i = 1; i < sorted.Count; i++) gaps.Add(sorted[i] - sorted[i - 1]);
            double mean = gaps.Average(), variance = gaps.Sum(g => (g - mean) * (g - mean)) / gaps.Count;
            return Math.Sqrt(variance) < RhythmMaxSpreadS;
        }
        public static double PassFraction = 44.0 / 75.0;

        /// <summary>Scores one clip: the taps (times in seconds from the start of the clip) against its hazards.</summary>
        public static List<HazardResult> ScoreClip(IReadOnlyList<HazardWindow> hazards, IReadOnlyList<double> taps)
        {
            var results = hazards.Select(h => new HazardResult { HazardId = h.Id }).ToList();
            var sorted = taps.OrderBy(t => t).ToList();
            bool spam = sorted.Count > MaxTapsFor(hazards.Count) || IsRhythmic(sorted);
            for (int i = 0; i + 2 < sorted.Count && !spam; i++) if (sorted[i + 2] - sorted[i] <= PatternWithinS + 1e-9) spam = true;
            if (spam)
            {
                foreach (var r in results) r.Note = "Too many taps. Tap once when you see a hazard start to develop.";
                return results;
            }
            for (int i = 0; i < hazards.Count; i++)
            {
                var h = hazards[i];
                double? tap = sorted.Cast<double?>().FirstOrDefault(t => t >= h.WindowStartS && t <= h.WindowEndS);
                if (tap == null)
                {
                    results[i].Note = sorted.Any(t => t > h.WindowEndS && t < h.WindowEndS + 3) ? "You saw it too late." : "You did not spot this hazard.";
                    continue;
                }
                double fraction = (tap.Value - h.WindowStartS) / Math.Max(0.001, h.WindowEndS - h.WindowStartS);   // 0 early to 1 late
                results[i].Points = Math.Max(1, MaxPoints - Math.Min(MaxPoints - 1, (int)(fraction * MaxPoints)));
                results[i].TapAtS = tap;
                results[i].Note = results[i].Points >= 4 ? "Well spotted, early." : results[i].Points >= 2 ? "Spotted, but you could have seen it sooner." : "Spotted very late.";
            }
            return results;
        }

        public static int Total(IEnumerable<HazardResult> results) => results.Sum(r => r.Points);

        public static bool Passed(int points, int possible) => possible > 0 && points >= (int)Math.Ceiling(possible * PassFraction);
    }
}
