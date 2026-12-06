using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class HighwayCodeTests
    {
        private static string Gb()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return System.IO.Path.Combine(dir!.FullName, "content", "countries", "gb");
        }

        [Test]
        public void TheRealCatalogueHasEveryRuleWithTitleSummaryAndALink()
        {
            string path = System.IO.Path.Combine(Gb(), "hc_rules.json");
            if (!System.IO.File.Exists(path)) Assert.Ignore("no Highway Code catalogue in this branch");
            var cat = HighwayCodeCatalogue.FromJson(System.IO.File.ReadAllText(path));
            Assert.That(cat.Rules.Count, Is.EqualTo(307));
            Assert.That(cat.Rules.Select(r => r.Number).Distinct().Count(), Is.EqualTo(307));
            Assert.That(cat.Rules.All(r => r.Title.Length > 0 && r.Summary.Length > 0 && r.Url.StartsWith("https://www.gov.uk/")), Is.True);
            Assert.That(cat.Sections.Count(), Is.EqualTo(14));
            Assert.That(cat.Find(103)!.ForceLabel, Is.Not.Empty);
            Assert.That(cat.Search("rule 126"), Has.Count.EqualTo(1));
            Assert.That(cat.Search("126")[0].Number, Is.EqualTo(126));
            Assert.That(cat.Search("roundabout").Count, Is.GreaterThan(3));
            Assert.That(cat.Search("zzzzqq"), Is.Empty);
            Assert.That(cat.InSection(cat.Sections.First()).Select(r => r.Number), Is.Ordered);
        }

        [Test]
        public void KnowledgeCardsLoadAndNameTheirRuleNumbers()
        {
            string path = System.IO.Path.Combine(Gb(), "strings", "en", "knowledge_cards.json");
            if (!System.IO.File.Exists(path)) Assert.Ignore("no knowledge cards in this branch");
            var cards = KnowledgeCard.ListFromJson(System.IO.File.ReadAllText(path));
            Assert.That(cards.Count, Is.GreaterThanOrEqualTo(30));
            Assert.That(cards.All(c => c.Rule.Length > 0 && c.Why.Length > 0), Is.True);
            Assert.That(new KnowledgeCard { HighwayCode = "Rules 97, 98 and 100" }.Numbers(), Is.EqualTo(new[] { 97, 98, 100 }));
            Assert.That(cards.Count(c => c.Numbers().Count > 0), Is.GreaterThan(cards.Count / 2));
        }
    }
}
