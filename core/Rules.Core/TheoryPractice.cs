using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>The 14 practice categories (ids are stable strings) and the fallback from the older "topic" field.</summary>
    public static class PracticeCategories
    {
        public const string Fallback = "rules_of_the_road";

        /// <summary>The 14 categories in display order.</summary>
        public static readonly string[] All =
        {
            "alertness", "attitude", "documents", "hazard_awareness", "road_and_traffic_signs", "incidents_and_emergencies", "other_types_of_vehicle",
            "vehicle_handling", "motorway_rules", "rules_of_the_road", "safety_margins", "safety_and_your_vehicle", "vulnerable_road_users", "vehicle_loading",
        };

        /// <summary>English display names (the UI may localise them).</summary>
        public static string DisplayName(string id)
        {
            switch (id)
            {
                case "incidents_and_emergencies": return "Incidents, accidents and emergencies";
                case "road_and_traffic_signs": return "Road and traffic signs";
                case "rules_of_the_road": return "Rules of the road";
                default:
                    var t = id.Replace('_', ' ');
                    return t.Length == 0 ? t : char.ToUpperInvariant(t[0]) + t.Substring(1);
            }
        }

        /// <summary>Topic (today's content field) to category. A topic that is already a category id maps to itself. Anything unknown goes to <see cref="Fallback"/>.</summary>
        public static readonly IReadOnlyDictionary<string, string> TopicToCategory = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["incidents_accidents_emergencies"] = "incidents_and_emergencies",
            ["vulnerable_users"] = "vulnerable_road_users",
            ["speed_and_space"] = "safety_margins",
            ["weather"] = "vehicle_handling",
            ["signs"] = "road_and_traffic_signs",
            ["roundabouts"] = "rules_of_the_road",
            ["junctions"] = "rules_of_the_road",
            ["traffic_lights"] = "rules_of_the_road",
            ["lane_position"] = "rules_of_the_road",
            ["signals"] = "rules_of_the_road",
            ["crossings"] = "rules_of_the_road",
            ["parking"] = "rules_of_the_road",
            ["observation"] = "rules_of_the_road",
        };

        public static bool IsCategory(string? id) => !string.IsNullOrEmpty(id) && Array.IndexOf(All, id) >= 0;

        /// <summary>The category for a question: its explicit category if valid, else the mapped topic, else <see cref="Fallback"/>.</summary>
        public static string Resolve(string? category, string? topic)
        {
            if (IsCategory(category)) return category!;
            if (!string.IsNullOrEmpty(topic))
            {
                if (IsCategory(topic)) return topic!;
                if (TopicToCategory.TryGetValue(topic!, out var c)) return c;
            }
            return Fallback;
        }
    }

    /// <summary>Answered / correct / total for one category over a pool.</summary>
    public readonly struct CategorySummary
    {
        public CategorySummary(string category, int answered, int correct, int total) { Category = category; Answered = answered; Correct = correct; Total = total; }
        public string Category { get; }
        /// <summary>Questions in the pool seen at least once.</summary>
        public int Answered { get; }
        /// <summary>Questions in the pool whose last answer was right.</summary>
        public int Correct { get; }
        public int Total { get; }
    }

    /// <summary>
    /// Per-question practice memory: seen, correct count, wrong count, last answer, flagged. Saved as one string:
    /// "id|correct|wrong|last|flag|seq;..." where last is 1 (right), 0 (wrong) or - (never answered), flag is 0/1 and seq is the order of the last answer
    /// (bigger = more recent). Older strings without seq still parse. Question ids must not contain '|' or ';'.
    /// </summary>
    public sealed class PracticeProgress
    {
        private sealed class Item { public int Correct, Wrong, Seq; public bool? Last; public bool Flag; }
        private readonly Dictionary<string, Item> _items = new Dictionary<string, Item>();
        private int _seq;

        private Item Get(string id) { if (!_items.TryGetValue(id, out var it)) _items[id] = it = new Item(); return it; }

        public void Record(string questionId, bool correct)
        {
            if (string.IsNullOrEmpty(questionId)) return;
            var it = Get(questionId);
            if (correct) it.Correct++; else it.Wrong++;
            it.Last = correct; it.Seq = ++_seq;
        }

        public void SetFlag(string questionId, bool flagged)
        {
            if (string.IsNullOrEmpty(questionId)) return;
            if (!flagged && !_items.ContainsKey(questionId)) return;
            Get(questionId).Flag = flagged;
        }

        public bool IsFlagged(string id) => _items.TryGetValue(id, out var it) && it.Flag;
        public bool IsSeen(string id) => _items.TryGetValue(id, out var it) && it.Correct + it.Wrong > 0;
        public int CorrectCount(string id) => _items.TryGetValue(id, out var it) ? it.Correct : 0;
        public int WrongCount(string id) => _items.TryGetValue(id, out var it) ? it.Wrong : 0;
        /// <summary>True/false for the last answer, null if never answered.</summary>
        public bool? LastCorrect(string id) => _items.TryGetValue(id, out var it) ? it.Last : null;
        /// <summary>Order of the last answer (0 = never); smaller = answered longer ago.</summary>
        public int LastSeq(string id) => _items.TryGetValue(id, out var it) ? it.Seq : 0;

        /// <summary>Per category (given order, default all 14) for the pool.</summary>
        public List<CategorySummary> Summary(IEnumerable<TheorySetDef.Question> pool, IEnumerable<string>? categories = null)
        {
            var cats = (categories ?? PracticeCategories.All).ToList();
            var tot = cats.ToDictionary(c => c, c => new int[3]);
            foreach (var q in pool.GroupBy(q => q.Id).Select(g => g.First()))
            {
                if (!tot.TryGetValue(q.PracticeCategory, out var a)) continue;
                a[2]++;
                if (IsSeen(q.Id)) a[0]++;
                if (LastCorrect(q.Id) == true) a[1]++;
            }
            return cats.Select(c => new CategorySummary(c, tot[c][0], tot[c][1], tot[c][2])).ToList();
        }

        /// <summary>The summary of all the given categories combined (the "All categories" row).</summary>
        public CategorySummary SummaryAll(IEnumerable<TheorySetDef.Question> pool, IEnumerable<string>? categories = null)
        {
            var l = Summary(pool, categories);
            return new CategorySummary("all", l.Sum(s => s.Answered), l.Sum(s => s.Correct), l.Sum(s => s.Total));
        }

        public string Serialize()
        {
            var sb = new StringBuilder();
            foreach (var kv in _items.OrderBy(k => k.Key, StringComparer.Ordinal))
            {
                var it = kv.Value;
                if (it.Correct == 0 && it.Wrong == 0 && !it.Flag) continue;
                sb.Append(kv.Key).Append('|').Append(it.Correct.ToString(CultureInfo.InvariantCulture)).Append('|').Append(it.Wrong.ToString(CultureInfo.InvariantCulture)).Append('|')
                  .Append(it.Last == null ? '-' : it.Last.Value ? '1' : '0').Append('|').Append(it.Flag ? '1' : '0').Append('|').Append(it.Seq.ToString(CultureInfo.InvariantCulture)).Append(';');
            }
            return sb.ToString();
        }

        public static PracticeProgress Parse(string? s)
        {
            var p = new PracticeProgress();
            foreach (var part in (s ?? "").Split(';'))
            {
                var f = part.Split('|');
                if (f.Length < 5 || f.Length > 6 || f[0].Length == 0) continue;
                if (!int.TryParse(f[1], NumberStyles.None, CultureInfo.InvariantCulture, out int c) || !int.TryParse(f[2], NumberStyles.None, CultureInfo.InvariantCulture, out int w)) continue;
                int seq = 0;
                if (f.Length == 6 && !int.TryParse(f[5], NumberStyles.None, CultureInfo.InvariantCulture, out seq)) continue;
                p._items[f[0]] = new Item { Correct = c, Wrong = w, Seq = seq, Last = f[3] == "1" ? true : f[3] == "0" ? false : (bool?)null, Flag = f[4] == "1" };
                if (seq > p._seq) p._seq = seq;
            }
            return p;
        }
    }

    public enum PracticeFilter { All, Smart, PreviouslyWrong, NotYetSeen, Flagged }

    /// <summary>What you see straight after answering a practice question.</summary>
    public sealed class PracticeFeedback
    {
        public bool Correct;
        public int ChosenIndex, CorrectIndex;
        public string Explanation = "", HcRule = "";
    }

    /// <summary>How a practice run went.</summary>
    public sealed class PracticeSummary
    {
        public int Score, Total, Answered;
        /// <summary>Ids answered wrongly, in session order.</summary>
        public List<string> WrongIds = new List<string>();
        public bool Finished;
    }

    /// <summary>A practice run: a short list of questions with instant feedback. Answers are not reshuffled (options stay as in the content).</summary>
    public sealed class PracticeSession
    {
        public const string NoHint = "No hint for this question.";
        private readonly List<TheorySetDef.Question> _qs;
        private readonly PracticeFeedback?[] _fb;
        private readonly PracticeProgress _progress;

        /// <summary>Picks the question ids for a session: filtered, de-duplicated, deterministic for a seed, never repeating a question.</summary>
        public static List<string> Build(IEnumerable<TheorySetDef.Question> pool, PracticeProgress progress, IEnumerable<string>? categories, PracticeFilter filter, int count = 10, int seed = 0)
        {
            var cats = categories == null ? null : new HashSet<string>(categories);
            if (cats != null && cats.Count == 0) cats = null; // none chosen = all
            var seen = new HashSet<string>();
            var cand = new List<TheorySetDef.Question>();
            foreach (var q in pool.OrderBy(q => q.Id, StringComparer.Ordinal))
            {
                if (q.Id.Length == 0 || !seen.Add(q.Id)) continue;
                if (cats != null && !cats.Contains(q.PracticeCategory)) continue;
                cand.Add(q);
            }
            var rng = new Random(seed);
            Shuffle(cand, rng);
            IEnumerable<TheorySetDef.Question> ordered;
            switch (filter)
            {
                case PracticeFilter.PreviouslyWrong: ordered = cand.Where(q => progress.LastCorrect(q.Id) == false); break;
                case PracticeFilter.NotYetSeen: ordered = cand.Where(q => !progress.IsSeen(q.Id)); break;
                case PracticeFilter.Flagged: ordered = cand.Where(q => progress.IsFlagged(q.Id)); break;
                case PracticeFilter.Smart:
                    // wrong first, then unseen, then the rest by oldest last answer; ties keep the seeded shuffle (OrderBy is stable)
                    ordered = cand.OrderBy(q => progress.LastCorrect(q.Id) == false ? 0 : !progress.IsSeen(q.Id) ? 1 : 2)
                                  .ThenBy(q => progress.LastCorrect(q.Id) == false || !progress.IsSeen(q.Id) ? 0 : progress.LastSeq(q.Id));
                    break;
                default: ordered = cand; break;
            }
            return ordered.Take(Math.Max(0, count)).Select(q => q.Id).ToList();
        }

        internal static void Shuffle<T>(IList<T> l, Random rng)
        {
            for (int k = l.Count - 1; k > 0; k--) { int j = rng.Next(k + 1); (l[k], l[j]) = (l[j], l[k]); }
        }

        /// <param name="ids">From <see cref="Build"/>. Ids not in the pool are skipped.</param>
        public PracticeSession(IEnumerable<TheorySetDef.Question> pool, IEnumerable<string> ids, PracticeProgress progress)
        {
            var by = new Dictionary<string, TheorySetDef.Question>();
            foreach (var q in pool) if (!by.ContainsKey(q.Id)) by[q.Id] = q;
            var used = new HashSet<string>();
            _qs = ids.Where(i => by.ContainsKey(i) && used.Add(i)).Select(i => by[i]).ToList();
            _fb = new PracticeFeedback?[_qs.Count];
            _progress = progress;
        }

        public int Count => _qs.Count;
        public int Index { get; private set; }
        public bool IsEmpty => _qs.Count == 0;
        public TheorySetDef.Question? Current => _qs.Count == 0 ? null : _qs[Index];
        public bool IsAnswered(int i) => i >= 0 && i < _fb.Length && _fb[i] != null;
        public bool CurrentAnswered => IsAnswered(Index);
        /// <summary>Feedback already given for question i (null if unanswered), so Previous shows its answered state.</summary>
        public PracticeFeedback? FeedbackAt(int i) => i >= 0 && i < _fb.Length ? _fb[i] : null;
        public int AnsweredCount => _fb.Count(f => f != null);
        public bool AllAnswered => _qs.Count > 0 && AnsweredCount == _qs.Count;
        public bool HasNext => Index < _qs.Count - 1;
        public bool HasPrevious => Index > 0;

        /// <summary>Answers the current question (option = index in the question's Options). Returns the feedback; answering again returns the first feedback and records nothing. Null for a bad index or empty session.</summary>
        public PracticeFeedback? Answer(int optionIndex)
        {
            var q = Current;
            if (q == null) return null;
            if (_fb[Index] != null) return _fb[Index];
            if (optionIndex < 0 || optionIndex >= q.Options.Count) return null;
            var f = new PracticeFeedback { Correct = optionIndex == q.AnswerIndex, ChosenIndex = optionIndex, CorrectIndex = q.AnswerIndex, Explanation = q.Explanation, HcRule = q.HighwayCodeRule };
            _fb[Index] = f;
            _progress.Record(q.Id, f.Correct);
            return f;
        }

        public string Hint => Current != null && Current.Hint.Length > 0 ? Current.Hint : NoHint;
        public bool HasHint => Current != null && Current.Hint.Length > 0;

        public bool IsFlagged => Current != null && _progress.IsFlagged(Current.Id);
        /// <summary>Toggles the flag on the current question; returns the new state.</summary>
        public bool ToggleFlag()
        {
            if (Current == null) return false;
            bool now = !_progress.IsFlagged(Current.Id);
            _progress.SetFlag(Current.Id, now);
            return now;
        }

        public void Next() { if (HasNext) Index++; }
        public void Previous() { if (HasPrevious) Index--; }

        public PracticeSummary Summary()
        {
            var s = new PracticeSummary { Total = _qs.Count, Answered = AnsweredCount, Finished = AllAnswered };
            for (int i = 0; i < _qs.Count; i++)
            {
                if (_fb[i] == null) continue;
                if (_fb[i]!.Correct) s.Score++; else s.WrongIds.Add(_qs[i].Id);
            }
            return s;
        }
    }
}
