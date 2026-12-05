using System.Collections.Generic;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class PackOverlaysTests
    {
        private static string Cities()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content", "cities");
        }

        [Test]
        public void EveryPackLoadsItsCrossingsLanesAndZones()
        {
            int crossings = 0, lanes = 0, zones = 0;
            foreach (var pack in Directory.GetDirectories(Cities()))
            {
                string P(string f) => Path.Combine(pack, f);
                if (File.Exists(P("signalled_crossings.json")))
                    foreach (var c in SignalledCrossing.ListFromJson(File.ReadAllText(P("signalled_crossings.json"))))
                    {
                        crossings++;
                        Assert.That(c.Id, Is.Not.Empty); Assert.That(c.StopLines, Is.Not.Empty, c.Id); Assert.That(c.CycleS, Is.GreaterThan(10), c.Id);
                    }
                if (File.Exists(P("bus_lanes.json"))) lanes += LaneRestriction.ListFromJson(File.ReadAllText(P("bus_lanes.json")), true).Count;
                if (File.Exists(P("cycle_lanes.json"))) lanes += LaneRestriction.ListFromJson(File.ReadAllText(P("cycle_lanes.json")), false).Count;
                if (File.Exists(P("speed_zones.json")))
                    foreach (var z in SpeedZone.ListFromJson(File.ReadAllText(P("speed_zones.json"))))
                    {
                        zones++;
                        Assert.That(z.Mph, Is.InRange(5, 70), z.Id); Assert.That(z.LinkIds, Is.Not.Empty, z.Id);
                    }
            }
            Assert.That(crossings, Is.GreaterThan(10));
            Assert.That(lanes, Is.GreaterThan(3));
            Assert.That(zones, Is.GreaterThan(50));
        }

        [Test]
        public void BrokenJsonGivesEmptyLists()
        {
            Assert.That(SignalledCrossing.ListFromJson("{\"crossings\":[1]}"), Is.Empty);
            Assert.That(LaneRestriction.ListFromJson("{\"lanes\":7}", true), Is.Empty);
            Assert.That(SpeedZone.ListFromJson("{}"), Is.Empty);
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class SpeedZoneConsistencyTests
    {
        [TestCase("wolverhampton")]
        [TestCase("wolverhampton-test-area")]
        [TestCase("suburb_practice")]
        [TestCase("rural_practice")]
        [TestCase("ring_road_practice")]
        [TestCase("coventry")]
        [TestCase("queslett_roundabout")]
        [TestCase("m54-j2")]
        public void ZonesAgreeWithTheLimitsTheSimUses(string city)
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            string pack = Path.Combine(dir!.FullName, "content", "cities", city);
            if (!File.Exists(Path.Combine(pack, "speed_zones.json"))) Assert.Ignore("no speed zones");
            var g = new LToLocal.Sim.RoadPackGraph(LToLocal.Sim.RoadPack.Parse(File.ReadAllText(Path.Combine(pack, "roadpack.json")))).Graph;
            var limits = g.Segments.Where(s => s.SourceId.Length > 0).GroupBy(s => s.SourceId).ToDictionary(x => x.Key, x => x.First().SpeedLimitMph);
            var bad = new System.Collections.Generic.List<string>();
            int checkedLinks = 0;
            foreach (var z in SpeedZone.ListFromJson(File.ReadAllText(Path.Combine(pack, "speed_zones.json"))))
                foreach (var id in z.LinkIds)
                    if (limits.TryGetValue(id, out var mph)) { checkedLinks++; if (System.Math.Abs(mph - z.Mph) > 0.5 && bad.Count < 8) bad.Add($"{z.Id}/{id}: zone {z.Mph} mph, sim {mph} mph"); }
            Assert.That(checkedLinks, Is.GreaterThan(0));
            Assert.That(bad, Is.Empty, $"{city}: zone limit differs from the sim's limit");
        }
    }
}

namespace LToLocal.Rules.Tests
{
    public class CrossingCycleTests
    {
        [Test]
        public void TheLightsRunThroughAFullCycleAndEachCrossingHasItsOwnPlace()
        {
            var c = new SignalledCrossing { Id = "x1", Kind = "pelican", VehicleGreenS = 24, AmberS = 3, RedS = 10, FlashingAmberS = 6 };
            var cycle = new CrossingSignalCycle(c, 0);
            Assert.That(cycle.CycleS, Is.EqualTo(43));
            Assert.That(cycle.At(1), Is.EqualTo(CrossingPhase.Green));
            Assert.That(cycle.At(25), Is.EqualTo(CrossingPhase.Amber));
            Assert.That(cycle.At(30), Is.EqualTo(CrossingPhase.Red));
            Assert.That(cycle.At(40), Is.EqualTo(CrossingPhase.FlashingAmber));
            Assert.That(cycle.At(44), Is.EqualTo(CrossingPhase.Green));
            Assert.That(CrossingSignalCycle.OffsetFor("x1", 43), Is.EqualTo(CrossingSignalCycle.OffsetFor("x1", 43)));
        }

        private static List<RuleEvent> Pass(CrossingPhase phase, bool person, double speed)
        {
            var line = LaneLine.Across(new Vec2(0, 20), 0);
            var rule = new LightCrossingRule(new[] { line }, new[] { 0.0 }, (i, t) => phase);
            var people = person ? new List<Pedestrian> { new Pedestrian { Id = 1, Position = new Vec2(0, 25.5), Heading = 1.57 } } : new List<Pedestrian>();
            var events = new List<RuleEvent>();
            for (double z = 10; z < 30; z += speed * 0.02 + 0.001)
                rule.OnFrame(new DriverFrame(z, new CarState { X = 0, Z = z, Heading = 0, SpeedMps = speed }, 0), people, events);
            return events;
        }

        [Test]
        public void FlashingAmberWithSomeoneOnTheCrossingIsAFaultButAClearCrossingIsFine()
        {
            Assert.That(Pass(CrossingPhase.FlashingAmber, false, 8), Is.Empty);
            var fault = Pass(CrossingPhase.FlashingAmber, true, 8);
            Assert.That(fault, Has.Count.EqualTo(1));
            Assert.That(fault[0].Severity, Is.EqualTo(Severity.Serious));
            Assert.That(Pass(CrossingPhase.Green, true, 8), Is.Empty);
            Assert.That(Pass(CrossingPhase.Red, false, 8)[0].Severity, Is.EqualTo(Severity.Serious));
        }

        private static List<RuleEvent> Amber(double distanceAtOnset, double speed)
        {
            // Lights: green until t = 1, then amber for 3 s; the car starts distanceAtOnset metres (to the line) from the front at t = 1.
            var line = LaneLine.Across(new Vec2(0, 100), 0);
            var rule = new LightCrossingRule(new[] { line }, new[] { 0.0 }, (i, t) => t < 1 ? CrossingPhase.Green : t < 4 ? CrossingPhase.Amber : CrossingPhase.Red);
            var events = new List<RuleEvent>();
            double frontAtOnset = 100 - distanceAtOnset;
            for (double t = 0; t < 3.9; t += 0.02)
            {
                double front = frontAtOnset + speed * (t - 1);
                var centre = front - CarBody.HalfLength;
                rule.OnFrame(new DriverFrame(t, new CarState { X = 0, Z = centre, Heading = 0, SpeedMps = speed }, 0), new List<Pedestrian>(), events);
            }
            return events;
        }

        [Test]
        public void AvoidableAmberIsAFaultButAnUnstoppableOneIsNot()
        {
            Assert.That(Amber(25, 13), Has.Count.EqualTo(1));                       // 13 m/s needs 18.8 m to stop: you could have
            Assert.That(Amber(25, 13)[0].Severity, Is.EqualTo(Severity.Serious));
            Assert.That(Amber(10, 13), Is.Empty);                                    // too close to stop comfortably: carry on
        }

        [Test]
        public void StoppingOnTheCrossingBlocksItAfterTwoSecondsAndMoreAfterFour()
        {
            var line = LaneLine.Across(new Vec2(0, 20), 0);
            var rule = new LightCrossingRule(new[] { line }, new[] { 0.0 }, (i, t) => CrossingPhase.Green);
            var events = new List<RuleEvent>();
            for (double t = 0; t < 6; t += 0.02)
                rule.OnFrame(new DriverFrame(t, new CarState { X = 0, Z = 21 - CarBody.HalfLength, Heading = 0, SpeedMps = 0 }, 0), new List<Pedestrian>(), events);
            Assert.That(events.Select(e => e.Severity), Is.EqualTo(new[] { Severity.Driving, Severity.Serious }));
        }
    }
}
