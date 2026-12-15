using System;
using LToLocal.Sim;

namespace Sim.Core.Tests;

public class StartSafetyTests
{
    private const double Dt = FixedStepClock.DefaultStepSeconds;

    private static CarState StartOf(RoundaboutGeometry g)
    {
        var (pos, heading) = g.Entry[2].Sample(25);   // the south arm, as RoundaboutCourse.StartState
        return new CarState { X = pos.X, Z = pos.Z, Heading = heading };
    }

    [Test]
    public void RoundaboutTrafficCanBeClearedAroundTheStart()
    {
        var g = new RoundaboutGeometry(new Vec2(0, 0));
        var t = new RoundaboutTraffic(g, new RoundaboutTrafficParams { TargetCars = 10 }, seed: 2026);
        var away = new CarState { X = 1000, Z = 1000 };
        for (int i = 0; i < 50 * 40; i++) t.Step(Dt, away);
        var start = StartOf(g);
        var s = new Vec2(start.X, start.Z);
        t.RemoveNear(s, 45);
        foreach (var c in t.Cars) Assert.That((c.Position - s).Length, Is.GreaterThanOrEqualTo(45));
    }

    [Test]
    public void NothingTouchesAParkedPlayerAtTheRoundaboutStart()
    {
        var g = new RoundaboutGeometry(new Vec2(0, 0));
        var t = new RoundaboutTraffic(g, new RoundaboutTrafficParams { TargetCars = 10 }, seed: 2026);
        var away = new CarState { X = 1000, Z = 1000 };
        for (int i = 0; i < 50 * 40; i++) t.Step(Dt, away);
        var start = StartOf(g);
        var s = new Vec2(start.X, start.Z);
        t.RemoveNear(s, 45);
        for (int i = 0; i < 50 * 20; i++)
        {
            t.Step(Dt, start);
            foreach (var c in t.Cars)
                Assert.That(CrashCheck.BoxesOverlap(s, start.Heading, CrashCheck.CarLengthM, CrashCheck.CarWidthM, c.Position, c.Heading, c.LengthM, c.IsCyclist ? 0.7 : 1.8), Is.False, $"a vehicle touched the player at step {i}");
        }
    }

    [Test]
    public void TwoLaneRoundaboutTrafficCanBeClearedAroundTheStart()
    {
        var g = new TwoLaneRoundaboutGeometry(new Vec2(0, 0));
        var t = new TwoLaneRoundaboutTraffic(g, new TwoLaneTrafficParams { TargetCars = 12 }, seed: 2026);
        var away = new CarState { X = 1000, Z = 1000 };
        for (int i = 0; i < 50 * 40; i++) t.Step(Dt, away);
        var (pos, _) = g.Entry[2, 0].Sample(25);
        var s = pos;
        t.RemoveNear(s, 45);
        foreach (var c in t.Cars) Assert.That((c.Position - s).Length, Is.GreaterThanOrEqualTo(45));
    }

    [Test]
    public void ACarDrivingAwayIsSeparatingAndOneComingTowardsIsNot()
    {
        var me = new Vec2(0, 0);
        var ahead = new Vec2(0, 4);
        // they drive north at 10 m/s, I sit still: the gap opens
        Assert.That(CrashCheck.IsSeparating(me, 0, 0, ahead, 0, 10), Is.True);
        // they drive south at me: the gap closes
        Assert.That(CrashCheck.IsSeparating(me, 0, 0, ahead, Math.PI, 10), Is.False);
        // both stopped: no one is moving away
        Assert.That(CrashCheck.IsSeparating(me, 0, 0, ahead, 0, 0), Is.False);
        // I am driving into the back of a slower car ahead: closing
        Assert.That(CrashCheck.IsSeparating(me, 0, 10, ahead, 0, 3), Is.False);
        // a faster car ahead pulling away from me
        Assert.That(CrashCheck.IsSeparating(me, 0, 3, ahead, 0, 10), Is.True);
    }
}
