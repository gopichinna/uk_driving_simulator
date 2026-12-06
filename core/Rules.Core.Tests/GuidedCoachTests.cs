using System.Collections.Generic;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class GuidedCoachTests
    {
        // A straight 300 m lane along +z that ends at a junction with the given control.
        private static (LaneGraph g, GuidedCoach c) Road(LineControl control)
        {
            var g = new LaneGraph();
            int node = g.AddNode("j", new Vec2(0, 300));
            g.AddLane("approach", new[] { new Vec2(0, 0), new Vec2(0, 300) }, 30, node, control);
            return (g, new GuidedCoach(g));
        }

        private static List<string> Drive(GuidedCoach c, double speed = 12)
        {
            var said = new List<string>();
            for (double z = 5; z < 296; z += speed * 0.05)
            {
                c.Update(new CarState { X = 0, Z = z, Heading = 0, SpeedMps = speed }, z / speed);
                if (c.Fresh) said.Add($"{c.Current!.Id}@{z:0}");
            }
            return said;
        }

        [TestCase(LineControl.Signals, "coach.lights")]
        [TestCase(LineControl.GiveWay, "coach.giveway")]
        [TestCase(LineControl.Stop, "coach.stop")]
        [TestCase(LineControl.None, "coach.junction")]
        public void SaysWhatIsAheadOnceBeforeTheJunction(LineControl control, string id)
        {
            var (_, c) = Road(control);
            var said = Drive(c);
            Assert.That(said, Has.Count.EqualTo(1));
            Assert.That(said[0], Does.StartWith(id));
            double z = double.Parse(said[0].Split('@')[1]);
            Assert.That(300 - z, Is.InRange(40, 91), "given while there is still time to act");
        }

        [Test]
        public void LightSaysLessAndLaterAndOffSaysNothing()
        {
            var (_, full) = Road(LineControl.None);
            var (_, light) = Road(LineControl.None);
            light.Level = CoachLevel.Light;
            var (_, off) = Road(LineControl.Signals);
            off.Level = CoachLevel.Off;
            Assert.That(Drive(full), Has.Count.EqualTo(1));
            Assert.That(Drive(light), Is.Empty, "light level skips the plain junction prompt");
            Assert.That(Drive(off), Is.Empty);
            var (_, lightLights) = Road(LineControl.Signals);
            lightLights.Level = CoachLevel.Light;
            var said = Drive(lightLights);
            Assert.That(said, Has.Count.EqualTo(1));
            Assert.That(300 - double.Parse(said[0].Split('@')[1]), Is.LessThanOrEqualTo(51), "and later than at the full level");
        }

        [Test]
        public void SaysNothingWhenStationaryAndAgainOnTheNextApproach()
        {
            var (_, c) = Road(LineControl.Signals);
            for (int i = 0; i < 50; i++) c.Update(new CarState { X = 0, Z = 280, Heading = 0, SpeedMps = 0 }, i * 0.1);
            Assert.That(c.Current, Is.Null);
            Assert.That(Drive(c), Has.Count.EqualTo(1));
            c.Reset();
            Assert.That(Drive(c), Has.Count.EqualTo(1));
        }

        [Test]
        public void TheRealScriptLoadsAndItsWordsAndVoiceKeysAreUsed()
        {
            var dir = new System.IO.DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
            while (dir != null && !System.IO.Directory.Exists(System.IO.Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            var script = CoachScript.FromJson(System.IO.File.ReadAllText(System.IO.Path.Combine(dir!.FullName, "content", "coach", "prompts.json")));
            Assert.That(script.Prompts.Count, Is.EqualTo(10));
            Assert.That(script.Get("coach.junction")!.Levels, Does.Contain("light"));
            foreach (var p in script.Prompts.Values)
                Assert.That(System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "content", "audio", "voice", "en", "voice." + p.Id + ".wav")), Is.True, p.Id);

            var g = new LaneGraph();
            int node = g.AddNode("j", new Vec2(0, 300));
            g.AddLane("a", new[] { new Vec2(0, 0), new Vec2(0, 300) }, 30, node, LineControl.None);
            var c = new GuidedCoach(g, null, script);
            var said = Drive(c);
            Assert.That(said, Has.Count.EqualTo(1));
            Assert.That(c.Current!.Text, Is.EqualTo(script.Get("coach.junction")!.Text));
            Assert.That(c.Current.VoiceKey, Is.EqualTo("voice.coach.junction"));
        }
    }
}
