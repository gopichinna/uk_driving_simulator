using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LToLocal.Rules
{
    /// <summary>
    /// Spaced repetition for theory questions (a Leitner ladder): a question you get wrong comes back tomorrow; each time you get it right it comes back after a longer gap
    /// (1, 3, 7, 14, 30 days); right at the top of the ladder and it is learned and leaves the list. Wrong at any step puts it back at the start. Saved as one string.
    /// </summary>
    public sealed class QuestionReview
    {
        private readonly Dictionary<string, (int stage, int due)> _items = new Dictionary<string, (int, int)>();
        public int[] IntervalsDays { get; set; } = { 1, 3, 7, 14, 30 };

        /// <summary>Questions on the list (wrong or not yet learned).</summary>
        public int Count => _items.Count;

        /// <summary>Record an answer. A question not yet on the list joins it only if it was wrong.</summary>
        public void Record(string questionId, bool correct, int today)
        {
            if (questionId.Length == 0) return;
            if (!_items.TryGetValue(questionId, out var item))
            {
                if (!correct) _items[questionId] = (0, today + IntervalsDays[0]);
                return;
            }
            if (!correct) { _items[questionId] = (0, today + IntervalsDays[0]); return; }
            // Right again, but only a new day moves it up (answering the same question twice today does not).
            if (item.due > today) return;
            int next = item.stage + 1;
            if (next >= IntervalsDays.Length) _items.Remove(questionId);
            else _items[questionId] = (next, today + IntervalsDays[next]);
        }

        /// <summary>Questions due today or earlier, the most overdue first.</summary>
        public List<string> Due(int today, int max = 20) =>
            _items.Where(kv => kv.Value.due <= today).OrderBy(kv => kv.Value.due).ThenBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => kv.Key).Take(max).ToList();

        public int DueCount(int today) => _items.Count(kv => kv.Value.due <= today);

        public string Serialize()
        {
            var sb = new StringBuilder();
            foreach (var kv in _items) sb.Append(kv.Key).Append('|').Append(kv.Value.stage).Append('|').Append(kv.Value.due).Append(';');
            return sb.ToString();
        }

        public static QuestionReview Parse(string s)
        {
            var r = new QuestionReview();
            foreach (var part in (s ?? "").Split(';'))
            {
                var f = part.Split('|');
                if (f.Length == 3 && f[0].Length > 0 && int.TryParse(f[1], out int stage) && int.TryParse(f[2], out int due)) r._items[f[0]] = (stage, due);
            }
            return r;
        }
    }
}
