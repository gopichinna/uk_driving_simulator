using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class SignCatalogueTests
    {
        private const string Signs = @"{""signs"":[
          {""id"":""stop"",""name"":""Stop"",""category"":""Orders"",""meaning"":""Stop and give way."",""image"":""stop.png"",""hcRule"":""Rule 107"",""confusedWith"":[""giveway""]},
          {""id"":""giveway"",""name"":""Give way"",""category"":""Orders"",""meaning"":""Give way to traffic on the major road."",""image"":""giveway.png""},
          {""id"":""noentry"",""name"":""No entry"",""category"":""Orders"",""meaning"":""No vehicles may enter."",""image"":""noentry.png""},
          {""id"":""humps"",""name"":""Road humps"",""category"":""Warning"",""meaning"":""Humps in the road."",""image"":""humps.png""},
          {""id"":""bend"",""name"":""Bend to left"",""category"":""Warning"",""meaning"":""A bend to the left."",""image"":""bend.png""}]}";
        private const string Groups = @"{""groups"":[{""id"":""g1"",""title"":""Stop or give way"",""summary"":""s"",""difficulty"":1,""signIds"":[""stop"",""giveway"",""missing""]}]}";

        [Test]
        public void LoadsSignsGroupsAndSearches()
        {
            var cat = SignCatalogue.FromJson(Signs, Groups);
            Assert.That(cat.Signs, Has.Count.EqualTo(5));
            Assert.That(cat.Categories, Is.EquivalentTo(new[] { "Orders", "Warning" }));
            Assert.That(cat.InGroup(cat.Groups[0]).Select(s => s.Id), Is.EqualTo(new[] { "stop", "giveway" }), "an unknown id in a group is skipped");
            Assert.That(cat.Search("hump").Single().Id, Is.EqualTo("humps"));
            Assert.That(cat.Search("ORDERS"), Has.Count.EqualTo(3));
            Assert.That(SignCatalogue.FromJson("{}").Signs, Is.Empty);
        }

        [Test]
        public void TheQuizHasPictureAndMeaningQuestionsWithTheLookAlikeAsADistractor()
        {
            var cat = SignCatalogue.FromJson(Signs, Groups);
            var quiz = cat.MakeQuiz(cat.Signs, 5, 3);
            Assert.That(quiz.Questions, Has.Count.EqualTo(5));
            Assert.That(quiz.Questions.Any(q => q.Image.Length > 0 && q.OptionImages.Count == 0), Is.True, "picture to meaning");
            Assert.That(quiz.Questions.Any(q => q.Image.Length == 0 && q.OptionImages.Count == 4), Is.True, "meaning to picture");
            foreach (var q in quiz.Questions)
            {
                Assert.That(q.Options, Has.Count.EqualTo(4));
                Assert.That(q.Options.Distinct().Count(), Is.EqualTo(4));
                Assert.That(q.AnswerIndex, Is.InRange(0, 3));
            }
            var stopQ = quiz.Questions.First(q => q.Id.StartsWith("sq_stop_"));
            Assert.That(stopQ.Options, Does.Contain("Give way"), "the look-alike is offered as a wrong answer");
            Assert.That(cat.MakeQuiz(cat.Signs, 5, 3).Questions.Select(q => q.Id), Is.EqualTo(quiz.Questions.Select(q => q.Id)), "same seed, same quiz");
        }

        [Test]
        public void QuizNeverOffersTwoSignsThatLookTheSame()
        {
            var cat = SignCatalogue.FromJson(Signs, Groups);
            // Make "giveway" and "noentry" share one picture (as some real signs do): they must never be in the same question.
            cat.Find("giveway")!.ImageKey = "same"; cat.Find("noentry")!.ImageKey = "same";
            for (int seed = 0; seed < 40; seed++)
            {
                var quiz = cat.MakeQuiz(cat.Signs, 5, seed);
                foreach (var q in quiz.Questions)
                {
                    var shown = q.OptionImages.Count > 0 ? q.OptionImages.Select(i => cat.Signs.First(sg => sg.Image == i).LookKey).ToList() : q.Options.Select(o => cat.Signs.First(sg => sg.Name == o).LookKey).ToList();
                    Assert.AreEqual(shown.Count, shown.Distinct().Count(), $"seed {seed}: identical-looking options in one question");
                }
            }
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class SignCatalogueContentTests
    {
        private static string Gb()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return System.IO.Path.Combine(dir!.FullName, "content", "countries", "gb");
        }

        [Test]
        public void TheRealCatalogueLoadsEverySignHasAPictureAndTheGroupsCoverThem()
        {
            string gb = Gb();
            if (!System.IO.File.Exists(System.IO.Path.Combine(gb, "signs.json"))) Assert.Ignore("the sign catalogue is not in this branch yet");
            var cat = SignCatalogue.FromJson(System.IO.File.ReadAllText(System.IO.Path.Combine(gb, "signs.json")), System.IO.File.ReadAllText(System.IO.Path.Combine(gb, "sign_groups.json")));
            Assert.That(cat.Signs.Count, Is.GreaterThan(250));
            Assert.That(cat.Groups.Count, Is.GreaterThan(20));
            foreach (var s in cat.Signs)
            {
                Assert.That(s.Name, Is.Not.Empty, s.Id); Assert.That(s.Meaning, Is.Not.Empty, s.Id);
                Assert.That(System.IO.File.Exists(System.IO.Path.Combine(gb, "signs", s.Image)), Is.True, $"{s.Id}: picture {s.Image}");
            }
            foreach (var g in cat.Groups)
            {
                Assert.That(g.SignIds.Count, Is.GreaterThanOrEqualTo(3), $"group {g.Id} has no signs (wrong key in the file?)");
                Assert.That(cat.InGroup(g).Count, Is.EqualTo(g.SignIds.Count), $"group {g.Id} has unknown sign ids");
            }
            Assert.That(cat.Groups.Sum(g => g.SignIds.Count), Is.GreaterThan(250));
            // Fields the screens show: a vacuous check here once hid a wrong key.
            Assert.That(cat.Signs.Count(s => s.WhatToDo.Length > 0), Is.GreaterThan(cat.Signs.Count * 0.9), "what to do");
            Assert.That(cat.Signs.Count(s => s.HighwayCode.Length > 0), Is.GreaterThan(cat.Signs.Count * 0.9), "Highway Code rule");
            Assert.That(cat.Signs.Count(s => s.ConfusedWith.Count > 0), Is.GreaterThan(cat.Signs.Count * 0.5), "look-alikes");
            Assert.That(cat.Signs.Count(s => s.Category.Length > 0 && s.Meaning.Length > 0), Is.EqualTo(cat.Signs.Count));
            var quiz = cat.MakeQuiz(cat.Signs, 10, 1);
            Assert.That(quiz.Questions.Count, Is.EqualTo(10));
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class SignDriveTests
    {
        [Test]
        public void TheRealSignDrivesLoadAndTheirSignsAreInTheCatalogue()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string gb = System.IO.Path.Combine(dir!.FullName, "content", "countries", "gb");
            if (!System.IO.File.Exists(System.IO.Path.Combine(gb, "sign_drives.json"))) Assert.Ignore("no sign drives in this branch");
            var drives = SignDrive.ListFromJson(System.IO.File.ReadAllText(System.IO.Path.Combine(gb, "sign_drives.json")));
            var cat = SignCatalogue.FromJson(System.IO.File.ReadAllText(System.IO.Path.Combine(gb, "signs.json")));
            Assert.That(drives.Count, Is.GreaterThanOrEqualTo(12));
            foreach (var d in drives)
            {
                Assert.That(d.Links.Count, Is.GreaterThanOrEqualTo(2), d.Id);   // a motorway drive is a few long links
                Assert.That(d.SignsMet.Count, Is.GreaterThan(1), d.Id);
                foreach (var id in d.DistinctSignIds()) Assert.That(cat.Find(id), Is.Not.Null, $"{d.Id}: {id}");
            }
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class WhoGoesFirstTests
    {
        [Test]
        public void ShufflingKeepsTheRightAnswerWithItsText()
        {
            var p = new WgfPuzzle { Id = "x", Options = { "A", "B", "C" }, AnswerIndex = 1 };
            for (int seed = 0; seed < 20; seed++)
            {
                var s = p.Shuffled(new System.Random(seed));
                Assert.That(s.Options[s.AnswerIndex], Is.EqualTo("B"));
                Assert.That(s.Options.Count, Is.EqualTo(3));
            }
        }

        [Test]
        public void ParkedVehiclesAreOptionalAndTolerant()
        {
            string json = "{\"puzzles\":[{\"id\":\"a\",\"layout\":\"narrow_road_parked_cars\",\"options\":[\"x\",\"y\"],\"parked\":[{\"side\":\"right\",\"kind\":\"van\",\"along\":0.4},{\"kind\":\"boat\",\"along\":9}]},{\"id\":\"b\",\"options\":[\"x\",\"y\"]}]}";
            var list = WgfPuzzle.ListFromJson(json);
            Assert.That(list.Count, Is.EqualTo(2));
            Assert.That(list[0].Parked.Count, Is.EqualTo(2));
            Assert.That(list[0].Parked[0].Side, Is.EqualTo("right"));
            Assert.That(list[0].Parked[0].Kind, Is.EqualTo("van"));
            Assert.That(list[0].Parked[0].Along, Is.EqualTo(0.4).Within(1e-9));
            Assert.That(list[0].Parked[1].Kind, Is.EqualTo("car"));
            Assert.That(list[0].Parked[1].Along, Is.EqualTo(1.0));
            Assert.That(list[1].Parked, Is.Empty);
            Assert.That(list[0].Shuffled(new System.Random(1)).Parked.Count, Is.EqualTo(2));
        }

        [Test]
        public void TheRealPuzzlesAreWellFormed()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string f = System.IO.Path.Combine(dir!.FullName, "content", "puzzles", "who_goes_first.json");
            if (!System.IO.File.Exists(f)) Assert.Ignore("no puzzles in this branch");
            var list = WgfPuzzle.ListFromJson(System.IO.File.ReadAllText(f));
            Assert.That(list.Count, Is.GreaterThanOrEqualTo(20));
            foreach (var p in list)
            {
                Assert.That(p.AnswerIndex, Is.InRange(0, p.Options.Count - 1), p.Id);
                Assert.That(p.Actors.Count, Is.GreaterThanOrEqualTo(2), p.Id);
                Assert.That(p.Reason, Is.Not.Empty, p.Id);
                Assert.That(p.Layout, Is.AnyOf("crossroads", "t_junction", "roundabout", "mini_roundabout", "narrow_road_parked_cars", "zebra", "side_road", "lights_out_of_order"), p.Id);
            }
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class SignMasteryTests
    {
        [Test]
        public void StatesFollowTheSpec()
        {
            var m = new SignMastery();
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.NotSeen));
            m.Seen("a");
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.Learning));
            m.Answer("a", true, 1); m.Answer("a", true, 1);                      // two right on one day: still learning
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.Learning));
            m.Answer("a", true, 2);
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.Learning));        // two days
            m.Answer("a", true, 5);
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.Known));           // three separate days
            m.Answer("a", false, 6);                                             // a mistake: back to learning
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.Learning));
            m.Answer("a", true, 7);
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.Learning));        // one new day is not enough
            m.Answer("a", true, 8);
            Assert.That(m.State("a"), Is.EqualTo(MasteryState.Known));           // two new days
        }

        [Test]
        public void AWrongAnswerBeforeKnownDelaysItAndSavingKeepsEverything()
        {
            var m = new SignMastery();
            m.Answer("b", true, 1); m.Answer("b", false, 2); m.Answer("b", true, 3); m.Answer("b", true, 4);
            Assert.That(m.State("b"), Is.EqualTo(MasteryState.Learning), "a wrong answer in the last 5 tries");
            var back = SignMastery.Parse(m.Serialize());
            Assert.That(back.State("b"), Is.EqualTo(MasteryState.Learning));
            m.Answer("b", true, 5); m.Answer("b", true, 6); m.Answer("b", true, 7);
            Assert.That(SignMastery.Parse(m.Serialize()).State("b"), Is.EqualTo(MasteryState.Known));
        }

        [Test]
        public void FindsTheSignOfAQuizQuestion()
        {
            Assert.That(SignMastery.SignOfQuestion("sq_GB.SIGN.STOP_m"), Is.EqualTo("GB.SIGN.STOP"));
            Assert.That(SignMastery.SignOfQuestion("m14_vuln_01"), Is.Null);
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class DailyPlanTests
    {
        private static PlanState State(int budget, int due = 0) => new PlanState
        {
            BudgetMinutes = budget, DueReviews = due, SignOrder = new List<string> { "s1", "s2", "s3", "s4", "s5", "s6", "s7", "s8", "s9", "s10" },
            NextLessonId = "gb-s0-00", NextLessonTitle = "Try the controls",
            Clips = { ("c1", "Clip 1", 4, 5), ("c2", "Clip 2", 1, 5), ("c3", "Clip 3", -1, 5) },
        };

        [Test]
        public void ZeroStateFiveMinutePlanIsSignsAndFlashCards()
        {
            var p = DailyPlan.Build(State(5));
            Assert.That(p.Select(i => i.Kind), Is.EqualTo(new[] { PlanKind.NewSigns, PlanKind.FlashCards }));
            Assert.That(p[0].Count, Is.EqualTo(5));
        }

        [Test]
        public void DueReviewsComeFirstAndAreCappedByTheBudget()
        {
            var five = DailyPlan.Build(State(5, 7)); var fifteen = DailyPlan.Build(State(15, 7));
            Assert.That(five[0].Kind, Is.EqualTo(PlanKind.TheoryReview)); Assert.That(five[0].Count, Is.EqualTo(5));
            Assert.That(fifteen[0].Kind, Is.EqualTo(PlanKind.TheoryReview)); Assert.That(fifteen[0].Count, Is.EqualTo(7));
        }

        [Test]
        public void AFaultPicksItsLessonAndKnownSignsAreSkipped()
        {
            var s = State(15); s.FaultLessonId = "gb-s2-roundabouts"; s.FaultLessonTitle = "Roundabouts"; s.FaultWhy = "You did not give way on a roundabout."; s.SignState = id => id == "s1" || id == "s2" ? MasteryState.Known : MasteryState.NotSeen;
            var p = DailyPlan.Build(s);
            Assert.That(p.First(i => i.Kind == PlanKind.Lesson).RefId, Is.EqualTo("gb-s2-roundabouts"));
            Assert.That(p.First(i => i.Kind == PlanKind.NewSigns).RefId.Split(',')[0], Is.EqualTo("s3"));
            Assert.That(p.First(i => i.Kind == PlanKind.NewSigns).Count, Is.EqualTo(8));
        }

        [Test]
        public void ThirtyMinutesAddsAHazardClipTheWeakestOneAndAMiniMock_AndTheSameStateGivesTheSamePlan()
        {
            var a = DailyPlan.Build(State(30)); var b = DailyPlan.Build(State(30));
            Assert.That(a.First(i => i.Kind == PlanKind.HazardClip).RefId, Is.EqualTo("c3"), "never tried counts lowest");
            Assert.That(a.Last().Kind, Is.EqualTo(PlanKind.MiniMock));
            Assert.That(a.Select(i => i.Kind + i.RefId + i.Count), Is.EqualTo(b.Select(i => i.Kind + i.RefId + i.Count)));
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class ProgressSummaryTests
    {
        [Test]
        public void TheSummaryHasEverySectionAndNoPersonalDetails()
        {
            var text = ProgressSummary.Build(new ProgressData { Date = "6 Dec 2026", LessonsDone = 12, LessonsTotal = 53, ThreeStarLessons = 4, StageUnlocked = 2, SignsKnown = 20, SignsLearning = 15, SignsTotal = 307, TheorySets = 20, TheorySetsTried = 3, TheorySetsPassed = 1, DueReviews = 7, HazardClipsTried = 2, BestHazardPoints = 4, HazardPointsPossible = 5, WeakRules = { "Give way at roundabouts: 3 faults" } });
            foreach (var part in new[] { "Driving lessons", "Rules to work on", "Signs and markings", "Theory and hazard awareness", "12 of 53", "20 of 307", "1 of 20", "best single clip: 4 of 5", "Give way at roundabouts", "Nothing was sent" }) Assert.That(text, Does.Contain(part), part);
            Assert.That(text, Does.Not.Contain("@"));
        }

        [Test]
        public void NothingTriedYetStillReadsWell()
        {
            var text = ProgressSummary.Build(new ProgressData { Date = "d", LessonsTotal = 53, SignsTotal = 307, TheorySets = 20 });
            Assert.That(text, Does.Contain("Nothing flagged right now.")); Assert.That(text, Does.Contain("none tried yet"));
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class MockTestHistoryTests
    {
        [Test]
        public void KeepsTheLastTenAndSurvivesSaving()
        {
            var h = new MockTestHistory();
            for (int i = 0; i < 12; i++) h.Add(new MockTestHistory.Entry { Date = $"d{i}", Passed = i % 2 == 0, Driving = i, Serious = 0, Dangerous = i == 11 ? 1 : 0, Categories = { "Use of speed", "Junctions: turning right" } });
            Assert.That(h.Entries.Count, Is.EqualTo(10));
            var back = MockTestHistory.Parse(h.Serialize());
            Assert.That(back.Entries.Count, Is.EqualTo(10));
            var latest = back.Latest(3);
            Assert.That(latest.Select(e => e.Date), Is.EqualTo(new[] { "d11", "d10", "d9" }));
            Assert.That(latest[0].Dangerous, Is.EqualTo(1)); Assert.That(latest[1].Passed, Is.True); Assert.That(latest[0].Categories.Count, Is.EqualTo(2));
        }

        [Test]
        public void TheSummaryListsTheLastTests()
        {
            var d = new ProgressData { Date = "d" };
            d.MockTests.Add(new MockTestHistory.Entry { Date = "6 Dec", Passed = false, Driving = 17, Serious = 1, Categories = { "Use of speed" } });
            var text = ProgressSummary.Build(d);
            Assert.That(text, Does.Contain("6 Dec: Not yet, 17 driving faults (15 allowed), 1 serious")); Assert.That(text, Does.Contain("Marked: Use of speed"));
            Assert.That(ProgressSummary.Build(new ProgressData()), Does.Contain("None taken yet."));
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class DashControlsTests
    {
        [Test]
        public void ShowMeQuestionsMapToControls()
        {
            Assert.That(DashControls.ForShowMeQuestion("smtm_13_show_wash_wipe"), Is.EqualTo(DashControl.WashWipe));
            Assert.That(DashControls.ForShowMeQuestion("smtm_14_show_dipped_headlights"), Is.EqualTo(DashControl.DippedHeadlights));
            Assert.That(DashControls.ForShowMeQuestion("smtm_01_tell_me_brakes"), Is.Null);
        }

        [Test]
        public void DippedAndMainBeamAreOneLeverAndSwitchesToggle()
        {
            var p = new DashPanel();
            p.Press(DashControl.DippedHeadlights); Assert.That(p.IsOn(DashControl.DippedHeadlights), Is.True);
            p.Press(DashControl.MainBeam); Assert.That(p.IsOn(DashControl.MainBeam), Is.True); Assert.That(p.IsOn(DashControl.DippedHeadlights), Is.False);
            p.Press(DashControl.MainBeam); Assert.That(p.IsOn(DashControl.MainBeam), Is.False);
            p.Press(DashControl.Horn); Assert.That(p.IsOn(DashControl.Horn), Is.False, "a horn does not stay on");
        }

        [Test]
        public void ShowMeIsPassedByTheRightControlInTimeAndMissedOtherwise()
        {
            var ok = new ShowMeCheck(DashControl.RearDemister, "q", 100);
            ok.Press(DashControl.Horn, 102); Assert.That(ok.Active, Is.True); Assert.That(ok.WrongPressed, Is.EqualTo(DashControl.Horn));
            ok.Press(DashControl.RearDemister, 105); Assert.That(ok.Outcome, Is.EqualTo(ShowMeCheck.Result.Passed));
            var late = new ShowMeCheck(DashControl.Horn, "q", 100);
            late.Update(100 + ShowMeCheck.WindowS + 0.5); Assert.That(late.Outcome, Is.EqualTo(ShowMeCheck.Result.Missed));
            late.Press(DashControl.Horn, 120); Assert.That(late.Outcome, Is.EqualTo(ShowMeCheck.Result.Missed), "pressing after the time is up does not undo it");
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class AchievementsTests
    {
        [Test]
        public void UnlocksWhenTheCounterReachesTheMinimumAndOnlyOnce()
        {
            var set = AchievementSet.FromJson("{\"achievements\":[{\"id\":\"a\",\"name\":\"A\",\"icon\":\"x/a.png\",\"criteria\":{\"counter\":\"signs\",\"min\":2}},{\"id\":\"b\",\"name\":\"B\",\"criteria\":{\"counter\":\"signs\",\"min\":3}}]}");
            var c = new CounterStore();
            c.Bump("signs"); Assert.That(set.Check(c), Is.Empty);
            c.Bump("signs"); Assert.That(set.Check(c).Select(a => a.Id), Is.EqualTo(new[] { "a" }));
            Assert.That(set.Check(c), Is.Empty, "not twice");
            c.Bump("signs"); Assert.That(set.Check(c).Select(a => a.Id), Is.EqualTo(new[] { "b" }));
            var back = new AchievementSet { All = set.All }; back.Restore(set.Serialize());
            Assert.That(back.IsUnlocked("a") && back.IsUnlocked("b"), Is.True);
        }

        [Test]
        public void SetsCountDifferentThingsAndSurviveSaving()
        {
            var c = new CounterStore();
            Assert.That(c.AddToSet("seen", "x"), Is.True); Assert.That(c.AddToSet("seen", "x"), Is.False); c.AddToSet("seen", "y");
            c.SetMax("best", 40); c.SetMax("best", 30);
            var back = CounterStore.Parse(c.Serialize());
            Assert.That(back.Get("seen"), Is.EqualTo(2)); Assert.That(back.Get("best"), Is.EqualTo(40));
        }

        [Test]
        public void TheRealAchievementsLoadAndEveryIconExists()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string f = System.IO.Path.Combine(dir!.FullName, "content", "progress", "achievements.json");
            if (!System.IO.File.Exists(f)) Assert.Ignore("no achievements in this branch");
            var set = AchievementSet.FromJson(System.IO.File.ReadAllText(f));
            Assert.That(set.All.Count, Is.EqualTo(30));
            foreach (var a in set.All) Assert.That(System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "content", "ui", "icons", "achievements", a.IconName + ".png")), Is.True, a.Id);
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class EntitlementsTests
    {
        [Test]
        public void FreeLearnerGetsTheFirstThingsAndNothingElse()
        {
            var e = new Entitlements();
            Assert.That(e.CanPlayLesson(true), Is.True); Assert.That(e.CanPlayLesson(false), Is.False);
            Assert.That(e.CanTakeTheorySet(3), Is.True); Assert.That(e.CanTakeTheorySet(4), Is.False);
            Assert.That(e.CanPlayHazardClip(2), Is.True); Assert.That(e.CanPlayHazardClip(3), Is.False);
            Assert.That(e.CanTakeHazardTest, Is.False); Assert.That(e.CanTakeMockDrivingTest, Is.False);
        }

        [Test]
        public void PurchaseOrTheBetaSwitchOpensEverything()
        {
            foreach (var e in new[] { new Entitlements { Purchased = true }, new Entitlements { BetaUnlockAll = true } })
            {
                Assert.That(e.CanPlayLesson(false), Is.True); Assert.That(e.CanTakeTheorySet(20), Is.True); Assert.That(e.CanPlayHazardClip(39), Is.True);
                Assert.That(e.CanTakeHazardTest, Is.True); Assert.That(e.CanTakeMockDrivingTest, Is.True);
            }
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class StartLinesTests
    {
        [Test]
        public void TheRealStartsFileGivesTwoOpeningLinesForEveryRoute()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string starts = System.IO.Path.Combine(dir!.FullName, "content", "virtual_test", "test_centre_starts.json");
            string routes = System.IO.Path.Combine(dir.FullName, "content", "virtual_test", "routes");
            if (!System.IO.File.Exists(starts) || !System.IO.Directory.Exists(routes)) Assert.Ignore("no starts in this branch");
            string json = System.IO.File.ReadAllText(starts);
            int n = 0;
            foreach (var f in System.IO.Directory.GetFiles(routes, "*.json"))
            {
                var r = VirtualRoute.FromJson(System.IO.File.ReadAllText(f));
                r.AddStartLines(json);
                Assert.That(r.StartLines.Select(s => s.lineId), Is.EqualTo(new[] { "examiner.start.leave_centre", "examiner.start.join_road" }), r.Id);
                n++;
            }
            Assert.That(n, Is.GreaterThanOrEqualTo(18));
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class FixedPlanTests
    {
        [Test]
        public void TheRealFourteenDayPlanLoadsAndEveryIdPointsAtRealContent()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string f = System.IO.Path.Combine(dir!.FullName, "content", "progress", "daily_plan_days.json");
            if (!System.IO.File.Exists(f)) Assert.Ignore("no plan in this branch");
            var plan = FixedPlan.FromJson(System.IO.File.ReadAllText(f));
            Assert.That(plan.DayCount, Is.EqualTo(14));
            string c = System.IO.Path.Combine(dir.FullName, "content");
            for (int day = 1; day <= 14; day++)
                foreach (int budget in new[] { 5, 15, 30 })
                {
                    var items = plan.Items(day, budget);
                    Assert.That(items, Is.Not.Empty, $"day {day} / {budget}");
                    foreach (var it in items)
                    {
                        bool ok = it.Kind switch
                        {
                            PlanKind.Lesson => System.IO.Directory.GetFiles(System.IO.Path.Combine(c, "lessons", "gb"), "*.json").Any(file => System.IO.File.ReadAllText(file).Contains("\"" + it.RefId + "\"")),
                            PlanKind.HazardClip => System.IO.File.Exists(System.IO.Path.Combine(c, "hazard", it.RefId + ".json")),
                            PlanKind.TheorySet => FixedPlan.TheorySetNumber(it.RefId) >= 1 && System.IO.File.Exists(System.IO.Path.Combine(c, "quizzes", "gb", "tests", $"set-{FixedPlan.TheorySetNumber(it.RefId):00}.json")) || System.IO.File.Exists(System.IO.Path.Combine(c, "quizzes", "gb", "tests", $"set-{FixedPlan.TheorySetNumber(it.RefId)}.json")),
                            _ => it.RefId.Length > 0,
                        };
                        Assert.That(ok, Is.True, $"day {day}: {it.Kind} {it.RefId}");
                    }
                }
            Assert.That(FixedPlan.TheorySetNumber("gb-theory-set-07"), Is.EqualTo(7));
        }

        [Test]
        public void SomeoneWhoHasDrivenBeforeGetsHazardPracticeAndAMiniMockInTheFifteenMinutePlan()
        {
            PlanState State(int experience)
            {
                var st = new PlanState { BudgetMinutes = 15, Experience = experience, NextLessonId = "l1", NextLessonTitle = "Lesson 1" };
                st.Clips.Add(("c1", "Clip one", -1, 5));
                return st;
            }
            var newDriver = DailyPlan.Build(State(0));
            var experienced = DailyPlan.Build(State(2));
            Assert.IsFalse(newDriver.Any(p => p.Kind == PlanKind.HazardClip || p.Kind == PlanKind.MiniMock));
            Assert.IsTrue(newDriver.Any(p => p.Kind == PlanKind.FlashCards));
            Assert.IsTrue(experienced.Any(p => p.Kind == PlanKind.HazardClip));
            Assert.IsTrue(experienced.Any(p => p.Kind == PlanKind.MiniMock));
            Assert.IsTrue(experienced.Any(p => p.Kind == PlanKind.Lesson), "the next lesson stays in the plan");
        }

        [Test]
        public void GlossarySortsSearchesAndSkipsBrokenEntries()
        {
            var g = Glossary.FromJson(@"{""entries"":[
              {""id"":""c"",""term"":""Carriageway"",""meaning"":""The part of the road for vehicles."",""example"":""A dual carriageway has two roads side by side."",""hcRules"":[""Rule 137""]},
              {""id"":""a"",""term"":""Arm"",""meaning"":""One road that joins a junction or roundabout.""},
              {""id"":""x"",""term"":""No meaning"",""meaning"":""""},
              {""id"":""g"",""term"":""Give way"",""meaning"":""Let other traffic go first.""}]}");
            Assert.AreEqual(new[] { "Arm", "Carriageway", "Give way" }, g.Entries.Select(e => e.Term).ToArray());
            Assert.AreEqual("Carriageway", g.Search("car")[0].Term);
            Assert.AreEqual("Arm", g.Search("junction")[0].Term, "matches inside the meaning too");
            Assert.AreEqual(3, g.Search("").Count);
            Assert.AreEqual(0, Glossary.FromJson("").Entries.Count);
            Assert.AreEqual(1, g.Entries.First(e => e.Id == "c").HcRules.Count);
        }

        [Test]
        public void TheRealGlossaryLoadsAndEveryWordShows()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string path = System.IO.Path.Combine(dir!.FullName, "content", "countries", "gb", "glossary.json");
            if (!System.IO.File.Exists(path)) Assert.Ignore("no glossary yet");
            var g = Glossary.FromJson(System.IO.File.ReadAllText(path));
            Assert.GreaterOrEqual(g.Entries.Count, 100);
            Assert.AreEqual(g.Entries.Count, g.Entries.Select(e => e.Id).Distinct().Count(), "ids are unique");
            Assert.AreEqual(g.Entries.Count, g.Search("").Count);
            Assert.IsTrue(g.Entries.All(e => e.Meaning.Length <= 200), "meanings stay short enough for a card");
        }


        [Test]
        public void FreeTierLimitsAndTheDailyFreeDrive()
        {
            var e = new Entitlements();
            Assert.IsTrue(e.CanTakeTheorySet(3)); Assert.IsFalse(e.CanTakeTheorySet(4));
            Assert.IsTrue(e.CanOpenSignGroup(2)); Assert.IsFalse(e.CanOpenSignGroup(3));
            Assert.IsTrue(e.CanOpenRuleTopic(2)); Assert.IsFalse(e.CanOpenRuleTopic(3));
            Assert.IsTrue(e.CanPlaySignDrive(2)); Assert.IsFalse(e.CanPlaySignDrive(3));
            Assert.IsFalse(e.CanTakeMockDrivingTest); Assert.IsFalse(e.CanTakeHazardTest);
            e.Purchased = true;
            Assert.IsTrue(e.CanOpenSignGroup(20)); Assert.IsTrue(e.CanTakeMockDrivingTest); Assert.IsTrue(e.CanOpenRuleTopic(9));

            var a = new FreeDriveAllowance();
            Assert.AreEqual(180, a.Remaining(100));
            a.Add(100, 100); Assert.AreEqual(80, a.Remaining(100));
            a.Add(100, 500); Assert.AreEqual(0, a.Remaining(100)); Assert.IsFalse(a.Available(100));
            Assert.IsTrue(a.Available(101), "a new day starts again");
            var back = FreeDriveAllowance.Parse(a.Serialize());
            Assert.AreEqual(0, back.Remaining(100));
            Assert.AreEqual(180, FreeDriveAllowance.Parse("garbage").Remaining(5));
            Assert.AreEqual(180, FreeDriveAllowance.Parse(null!).Remaining(5));
        }

        [Test]
        public void RevisionSheetsNeverShowRuleCodes()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string rev = System.IO.Path.Combine(dir!.FullName, "content", "revision");
            if (!System.IO.Directory.Exists(rev)) Assert.Ignore("no revision sheets");
            foreach (var f in System.IO.Directory.GetFiles(rev, "*.md"))
                Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch(System.IO.File.ReadAllText(f), @"\bGB\.[A-Z0-9]+\.[A-Z0-9_]+"), $"{System.IO.Path.GetFileName(f)} shows a rule code");
        }

        [Test]
        public void ActivityLogKeepsThirtyDaysGroupsByDayAndSurvivesDamage()
        {
            var log = new ActivityLog();
            log.Add(100, "theory", "Practice test 1", "41/50", 0);
            log.Add(110, "quiz", "Signs | warning", "8/10", 1);
            log.Add(129, "hazard", "Clip one", "4/5");
            log.Add(129, "hazard", "Clip two", "5/5");
            var days = log.ByDay(129);
            Assert.AreEqual(3, days.Count, "day 100 is 29 days ago: still kept");
            log.Prune(130);   // 30 days after day 100: gone
            Assert.IsFalse(log.Entries.Any(e => e.Day == 100));
            var today = log.ByDay(130);
            Assert.AreEqual(129, today[0].day, "newest day first");
            Assert.AreEqual("Clip two", today[0].items[0].Title, "newest entry first");
            Assert.AreEqual("Signs / warning", log.Entries.First(e => e.Kind == "quiz").Title, "the separator is removed");
            var back = ActivityLog.Parse(log.Serialize());
            Assert.AreEqual(log.Entries.Count, back.Entries.Count);
            Assert.AreEqual(0, ActivityLog.Parse("garbage\n|||\n1|a").Entries.Count);
            Assert.AreEqual("Today", ActivityLog.DayLabel(5, 5, d => "x"));
            Assert.AreEqual("Yesterday", ActivityLog.DayLabel(4, 5, d => "x"));
        }

        [Test]
        public void LearningTimeAddsByDayKeepsThirtyDaysAndFormats()
        {
            var lt = new LearningTime();
            lt.Add(100, 600); lt.Add(100, 300); lt.Add(104, 1200); lt.Add(0, -5); lt.Add(105, double.NaN);
            Assert.AreEqual(900, lt.SecondsOn(100), 1e-9);
            Assert.AreEqual(2100, lt.LastDays(106, 7), 1e-9, "days 100 and 104 are inside the last 7 days of day 106");
            Assert.AreEqual(1200, lt.LastDays(110, 7), 1e-9, "day 100 is older than 7 days by day 110");
            lt.Add(140, 60);   // 40 days after day 100: the old days are dropped
            Assert.AreEqual(0, lt.SecondsOn(100));
            var back = LearningTime.Parse(lt.Serialize());
            Assert.AreEqual(60, back.SecondsOn(140));
            Assert.AreEqual(0, LearningTime.Parse("junk;::;1:x;2:-4;3:999999").LastDays(10, 30));
            Assert.AreEqual("0 min", LearningTime.Format(10)); Assert.AreEqual("25 min", LearningTime.Format(1500)); Assert.AreEqual("1 h 05 min", LearningTime.Format(3900));
        }
    }
}
