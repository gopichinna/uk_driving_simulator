using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class CoachFadeTests
    {
        private static void Approach(CoachFade f, double t, params RuleEvent[] faults)
        {
            f.OnPrompt("coach.junction", new[] { "GB.JCT.GIVE_WAY" }, t);
            foreach (var e in faults) f.OnEvent(e);
            f.Update(t + 11);
        }

        private static RuleEvent Fault(Severity s) => new RuleEvent("GB.JCT.GIVE_WAY", RuleOutcome.Violation, s, 0, "x", "s");

        [Test]
        public void ThreeCleanApproachesStepAPromptDownToLight()
        {
            var f = new CoachFade();
            Approach(f, 0); Approach(f, 20);
            Assert.That(f.LevelOf("coach.junction"), Is.EqualTo(CoachLevel.Full));
            Approach(f, 40);
            Assert.That(f.LevelOf("coach.junction"), Is.EqualTo(CoachLevel.Light));
            Assert.That(f.LevelOf("coach.roundabout"), Is.EqualTo(CoachLevel.Full), "other prompts are not affected");
        }

        [Test]
        public void ASeriousFaultOrTwoMinorOnesStepItBackUp()
        {
            var f = new CoachFade();
            for (int i = 0; i < 3; i++) Approach(f, i * 20);
            Assert.That(f.LevelOf("coach.junction"), Is.EqualTo(CoachLevel.Light));
            Approach(f, 100, Fault(Severity.Serious));
            Assert.That(f.LevelOf("coach.junction"), Is.EqualTo(CoachLevel.Full));
            Assert.That(f.StreakOf("coach.junction"), Is.EqualTo(0));

            var g = new CoachFade();
            for (int i = 0; i < 3; i++) Approach(g, i * 20);
            Approach(g, 100, Fault(Severity.Driving));          // one minor: streak broken, level kept
            Assert.That(g.LevelOf("coach.junction"), Is.EqualTo(CoachLevel.Light));
            Approach(g, 130, Fault(Severity.Driving));          // second minor within three approaches: back up
            Assert.That(g.LevelOf("coach.junction"), Is.EqualTo(CoachLevel.Full));
        }

        [Test]
        public void ASavedStateIsRestored()
        {
            var f = new CoachFade();
            for (int i = 0; i < 3; i++) Approach(f, i * 20);
            var back = CoachFade.Parse(f.Serialize());
            Assert.That(back.LevelOf("coach.junction"), Is.EqualTo(CoachLevel.Light));
            Assert.That(CoachFade.Parse("junk;;a|b|c").LevelOf("x"), Is.EqualTo(CoachLevel.Full));
        }
    }
}
