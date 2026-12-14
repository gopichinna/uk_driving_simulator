#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    /// <summary>One finished thing: a theory test, a quiz, a hazard clip, a mock driving test...</summary>
    public sealed class ActivityEntry
    {
        public int Day;                       // days since 2020-01-01
        public string Kind = "", Title = "", Detail = "";
        public int Passed = -1;               // 1 passed, 0 not passed, -1 not a pass-or-fail thing
    }

    /// <summary>
    /// The history of what the learner finished, kept for 30 days so they can look back ("what did I do on Monday, and how did it go?"). Saved as one line per entry:
    /// day|kind|passed|title|detail (the separators are removed from the text).
    /// </summary>
    public sealed class ActivityLog
    {
        public const int KeepDays = 30, KeepEntries = 400;
        public List<ActivityEntry> Entries { get; } = new List<ActivityEntry>();

        public void Add(int day, string kind, string title, string detail, int passed = -1)
        {
            Entries.Add(new ActivityEntry { Day = day, Kind = Clean(kind), Title = Clean(title), Detail = Clean(detail), Passed = passed });
            Prune(day);
        }

        /// <summary>Drops anything older than 30 days (and, if it somehow grows huge, the oldest).</summary>
        public void Prune(int today)
        {
            Entries.RemoveAll(e => today - e.Day >= KeepDays);
            while (Entries.Count > KeepEntries) Entries.RemoveAt(0);
        }

        /// <summary>Newest day first, and within a day the newest entry first.</summary>
        public List<(int day, List<ActivityEntry> items)> ByDay(int today)
        {
            Prune(today);
            return Entries.Select((e, i) => (e, i)).GroupBy(x => x.e.Day).OrderByDescending(g => g.Key)
                .Select(g => (g.Key, g.OrderByDescending(x => x.i).Select(x => x.e).ToList())).ToList();
        }

        public static string DayLabel(int day, int today, Func<int, string> weekdayAndDate) => today - day == 0 ? "Today" : today - day == 1 ? "Yesterday" : weekdayAndDate(day);

        private static string Clean(string s) => (s ?? "").Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');

        public string Serialize() => string.Join("\n", Entries.Select(e => $"{e.Day}|{e.Kind}|{e.Passed}|{e.Title}|{e.Detail}"));

        public static ActivityLog Parse(string? text)
        {
            var log = new ActivityLog();
            foreach (var line in (text ?? "").Split('\n'))
            {
                var p = line.Split('|');
                if (p.Length < 5 || !int.TryParse(p[0], out int day) || !int.TryParse(p[2], out int passed) || day < 0) continue;
                log.Entries.Add(new ActivityEntry { Day = day, Kind = p[1], Passed = passed, Title = p[3], Detail = p[4] });
            }
            return log;
        }
    }
}
