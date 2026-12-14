using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// A mock theory test (content/quizzes/gb/tests/set-NN.json): 50 questions, a pass mark and a time limit,
    /// built from the question bank. Same shape as the real test: answers can be changed and questions flagged
    /// until you finish; nothing is marked until the end.
    /// </summary>
    public sealed class TheorySetDef
    {
        public sealed class Question
        {
            public string Id = "", Text = "", Explanation = "", RuleId = "", HighwayCodeRule = "";
            public List<string> Options = new List<string>();
            /// <summary>A picture shown with the question (a sign), as a file name in the signs folder; empty for text only.</summary>
            public string Image = "";
            /// <summary>For questions whose answers are pictures: one file name per option (same order as <see cref="Options"/>); empty for text answers.</summary>
            public List<string> OptionImages = new List<string>();
            public int AnswerIndex;
            public int Difficulty;
            /// <summary>Optional "topic" field from the content (older tagging); used by <see cref="PracticeCategories.Resolve"/> when no category is given.</summary>
            public string Topic = "";
            /// <summary>Optional "category" field (one of <see cref="PracticeCategories.All"/>); empty until content is tagged.</summary>
            public string Category = "";
            /// <summary>Optional hint shown by the Hint button in practice; empty when the content has none.</summary>
            public string Hint = "";
            /// <summary>The practice category: the tagged category if valid, else mapped from the topic.</summary>
            public string PracticeCategory => PracticeCategories.Resolve(Category, Topic);
        }

        public string Id = "";
        public int SetNumber, PassMark, TimeLimitMinutes;
        public List<Question> Questions = new List<Question>();

        /// <summary>A custom test made from chosen questions (quick tests, practising wrong answers).</summary>
        public static TheorySetDef FromQuestions(string id, int passMark, int minutes, IEnumerable<Question> questions)
        {
            var set = new TheorySetDef { Id = id, SetNumber = 0, PassMark = passMark, TimeLimitMinutes = minutes };
            set.Questions.AddRange(questions);
            return set;
        }

        /// <summary>
        /// A quick test of <paramref name="count"/> different questions picked at random (the same seed picks the same ones) from every
        /// question in the given sets. The pass mark is 90%.
        /// </summary>
        public static TheorySetDef Quick(IEnumerable<TheorySetDef> sets, int count, int seed)
        {
            var seen = new HashSet<string>();
            var all = new List<Question>();
            foreach (var s in sets) foreach (var q in s.Questions) if (seen.Add(q.Id)) all.Add(q);
            var rng = new Random(seed);
            for (int k = all.Count - 1; k > 0; k--) { int j = rng.Next(k + 1); (all[k], all[j]) = (all[j], all[k]); }
            var pick = all.Take(Math.Min(count, all.Count)).ToList();
            return FromQuestions($"quick-{seed}", (int)Math.Ceiling(pick.Count * 0.9), Math.Max(5, pick.Count), pick);
        }

        /// <summary>The set's name, for topic sets (those have a "title"); the numbered practice tests leave it empty.</summary>
        public string Title = "";

        private static string FirstOf(Dictionary<string, object?> o, string a, string b) { var v = LessonDef.S(o, a); return v.Length > 0 ? v : LessonDef.S(o, b); }

        /// <summary>The rule a question tests: "rule", or the first of "ruleIds" in the topic sets.</summary>
        private static string FirstRuleId(Dictionary<string, object?> o)
        {
            var v = LessonDef.S(o, "rule");
            if (v.Length > 0) return v;
            return o.Get("ruleIds") is List<object?> l && l.Count > 0 && l[0] is string s ? s : "";
        }

        public static TheorySetDef FromJson(string json)
        {
            var o = MiniJson.Obj(MiniJson.Parse(json));
            var set = new TheorySetDef
            {
                Id = LessonDef.S(o, "id"), Title = LessonDef.S(o, "title"),
                SetNumber = (int)LessonDef.N(o, "setNumber"),
                PassMark = (int)LessonDef.N(o, "passMark"),
                TimeLimitMinutes = (int)LessonDef.N(o, "timeLimitMinutes"),
            };
            if (o.Get("questions") is List<object?> qs)
                foreach (var x in qs)
                {
                    var qo = MiniJson.Obj(x);
                    var q = new Question
                    {
                        Id = LessonDef.S(qo, "id"), Text = LessonDef.S(qo, "question"), Explanation = FirstOf(qo, "explain", "reason"),
                        RuleId = FirstRuleId(qo), HighwayCodeRule = FirstOf(qo, "hc_rule", "hcRule"),
                        AnswerIndex = (int)LessonDef.N(qo, "answer"), Difficulty = (int)LessonDef.N(qo, "difficulty"),
                    };
                    LessonDef.Strings(qo.Get("options"), q.Options);
                    q.Topic = LessonDef.S(qo, "topic"); q.Category = LessonDef.S(qo, "category"); q.Hint = LessonDef.S(qo, "hint");
                    q.Image = LessonDef.S(qo, "image");
                    LessonDef.Strings(qo.Get("optionImages"), q.OptionImages);
                    set.Questions.Add(q);
                }
            if (set.PassMark <= 0) set.PassMark = (int)Math.Ceiling(set.Questions.Count * 0.86);
            if (set.TimeLimitMinutes <= 0) set.TimeLimitMinutes = 57;
            return set;
        }
    }

    /// <summary>How well one topic (a rule) went in a finished test.</summary>
    public readonly struct TopicResult
    {
        public TopicResult(string ruleId, int correct, int total)
        {
            RuleId = ruleId;
            Correct = correct;
            Total = total;
        }

        public string RuleId { get; }
        public int Correct { get; }
        public int Total { get; }
        public int Wrong => Total - Correct;
    }

    /// <summary>One attempt at a <see cref="TheorySetDef"/>. Pure logic; the game draws it and calls <see cref="Tick"/>.</summary>
    public sealed class TheoryTestSession
    {
        public const int NoAnswer = -1;

        /// <summary>
        /// A new attempt. With a <paramref name="shuffleSeed"/> each question's answers are shown in a different order (the same seed gives the
        /// same order), so the right answer is not always in the same place. Answers are stored as the position shown on screen.
        /// </summary>
        public TheoryTestSession(TheorySetDef set, int? shuffleSeed = null)
        {
            Set = set;
            _order = new int[set.Questions.Count][];
            var rng = shuffleSeed.HasValue ? new Random(shuffleSeed.Value * 7919 + set.SetNumber) : null;
            for (int i = 0; i < set.Questions.Count; i++)
            {
                var o = Enumerable.Range(0, set.Questions[i].Options.Count).ToArray();
                if (rng != null)
                    for (int k = o.Length - 1; k > 0; k--) { int j = rng.Next(k + 1); (o[k], o[j]) = (o[j], o[k]); } // Fisher-Yates
                _order[i] = o;
            }
            Answers = Enumerable.Repeat(NoAnswer, set.Questions.Count).ToArray();
            Flags = new bool[set.Questions.Count];
            TimeLeftS = set.TimeLimitMinutes * 60.0;
        }

        private readonly int[][] _order; // _order[question][shown position] = original option index

        public TheorySetDef Set { get; }

        /// <summary>The options of question <paramref name="i"/> in the order shown on screen.</summary>
        public List<string> ShownOptions(int i) => _order[i].Select(o => Set.Questions[i].Options[o]).ToList();

        /// <summary>The picture for each shown option (in the shown order), or an empty list when the answers are text.</summary>
        public List<string> ShownOptionImages(int i) => Set.Questions[i].OptionImages.Count == 0 ? new List<string>() : _order[i].Select(o => Set.Questions[i].OptionImages[o]).ToList();

        /// <summary>Where the right answer of question <paramref name="i"/> appears on screen.</summary>
        public int CorrectShownIndex(int i) => Array.IndexOf(_order[i], Set.Questions[i].AnswerIndex);
        public int[] Answers { get; }
        public bool[] Flags { get; }
        public int Index { get; private set; }
        public double TimeLeftS { get; private set; }
        public bool Finished { get; private set; }
        public bool TimedOut { get; private set; }
        public int Score { get; private set; }
        public bool Passed { get; private set; }

        public int Count => Set.Questions.Count;
        public TheorySetDef.Question Current => Set.Questions[Index];
        public int AnsweredCount => Answers.Count(a => a != NoAnswer);
        public int UnansweredCount => Count - AnsweredCount;
        public int FlaggedCount => Flags.Count(f => f);

        /// <summary>Advances the clock. Time running out finishes the test (unanswered questions are wrong).</summary>
        public void Tick(double dt)
        {
            if (Finished) return;
            TimeLeftS = Math.Max(0, TimeLeftS - dt);
            if (TimeLeftS <= 0) { TimedOut = true; Finish(); }
        }

        public void GoTo(int index) { if (!Finished) Index = Math.Max(0, Math.Min(Count - 1, index)); }
        public void Next() => GoTo(Index + 1);
        public void Previous() => GoTo(Index - 1);

        /// <summary>Picks an answer for the current question. Choosing the same one again clears it.</summary>
        public void Choose(int option)
        {
            if (Finished || option < 0 || option >= Current.Options.Count) return; // option = position on screen
            Answers[Index] = Answers[Index] == option ? NoAnswer : option;
        }

        public void ToggleFlag() { if (!Finished) Flags[Index] = !Flags[Index]; }

        /// <summary>Question numbers (0-based) still unanswered or flagged, in order. Shown on the review screen.</summary>
        public List<int> NeedsReview() =>
            Enumerable.Range(0, Count).Where(i => Answers[i] == NoAnswer || Flags[i]).ToList();

        public bool IsCorrect(int i) => Answers[i] == CorrectShownIndex(i);

        public void Finish()
        {
            if (Finished) return;
            Finished = true;
            Score = Enumerable.Range(0, Count).Count(IsCorrect);
            Passed = Score >= Set.PassMark;
        }

        /// <summary>A test of just the questions you got wrong (for practising them again): you must get them all right.</summary>
        public TheorySetDef WrongAnswersSet()
        {
            var wrong = WrongQuestions().Select(i => Set.Questions[i]).ToList();
            return TheorySetDef.FromQuestions($"{Set.Id}-wrong", wrong.Count, Math.Max(3, wrong.Count), wrong);
        }

        public List<int> WrongQuestions() =>
            Finished ? Enumerable.Range(0, Count).Where(i => !IsCorrect(i)).ToList() : new List<int>();

        /// <summary>Results by topic, weakest (most wrong) first. Only valid once finished.</summary>
        public List<TopicResult> Topics()
        {
            var by = new Dictionary<string, (int correct, int total)>();
            for (int i = 0; i < Count; i++)
            {
                string r = Set.Questions[i].RuleId;
                by.TryGetValue(r, out var v);
                by[r] = (v.correct + (IsCorrect(i) ? 1 : 0), v.total + 1);
            }
            return by.Select(kv => new TopicResult(kv.Key, kv.Value.correct, kv.Value.total))
                     .OrderByDescending(t => t.Wrong).ThenBy(t => t.RuleId, StringComparer.Ordinal).ToList();
        }
    }
}
