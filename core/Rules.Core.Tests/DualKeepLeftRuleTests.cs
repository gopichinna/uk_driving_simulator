using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class DualKeepLeftRuleTests
    {
        private static RoadPackGraph Build()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return new RoadPackGraph(RoadPack.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "content", "cities", "m54-j2", "roadpack.json"))));
        }

        // A long 2+ lane one-way road at 40 mph or more; returns its lanes nearside first.
        private static List<Segment> Road(RoadPackGraph b, DualKeepLeftRule rule)
        {
            foreach (var seg in b.Graph.Segments.Where(s => s.Kind == SegmentKind.Lane && s.Group >= 0 && s.SpeedLimitMph >= 40 && s.Length >= 420))
            {
                var lanes = b.Graph.Segments.Where(s => s.Kind == SegmentKind.Lane && s.Group == seg.Group).ToList();
                if (lanes.Count < 2) continue;
                return lanes.OrderBy(l => rule.LaneIndex(l, l.Length / 2)).ToList();
            }
            throw new InvalidOperationException("no suitable road");
        }

        private static List<RuleEvent> Drive(RoadPackGraph b, DualKeepLeftRule rule, Segment lane, int indicator = 0, Func<Vec2, double, List<RoadUser>>? users = null, double speed = 13)
        {
            var events = new List<RuleEvent>();
            double t = 0;
            for (double s = 0; s < lane.Length - 130; s += speed * 0.05, t += 0.05)
            {
                var (p, h) = lane.Path.Sample(s);
                rule.OnFrame(new DriverFrame(t, new CarState { X = p.X, Z = p.Z, Heading = h, SpeedMps = speed }, indicator), users?.Invoke(p, h) ?? new List<RoadUser>(), events);
            }
            return events;
        }

        [Test]
        public void StayingInTheOffsideLaneForTwentySecondsIsAFault()
        {
            var b = Build(); var rule = new DualKeepLeftRule(b.Graph);
            var lanes = Road(b, rule);
            var e = Drive(b, rule, lanes[1]);
            Assert.That(e.Single().RuleId, Is.EqualTo(DualKeepLeftRule.RuleId));
            Assert.That(e.Single().Severity, Is.EqualTo(Severity.Driving));
        }

        [Test]
        public void LinksWithAClimbingLaneAreNotJudged()
        {
            var b = Build(); var rule = new DualKeepLeftRule(b.Graph);
            var lanes = Road(b, rule);
            rule.SkipLinks.Add(lanes[1].SourceId);
            Assert.That(Drive(b, rule, lanes[1]), Is.Empty);
        }

        [Test]
        public void TheLeftLaneIsFine()
        {
            var b = Build(); var rule = new DualKeepLeftRule(b.Graph);
            Assert.That(Drive(b, rule, Road(b, rule)[0]), Is.Empty);
        }

        [Test]
        public void OvertakingASlowerCarInTheLeftLaneIsFine()
        {
            var b = Build(); var rule = new DualKeepLeftRule(b.Graph);
            var lanes = Road(b, rule);
            // A slow car always 25 m ahead in the nearside lane.
            var e = Drive(b, rule, lanes[1], users: (p, h) =>
            {
                Vec2 fwd = Vec2.FromHeading(h), left = fwd.LeftNormal;
                return new List<RoadUser> { new RoadUser(1, p + fwd * 25 + left * 3.3, h, 8, false) };
            });
            Assert.That(e, Is.Empty);
        }

        [Test]
        public void IndicatingRightIsNotJudged()
        {
            var b = Build(); var rule = new DualKeepLeftRule(b.Graph);
            Assert.That(Drive(b, rule, Road(b, rule)[1], indicator: 1), Is.Empty);
        }

        [Test]
        public void SlowDrivingIsNotJudged()
        {
            var b = Build(); var rule = new DualKeepLeftRule(b.Graph);
            Assert.That(Drive(b, rule, Road(b, rule)[1], speed: 5), Is.Empty);
        }
    }
}
