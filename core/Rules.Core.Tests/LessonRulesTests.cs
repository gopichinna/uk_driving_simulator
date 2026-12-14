using System.Collections.Generic;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class LessonRulesTests
    {
        private static readonly LessonDef.ScenarioRef Ref = new LessonDef.ScenarioRef { Id = "s", MaxMinor = 3, MaxSerious = 0 };

        private static ScenarioResult R(bool completed, int minor = 0, int serious = 0, int dangerous = 0) =>
            new ScenarioResult { Completed = completed, Summary = new DriveSummary { Driving = minor, Serious = serious, Dangerous = dangerous } };

        [Test]
        public void OnlyACompletedPassedDriveCanContinue()
        {
            Assert.That(LessonRules.CanContinue(R(true), Ref), Is.True);
            Assert.That(LessonRules.CanContinue(R(true, minor: 3), Ref), Is.True);
            Assert.That(LessonRules.CanContinue(R(true, minor: 4), Ref), Is.False);
            Assert.That(LessonRules.CanContinue(R(true, serious: 1), Ref), Is.False);
            Assert.That(LessonRules.CanContinue(R(true, dangerous: 1), Ref), Is.False);
            Assert.That(LessonRules.CanContinue(R(false), Ref), Is.False, "ended early");
            Assert.That(LessonRules.CanContinue(R(true), null), Is.False);
        }

        [Test]
        public void StarLadder()
        {
            var lesson = new LessonDef { Id = "l" };
            lesson.Scenarios.Add(Ref); lesson.Scenarios.Add(Ref);
            int S(bool quiz, params ScenarioResult[] r) => Stars.For(lesson, r, quiz);
            Assert.That(S(true, R(true)), Is.EqualTo(0), "second drive missing");
            Assert.That(S(true, R(true), R(false)), Is.EqualTo(0));
            Assert.That(S(true, R(true), R(true, serious: 1)), Is.EqualTo(1));
            Assert.That(S(true, R(true), R(true, minor: 1)), Is.EqualTo(2));
            Assert.That(S(false, R(true), R(true)), Is.EqualTo(2));
            Assert.That(S(true, R(true), R(true)), Is.EqualTo(3));
            Assert.That(LessonRules.NextStarHint(lesson, new[] { R(true), R(true) }, true), Is.Empty);
            Assert.That(LessonRules.NextStarHint(lesson, new[] { R(true) }, true), Does.Contain("Finish every drive"));
        }

        [Test]
        public void NextLessonNeedsAStarOnTheOneBefore()
        {
            var a = new LessonDef { Id = "a", Stage = 0, Order = 0 };
            var b = new LessonDef { Id = "b", Stage = 0, Order = 1 };
            var c = new LessonDef { Id = "c", Stage = 0, Order = 2 };
            var all = new List<LessonDef> { a, b, c };
            var p = new LessonProgress();
            Assert.That(LessonRules.UnlockedInOrder(p, a, all, null), Is.True);
            Assert.That(LessonRules.UnlockedInOrder(p, b, all, null), Is.False);
            p.Record("a", 1);
            Assert.That(LessonRules.UnlockedInOrder(p, b, all, null), Is.True);
            Assert.That(LessonRules.UnlockedInOrder(p, c, all, null), Is.False);
            Assert.That(LessonRules.UnlockedInOrder(p, c, all, null, l => l.Id != "b"), Is.True, "unplayable lessons are skipped");
        }

        [Test]
        public void TheFirstLessonOfAStageNeedsTheLastLessonOfTheStageBefore()
        {
            LessonDef Mk(string id, int stage, int order) => new LessonDef { Id = id, Stage = stage, Order = order };
            var a = Mk("a", 0, 0); var b = Mk("b", 0, 1); var c = Mk("c", 1, 0);
            var all = new List<LessonDef> { a, b, c };
            var p = new LessonProgress();
            p.Record("a", 1);
            Assert.That(LessonRules.UnlockedInOrder(p, c, all, null), Is.False, "b has no star yet");
            p.Record("b", 1);
            Assert.That(LessonRules.UnlockedInOrder(p, c, all, null), Is.True);
        }

        [Test]
        public void Lesson0DrivesBothHaveARealFinishAndNeedMovement()
        {
            string root = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../.."));
            string dir = Directory.Exists(Path.Combine(root, "content")) ? Path.Combine(root, "content") : null!;
            if (dir == null) Assert.Ignore("content folder not found");
            foreach (var id in new[] { "s0_00_suburb_drive_point", "s0_00_suburb_stop_signal" })
            {
                var def = ScenarioDef.FromJson(File.ReadAllText(Path.Combine(dir, "scenarios/gb", id + ".json")));
                Assert.That(def.Events.Any(e => e.Type == "finish_after_s"), Is.True, id);
                var d = new ScenarioDirector(def);
                var still = new CarState { X = 10, Z = 10 };
                for (int i = 0; i < 60 * 50 && !d.Finished; i++) d.Step(0.02, null!, still);
                Assert.That(d.Finished && !d.Completed, Is.True, id + " standing still must not complete");
                var d2 = new ScenarioDirector(def);
                var car = new CarState { X = 10, Z = 10 };
                for (int i = 0; i < 60 * 50 && !d2.Finished; i++) { car.Z += 0.1; d2.Step(0.02, null!, car); }
                Assert.That(d2.Completed, Is.True, id + " driving completes");
            }
        }

        [Test]
        public void StageZeroOnlyJudgesTheListedRulesButDangerAlwaysCounts()
        {
            var sref = new LessonDef.ScenarioRef();
            sref.RulesJudged.Add("GB.SPD.OVER_LIMIT");
            var l0 = new LessonDef { Id = "x", Stage = 0 };
            var l1 = new LessonDef { Id = "y", Stage = 1 };
            var ev = new List<RuleEvent>
            {
                new RuleEvent("GB.POS.KEEP_LEFT", RuleOutcome.Violation, Severity.Serious, 1, "m", "s"),
                new RuleEvent("GB.SPD.OVER_LIMIT", RuleOutcome.Violation, Severity.Driving, 2, "m", "s"),
                new RuleEvent("GB.POS.KEEP_LEFT", RuleOutcome.Violation, Severity.Dangerous, 3, "m", "s"),
            };
            Assert.That(LessonRules.JudgedEvents(ev, l0, sref).Count, Is.EqualTo(2));
            Assert.That(LessonRules.JudgedEvents(ev, l1, sref).Count, Is.EqualTo(3), "later stages count everything");
        }
    }
}
