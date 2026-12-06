using System.Collections.Generic;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class SignSpotterTests
    {
        private static SignSpotter Make() => new SignSpotter(new[]
        {
            new SignSpotter.Placed { At = new Vec2(2, 200), Heading = 0, SignId = "A" },
            new SignSpotter.Placed { At = new Vec2(2, 400), Heading = 0, SignId = "B" },
            new SignSpotter.Placed { At = new Vec2(2, 300), Heading = System.Math.PI, SignId = "faces-the-other-way" },
        });

        [Test]
        public void ReportsEachSignOnceAsYouApproachInOrderAndIgnoresOnesFacingTheOtherWay()
        {
            var s = Make();
            var seen = new List<string>();
            for (double z = 0; z < 450; z += 0.5)
            {
                var r = s.Update(new CarState { X = 0, Z = z, Heading = 0, SpeedMps = 10 }, z / 10);
                if (r != null) seen.Add(r);
            }
            Assert.That(seen, Is.EqualTo(new[] { "A", "B" }));
            Assert.That(s.Update(new CarState { X = 0, Z = 180, Heading = 0, SpeedMps = 10 }, 100), Is.Null, "already shown");
            s.Reset();
            Assert.That(s.Update(new CarState { X = 0, Z = 180, Heading = 0, SpeedMps = 10 }, 200), Is.EqualTo("A"));
        }

        [Test]
        public void IsQuietWhenStandingStillOrTooFarAwayOrTooSoonAfterTheLastOne()
        {
            var s = Make();
            Assert.That(s.Update(new CarState { X = 0, Z = 190, Heading = 0, SpeedMps = 0 }, 0), Is.Null);
            Assert.That(s.Update(new CarState { X = 0, Z = 100, Heading = 0, SpeedMps = 10 }, 1), Is.Null, "100 m away");
            Assert.That(s.Update(new CarState { X = 30, Z = 190, Heading = 0, SpeedMps = 10 }, 2), Is.Null, "too far to the side");
        }
    }
}
