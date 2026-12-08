#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>One sign, marking or signal from the Highway Code (content/countries/gb/signs.json).</summary>
    public sealed class SignInfo
    {
        public string Id = "", Name = "", Category = "", Subcategory = "", Meaning = "", WhatToDo = "", HighwayCode = "", Image = "";
        public int Difficulty = 1;
        public List<string> ConfusedWith = new List<string>();
        /// <summary>A fingerprint of the picture (set by the game from the picture file): two signs with the same key look identical, so they must never be answers in the same question.</summary>
        public string ImageKey = "";
        public string LookKey => ImageKey.Length > 0 ? ImageKey : Image;
        public string Title => Name.Length > 0 ? Name : Id;
    }

    /// <summary>A themed group of signs for learning (sign_groups.json): "Speed limit signs", "Warning triangles: bends"...</summary>
    public sealed class SignGroup
    {
        public string Id = "", Title = "", Summary = "";
        public int Difficulty = 1;
        public List<string> SignIds = new List<string>();
    }

    /// <summary>All the signs and their groups, with lookup and a quiz maker.</summary>
    public sealed class SignCatalogue
    {
        public static readonly SignCatalogue Empty = new SignCatalogue();
        public List<SignInfo> Signs { get; } = new List<SignInfo>();
        public List<SignGroup> Groups { get; } = new List<SignGroup>();

        public SignInfo? Find(string id) => Signs.Find(s => s.Id == id);

        public IEnumerable<string> Categories => Signs.Select(s => s.Category).Where(c => c.Length > 0).Distinct();

        public List<SignInfo> InCategory(string category) => Signs.Where(s => s.Category == category).ToList();

        public List<SignInfo> InGroup(SignGroup g) => g.SignIds.Select(Find).Where(s => s != null).Select(s => s!).ToList();

        /// <summary>Signs whose name, meaning or category contain the text (case does not matter).</summary>
        public List<SignInfo> Search(string text)
        {
            text = text.Trim();
            if (text.Length == 0) return Signs.ToList();
            return Signs.Where(s => s.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || s.Meaning.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                                 || s.Category.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public static SignCatalogue FromJson(string signsJson, string? groupsJson = null)
        {
            var cat = new SignCatalogue();
            var root = MiniJson.Obj(MiniJson.Parse(signsJson));
            if (root.Get("signs") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    var s = new SignInfo
                    {
                        Id = Str(d, "id"), Name = Str(d, "name"), Category = Str(d, "category"), Subcategory = Str(d, "subcategory"),
                        Meaning = Str(d, "meaning"), WhatToDo = Str(d, "whatToDo"), HighwayCode = Str(d, "hcRule"), Image = Str(d, "image"),
                        Difficulty = d.Get("difficulty") is double dd ? (int)dd : 1,
                    };
                    if (d.Get("confusedWith") is List<object?> cw) foreach (var x in cw) if (x is string c) s.ConfusedWith.Add(c);
                    if (s.Id.Length > 0) cat.Signs.Add(s);
                }
            if (groupsJson != null && groupsJson.Length > 0)
            {
                var g = MiniJson.Obj(MiniJson.Parse(groupsJson));
                if ((g.Get("groups") ?? g.Get("signGroups")) is List<object?> gl)
                    foreach (var o in gl)
                    {
                        if (!(o is Dictionary<string, object?> d)) continue;
                        var grp = new SignGroup { Id = Str(d, "id"), Title = Str(d, "title"), Summary = Str(d, "summary"), Difficulty = d.Get("difficulty") is double dd ? (int)dd : 1 };
                        // The groups file lists its signs under "signs" (older notes said "signIds"): accept both.
                        if ((d.Get("signs") ?? d.Get("signIds")) is List<object?> ids) foreach (var x in ids) if (x is string id) grp.SignIds.Add(id);
                        cat.Groups.Add(grp);
                    }
            }
            return cat;
        }

        private static string Str(Dictionary<string, object?> d, string k) => d.Get(k) as string ?? "";

        /// <summary>
        /// A quiz made from the signs themselves: half "what does this sign mean?" (the picture, four meanings) and half "which sign means this?" (the meaning, four
        /// pictures). Wrong answers come first from the sign's look-alikes (confusedWith), then from the same category. Deterministic for a seed.
        /// </summary>
        public TheorySetDef MakeQuiz(IReadOnlyList<SignInfo> from, int count, int seed)
        {
            var rng = new Random(seed);
            var pool = from.Where(s => s.Image.Length > 0 && s.Name.Length > 0).OrderBy(_ => rng.Next()).Take(count).ToList();
            var questions = new List<TheorySetDef.Question>();
            for (int n = 0; n < pool.Count; n++)
            {
                var sign = pool[n];
                var wrong = new List<SignInfo>();
                // A wrong answer must not look the same as the right one or as another wrong one (some signs share a picture), and must not have the same name.
                bool Fits(SignInfo x) => x.Id != sign.Id && x.Image.Length > 0 && x.Name.Length > 0 && x.LookKey != sign.LookKey && x.Name != sign.Name && !wrong.Any(w => w.LookKey == x.LookKey || w.Name == x.Name);
                foreach (var id in sign.ConfusedWith) { var s = Find(id); if (s != null && wrong.Count < 3 && Fits(s)) wrong.Add(s); }
                foreach (var s in Signs.Where(x => x.Category == sign.Category).OrderBy(_ => rng.Next()))
                    if (wrong.Count < 3 && Fits(s)) wrong.Add(s);
                foreach (var s in Signs.OrderBy(_ => rng.Next()))
                    if (wrong.Count < 3 && Fits(s)) wrong.Add(s);
                if (wrong.Count < 3) continue;
                var options = new List<SignInfo> { sign };
                options.AddRange(wrong.Take(3));
                options = options.OrderBy(_ => rng.Next()).ToList();
                bool pictureToMeaning = n % 2 == 0;
                var q = new TheorySetDef.Question
                {
                    Id = $"sq_{sign.Id}_{(pictureToMeaning ? "m" : "p")}",
                    Text = pictureToMeaning ? "What does this sign mean?" : $"Which sign means: {sign.Name}?",
                    Explanation = sign.Meaning.Length > 0 ? sign.Meaning : sign.Name,
                    RuleId = "", HighwayCodeRule = sign.HighwayCode, Difficulty = sign.Difficulty,
                    AnswerIndex = options.IndexOf(sign),
                };
                if (pictureToMeaning) { q.Image = sign.Image; foreach (var o in options) q.Options.Add(o.Name); }
                else foreach (var o in options) { q.Options.Add(o.Name); q.OptionImages.Add(o.Image); }
                questions.Add(q);
            }
            return TheorySetDef.FromQuestions($"signs-quiz-{seed}", (int)Math.Ceiling(questions.Count * 0.9), Math.Max(5, questions.Count), questions);
        }
    }
}
