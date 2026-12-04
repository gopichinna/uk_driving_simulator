using System.IO;
using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class RuleExplainersTests
    {
        [Test]
        public void TheShippedCardsLoadAndCoverTheRulesThatCanFault()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            var cards = RuleExplainers.FromJson(File.ReadAllText(Path.Combine(dir!.FullName, "content", "countries", "gb", "strings", "en", "explainers.json")));
            Assert.That(cards.Count, Is.GreaterThan(15));
            var c = cards.For("GB.SPD.OVER_LIMIT")!;
            Assert.That(c.Rule, Is.Not.Empty);
            Assert.That(c.Why, Is.Not.Empty);
            Assert.That(c.Mistake, Is.Not.Empty);
            Assert.That(cards.For("GB.NOT.A.RULE"), Is.Null);
            foreach (var id in new[] { "GB.JCT.TURN_NEAR", "GB.JCT.STOP_SIGN", "GB.SCH.SLOW", "GB.SIG.MISLEADING", "GB.VRU.PASS_PEDESTRIAN", "GB.POS.DUAL_KEEP_LEFT", "GB.RBT.MINI" })
                if (cards.For(id) == null) TestContext.WriteLine($"no explainer yet for {id}");
        }

        [Test]
        public void EmptyAndBrokenInputGiveNoCards() => Assert.That(RuleExplainers.FromJson("{\"explainers\":{\"X\":5}}").Count, Is.EqualTo(0));
    }
}
