using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class HazardScoringTests
    {
        private static readonly HazardWindow[] One = { new HazardWindow { Id = "h1", WindowStartS = 10, WindowEndS = 15 } };

        [TestCase(10.2, 5)]
        [TestCase(11.3, 4)]
        [TestCase(12.4, 3)]
        [TestCase(13.5, 2)]
        [TestCase(14.9, 1)]
        public void EarlierInTheWindowScoresMore(double tap, int points) =>
            Assert.That(HazardScoring.ScoreClip(One, new[] { tap })[0].Points, Is.EqualTo(points));

        [Test]
        public void TooEarlyTooLateOrNeverScoresNothing()
        {
            Assert.That(HazardScoring.ScoreClip(One, new[] { 8.0 })[0].Points, Is.EqualTo(0), "before it develops");
            var late = HazardScoring.ScoreClip(One, new[] { 16.0 })[0];
            Assert.That(late.Points, Is.EqualTo(0));
            Assert.That(late.Note, Does.Contain("late"));
            Assert.That(HazardScoring.ScoreClip(One, new double[0])[0].Note, Does.Contain("did not spot"));
        }

        [Test]
        public void TappingAllTheTimeOrInAPatternScoresNothing()
        {
            Assert.That(HazardScoring.ScoreClip(One, Enumerable.Range(0, 20).Select(i => i * 1.0 + 0.5).ToArray())[0].Points, Is.EqualTo(0), "a tap every second");
            Assert.That(HazardScoring.ScoreClip(One, new[] { 10.5, 10.9, 11.3 })[0].Points, Is.EqualTo(0), "three quick taps in a row");
            Assert.That(HazardScoring.ScoreClip(One, new[] { 10.5, 14.0 })[0].Points, Is.EqualTo(5), "a second, spaced tap does no harm: the first one counts");
        }

        [Test]
        public void TwoHazardsAreScoredSeparatelyAndThePassMarkIsAFraction()
        {
            var two = new[] { One[0], new HazardWindow { Id = "h2", WindowStartS = 30, WindowEndS = 35 } };
            var r = HazardScoring.ScoreClip(two, new[] { 10.1, 34.5 });
            Assert.That(r.Select(x => x.Points), Is.EqualTo(new[] { 5, 1 }));
            Assert.That(HazardScoring.Total(r), Is.EqualTo(6));
            Assert.That(HazardScoring.Passed(44, 75), Is.True);
            Assert.That(HazardScoring.Passed(43, 75), Is.False);
        }
    }
}
