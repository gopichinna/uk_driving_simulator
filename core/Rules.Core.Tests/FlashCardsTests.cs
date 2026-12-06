using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class FlashCardsTests
    {
        private static FlashCardDeck Deck() => FlashCardDeck.FromJson("{\"cards\":[" + string.Join(",", Enumerable.Range(1, 12).Select(i => $"{{\"id\":\"c{i}\",\"ruleId\":\"GB.X\",\"front\":\"Q{i}\",\"back\":\"A{i}\",\"hcRule\":\"1\"}}")) + "]}");

        [Test]
        public void DueCardsComeFirstThenUnknownOnesAndKnownOnesAreSkipped()
        {
            var deck = Deck();
            var known = new HashSet<string> { "c1", "c2", "c3", "c4", "c5", "c6" };
            var session = deck.Session(new[] { "c2" }, known, 5, 1);
            Assert.That(session[0].Id, Is.EqualTo("c2"), "due first");
            Assert.That(session, Has.Count.EqualTo(5));
            Assert.That(session.Skip(1).All(c => !known.Contains(c.Id)), Is.True);
            Assert.That(session.Select(c => c.Id).Distinct().Count(), Is.EqualTo(5));
        }

        [Test]
        public void WhenEverythingIsKnownTheDeckStartsAgain()
        {
            var deck = Deck();
            var all = new HashSet<string>(deck.Cards.Select(c => c.Id));
            Assert.That(deck.Session(new string[0], all, 4, 2), Has.Count.EqualTo(4));
        }

        [Test]
        public void TheRealDeckLoadsAndEveryCardHasBothSides()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string path = System.IO.Path.Combine(dir!.FullName, "content", "countries", "gb", "strings", "en", "flashcards.json");
            if (!System.IO.File.Exists(path)) Assert.Ignore("no flash-cards in this branch");
            var deck = FlashCardDeck.FromJson(System.IO.File.ReadAllText(path));
            Assert.That(deck.Cards.Count, Is.GreaterThan(80));
            Assert.That(deck.Cards.All(c => c.Back.Length > 0), Is.True);
        }
    }
}
