using LToLocal.Rules;
using LToLocal.Sim;

namespace Rules.Core.Tests;

public class HorsePassingRuleTests
{
    // The horse walks north along x = 0; the car overtakes in the lane to the side at a set speed and offset.
    private static List<RuleEvent> Overtake(double mph, double offsetM)
    {
        var rule = new HorsePassingRule();
        var events = new List<RuleEvent>();
        double mps = mph / 2.236936, horseZ = 0;
        for (double t = 0; t < 40; t += 0.05)
        {
            horseZ += 2.2 * 0.05;
            double carZ = -30 + mps * t;
            var users = new[] { new RoadUser(1, new Vec2(0, horseZ), 0, 2.2, true, 2.6, isHorse: true) };
            rule.OnFrame(new DriverFrame(t, new CarState { X = offsetM, Z = carZ, Heading = 0, SpeedMps = mps }, 0), users, events);
        }
        return events;
    }

    [Test] public void SlowAndWideIsGood() { var e = Overtake(8, 3.6); Assert.That(e, Has.Count.EqualTo(1)); Assert.That(e[0].Outcome, Is.EqualTo(RuleOutcome.GoodPractice)); }
    [Test] public void FastIsSerious() { var e = Overtake(16, 3.6); Assert.That(e, Has.Count.EqualTo(1)); Assert.That(e[0].Severity, Is.EqualTo(Severity.Serious)); Assert.That(e[0].Source, Does.Contain("215")); }
    [Test] public void TooCloseIsDangerous() { var e = Overtake(8, 1.7); Assert.That(e, Has.Count.EqualTo(1)); Assert.That(e[0].Severity, Is.EqualTo(Severity.Dangerous)); }

    [Test]
    public void TheHornNearAHorseIsAFault()
    {
        var rule = new HorsePassingRule();
        var events = new List<RuleEvent>();
        var users = new[] { new RoadUser(1, new Vec2(0, 30), 0, 2.2, true, 2.6, isHorse: true) };
        rule.OnHorn(new DriverFrame(5, new CarState { X = 1, Z = 0, SpeedMps = 5 }, 0), users, events);
        Assert.That(events, Has.Count.EqualTo(1));
        Assert.That(events[0].Outcome, Is.EqualTo(RuleOutcome.Violation));
    }

    [Test]
    public void CyclistRuleIgnoresHorses()
    {
        var rule = new CyclistPassingRule();
        var events = new List<RuleEvent>();
        for (double t = 0; t < 30; t += 0.05)
            rule.OnFrame(new DriverFrame(t, new CarState { X = 1.2, Z = -20 + 8 * t, SpeedMps = 8 }, 0), new[] { new RoadUser(1, new Vec2(0, 2.2 * t), 0, 2.2, true, 2.6, isHorse: true) }, events);
        Assert.That(events, Is.Empty);
    }
}
