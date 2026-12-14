using LToLocal.Rules;

namespace LToLocal.Rules.Tests
{
    public class TheoryPracticeTests
    {
        private static TheorySetDef.Question Q(string id, string cat = "", string topic = "", string hint = "") =>
            new TheorySetDef.Question { Id = id, Text = id, Options = { "a", "b", "c", "d" }, AnswerIndex = 1, Explanation = "why " + id, HighwayCodeRule = "12", Category = cat, Topic = topic, Hint = hint };

        private static List<TheorySetDef.Question> Pool(int perCat = 12)
        {
            var l = new List<TheorySetDef.Question>();
            foreach (var c in PracticeCategories.All) for (int i = 0; i < perCat; i++) l.Add(Q($"{c}-{i:00}", c));
            return l;
        }

        [Test]
        public void TopicFallbackTable()
        {
            Assert.That(Q("a", topic: "incidents_accidents_emergencies").PracticeCategory, Is.EqualTo("incidents_and_emergencies"));
            Assert.That(Q("a", topic: "vulnerable_users").PracticeCategory, Is.EqualTo("vulnerable_road_users"));
            Assert.That(Q("a", topic: "alertness").PracticeCategory, Is.EqualTo("alertness"));
            Assert.That(Q("a", topic: "roundabouts").PracticeCategory, Is.EqualTo("rules_of_the_road"));
            Assert.That(Q("a", topic: "zzz").PracticeCategory, Is.EqualTo("rules_of_the_road"));
            Assert.That(Q("a").PracticeCategory, Is.EqualTo("rules_of_the_road"));
            Assert.That(Q("a", cat: "documents", topic: "weather").PracticeCategory, Is.EqualTo("documents"));
            Assert.That(Q("a", cat: "bogus", topic: "weather").PracticeCategory, Is.EqualTo("vehicle_handling"));
            Assert.That(PracticeCategories.All.Length, Is.EqualTo(14));
            Assert.That(PracticeCategories.TopicToCategory.Values.All(PracticeCategories.IsCategory));
        }

        [Test]
        public void LoaderReadsCategoryHintAndTopic()
        {
            var set = TheorySetDef.FromJson("{\"id\":\"s\",\"questions\":[{\"id\":\"q1\",\"question\":\"x\",\"options\":[\"a\",\"b\"],\"answer\":0,\"topic\":\"weather\",\"hint\":\"h\"},{\"id\":\"q2\",\"question\":\"y\",\"options\":[\"a\",\"b\"],\"answer\":1,\"category\":\"alertness\"}]}");
            Assert.That(set.Questions[0].PracticeCategory, Is.EqualTo("vehicle_handling"));
            Assert.That(set.Questions[0].Hint, Is.EqualTo("h"));
            Assert.That(set.Questions[1].PracticeCategory, Is.EqualTo("alertness"));
            Assert.That(set.Questions[1].Hint, Is.EqualTo(""));
        }

        [Test]
        public void ProgressRecordsAndRoundTrips()
        {
            var p = new PracticeProgress();
            p.Record("a", true); p.Record("a", false); p.Record("b", true); p.SetFlag("c", true); p.SetFlag("b", true);
            Assert.That(p.CorrectCount("a"), Is.EqualTo(1));
            Assert.That(p.WrongCount("a"), Is.EqualTo(1));
            Assert.That(p.LastCorrect("a"), Is.False);
            Assert.That(p.LastCorrect("c"), Is.Null);
            Assert.That(p.IsSeen("c"), Is.False);
            var r = PracticeProgress.Parse(p.Serialize());
            Assert.That(r.Serialize(), Is.EqualTo(p.Serialize()));
            Assert.That(r.IsFlagged("c") && r.IsFlagged("b") && !r.IsFlagged("a"));
            Assert.That(r.LastCorrect("a"), Is.False);
            Assert.That(r.LastSeq("b"), Is.EqualTo(p.LastSeq("b")));
            r.Record("z", true);
            Assert.That(r.LastSeq("z"), Is.GreaterThan(r.LastSeq("b")));
        }

        [Test]
        public void ParseIsTolerant()
        {
            Assert.That(PracticeProgress.Parse(null).Serialize(), Is.EqualTo(""));
            var p = PracticeProgress.Parse("garbage;a|x|1|1|0;b|2|1|0|1;|1|1|1|1;c|1|0|1|0|5");
            Assert.That(p.CorrectCount("b"), Is.EqualTo(2));
            Assert.That(p.IsFlagged("b"));
            Assert.That(p.LastSeq("c"), Is.EqualTo(5));
            Assert.That(p.IsSeen("a"), Is.False);
        }

        [Test]
        public void CategorySummaryCounts()
        {
            var pool = new List<TheorySetDef.Question> { Q("a1", "alertness"), Q("a2", "alertness"), Q("a3", "alertness"), Q("d1", "documents") };
            var p = new PracticeProgress();
            p.Record("a1", true); p.Record("a2", false); p.Record("a2", true); p.Record("a3", false); p.Record("ghost", true);
            var s = p.Summary(pool).ToDictionary(x => x.Category);
            Assert.That((s["alertness"].Answered, s["alertness"].Correct, s["alertness"].Total), Is.EqualTo((3, 2, 3)));
            Assert.That((s["documents"].Answered, s["documents"].Correct, s["documents"].Total), Is.EqualTo((0, 0, 1)));
            Assert.That(p.SummaryAll(pool).Total, Is.EqualTo(4));
            Assert.That(p.Summary(pool, new[] { "documents" }).Count, Is.EqualTo(1));
        }

        [Test]
        public void BuildDeterministicNoDuplicatesAndCount()
        {
            var pool = Pool(); var p = new PracticeProgress();
            var a = PracticeSession.Build(pool, p, null, PracticeFilter.All, 10, 7);
            var b = PracticeSession.Build(pool.AsEnumerable().Reverse(), p, null, PracticeFilter.All, 10, 7);
            Assert.That(a, Is.EqualTo(b));
            Assert.That(a.Count, Is.EqualTo(10));
            Assert.That(a.Distinct().Count(), Is.EqualTo(10));
            Assert.That(PracticeSession.Build(pool, p, null, PracticeFilter.All, 10, 8), Is.Not.EqualTo(a));
            var dup = pool.Concat(pool).ToList();
            var all = PracticeSession.Build(dup, p, null, PracticeFilter.All, 1000, 1);
            Assert.That(all.Count, Is.EqualTo(pool.Count));
            Assert.That(all.Distinct().Count(), Is.EqualTo(pool.Count));
        }

        [Test]
        public void BuildHonoursCategories()
        {
            var pool = Pool();
            var ids = PracticeSession.Build(pool, new PracticeProgress(), new[] { "documents", "attitude" }, PracticeFilter.All, 50, 3);
            Assert.That(ids.Count, Is.EqualTo(24));
            Assert.That(ids.All(i => i.StartsWith("documents") || i.StartsWith("attitude")));
            Assert.That(PracticeSession.Build(pool, new PracticeProgress(), new string[0], PracticeFilter.All, 500, 3).Count, Is.EqualTo(pool.Count));
        }

        [Test]
        public void FiltersSelectRightQuestions()
        {
            var pool = Pool(5);
            var p = new PracticeProgress();
            p.Record("alertness-00", false); p.Record("alertness-01", true); p.Record("alertness-02", false); p.Record("alertness-02", true);
            p.SetFlag("alertness-03", true);
            var cat = new[] { "alertness" };
            Assert.That(PracticeSession.Build(pool, p, cat, PracticeFilter.PreviouslyWrong, 10, 1), Is.EqualTo(new[] { "alertness-00" }));
            Assert.That(PracticeSession.Build(pool, p, cat, PracticeFilter.Flagged, 10, 1), Is.EqualTo(new[] { "alertness-03" }));
            var unseen = PracticeSession.Build(pool, p, cat, PracticeFilter.NotYetSeen, 10, 1);
            Assert.That(unseen, Is.EquivalentTo(new[] { "alertness-03", "alertness-04" }));
            Assert.That(PracticeSession.Build(pool, new PracticeProgress(), cat, PracticeFilter.Flagged, 10, 1), Is.Empty);
        }

        [Test]
        public void SmartOrdersWrongThenUnseenThenOldest()
        {
            var pool = Pool(6).Where(q => q.PracticeCategory == "alertness").ToList();
            var p = new PracticeProgress();
            p.Record("alertness-00", true);   // oldest correct
            p.Record("alertness-01", false);  // wrong
            p.Record("alertness-02", true);
            p.Record("alertness-03", true);   // newest correct
            var ids = PracticeSession.Build(pool, p, null, PracticeFilter.Smart, 10, 5);
            Assert.That(ids[0], Is.EqualTo("alertness-01"));
            Assert.That(ids.Skip(1).Take(2), Is.EquivalentTo(new[] { "alertness-04", "alertness-05" }));
            Assert.That(ids.Skip(3), Is.EqualTo(new[] { "alertness-00", "alertness-02", "alertness-03" }));
            Assert.That(PracticeSession.Build(pool, p, null, PracticeFilter.Smart, 10, 5), Is.EqualTo(ids));
        }

        [Test]
        public void SessionGivesImmediateFeedbackAndRemembersState()
        {
            var pool = new List<TheorySetDef.Question> { Q("q1", "alertness", hint: "think"), Q("q2", "alertness") };
            var p = new PracticeProgress();
            var s = new PracticeSession(pool, new[] { "q1", "q2", "q1", "nope" }, p);
            Assert.That(s.Count, Is.EqualTo(2));
            Assert.That(s.Hint, Is.EqualTo("think"));
            var f = s.Answer(0)!;
            Assert.That((f.Correct, f.CorrectIndex, f.Explanation, f.HcRule), Is.EqualTo((false, 1, "why q1", "12")));
            Assert.That(s.Answer(1)!.Correct, Is.False, "second answer ignored");
            Assert.That(p.WrongCount("q1"), Is.EqualTo(1));
            Assert.That(p.CorrectCount("q1"), Is.EqualTo(0));
            Assert.That(s.Answer(9)!.ChosenIndex, Is.EqualTo(0), "already answered");
            s.Next();
            Assert.That(s.Hint, Is.EqualTo(PracticeSession.NoHint));
            Assert.That(s.CurrentAnswered, Is.False);
            Assert.That(s.Answer(9), Is.Null, "bad option");
            Assert.That(s.ToggleFlag(), Is.True);
            Assert.That(p.IsFlagged("q2"));
            Assert.That(s.Answer(1)!.Correct, Is.True);
            Assert.That(s.ToggleFlag(), Is.False);
            s.Next(); Assert.That(s.Index, Is.EqualTo(1));
            s.Previous();
            Assert.That(s.FeedbackAt(0)!.ChosenIndex, Is.EqualTo(0));
            Assert.That(s.CurrentAnswered);
            var sum = s.Summary();
            Assert.That((sum.Score, sum.Total, sum.Finished), Is.EqualTo((1, 2, true)));
            Assert.That(sum.WrongIds, Is.EqualTo(new[] { "q1" }));
        }

        [Test]
        public void EmptySessionIsSafe()
        {
            var s = new PracticeSession(new List<TheorySetDef.Question>(), new string[0], new PracticeProgress());
            Assert.That(s.Current, Is.Null);
            Assert.That(s.Answer(0), Is.Null);
            Assert.That(s.ToggleFlag(), Is.False);
            s.Next(); s.Previous();
            Assert.That(s.Summary().Finished, Is.False);
        }

        [Test]
        public void DefaultBlueprintIs50ProportionalMin2()
        {
            var pool = new List<TheorySetDef.Question>();
            var sizes = new Dictionary<string, int> { ["rules_of_the_road"] = 470, ["road_and_traffic_signs"] = 398, ["vulnerable_road_users"] = 370, ["documents"] = 24, ["vehicle_loading"] = 14, ["alertness"] = 84, ["attitude"] = 72 };
            foreach (var kv in sizes) for (int i = 0; i < kv.Value; i++) pool.Add(Q($"{kv.Key}-{i}", kv.Key));
            var bp = MockBlueprint.Default(pool);
            Assert.That(bp.Total, Is.EqualTo(50));
            Assert.That(bp.Counts.Values.All(v => v >= 2));
            Assert.That(bp.Counts["rules_of_the_road"], Is.GreaterThan(bp.Counts["documents"]));
            Assert.That(MockBlueprint.Default(pool), Is.Not.Null.And.Property("Total").EqualTo(50));
            Assert.That(MockBlueprint.Default(Pool(1)).Total, Is.EqualTo(14), "tiny pool caps at its size");
        }

        [Test]
        public void BlueprintLoadsFromJsonOrFallsBack()
        {
            var pool = Pool();
            var bp = MockBlueprint.LoadOrDefault("{\"categories\":{\"alertness\":4,\"documents\":3,\"nonsense\":9}}", pool);
            Assert.That(bp.Counts, Is.EquivalentTo(new Dictionary<string, int> { ["alertness"] = 4, ["documents"] = 3 }));
            Assert.That(MockBlueprint.LoadOrDefault(null, pool).Total, Is.EqualTo(50));
            Assert.That(MockBlueprint.LoadOrDefault("not json{", pool).Total, Is.EqualTo(50));
            Assert.That(MockBlueprint.LoadOrDefault("{}", pool).Total, Is.EqualTo(50));
        }

        [Test]
        public void MockBuilderHonoursCountsDistinctDeterministic()
        {
            var pool = Pool(30);
            var bp = MockBlueprint.Default(pool);
            var ids = MockBuilder.Build(pool, bp, 11);
            Assert.That(ids.Count, Is.EqualTo(50));
            Assert.That(ids.Distinct().Count(), Is.EqualTo(50));
            var byId = pool.ToDictionary(q => q.Id);
            foreach (var kv in bp.Counts) Assert.That(ids.Count(i => byId[i].PracticeCategory == kv.Key), Is.EqualTo(kv.Value), kv.Key);
            Assert.That(MockBuilder.Build(pool, bp, 11), Is.EqualTo(ids));
            Assert.That(MockBuilder.Build(pool, bp, 12), Is.Not.EqualTo(ids));
        }

        [Test]
        public void MockBuilderTopsUpWhenCategoryTooSmall()
        {
            var pool = Pool(30).Where(q => q.PracticeCategory != "documents" || q.Id.EndsWith("00")).ToList();
            var bp = new MockBlueprint(); bp.Counts["documents"] = 5; bp.Counts["alertness"] = 5;
            var ids = MockBuilder.Build(pool, bp, 1);
            Assert.That(ids.Count, Is.EqualTo(10));
            Assert.That(ids.Distinct().Count(), Is.EqualTo(10));
        }

        [Test]
        public void MockSeriesKeepsOverlapLow()
        {
            var pool = Pool(40); // 560 questions
            var bp = MockBlueprint.Default(pool);
            var series = MockBuilder.BuildSeries(pool, bp, 20, 100);
            Assert.That(series.Count, Is.EqualTo(20));
            Assert.That(series.All(s => s.Count == 50 && s.Distinct().Count() == 50));
            Assert.That(series.Select(s => string.Join(",", s.OrderBy(x => x))).Distinct().Count(), Is.EqualTo(20));
            for (int i = 0; i < 20; i++) for (int j = i + 1; j < 20; j++)
                Assert.That(series[i].Intersect(series[j]).Count(), Is.LessThanOrEqualTo(25), $"{i}/{j}");
        }
    }
}
