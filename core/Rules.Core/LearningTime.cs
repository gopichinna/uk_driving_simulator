#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    /// <summary>
    /// How long the learner actually spent using the app, by day (days since 2020-01-01), kept for 30 days. Saved as "day:seconds;day:seconds".
    /// The game adds time only while the app is open and being touched, so leaving the phone on does not count.
    /// </summary>
    public sealed class LearningTime
    {
        public const int KeepDays = 30;
        private readonly SortedDictionary<int, double> _byDay = new SortedDictionary<int, double>();

        public void Add(int day, double seconds)
        {
            if (seconds <= 0 || double.IsNaN(seconds) || double.IsInfinity(seconds)) return;
            _byDay[day] = (_byDay.TryGetValue(day, out var s) ? s : 0) + seconds;
            foreach (var old in _byDay.Keys.Where(d => day - d >= KeepDays).ToList()) _byDay.Remove(old);
        }

        public double SecondsOn(int day) => _byDay.TryGetValue(day, out var s) ? s : 0;

        /// <summary>Total over the last <paramref name="days"/> days including today.</summary>
        public double LastDays(int today, int days) => _byDay.Where(kv => today - kv.Key >= 0 && today - kv.Key < days).Sum(kv => kv.Value);

        /// <summary>"0 min", "25 min", "1 h 05 min".</summary>
        public static string Format(double seconds)
        {
            int m = (int)Math.Round(seconds / 60.0);
            return m < 60 ? $"{m} min" : $"{m / 60} h {m % 60:00} min";
        }

        public string Serialize() => string.Join(";", _byDay.Select(kv => $"{kv.Key}:{(int)kv.Value}"));

        public static LearningTime Parse(string? text)
        {
            var t = new LearningTime();
            foreach (var part in (text ?? "").Split(';'))
            {
                var p = part.Split(':');
                if (p.Length == 2 && int.TryParse(p[0], out int d) && int.TryParse(p[1], out int s) && d >= 0 && s >= 0 && s <= 86400) t._byDay[d] = s;
            }
            return t;
        }
    }
}
