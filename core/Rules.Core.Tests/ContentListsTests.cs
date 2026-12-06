using System.IO;
using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class ContentListsTests
    {
        private static string Strings(string file)
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return File.ReadAllText(Path.Combine(dir!.FullName, "content", "countries", "gb", "strings", "en", file));
        }

        [Test]
        public void TheShippedTopicsLoadAndGroupTheRuleCards()
        {
            var topics = RuleTopics.FromJson(Strings("rule_topics.json"));
            var cards = RuleExplainers.FromJson(Strings("explainers.json"));
            Assert.That(topics.Topics.Count, Is.InRange(6, 14));
            Assert.That(topics.Topics.All(t => t.Title.Length > 0 && t.RuleIds.Count > 0), Is.True);
            foreach (var id in cards.Ids()) Assert.That(topics.Of(id), Is.Not.Null, $"{id} has a card but no topic");
        }

        [Test]
        public void CardsCarryTheirTipAndSeverityNotes()
        {
            var c = RuleExplainers.FromJson(Strings("explainers.json")).For("GB.SPD.OVER_LIMIT")!;
            Assert.That(c.Tip, Is.Not.Empty);
            Assert.That(c.MinorNote, Is.Not.Empty);
            Assert.That(c.SeriousNote, Is.Not.Empty);
        }

        [Test]
        public void LessonsCarryDifficultyMinutesAndSummary()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            var lesson = LessonDef.FromJson(File.ReadAllText(Path.Combine(dir!.FullName, "content", "lessons", "gb", "04-give-way-tjunctions.json")));
            Assert.That(lesson.Difficulty, Is.InRange(1, 3));
            Assert.That(lesson.EstimatedMinutes, Is.GreaterThan(0));
            Assert.That(lesson.Summary, Is.Not.Empty);
        }

        [Test]
        public void TheHelpPagesLoad()
        {
            var h = HelpPages.FromJson(Strings("help.json"));
            Assert.That(h.Pages.Count, Is.GreaterThanOrEqualTo(5));
            Assert.That(h.Pages.All(p => p.Title.Length > 0 && p.Body.Length > 0), Is.True);
        }

        [Test]
        public void BrokenInputGivesEmptyLists()
        {
            Assert.That(RuleTopics.FromJson("{\"topics\":[5]}").Topics, Is.Empty);
            Assert.That(HelpPages.FromJson("{\"pages\":\"no\"}").Pages, Is.Empty);
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class VehicleSafetyQuestionsTests
    {
        [Test]
        public void TheRealQuestionsLoadWithBothKindsAndPickIsRepeatable()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            var q = VehicleSafetyQuestions.FromJson(System.IO.File.ReadAllText(System.IO.Path.Combine(dir!.FullName, "content", "virtual_test", "show_me_tell_me.json")));
            Assert.That(q.Questions.Count, Is.GreaterThanOrEqualTo(15));
            Assert.That(q.Pick(true, 3)!.IsTellMe, Is.True);
            Assert.That(q.Pick(false, 3)!.IsShowMe, Is.True);
            Assert.That(q.Pick(true, 5)!.Id, Is.EqualTo(q.Pick(true, 5)!.Id));
            foreach (var x in q.Questions) { Assert.That(x.Explanation, Is.Not.Empty, x.Id); Assert.That(x.HowToShow, Is.Not.Empty, x.Id); }
            Assert.That(VehicleSafetyQuestions.FromJson("{}").Pick(true, 1), Is.Null);
        }
    }
}
