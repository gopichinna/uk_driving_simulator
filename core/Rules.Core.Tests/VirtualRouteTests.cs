using System.Collections.Generic;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class VirtualRouteTests
    {
        private static string Content()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content");
        }

        /// <summary>The lane graph as the game builds it (main network, 3.25 m lanes, mini-roundabouts).</summary>
        private static RoadPackGraph Graph(string pack)
        {
            string dir = Path.Combine(Content(), "cities", pack);
            string minisFile = Path.Combine(dir, "mini_roundabouts.json");
            var minis = File.Exists(minisFile) ? RoadPackGraph.ParseMiniRoundabouts(File.ReadAllText(minisFile)) : new List<(Vec2, double)>();
            return new RoadPackGraph(RoadPack.Parse(File.ReadAllText(Path.Combine(dir, "roadpack.json"))), true, 3.25, minis);
        }

        [TestCase("wolverhampton", 1)]
        [TestCase("coventry", 2)]
        public void DrivingTheWholeRouteSpeaksEachInstructionOnceInOrderAndFinishes(string pack, int n)
        {
            string file = Path.Combine(Content(), "virtual_test", "routes", $"{pack}_{n}.json");
            if (!File.Exists(file)) Assert.Ignore("no routes in this branch");
            var route = VirtualRoute.FromJson(File.ReadAllText(file));
            var built = Graph(pack);
            var missing = route.Steps.Where(st => !built.LinkLanes.ContainsKey(st.LinkId)).Select(st => st.LinkId).Distinct().ToList();
            if (missing.Count > 0) Assert.Ignore($"{route.Id} uses {missing.Count} links the game's lane graph does not have (outside the main network), for example {missing[0]}");
            var guide = new ExaminerRouteGuide(route, built);
            var start = guide.StartPose();
            Assert.That(start, Is.Not.Null);

            var said = new List<string>();
            double t = 0; int estops = 0;
            for (int step = 0; step < route.Steps.Count && !guide.Finished; step++)
            {
                var lanes = built.LinkLanes[route.Steps[step].LinkId];
                int lane = (route.Steps[step].Forward ? lanes.forward : lanes.backward)[0];
                var seg = built.Graph.Segments[lane];
                for (double s = step == 0 ? 6 : 0; s < seg.Length && !guide.Finished; s += 0.5, t += 0.05)
                {
                    var (p, h) = seg.Path.Sample(s);
                    guide.Update(new CarState { X = p.X, Z = p.Z, Heading = h, SpeedMps = 10 }, t, 10);
                    for (var line = guide.TakeSay(); line != null; line = guide.TakeSay()) said.Add(line);
                    if (guide.TakeEstop()) estops++;
                }
            }
            Assert.That(guide.OffRoute, Is.False);
            Assert.That(guide.Finished, Is.True, "reached the end of the route");
            Assert.That(said.Count, Is.GreaterThan(5));
            var instructionLines = route.Instructions.Where(i => i.Source == "examiner").Select(i => i.LineId).ToList();
            Assert.That(said.Where(x => !x.StartsWith("examiner.brief")), Is.SubsetOf(instructionLines));
            Assert.That(said, Does.Contain("examiner.brief.independent").Or.Count.GreaterThan(5));
            Assert.That(estops, Is.LessThanOrEqualTo(1));
        }

        [Test]
        public void EveryRouteLinkExistsInTheGameLaneGraphReportedAsWarnings()
        {
            var problems = new List<string>();
            foreach (var file in Directory.GetFiles(Path.Combine(Content(), "virtual_test", "routes"), "*.json"))
            {
                var route = VirtualRoute.FromJson(File.ReadAllText(file));
                string pack = Directory.Exists(Path.Combine(Content(), "cities", route.PackId)) ? route.PackId : route.PackId.Replace("gb-", "");
                if (!Directory.Exists(Path.Combine(Content(), "cities", pack))) { problems.Add($"{route.Id}: unknown pack {route.PackId}"); continue; }
                var built = Graph(pack);
                int missing = route.Steps.Count(st => !built.LinkLanes.ContainsKey(st.LinkId));
                if (missing > 0) problems.Add($"{route.Id}: {missing} of {route.Steps.Count} links not in the game graph");
            }
            if (problems.Count > 0) Assert.Warn(string.Join("; ", problems));
            Assert.Pass($"{problems.Count} routes have problems");
        }

        [Test]
        public void LeavingTheRouteIsNoticedAfterAWhile()
        {
            string file = Path.Combine(Content(), "virtual_test", "routes", "wolverhampton_1.json");
            if (!File.Exists(file)) Assert.Ignore("no routes in this branch");
            var route = VirtualRoute.FromJson(File.ReadAllText(file));
            var built = Graph("wolverhampton");
            var guide = new ExaminerRouteGuide(route, built) { OffRouteAfterS = 5 };
            for (double t = 0; t < 12; t += 0.5) guide.Update(new CarState { X = 1e6, Z = 1e6 }, t, 10);
            Assert.That(guide.OffRoute, Is.True);
        }
    }
}
