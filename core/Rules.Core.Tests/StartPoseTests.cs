using System;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class StartPoseTests
    {
        private static string CityDir()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content", "cities");
        }

        public static string[] Cities() => Directory.GetDirectories(CityDir())
            .Where(d => File.Exists(Path.Combine(d, "anchors.json")) && File.Exists(Path.Combine(d, "roadpack.json")))
            .Select(Path.GetFileName).ToArray()!;

        /// <summary>Mirrors ProjectSetup.Wolverhampton.cs free-drive start selection + WolverhamptonCourse.StartState.</summary>
        private static (int lane, double s) EditorStart(RoadPack pack, RoadPackGraph built)
        {
            var g = built.Graph;
            double minX = double.MaxValue, maxX = double.MinValue, minZ = double.MaxValue, maxZ = double.MinValue;
            foreach (var n in pack.Nodes.Values) { minX = Math.Min(minX, n.Pos.X); maxX = Math.Max(maxX, n.Pos.X); minZ = Math.Min(minZ, n.Pos.Z); maxZ = Math.Max(maxZ, n.Pos.Z); }
            var centre = new Vec2((minX + maxX) / 2, (minZ + maxZ) / 2);
            string startLink = ""; double best = double.MaxValue, off = 10;
            var a = pack.Links.Exists(l => l.RoadClass == "motorway") ? built.Anchor("start") : null;
            if (a.HasValue && !string.IsNullOrEmpty(g.Segments[a.Value.lane].SourceId)) { startLink = g.Segments[a.Value.lane].SourceId; off = a.Value.s; }
            else
                foreach (var l in pack.Links)
                {
                    if (!l.InMainNetwork || l.RoadClass == "service" || !built.LinkLanes.ContainsKey(l.Id)) continue;
                    bool major = l.RoadClass == "trunk" || l.RoadClass == "primary" || l.RoadClass == "secondary" || l.RoadClass == "tertiary";
                    if (!major) continue;
                    double len = new PathPolyline(l.Geometry).Length;
                    if (len < 60) continue;
                    var mid = l.Geometry[l.Geometry.Count / 2];
                    double score = (mid - centre).Length - len * 0.5 - (l.LanesForward >= 2 ? 600 : 0);
                    if (score < best) { best = score; startLink = l.Id; }
                }
            if (startLink.Length == 0)
                foreach (var l in pack.Links)
                {
                    if (!l.InMainNetwork || l.OneWay || l.RoadClass == "service" || !built.LinkLanes.ContainsKey(l.Id)) continue;
                    double len = new PathPolyline(l.Geometry).Length;
                    var mid = l.Geometry[l.Geometry.Count / 2];
                    double score = (mid - centre).Length - len * 0.5;
                    if (len >= 60 && score < best) { best = score; startLink = l.Id; }
                }
            int lane = startLink.Length > 0 ? built.LinkLanes[startLink].forward[0] : built.Spawns[0].lane;
            return (lane, off);
        }

        [TestCaseSource(nameof(Cities))]
        public void StartAnchorIsOnNearsideLaneAndNotWrongSide(string city)
        {
            var pack = RoadPack.Parse(File.ReadAllText(Path.Combine(CityDir(), city, "roadpack.json")));
            var b = new RoadPackGraph(pack, true, 3.25);
            var (lane, s0) = EditorStart(pack, b);
            var seg = b.Graph.Segments[lane];
            var (pos, heading) = seg.Path.Sample(Math.Min(s0, seg.Length - 1));
            var link = pack.Links.Find(l => l.Id == seg.SourceId)!;
            Console.WriteLine($"{city}: {seg.Name} oneWay={link.OneWay} fwd={link.LanesForward} back={link.LanesBackward} class={link.RoadClass} pos={pos.X:F1},{pos.Z:F1}");
            var rule = new KeepLeftRule(b.Graph);
            // Centred in the lane, heading along it, and on the nearside (left) of the link's centreline for two-way roads.
            var (ss, _, d) = seg.Path.Project(pos);
            Assert.That(d, Is.LessThan(0.05), city);
            Assert.That(Math.Cos(heading - seg.Path.Sample(ss).heading), Is.GreaterThan(0.99), city);
            if (!link.OneWay)
            {
                var cl = new PathPolyline(link.Geometry);
                var (cs, _, cd) = cl.Project(pos);
                var (cp, _) = cl.Sample(cs);
                var f = Vec2.FromHeading(heading);
                double left = (pos - cp).X * f.LeftNormal.X + (pos - cp).Z * f.LeftNormal.Z;
                Assert.That(left, Is.GreaterThan(1.0), $"{city} start is not left of the centre line");
            }
            Assert.That(rule.OnWrongSide(pos, heading), Is.False, $"{city} start is on the wrong side ({seg.Name})");
        }
    }
}
