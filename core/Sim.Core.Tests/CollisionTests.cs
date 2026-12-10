using LToLocal.Sim;

namespace Sim.Core.Tests;

public class CollisionTests
{
    [Test] public void CarsNoseToTailTouch() => Assert.That(CrashCheck.BoxesOverlap(new Vec2(0, 0), 0, 4.2, 1.8, new Vec2(0, 4.0), 0, 4.2, 1.8), Is.True);
    [Test] public void CarsWellApartDoNot() => Assert.That(CrashCheck.BoxesOverlap(new Vec2(0, 0), 0, 4.2, 1.8, new Vec2(0, 9), 0, 4.2, 1.8), Is.False);
    [Test] public void CarsSideBySideInLanesDoNot() => Assert.That(CrashCheck.BoxesOverlap(new Vec2(0, 0), 0, 4.2, 1.8, new Vec2(3.0, 0), 0, 4.2, 1.8), Is.False);
    [Test] public void APersonBesideTheCarIsHit() => Assert.That(CrashCheck.BoxHitsCircle(new Vec2(0, 0), 0, 4.2, 1.8, new Vec2(1.1, 0), 0.4), Is.True);
    [Test] public void APersonOnThePavementIsNot() => Assert.That(CrashCheck.BoxHitsCircle(new Vec2(0, 0), 0, 4.2, 1.8, new Vec2(3.5, 0), 0.4), Is.False);

    [Test]
    public void ReverseMovesTheCarBackwardsAndSlowly()
    {
        var p = new CarParams(); var s = new CarState();
        for (int i = 0; i < 500; i++) s = CarModel.Step(s, new CarControls(0, 1, 0, true), p, 0.02);
        Assert.That(s.Reversing, Is.True);
        Assert.That(s.Z, Is.LessThan(-5));
        Assert.That(s.SpeedMps, Is.LessThanOrEqualTo(p.ReverseTopSpeedMps + 0.01));
    }

    [Test]
    public void TheGearDoesNotChangeWhileMovingFast()
    {
        var p = new CarParams(); var s = new CarState { SpeedMps = 10 };
        s = CarModel.Step(s, new CarControls(0, 0, 0, true), p, 0.02);
        Assert.That(s.Reversing, Is.False);
    }
}
