using System;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    /// <summary>The game plays a hazard clip from 5 s before the first hazard starts to develop until 3 s after it is over. No clip may make the learner wait through a long drive.</summary>
    public class HazardPlayLengthTests
    {
        private static string Content()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content");
        }

        [Test]
        public void EveryRealClipPlaysForAShortTimeAndScoresATapAtTheStartOfTheWindow()
        {
            string dir = Path.Combine(Content(), "hazard");
            if (!Directory.Exists(dir)) Assert.Ignore("no clips");
            string report = ""; double total = 0; int n = 0;
            foreach (var f in Directory.GetFiles(dir, "*.json"))
            {
                var c = HazardClip.FromJson(File.ReadAllText(f));
                if (c.IsTutorial || c.Hazards.Count == 0) continue;
                double from = c.PlayFromS(), until = c.PlayUntilS(), len = until - from;
                total += len; n++;
                if (len > 30 || len < 6) report += $"{c.Id}: plays {len:0.0} s (from {from:0.0} to {until:0.0})\n";
                foreach (var h in c.Hazards)
                {
                    Assert.GreaterOrEqual(h.WindowStartS, from, $"{c.Id}: hazard starts before the clip does");
                    var results = HazardScoring.ScoreClip(c.Hazards, new System.Collections.Generic.List<double> { h.WindowStartS + 0.5 });
                    Assert.Greater(results.First(r => r.HazardId == h.Id).Points, 0, $"{c.Id}/{h.Id}: a tap at the start of the window scores nothing");
                }
            }
            TestContext.Out.WriteLine($"{n} clips, average play time {total / Math.Max(1, n):0.0} s");
            Assert.AreEqual("", report, "clips that play too long or too short:\n" + report);
        }

        [Test]
        public void NoRoadUserInAnyRealClipMovesFasterThanARealPersonOrVehicle()
        {
            string dir = Path.Combine(Content(), "hazard");
            if (!Directory.Exists(dir)) Assert.Ignore("no clips");
            string report = "";
            foreach (var f in Directory.GetFiles(dir, "*.json"))
            {
                var c = HazardClip.FromJson(File.ReadAllText(f));
                foreach (var a in c.Actors)
                    for (int i = 1; i < a.Keys.Count; i++)
                    {
                        double dt = a.Keys[i].T - a.Keys[i - 1].T;
                        if (dt <= 1e-6) continue;
                        double v = Math.Sqrt(Math.Pow(a.Keys[i].X - a.Keys[i - 1].X, 2) + Math.Pow(a.Keys[i].Z - a.Keys[i - 1].Z, 2)) / dt;
                        if (v > HazardClip.MaxSpeedFor(a.PoseKind) + 0.05) report += $"{c.Id}/{a.Id} ({a.Kind}) {v:0.0} m/s\n";
                    }
                foreach (var h in c.Hazards) if (h.WindowStartS < 0 || h.WindowEndS <= h.WindowStartS || h.WindowStartS >= c.DurationS) report += $"{c.Id}/{h.Id}: bad window {h.WindowStartS:0.0} to {h.WindowEndS:0.0}\n";
            }
            Assert.AreEqual("", report);
        }

        [Test]
        public void ASprintingPedestrianIsSlowedAndTheWindowMovesWithThem()
        {
            string json = "{\"id\":\"t\",\"durationS\":40,\"player\":[{\"t\":0,\"x\":0,\"z\":0,\"headingDeg\":0,\"speedMps\":8},{\"t\":40,\"x\":0,\"z\":320,\"headingDeg\":0,\"speedMps\":8}],"
                + "\"actors\":[{\"id\":\"p\",\"kind\":\"pedestrian\",\"keyframes\":[{\"t\":25,\"x\":-7,\"z\":200,\"headingDeg\":90,\"speedMps\":5},{\"t\":26.4,\"x\":0,\"z\":200,\"headingDeg\":90,\"speedMps\":5}]}],"
                + "\"hazards\":[{\"id\":\"h\",\"windowStartS\":25,\"windowEndS\":32,\"actorId\":\"p\"}]}";
            var raw = HazardClip.FromJson(json, carefulDriver: false);
            var real = HazardClip.FromJson(json);
            Assert.AreEqual(25, raw.Actors[0].Keys[0].T, 1e-9, "without the fix nothing changes");
            double span = real.Actors[0].Keys[1].T - real.Actors[0].Keys[0].T;
            Assert.AreEqual(7.0 / 2.0, span, 0.01, "7 m at 2 m/s");
            Assert.Less(real.Actors[0].Keys[0].T, 25, "the person starts earlier");
            Assert.Less(real.Hazards[0].WindowStartS, 25, "and the scoring window opens with them");
        }
    }
}
