using LToLocal.Rules;
using LToLocal.Sim;

namespace Rules.Core.Tests;

public class SpeedHumpRuleTests
{
    private static readonly Hump[] Humps = { new Hump(new Vec2(0, 0), System.Math.PI / 2, 3.6, 7, 0.09) };

    private static List<RuleEvent> Cross(double mph)
    {
        var rule = new SpeedHumpRule(Humps);
        var events = new List<RuleEvent>();
        for (double x = -10; x <= 10; x += 0.2)
            rule.OnFrame(new DriverFrame(x, new CarState { X = x, Z = 0, Heading = System.Math.PI / 2, SpeedMps = mph / 2.236936 }, 0), events);
        return events;
    }

    [Test] public void SlowIsGoodPractice() { var e = Cross(10); Assert.That(e, Has.Count.EqualTo(1)); Assert.That(e[0].Outcome, Is.EqualTo(RuleOutcome.GoodPractice)); }
    [Test] public void AbitFastIsMinor() { var e = Cross(20); Assert.That(e, Has.Count.EqualTo(1)); Assert.That(e[0].Severity, Is.EqualTo(Severity.Driving)); }
    [Test] public void VeryFastIsSerious() { var e = Cross(35); Assert.That(e, Has.Count.EqualTo(1)); Assert.That(e[0].Severity, Is.EqualTo(Severity.Serious)); Assert.That(e[0].Source, Does.Contain("153")); }

    [Test]
    public void HeightRisesToTheMiddleAndIsZeroOutside()
    {
        Assert.That(Humps[0].HeightAt(new Vec2(0, 0)), Is.EqualTo(0.09).Within(1e-9));
        Assert.That(Humps[0].HeightAt(new Vec2(5, 0)), Is.EqualTo(0));
        Assert.That(Humps[0].HeightAt(new Vec2(1.0, 0)), Is.InRange(0.01, 0.09));
    }

    [Test]
    public void TheTownHasHumpsOnChurchStreet()
    {
        var geo = new TownGeometry();
        Assert.That(geo.Humps, Has.Count.EqualTo(3));
        foreach (var h in geo.Humps) Assert.That(geo.Graph.Nearest(h.Centre, out _, out double d, lanesOnly: true), Is.Not.Null);
    }
}
