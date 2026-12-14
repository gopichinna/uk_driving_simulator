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

        [Test]
        public void TheTapLimitIsTenForOneHazardAndTwelveForTwo()
        {
            Assert.That(HazardScoring.MaxTapsFor(1), Is.EqualTo(10));
            Assert.That(HazardScoring.MaxTapsFor(2), Is.EqualTo(12));
            Assert.That(HazardScoring.MaxPoints, Is.EqualTo(5));
            Assert.That(HazardScoring.PassFraction, Is.EqualTo(44.0 / 75.0));
            // Ten uneven, well spaced taps on a one-hazard clip are cautious, not spam; the early one inside the window scores.
            var ten = new[] { 2.0, 4.1, 5.0, 8.3, 10.4, 12.0, 15.9, 19.0, 21.7, 26.0 };
            Assert.That(HazardScoring.ScoreClip(One, ten)[0].Points, Is.EqualTo(5), "the 10.4 s tap is early in the window");
            Assert.That(HazardScoring.ScoreClip(One, ten.Append(30.3).ToArray())[0].Points, Is.EqualTo(0), "eleven is too many for one hazard");
        }

        [Test]
        public void SpamTapsScoreZero()
        {
            Assert.That(HazardScoring.ScoreClip(One, Enumerable.Range(0, 30).Select(i => i * 0.4).ToArray())[0].Points, Is.EqualTo(0));
            Assert.That(HazardScoring.ScoreClip(One, new[] { 10.2, 10.5, 10.9 })[0].Points, Is.EqualTo(0), "three taps inside 1 s");
        }

        [Test]
        public void ANormalEarlyTapAndAGenuineTapPairAreNotFlagged()
        {
            Assert.That(HazardScoring.ScoreClip(One, new[] { 10.4 })[0].Points, Is.EqualTo(5));
            // A tap, then a correction 0.8 s later: two taps never make a pattern, and three over 1.1 s is slower than the 1.0 s limit.
            Assert.That(HazardScoring.ScoreClip(One, new[] { 10.4, 11.2 })[0].Points, Is.EqualTo(5));
            Assert.That(HazardScoring.ScoreClip(One, new[] { 3.0, 10.4, 11.5 })[0].Points, Is.EqualTo(5));
        }

        [Test]
        public void RegularRhythmicTappingIsFlagged()
        {
            Assert.That(HazardScoring.IsRhythmic(new[] { 4.0, 8.0, 12.0, 16.0, 20.0 }), Is.True);
            Assert.That(HazardScoring.ScoreClip(One, new[] { 2.0, 6.0, 10.5, 14.5, 18.5, 22.5 })[0].Points, Is.EqualTo(0), "a tap about every 4 s, one of them inside the window");
            Assert.That(HazardScoring.IsRhythmic(new[] { 2.0, 6.0, 10.0, 14.0 }), Is.False, "four taps are not enough to call a rhythm");
            Assert.That(HazardScoring.IsRhythmic(new[] { 2.0, 3.5, 9.0, 11.0, 17.5 }), Is.False, "uneven gaps");
        }
    }
}
