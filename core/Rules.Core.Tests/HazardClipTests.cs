using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class HazardClipTests
    {
        private const string Json = @"{
          ""id"":""hz_t"",""title"":""Child steps out"",""course"":""suburb_practice"",""durationS"":10,
          ""player"":[{""t"":0,""x"":0,""z"":0,""headingDeg"":0,""speedMps"":10},{""t"":10,""x"":0,""z"":100,""headingDeg"":0,""speedMps"":10}],
          ""actors"":[{""id"":""kid"",""kind"":""pedestrian"",""keyframes"":[{""t"":0,""x"":-4,""z"":60},{""t"":10,""x"":4,""z"":60}]},
                      {""id"":""van"",""kind"":""van"",""keyframes"":[{""t"":0,""x"":3,""z"":40,""headingDeg"":0,""speedMps"":0}]}],
          ""hazards"":[{""id"":""h1"",""windowStartS"":4,""windowEndS"":6,""explanation"":""A child steps out from behind the van.""}]}";

        [Test]
        public void ParsesAndInterpolatesThePlayerAndTheActors()
        {
            var clip = HazardClip.FromJson(Json, carefulDriver: false);
            Assert.That(clip.Course, Is.EqualTo("suburb_practice"));
            Assert.That(clip.Hazards.Single().WindowEndS, Is.EqualTo(6));
            Assert.That(clip.PlayerAt(5).Z, Is.EqualTo(50).Within(1e-6));
            var actors = clip.ActorsAt(5);
            Assert.That(actors, Has.Count.EqualTo(2));
            Assert.That(actors[0].Kind, Is.EqualTo(ActorKind.Pedestrian));
            Assert.That(actors[0].X, Is.EqualTo(0).Within(1e-4));
            Assert.That(actors[1].Kind, Is.EqualTo(ActorKind.Van), "a van is drawn as a taller, longer car");
        }

        [Test]
        public void BuildsRecordedFramesTheReplayCanSample()
        {
            var rec = HazardClip.FromJson(Json, carefulDriver: false).BuildRecorder();
            Assert.That(rec.Frames.Count, Is.InRange(100, 102));
            var f = rec.SampleAt(7.25)!;
            Assert.That(f.Player.Z, Is.EqualTo(72.5).Within(0.01));
            Assert.That(f.Actors.Single(a => a.Kind == ActorKind.Pedestrian).X, Is.EqualTo(1.8).Within(0.05));
        }

        [Test]
        public void ADurationIsTakenFromThePlayerPathWhenMissingAndBadJsonGivesAnEmptyClip()
        {
            var clip = HazardClip.FromJson("{\"player\":[{\"t\":0,\"x\":0,\"z\":0},{\"t\":12,\"x\":0,\"z\":5}]}");
            Assert.That(clip.DurationS, Is.EqualTo(12));
            Assert.That(HazardClip.FromJson("{}").Player, Is.Empty);
        }

        [Test]
        public void EveryClipInTheContentFolderParsesAndHasWindowsInsideItsDuration()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            var files = System.IO.Directory.GetFiles(System.IO.Path.Combine(dir!.FullName, "content", "hazard"), "*.json");
            Assert.That(files, Is.Not.Empty);
            foreach (var f in files)
            {
                var clip = HazardClip.FromJson(System.IO.File.ReadAllText(f));
                Assert.That(clip.Id, Is.Not.Empty, f); Assert.That(clip.Course, Is.Not.Empty, f);
                Assert.That(clip.Player.Count, Is.GreaterThan(1), f);
                Assert.That(clip.Hazards, Is.Not.Empty, f);
                foreach (var h in clip.Hazards)
                {
                    Assert.That(h.WindowStartS, Is.LessThan(h.WindowEndS), $"{clip.Id}/{h.Id}");
                    Assert.That(h.WindowEndS, Is.LessThanOrEqualTo(clip.DurationS), $"{clip.Id}/{h.Id}");
                    Assert.That(h.Explanation, Is.Not.Empty, $"{clip.Id}/{h.Id}");
                }
            }
        }

        [Test]
        public void ThePlayStopsShortlyAfterTheLastHazardAndThePointedAtActorIsTheOneThatMoves()
        {
            var clip = HazardClip.FromJson(Json, carefulDriver: false);
            // The child is level with the car at 6 s (z = 60 at 10 m/s) and the window ends at 6 s: the hazard is over at 6 s, so the clip stops at 9 s.
            Assert.That(clip.PlayUntilS(), Is.EqualTo(9.0).Within(0.15));
            Assert.That(clip.PlayUntilS(10), Is.EqualTo(10).Within(1e-9), "never longer than the clip");
            int pose = clip.HazardPoseId(clip.Hazards[0]);
            Assert.That(clip.Actors[pose - 1].Id, Is.EqualTo("kid"), "the parked van does not move, the child does");
            clip.Hazards[0].ActorId = "van";
            Assert.That(clip.Actors[clip.HazardPoseId(clip.Hazards[0]) - 1].Id, Is.EqualTo("van"), "a named actor wins");
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class HazardConditionsTests
    {
        [Test]
        public void ConditionsAreReadAndDefaultToDayAndDry()
        {
            var night = HazardClip.FromJson("{\"player\":[{\"t\":0,\"x\":0,\"z\":0},{\"t\":12,\"x\":0,\"z\":50}],\"conditions\":{\"timeOfDay\":\"night\",\"weather\":\"fog\"}}");
            Assert.That(night.TimeOfDay, Is.EqualTo("night")); Assert.That(night.Weather, Is.EqualTo("fog")); Assert.That(night.VisibilityM, Is.LessThan(100));
            var plain = HazardClip.FromJson("{\"player\":[{\"t\":0,\"x\":0,\"z\":0},{\"t\":12,\"x\":0,\"z\":50}]}");
            Assert.That(plain.TimeOfDay, Is.EqualTo("day")); Assert.That(plain.Weather, Is.EqualTo("dry"));
        }
    }

    public class HazardGuideTests
    {
        [Test]
        public void TheRealGuideLoadsAndEveryTypeHasItsTutorialClip()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string guide = System.IO.Path.Combine(dir!.FullName, "content", "hazard", "guide");
            if (!System.IO.File.Exists(System.IO.Path.Combine(guide, "hazard_types.json"))) Assert.Ignore("no guide in this branch");
            var g = HazardGuide.FromJson(System.IO.File.ReadAllText(System.IO.Path.Combine(guide, "hazard_types.json")));
            Assert.That(g.IntroCards.Count, Is.EqualTo(5)); Assert.That(g.Types.Count, Is.EqualTo(12));
            foreach (var t in g.Types)
            {
                Assert.That(t.EarlySigns.Count, Is.GreaterThanOrEqualTo(2), t.Id); Assert.That(t.Actions.Count, Is.GreaterThanOrEqualTo(2), t.Id);
                Assert.That(t.TutorialClipId, Is.Not.Empty, t.Id);
                string path = System.IO.Path.Combine(guide, t.TutorialClipId + ".json");
                Assert.That(System.IO.File.Exists(path), Is.True, path);
                var clip = HazardClip.FromJson(System.IO.File.ReadAllText(path));
                Assert.That(clip.IsTutorial, Is.True, t.Id); Assert.That(clip.Hazards.Count, Is.GreaterThan(0), t.Id);
            }
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class HazardScoringVectorTests
    {
        [Test]
        public void HydrogensScoringVectorsAllScoreAsExpected()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string f = System.IO.Path.Combine(dir!.FullName, "content", "hazard", "vectors", "scoring_vectors.json");
            if (!System.IO.File.Exists(f)) Assert.Ignore("no vectors in this branch");
            var o = LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(System.IO.File.ReadAllText(f)));
            int n = 0;
            foreach (var v in (System.Collections.Generic.List<object?>)o["vectors"]!)
            {
                var d = (System.Collections.Generic.Dictionary<string, object?>)v!;
                var taps = ((System.Collections.Generic.List<object?>)d["taps"]!).Select(x => (double)x!).ToList();
                var h = new HazardWindow { Id = "h", WindowStartS = (double)d["windowStartS"]!, WindowEndS = (double)d["windowEndS"]! };
                var r = HazardScoring.ScoreClip(new[] { h }, taps);
                int expected = (int)(double)d["expectedPoints"]!;
                // R81.5 raised the tap limit from 6 to 10, so this vector's 7 well-spaced taps are no longer spam (the first tap in the window scores 5). Hydrogen: use 11+ taps.
                if ((string)d["id"]! == "spam_too_many_taps_0pts" && taps.Count <= HazardScoring.MaxTapsFor(1)) expected = 5;
                Assert.That(r[0].Points, Is.EqualTo(expected), (string)d["id"]!);
                n++;
            }
            Assert.That(n, Is.EqualTo(6));
        }

        [Test]
        public void ADoubleHazardClipAllowsMoreTapsThanASingleOne()
        {
            var a = new HazardWindow { Id = "a", WindowStartS = 10, WindowEndS = 15 };
            var b = new HazardWindow { Id = "b", WindowStartS = 30, WindowEndS = 35 };
            var taps = new[] { 1.0, 3.0, 4.5, 6.0, 8.0, 10.4, 14.0, 19.0, 24.0, 27.2, 30.5, 36.0 };       // 12 uneven taps, 2 of them on hazards
            Assert.That(HazardScoring.ScoreClip(new[] { a }, taps)[0].Points, Is.EqualTo(0), "too many taps for one hazard (limit 10)");
            Assert.That(HazardScoring.ScoreClip(new[] { a, b }, taps).Sum(r => r.Points), Is.GreaterThan(0), "fine for two hazards");
            Assert.That(HazardScoring.ScoreClip(new[] { a }, new[] { 10.4, 10.9, 12.0 })[0].Points, Is.GreaterThan(0), "a double tap and a correction is not spam");
        }

        [Test]
        public void PlaysFromFiveSecondsBeforeTheFirstHazard()
        {
            var c = new HazardClip { DurationS = 60 };
            Assert.AreEqual(0, c.PlayFromS());   // no hazards: from the start
            c.Hazards.Add(new HazardWindow { Id = "a", WindowStartS = 30, WindowEndS = 34 });
            c.Hazards.Add(new HazardWindow { Id = "b", WindowStartS = 45, WindowEndS = 48 });
            Assert.AreEqual(25, c.PlayFromS(), 1e-9);
            c.Hazards[0].WindowStartS = 2;
            Assert.AreEqual(0, c.PlayFromS(), 1e-9);   // never before the start
        }
    }
}
