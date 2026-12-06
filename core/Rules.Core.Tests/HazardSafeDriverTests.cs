using System;
using System.IO;
using LToLocal.Rules;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class HazardSafeDriverTests
    {
        private static string Content()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content");
        }

        [Test]
        public void NoRealClipHasTheCarHittingAnyoneAndTheCarStillMakesProgress()
        {
            string dir = Path.Combine(Content(), "hazard");
            if (!Directory.Exists(dir)) Assert.Ignore("no clips");
            string report = "";
            foreach (var f in Directory.GetFiles(dir, "*.json"))
            {
                var c = HazardClip.FromJson(File.ReadAllText(f));
                if (c.Actors.Count == 0) continue;
                if (!c.PathIsUsable) { report += $"{c.Id}: SKIPPED, the player path loops (told Hydrogen)\n"; continue; }
                double min = 99; string who = ""; double at = 0;
                for (double t = 0; t <= c.DurationS; t += 0.1)
                {
                    var p = HazardClip.At(c.Player, t);
                    foreach (var a in c.Actors)
                    {
                        var q = HazardClip.At(a.Keys, t);
                        double d = Math.Sqrt((p.X - q.X) * (p.X - q.X) + (p.Z - q.Z) * (p.Z - q.Z));
                        if (d < min) { min = d; who = a.Id; at = t; }
                    }
                }
                var first = c.Player[0]; var last = c.Player[c.Player.Count - 1];
                double travelled = Math.Sqrt((last.X - first.X) * (last.X - first.X) + (last.Z - first.Z) * (last.Z - first.Z));
                report += $"{c.Id}: closest {min:0.0} m ({who} at {at:0.0}s), travelled {travelled:0} m\n";
                Assert.That(min, Is.GreaterThan(2.0), report);   // centre to centre: a car body is about 1.8 m wide
                Assert.That(travelled, Is.GreaterThan(60), c.Id + " barely moves\n" + report);
            }
            TestContext.WriteLine(report);
        }

        [Test]
        public void ACarAheadOnTheLineMakesTheDriverSlowAndKeepAGap()
        {
            string json = "{\"id\":\"t\",\"durationS\":20,\"player\":[{\"t\":0,\"x\":0,\"z\":0,\"headingDeg\":0,\"speedMps\":13},{\"t\":20,\"x\":0,\"z\":260,\"headingDeg\":0,\"speedMps\":13}]," +
                          "\"actors\":[{\"id\":\"lead\",\"kind\":\"cyclist\",\"keyframes\":[{\"t\":0,\"x\":0,\"z\":60,\"headingDeg\":0,\"speedMps\":4},{\"t\":20,\"x\":0,\"z\":140,\"headingDeg\":0,\"speedMps\":4}]}],\"hazards\":[]}";
            var c = HazardClip.FromJson(json);
            double min = 99;
            for (double t = 0; t <= 20; t += 0.1) { var p = HazardClip.At(c.Player, t); var q = HazardClip.At(c.Actors[0].Keys, t); min = Math.Min(min, q.Z - p.Z); }
            Assert.That(min, Is.GreaterThan(4.5), "never closer than a car length behind the cyclist");
            Assert.That(HazardClip.At(c.Player, 20).SpeedMps, Is.LessThan(8), "follows at about the cyclist's pace");
        }
    }
}
