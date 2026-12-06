#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    public enum MasteryState { NotSeen, Learning, Known }

    /// <summary>
    /// How well the learner knows each sign (docs/specs/sign-mastery.md). Not seen until the card is opened or a quiz asks about it; learning after that; known once it has been answered
    /// right on 3 separate days with no wrong answer in the last 5 tries. A wrong answer on a known sign puts it back to learning until it is right on 2 more days.
    /// </summary>
    public sealed class SignMastery
    {
        private sealed class Item
        {
            public bool Viewed;
            public readonly SortedSet<int> CorrectDays = new SortedSet<int>();
            public readonly List<bool> Recent = new List<bool>();      // last 5 answers, oldest first
            public int BaselineDays;                                     // correct days at the last wrong answer on a known sign
            public bool Demoted;
        }

        private readonly Dictionary<string, Item> _items = new Dictionary<string, Item>();
        public const int DaysToKnow = 3, DaysAfterDemotion = 2, RecentWindow = 5;

        private Item Get(string id) { if (!_items.TryGetValue(id, out var it)) _items[id] = it = new Item(); return it; }

        /// <summary>The card was opened. Returns true if that changed anything (so the caller can save).</summary>
        public bool Seen(string id) { var it = Get(id); if (it.Viewed) return false; it.Viewed = true; return true; }

        public void Answer(string id, bool correct, int today)
        {
            var it = Get(id);
            bool wasKnown = StateOf(it) == MasteryState.Known;
            it.Recent.Add(correct);
            while (it.Recent.Count > RecentWindow) it.Recent.RemoveAt(0);
            if (correct) it.CorrectDays.Add(today);
            else if (wasKnown) { it.Demoted = true; it.BaselineDays = it.CorrectDays.Count; }
        }

        public MasteryState State(string id) => _items.TryGetValue(id, out var it) ? StateOf(it) : MasteryState.NotSeen;

        private static MasteryState StateOf(Item it)
        {
            if (!it.Viewed && it.Recent.Count == 0) return MasteryState.NotSeen;
            bool enoughDays = it.Demoted ? it.CorrectDays.Count >= it.BaselineDays + DaysAfterDemotion : it.CorrectDays.Count >= DaysToKnow;
            bool cleanRecent = it.Demoted || !it.Recent.Contains(false);
            bool lastRight = it.Recent.Count > 0 && it.Recent[it.Recent.Count - 1];
            return enoughDays && cleanRecent && lastRight ? MasteryState.Known : MasteryState.Learning;
        }

        public int CountKnown(IEnumerable<string> ids) => ids.Count(i => State(i) == MasteryState.Known);

        /// <summary>The sign id a sign-quiz question is about (question ids look like "sq_GB.SIGN.STOP_m"), or null.</summary>
        public static string? SignOfQuestion(string questionId) => questionId.StartsWith("sq_") && questionId.Length > 5 ? questionId.Substring(3, questionId.Length - 5) : null;

        public string Serialize() => string.Join("\n", _items.Select(kv =>
            $"{kv.Key}|{(kv.Value.Viewed ? 1 : 0)}|{string.Join(",", kv.Value.CorrectDays)}|{string.Concat(kv.Value.Recent.Select(r => r ? '1' : '0'))}|{(kv.Value.Demoted ? kv.Value.BaselineDays : -1)}"));

        public static SignMastery Parse(string text)
        {
            var m = new SignMastery();
            foreach (var line in (text ?? "").Split('\n'))
            {
                var p = line.Split('|');
                if (p.Length < 5 || p[0].Length == 0) continue;
                var it = m.Get(p[0]);
                it.Viewed = p[1] == "1";
                foreach (var d in p[2].Split(',')) if (int.TryParse(d, out int day)) it.CorrectDays.Add(day);
                foreach (char c in p[3]) it.Recent.Add(c == '1');
                if (int.TryParse(p[4], out int b) && b >= 0) { it.Demoted = true; it.BaselineDays = b; }
            }
            return m;
        }
    }
}
