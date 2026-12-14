using System;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    /// <summary>Saved progress lives on the phone and can be cut short or damaged (full storage, app killed mid-write, an old version). Loading it must never crash or throw: it falls back to empty.</summary>
    public class SavedProgressRobustnessTests
    {
        private static readonly string[] Damaged =
        {
            null!, "", " ", "\n\n", ";;;", "=", "a=", "=b", "a=b=c", "|||||", "x|y|z", "{", "{\"a\":", "[[[[", "\u0000\u0000", "12345678901234567890", "-1", "a=99999999999999999999;b=-5;",
            "2026-01-01|1|notanumber|0|0|", "2026-01-01|1|5|0|0|a;b;;", new string('x', 100000), "a=1;b=2;c", "id:1:2:3", "::::",
        };

        private static void NoThrow(string name, Action<string> load)
        {
            foreach (var s in Damaged)
                Assert.DoesNotThrow(() => load(s), $"{name} threw on input: {(s ?? "null").Substring(0, Math.Min(20, (s ?? "null").Length))}");
        }

        [Test] public void Survives_LessonProgress() => NoThrow("LessonProgress", s => LessonProgress.Parse(s));
        [Test] public void Survives_SignMastery() => NoThrow("SignMastery", s => SignMastery.Parse(s));
        [Test] public void Survives_MockHistory() => NoThrow("MockTestHistory", s => MockTestHistory.Parse(s));
        [Test] public void Survives_QuestionReview() => NoThrow("QuestionReview", s => QuestionReview.Parse(s));
        [Test] public void Survives_CoachFade() => NoThrow("CoachFade", s => CoachFade.Parse(s));
        [Test] public void Survives_Counters() => NoThrow("CounterStore", s => CounterStore.Parse(s));
        [Test] public void Survives_ReviewSchedule() => NoThrow("ReviewSchedule", s => ReviewSchedule.Parse(s));

        [Test]
        public void EmptyAfterDamageIsUsable()
        {
            Assert.AreEqual(0, MockTestHistory.Parse("garbage").Entries.Count);
            Assert.DoesNotThrow(() => LessonProgress.Parse("garbage").Serialize());
        }

        [Test]
        public void RoundTripKeepsData()
        {
            var h = new MockTestHistory();
            var again = MockTestHistory.Parse(h.Serialize());
            Assert.AreEqual(h.Entries.Count, again.Entries.Count);
        }
    }
}
