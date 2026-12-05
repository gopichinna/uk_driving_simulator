using System.IO;
using System.Linq;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Sim.Tests
{
    public class StopControlTests
    {
        private static string Content(params string[] rel)
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return File.ReadAllText(Path.Combine(new[] { dir!.FullName, "content" }.Concat(rel).ToArray()));
        }

        [Test]
        public void MinorApproachToAStopJunctionGetsAStopLine()
        {
            // The sample junction with its signals swapped for a STOP sign: the side road must stop, the main road must not.
            string json = Content("samples", "roadpack.sample.json")
                .Replace("\"controlledBy\": \"signals\"", "\"controlledBy\": \"stop\"")
                .Replace("\"signalPlans\"", "\"unusedSignalPlans\"");
            var b = new RoadPackGraph(RoadPack.Parse(json));
            var g = b.Graph;
            foreach (int lane in b.LinkLanes["l_south"].forward)
                Assert.That(g.Segments[lane].EndControl, Is.EqualTo(LineControl.Stop), "side road");
            foreach (int lane in b.LinkLanes["l_west"].forward)
                Assert.That(g.Segments[lane].EndControl, Is.Not.EqualTo(LineControl.Stop), "main road");
        }

        [Test]
        public void PacksWithoutStopSignsGetNoStopLines()
        {
            var graph = new RoadPackGraph(RoadPack.Parse(Content("cities", "wolverhampton", "roadpack.json"))).Graph;
            Assert.That(graph.Segments.Any(s => s.EndControl == LineControl.Stop), Is.False);
        }

        [Test]
        public void StopJunctionInTheSuburbPackBecomesAStopLine()
        {
            var graph = new RoadPackGraph(RoadPack.Parse(Content("cities", "suburb_practice", "roadpack.json"))).Graph;
            Assert.That(graph.Segments.Any(s => s.EndControl == LineControl.Stop), Is.True);
        }
    }
}

namespace LToLocal.Sim.Tests
{
    public class MiniRoundaboutGeometryTests
    {
        private static string Read(params string[] rel)
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return File.ReadAllText(Path.Combine(new[] { dir!.FullName, "content", "cities" }.Concat(rel).ToArray()));
        }

        private static double ClosestPass(RoadPackGraph b, Vec2 centre)
        {
            double best = double.MaxValue;
            foreach (var s in b.Graph.Segments.Where(s => s.Kind == SegmentKind.Connector && s.Node >= 0 && (b.Graph.Nodes[s.Node].Centre - centre).Length < 6))
                for (double t = 0; t <= s.Length; t += 0.25) best = System.Math.Min(best, (s.Path.Sample(t).pos - centre).Length);
            return best;
        }

        [Test]
        public void ConnectorsGoRoundTheDiscInsteadOfAcrossIt()
        {
            var pack = RoadPack.Parse(Read("coventry", "roadpack.json"));
            var minis = RoadPackGraph.ParseMiniRoundabouts(Read("coventry", "mini_roundabouts.json"));
            var plain = new RoadPackGraph(pack);
            var curved = new RoadPackGraph(pack, true, 3.25, minis);
            int checkedMinis = 0;
            foreach (var (centre, dia) in minis)
            {
                double before = ClosestPass(plain, centre), after = ClosestPass(curved, centre);
                if (before > 1e6) continue; // this mini-roundabout is not in the main network
                checkedMinis++;
                Assert.That(after, Is.GreaterThanOrEqualTo(dia / 2 + 0.2), "the car must stay off the painted disc");
                Assert.That(before, Is.LessThan(dia / 2 + 1.0), "before the change, paths ran over the disc");
            }
            Assert.That(checkedMinis, Is.GreaterThan(3));
        }

        [Test]
        public void ThePathsStillConnectAndKeepTheirEnds()
        {
            var pack = RoadPack.Parse(Read("coventry", "roadpack.json"));
            var minis = RoadPackGraph.ParseMiniRoundabouts(Read("coventry", "mini_roundabouts.json"));
            var plain = new RoadPackGraph(pack);
            var curved = new RoadPackGraph(pack, true, 3.25, minis);
            Assert.That(curved.Graph.Segments.Count, Is.EqualTo(plain.Graph.Segments.Count), "same lanes and connectors, only the shapes change");
            foreach (var s in curved.Graph.Segments.Where(s => s.Kind == SegmentKind.Connector))
            {
                var a = curved.Graph.Segments[s.FromLane].Path.Sample(curved.Graph.Segments[s.FromLane].Length).pos;
                var b = curved.Graph.Segments[s.ToLane].Path.Sample(0).pos;
                Assert.That((s.Path.Sample(0).pos - a).Length, Is.LessThan(0.01));
                Assert.That((s.Path.Sample(s.Length).pos - b).Length, Is.LessThan(0.01));
            }
        }
    }

    public class SatNavVoiceTests
    {
        [TestCase(Manoeuvre.TurnLeft, 20.0, "satnav.turn_left.now")]
        [TestCase(Manoeuvre.TurnLeft, 60.0, "satnav.turn_left.50")]
        [TestCase(Manoeuvre.TurnRight, 120.0, "satnav.turn_right.100")]
        [TestCase(Manoeuvre.TurnRight, 400.0, "satnav.turn_right.300")]
        [TestCase(Manoeuvre.StraightOn, 180.0, "satnav.straight_on.200")]
        [TestCase(Manoeuvre.Arrive, 10.0, "satnav.arrived")]
        [TestCase(Manoeuvre.Arrive, 100.0, "satnav.follow_road.100")]
        public void ChoosesTheRecordedLine(Manoeuvre m, double distance, string key) => Assert.That(SatNav.VoiceKey(m, distance), Is.EqualTo(key));

        [Test]
        public void EveryKeyItCanReturnHasAVoiceFile()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string voice = System.IO.Path.Combine(dir!.FullName, "content", "audio", "voice", "en");
            foreach (var m in new[] { Manoeuvre.TurnLeft, Manoeuvre.TurnRight, Manoeuvre.StraightOn, Manoeuvre.Arrive })
                for (double d = 0; d < 600; d += 5)
                {
                    var key = SatNav.VoiceKey(m, d);
                    if (key != null) Assert.That(System.IO.File.Exists(System.IO.Path.Combine(voice, key + ".wav")), Is.True, key);
                }
        }
    }
}
