using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    /// <summary>Drives routes through the Queslett four-way roundabout (a road pack) and checks the signalling and direction rules.</summary>
    public class PackRoundaboutRuleTests
    {
        private sealed class Sample { public Vec2 Pos; public double Heading; public bool OnRing; }
        private sealed class Route { public List<Sample> Samples = new List<Sample>(); public double Turn; public int FirstRing, LastRing; }

        private static RoadPackGraph Build(out HashSet<string> ring)
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            var pack = RoadPack.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "content", "cities", "queslett_roundabout", "roadpack.json")));
            ring = new HashSet<string>(pack.Links.Where(l => l.Roundabout).Select(l => l.Id));
            return new RoadPackGraph(pack);
        }

        /// <summary>Every simple route: an approach lane, round the ring, and out on another lane.</summary>
        private static List<Route> Routes(RoadPackGraph b, HashSet<string> ring)
        {
            var g = b.Graph;
            bool Ring(int seg) => g.Segments[seg].Kind == SegmentKind.Lane && ring.Contains(g.Segments[seg].SourceId);
            var routes = new List<Route>();
            foreach (var start in g.Segments.Where(s => s.Kind == SegmentKind.Lane && !ring.Contains(s.SourceId) && s.Length > 30))
            {
                var path = new List<int> { start.Id };
                void Walk(int cur, int ringLanes, int depth)
                {
                    if (depth > 14 || routes.Count > 200) return;
                    foreach (int conn in g.Segments[cur].Next)
                    {
                        int to = g.Segments[conn].ToLane;
                        if (to < 0 || path.Contains(to)) continue;
                        path.Add(conn); path.Add(to);
                        bool r = Ring(to);
                        if (!r && ringLanes >= 1 && g.Segments[to].Length > 20) routes.Add(MakeRoute(g, path.ToList(), ring));
                        else if (r || ringLanes == 0 && depth < 2) Walk(to, ringLanes + (r ? 1 : 0), depth + 1);
                        path.RemoveRange(path.Count - 2, 2);
                    }
                }
                Walk(start.Id, 0, 0);
            }
            return routes;
        }

        private static Route MakeRoute(LaneGraph g, List<int> segs, HashSet<string> ring)
        {
            var r = new Route { FirstRing = -1 };
            foreach (int id in segs)
            {
                var seg = g.Segments[id];
                bool onRing = seg.Kind == SegmentKind.Lane && ring.Contains(seg.SourceId);
                // Skip the first 20 m of the approach lane so the car starts well before the roundabout.
                for (double s = id == segs[0] ? Math.Max(0, seg.Length - 40) : 0; s < seg.Length; s += 0.2)
                {
                    var (p, h) = seg.Path.Sample(s);
                    if (onRing) { if (r.FirstRing < 0) r.FirstRing = r.Samples.Count; r.LastRing = r.Samples.Count; }
                    r.Samples.Add(new Sample { Pos = p, Heading = h, OnRing = onRing });
                }
            }
            // Turn measured as the rule does: the heading 12 m before the ring against the heading 10 m after leaving it.
            double a = r.Samples[Math.Max(0, r.FirstRing - 60)].Heading, z = r.Samples[Math.Min(r.Samples.Count - 1, r.LastRing + 50)].Heading;
            r.Turn = LaneGraph.Angle(z - a);
            return r;
        }

        private static List<RuleEvent> Drive(RoadPackGraph b, HashSet<string> ring, Route route, Func<int, int> indicatorAt, bool reversed = false)
        {
            var rule = new PackRoundaboutRule(b.Graph, ring);
            var events = new List<RuleEvent>();
            var samples = reversed ? route.Samples.AsEnumerable().Reverse().ToList() : route.Samples;
            double t = 0;
            for (int i = 0; i < samples.Count; i++, t += 0.2 / 8.0) // 8 m/s
            {
                var sm = samples[i];
                double h = reversed ? sm.Heading + Math.PI : sm.Heading;
                var ego = new CarState { X = sm.Pos.X, Z = sm.Pos.Z, Heading = h, SpeedMps = 8 };
                rule.OnFrame(new DriverFrame(t, ego, indicatorAt(i)), events);
            }
            // Drive a little way on so the car has left the roundabout for good.
            return events;
        }

        private static int ExitOf(RoadPackGraph b, HashSet<string> ring, Route route)
        {
            var rule = new PackRoundaboutRule(b.Graph, ring);
            var events = new List<RuleEvent>();
            double t = 0;
            foreach (var sm in route.Samples)
            {
                rule.OnFrame(new DriverFrame(t, new CarState { X = sm.Pos.X, Z = sm.Pos.Z, Heading = sm.Heading, SpeedMps = 8 }, 0), events);
                t += 0.025;
            }
            return rule.LastExitNumber;
        }

        /// <summary>The shortest real trip round the ring (not a brush with its edge) for the given exit numbers.</summary>
        private static Route Pick(RoadPackGraph b, HashSet<string> ring, List<Route> routes, Func<int, bool> exitNumber) =>
            routes.Where(r => r.LastRing - r.FirstRing >= 100).Where(r => exitNumber(ExitOf(b, ring, r))).OrderBy(r => r.Samples.Count).First();

        [Test]
        public void TheQueslettRoundaboutHasRoutesInEveryDirection()
        {
            var b = Build(out var ring);
            var routes = Routes(b, ring);
            Assert.That(ring, Is.Not.Empty);
            var exits = routes.Where(r => r.LastRing - r.FirstRing >= 100).Select(r => ExitOf(b, ring, r)).ToList();
            Assert.That(exits, Does.Contain(1), "first exits");
            Assert.That(exits, Does.Contain(2), "second exits");
            Assert.That(exits.Any(e => e >= 3), Is.True, "third or later exits");
        }

        [Test]
        public void SignallingCorrectlyEarnsGoodPracticeForEachKindOfExit()
        {
            var b = Build(out var ring);
            var routes = Routes(b, ring);
            var left = Pick(b, ring, routes, e => e == 1);
            var ahead = Pick(b, ring, routes, e => e == 2);
            var right = Pick(b, ring, routes, e => e == 3);

            var el = Drive(b, ring, left, i => i > left.FirstRing - 70 ? -1 : 0);                                        // left on approach, stays on
            Assert.That(Drive_Violations(el), Is.Empty, "left exit");
            Assert.That(el.Any(e => e.Outcome == RuleOutcome.GoodPractice), Is.True);

            var ea = Drive(b, ring, ahead, i => i > ahead.LastRing - 60 && i < ahead.LastRing + 10 ? -1 : 0);            // none on approach, left before leaving
            Assert.That(Drive_Violations(ea), Is.Empty, "straight on");

            var er = Drive(b, ring, right, i => i < right.FirstRing + 5 && i > right.FirstRing - 200 ? 1 : i > right.LastRing - 60 && i < right.LastRing + 10 ? -1 : 0);
            Assert.That(Drive_Violations(er), Is.Empty, "right exit");
        }

        private static List<RuleEvent> Drive_Violations(List<RuleEvent> e) => e.Where(x => x.Outcome == RuleOutcome.Violation).ToList();

        [Test]
        public void NoSignalsAtAllIsAFaultOnEveryExitButStraightOnApproach()
        {
            var b = Build(out var ring);
            var routes = Routes(b, ring);
            var left = Pick(b, ring, routes, e => e == 1);
            var ahead = Pick(b, ring, routes, e => e == 2);
            var right = Pick(b, ring, routes, e => e == 3);

            Assert.That(Drive_Violations(Drive(b, ring, left, _ => 0)).Select(e => e.RuleId), Is.EqualTo(new[] { RoundaboutRule.RuleSignalApproach }));
            Assert.That(Drive_Violations(Drive(b, ring, ahead, _ => 0)).Select(e => e.RuleId), Is.EqualTo(new[] { RoundaboutRule.RuleSignalExit }));
            Assert.That(Drive_Violations(Drive(b, ring, right, _ => 0)).Select(e => e.RuleId).OrderBy(x => x),
                Is.EqualTo(new[] { RoundaboutRule.RuleSignalApproach, RoundaboutRule.RuleSignalExit }.OrderBy(x => x)));
        }

        [Test]
        public void SignallingRightToGoStraightOnIsAFault()
        {
            var b = Build(out var ring);
            var ahead = Pick(b, ring, Routes(b, ring), e => e == 2);
            var e = Drive(b, ring, ahead, i => i < ahead.FirstRing + 5 && i > ahead.FirstRing - 200 ? 1 : i > ahead.LastRing - 60 && i < ahead.LastRing + 10 ? -1 : 0);
            Assert.That(Drive_Violations(e).Single().RuleId, Is.EqualTo(RoundaboutRule.RuleSignalApproach));
        }

        [Test]
        public void GoingAntiClockwiseIsDangerous()
        {
            var b = Build(out var ring);
            var route = Pick(b, ring, Routes(b, ring), e => e == 3);
            var e = Drive(b, ring, route, _ => 0, reversed: true);
            Assert.That(e.Any(x => x.RuleId == RoundaboutRule.RuleWrongWay && x.Severity == Severity.Dangerous), Is.True);
        }

        [Test]
        public void DrivingStraightPastTheRoundaboutNeverEntersTheRing()
        {
            var b = Build(out var ring);
            var rule = new PackRoundaboutRule(b.Graph, ring);
            var events = new List<RuleEvent>();
            var seg = b.Graph.Segments.First(s => s.Kind == SegmentKind.Lane && !ring.Contains(s.SourceId) && s.Length > 80);
            double t = 0;
            for (double s = 0; s < seg.Length; s += 0.2, t += 0.025)
            {
                var (p, h) = seg.Path.Sample(s);
                rule.OnFrame(new DriverFrame(t, new CarState { X = p.X, Z = p.Z, Heading = h, SpeedMps = 8 }, 0), events);
            }
            Assert.That(events, Is.Empty);
        }
    }
}
