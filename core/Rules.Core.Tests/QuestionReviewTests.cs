using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class QuestionReviewTests
    {
        [Test]
        public void AWrongAnswerComesBackTomorrowAndRightOnesMoveItUpTheLadderUntilLearned()
        {
            var r = new QuestionReview();
            r.Record("q1", true, 0);                    // right and not on the list: nothing to review
            Assert.That(r.Count, Is.EqualTo(0));
            r.Record("q1", false, 0);
            Assert.That(r.Due(0), Is.Empty);
            Assert.That(r.Due(1), Is.EqualTo(new[] { "q1" }));
            int day = 1;
            foreach (int gap in new[] { 3, 7, 14, 30 }) { r.Record("q1", true, day); Assert.That(r.Due(day), Is.Empty); day += gap; Assert.That(r.Due(day), Is.EqualTo(new[] { "q1" }), $"back after {gap} days"); }
            r.Record("q1", true, day);
            Assert.That(r.Count, Is.EqualTo(0), "right at the top of the ladder: learned");
        }

        [Test]
        public void WrongAgainStartsOverAndTheSameDayDoesNotClimbTwice()
        {
            var r = new QuestionReview();
            r.Record("q1", false, 0);
            r.Record("q1", true, 1);                    // stage 1, due day 4
            r.Record("q1", true, 1);                    // answered again the same day: no further climb
            Assert.That(r.Due(3), Is.Empty);
            Assert.That(r.Due(4), Is.EqualTo(new[] { "q1" }));
            r.Record("q1", false, 4);
            Assert.That(r.Due(5), Is.EqualTo(new[] { "q1" }), "back to tomorrow");
        }

        [Test]
        public void SavesAndLoadsAndIgnoresBadText()
        {
            var r = new QuestionReview();
            r.Record("a", false, 0); r.Record("sq_GB.SIGN.X_m", false, 2);
            var back = QuestionReview.Parse(r.Serialize());
            Assert.That(back.Count, Is.EqualTo(2));
            Assert.That(back.Due(10), Is.EqualTo(new[] { "a", "sq_GB.SIGN.X_m" }));
            Assert.That(QuestionReview.Parse("garbage;;|1|2;x|y|z").Count, Is.EqualTo(0));
            Assert.That(back.Due(10, max: 1), Has.Count.EqualTo(1));
        }
    }
}
