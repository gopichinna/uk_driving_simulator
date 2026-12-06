using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    public class EmergencyStopRuleTests
    {
        // Cruise at 13 m/s, the signal at t = 1, then brake after `react` seconds at `decel`, drifting sideways by `veer` m over the stop.
        private static List<RuleEvent> Run(double react, double decel, double veer = 0, double speed = 13)
        {
            var rule = new EmergencyStopRule();
            var events = new List<RuleEvent>();
            double z = 0, v = speed, dt = 0.02, signalAt = 1;
            for (double t = 0; t < 14; t += dt)
            {
                var f = new DriverFrame(t, new CarState { X = veer * Clamp01((t - signalAt) / 3), Z = z, Heading = 0, SpeedMps = v }, 0);
                if (System.Math.Abs(t - signalAt) < dt / 2) rule.Signal(f);
                rule.OnFrame(f, events);
                if (t >= signalAt + react) v = System.Math.Max(0, v - decel * dt);
                z += v * dt;
            }
            return events;
        }

        private static double Clamp01(double x) => x < 0 ? 0 : x > 1 ? 1 : x;

        [Test]
        public void AQuickStraightStopIsGoodPractice()
        {
            var e = Run(0.7, 7);
            Assert.That(e, Has.Count.EqualTo(1));
            Assert.That(e[0].Outcome, Is.EqualTo(RuleOutcome.GoodPractice));
        }

        [Test]
        public void ASlowReactionIsAFaultAndAVerySlowOneIsSerious()
        {
            Assert.That(Run(1.8, 7)[0].Severity, Is.EqualTo(Severity.Driving));
            Assert.That(Run(3.0, 7)[0].Severity, Is.EqualTo(Severity.Serious));
        }

        [Test]
        public void GentleBrakingTakesTooLongAndSwervingIsAFault()
        {
            Assert.That(Run(0.7, 3.0)[0].Severity, Is.EqualTo(Severity.Driving));       // about 1.7 times the distance a good stop needs
            Assert.That(Run(0.7, 2.3)[0].Severity, Is.EqualTo(Severity.Serious));      // over twice the distance
            var swerve = Run(0.7, 7, veer: 2.2);
            Assert.That(swerve[0].Severity, Is.EqualTo(Severity.Serious));
            Assert.That(swerve[0].Message, Does.Contain("swerved"));
        }

        [Test]
        public void NotStoppingAtAllIsDangerousAndTheSignalNeedsRealSpeed()
        {
            var none = Run(100, 0);
            Assert.That(none.Single().Severity, Is.EqualTo(Severity.Dangerous));
            var slow = Run(0.7, 7, speed: 2);
            Assert.That(slow, Is.Empty, "no exercise when you are barely moving");
        }
    }
}
