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
        private sealed class Route { public List<Sample> Samples = new List<Sample>(); public List<int> Segs = new List<int>(); public double Turn; public int FirstRing, LastRing; }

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
            var r = new Route { FirstRing = -1, Segs = segs };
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

        // ---------------- lane choice ----------------

        private const string TwoLaneArm = "l_1107171330_0"; // Queslett arm: left lane serves exits 1 and 2, right lane serves 3 and 4

        private static (RoundaboutLaneData data, Func<int, (string, int)?> laneOf) LaneInfo(RoadPackGraph b)
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            var data = RoundaboutLaneData.FromJson(File.ReadAllText(Path.Combine(dir!.FullName, "content", "cities", "queslett_roundabout", "roundabout_lanes.json")));
            var map = new Dictionary<int, (string, int)>();
            foreach (var kv in b.LinkLanes)
            {
                for (int i = 0; i < kv.Value.forward.Count; i++) map[kv.Value.forward[i]] = (kv.Key, i);
                for (int i = 0; i < kv.Value.backward.Count; i++) map[kv.Value.backward[i]] = (kv.Key, i);
            }
            return (data, id => map.TryGetValue(id, out var v) ? v : ((string, int)?)null);
        }

        private static List<RuleEvent> DriveWithLanes(RoadPackGraph b, HashSet<string> ring, Route route)
        {
            var (data, laneOf) = LaneInfo(b);
            var rule = new PackRoundaboutRule(b.Graph, ring) { LaneData = data, ApproachLaneOf = laneOf };
            var events = new List<RuleEvent>();
            double t = 0;
            foreach (var sm in route.Samples)
            {
                rule.OnFrame(new DriverFrame(t, new CarState { X = sm.Pos.X, Z = sm.Pos.Z, Heading = sm.Heading, SpeedMps = 8 }, 0), events);
                t += 0.025;
            }
            return events;
        }

        private static Route Through(RoadPackGraph b, HashSet<string> ring, int armLane, Func<int, bool> exit) =>
            Routes(b, ring).Where(r => r.LastRing - r.FirstRing >= 100 && r.Segs.Contains(b.LinkLanes[TwoLaneArm].forward[armLane]) && exit(ExitOf(b, ring, r))).OrderBy(r => r.Samples.Count).First();

        [Test]
        public void TheLaneDataForTheTwoLaneArmLoads()
        {
            var b = Build(out _);
            var (data, _) = LaneInfo(b);
            var arm = data.ArmByLink(TwoLaneArm)!;
            Assert.That(arm.Lanes.Count, Is.EqualTo(2));
            Assert.That(RoundaboutLaneData.LaneFor(arm, 1), Is.EqualTo(0));
            Assert.That(RoundaboutLaneData.LaneFor(arm, 4), Is.EqualTo(1));
        }

        [Test]
        public void TheRightLaneForARightExitIsFine()
        {
            var b = Build(out var ring);
            var r = Through(b, ring, 1, e => e >= 3);
            Assert.That(DriveWithLanes(b, ring, r).Where(e => e.RuleId == RoundaboutRule.RuleApproachLane), Is.Empty);
        }

        [Test]
        public void TheLeftLaneForALeftExitIsFine()
        {
            var b = Build(out var ring);
            var r = Through(b, ring, 0, e => e == 1 || e == 2);
            Assert.That(DriveWithLanes(b, ring, r).Where(e => e.RuleId == RoundaboutRule.RuleApproachLane), Is.Empty);
        }

        [Test]
        public void EveryRouteTheLaneGraphAllowsIsFreeOfStayInLaneFaults()
        {
            // The data (ring lane to exit lane) is partly a guess from UK defaults, so check it never contradicts the lane graph itself.
            var b = Build(out var ring);
            int judged = 0;
            foreach (var route in Routes(b, ring).Where(r => r.LastRing - r.FirstRing >= 100))
            {
                var events = DriveWithLanes(b, ring, route);
                judged++;
                Assert.That(events.Where(e => e.RuleId == RoundaboutRule.RuleStayInLane), Is.Empty, "a legal route was faulted for changing lane");
            }
            Assert.That(judged, Is.GreaterThan(5));
        }

        [Test]
        public void ChangingLaneOnTheWayOutIsAFaultWhenTheArrowsSayOtherwise()
        {
            var b = Build(out var ring);
            var (_, laneOf) = LaneInfo(b);
            // Find a route that leaves by an arm with two lanes, then describe that arm with the ring lanes swapped.
            foreach (var route in Routes(b, ring).Where(r => r.LastRing - r.FirstRing >= 100))
            {
                int lastRing = route.Segs.FindLastIndex(id => b.Graph.Segments[id].Kind == SegmentKind.Lane && ring.Contains(b.Graph.Segments[id].SourceId));
                if (lastRing < 0 || lastRing + 2 >= route.Segs.Count) continue;
                var exitInfo = laneOf(route.Segs[lastRing + 2]);
                if (exitInfo == null || b.LinkLanes[exitInfo.Value.Item1].forward.Count < 2) continue;
                var swapped = RoundaboutLaneData.FromJson("{\"roundabouts\":[{\"entryArms\":[],\"exitArms\":[{\"armLinkId\":\"" + exitInfo.Value.Item1 + "\",\"exitLanes\":["
                    + "{\"lane\":0,\"fromRingLanes\":[1],\"source\":\"markings_guess\"},{\"lane\":1,\"fromRingLanes\":[0],\"source\":\"markings_guess\"}]}]}]}");
                var rule = new PackRoundaboutRule(b.Graph, ring) { LaneData = swapped, ApproachLaneOf = laneOf };
                var events = new List<RuleEvent>();
                double tm = 0;
                foreach (var sm in route.Samples)
                {
                    rule.OnFrame(new DriverFrame(tm, new CarState { X = sm.Pos.X, Z = sm.Pos.Z, Heading = sm.Heading, SpeedMps = 8 }, 0), events);
                    tm += 0.025;
                }
                Assert.That(events.Any(e => e.RuleId == RoundaboutRule.RuleStayInLane), Is.True);
                return;
            }
            Assert.Inconclusive("no route leaves by a two-lane arm in this pack");
        }

        [Test]
        public void TheLeftLaneForARightExitIsAFaultTellingYouToUseTheRightLane()
        {
            var b = Build(out var ring);
            var r = Through(b, ring, 0, e => e >= 3);
            var f = DriveWithLanes(b, ring, r).Single(e => e.RuleId == RoundaboutRule.RuleApproachLane);
            Assert.That(f.Severity, Is.EqualTo(Severity.Driving));
            Assert.That(f.Message, Does.Contain("right lane"));
        }

        [Test]
        public void WhenTheArrowsSayLeftLaneForARightExitTheRightLaneIsAFault()
        {
            // The pack's own lanes only let the right lane reach the later exits, so flip the arrows to test the other direction.
            var b = Build(out var ring);
            var (_, laneOf) = LaneInfo(b);
            var flipped = RoundaboutLaneData.FromJson("{\"roundabouts\":[{\"entryArms\":[{\"armLinkId\":\"" + TwoLaneArm + "\",\"exitCount\":4,\"entryLanes\":["
                + "{\"lane\":0,\"servesExits\":[3,4],\"source\":\"markings_guess\"},{\"lane\":1,\"servesExits\":[1,2],\"source\":\"markings_guess\"}]}]}]}");
            var r = Through(b, ring, 1, e => e >= 3);
            var rule = new PackRoundaboutRule(b.Graph, ring) { LaneData = flipped, ApproachLaneOf = laneOf };
            var events = new List<RuleEvent>();
            double t = 0;
            foreach (var sm in r.Samples)
            {
                rule.OnFrame(new DriverFrame(t, new CarState { X = sm.Pos.X, Z = sm.Pos.Z, Heading = sm.Heading, SpeedMps = 8 }, 0), events);
                t += 0.025;
            }
            Assert.That(events.Single(e => e.RuleId == RoundaboutRule.RuleApproachLane).Message, Does.Contain("left lane"));
        }

        [Test]
        public void WithoutLaneDataNoLaneFaultIsEverRaised()
        {
            var b = Build(out var ring);
            var r = Through(b, ring, 0, e => e >= 3);
            Assert.That(Drive(b, ring, r, _ => 0).Where(e => e.RuleId == RoundaboutRule.RuleApproachLane), Is.Empty);
        }

        [Test]
        public void PeopleOnRoadsWithPavementsAreNeverJudgedAsWalkingInTheRoad()
        {
            // On the Tettenhall pack about a quarter of the simulated pedestrians are drawn inside the lanes (their routes run over the road).
            // On roads that have pavements they must not count as people walking in the road.
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string c = Path.Combine(dir!.FullName, "content", "cities", "suburb_practice");
            var pack = RoadPack.Parse(File.ReadAllText(Path.Combine(c, "roadpack.json")));
            var b = new RoadPackGraph(pack);
            var paved = new HashSet<string>(pack.Links.Where(l => l.Sidewalk != "none").Select(l => l.Id));
            var rules = new TownRules(b.Graph, DrivingSide.Left, null, null, null, id => paved.Contains(id));
            var routes = b.LoadPedestrianRoutes(File.ReadAllText(Path.Combine(c, "pedestrian_routes.json")));
            var traffic = new TownTraffic(b.Graph, b.Signals, new TownTrafficParams { TargetCars = 2 }, 3);
            var peds = new TownPedestrians(b.Graph, routes, 16, 5);
            var away = new CarState { X = 1e6, Z = 1e6 };
            int inRoadOnPaved = 0, judged = 0, samples = 0;
            for (int i = 0; i < 50 * 200; i++)
            {
                peds.Step(0.02, traffic, away);
                traffic.Step(0.02, away, i * 0.02);
                if (i % 25 != 0) continue;
                foreach (var p in peds.People)
                {
                    samples++;
                    var seg = b.Graph.Nearest(p.Position, out _, out double d, lanesOnly: true);
                    if (seg != null && d <= 1.75 && paved.Contains(seg.SourceId)) inRoadOnPaved++;
                    if (rules.PedestrianPassing.RoadHeadingAt!(p.Position) != null) judged++;
                }
            }
            Assert.That(samples, Is.GreaterThan(1000));
            Assert.That(inRoadOnPaved, Is.GreaterThan(0), "the artefact this test guards against should actually occur on this pack");
            Assert.That(judged, Is.LessThan(inRoadOnPaved / 4 + 1), "people on roads with pavements should almost never be judged");
        }

        [Test]
        public void MiniRoundaboutsAreLeftOutOfTheOrdinaryTurnRules()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string c = Path.Combine(dir!.FullName, "content", "cities", "coventry");
            var b = new RoadPackGraph(RoadPack.Parse(File.ReadAllText(Path.Combine(c, "roadpack.json"))));
            var minis = RoadPackGraph.ParseMiniRoundabouts(File.ReadAllText(Path.Combine(c, "mini_roundabouts.json")));
            int without = new TownRules(b.Graph, DrivingSide.Left).TurnJunctionCount;
            int with = new TownRules(b.Graph, DrivingSide.Left, null, null, null, null, minis).TurnJunctionCount;
            Assert.That(minis.Count, Is.GreaterThan(0));
            Assert.That(with, Is.LessThan(without), "mini-roundabout nodes should no longer be watched as ordinary junctions");
        }

        [Test]
        public void TheOrdinaryTurnRulesDoNotFireAroundARoundabout()
        {
            // Without signals the roundabout signalling rules fault you (correctly), but the plain "left turn needs a signal" and
            // "right turn needs a gap" rules must stay out of it: every bend round the ring looks like a turn.
            var b = Build(out var ring);
            foreach (var route in Routes(b, ring))
            {
                var rules = new TownRules(b.Graph, DrivingSide.Left, ring);
                var events = new List<RuleEvent>();
                double t = 0;
                foreach (var sm in route.Samples)
                {
                    rules.OnFrame(new DriverFrame(t, new CarState { X = sm.Pos.X, Z = sm.Pos.Z, Heading = sm.Heading, SpeedMps = 8 }, 0),
                        new List<LightState>(), new List<Pedestrian>(), new List<RoadUser>(), events);
                    t += 0.025;
                }
                // From the moment of entering the ring until the car has left it (a left turn at a different junction on the way in is a different matter).
                double from = route.FirstRing * 0.025, to = (route.LastRing + 20) * 0.025;
                Assert.That(events.Where(e => (e.RuleId == LeftTurnSignalRule.RuleId || e.RuleId == RightTurnGapRule.RuleId) && e.Time >= from && e.Time <= to), Is.Empty);
            }
        }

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
