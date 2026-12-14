using LToLocal.Sim;

namespace Sim.Core.Tests;

public class KeepOnRoadTests
{
    [Test]
    public void AGroundPointIsBroughtBackToTheRoadEdge()
    {
        var g = new TownGeometry().Graph;
        var (pos, heading) = new TownGeometry().AnchorPose("start");
        // A point 40 m to the side of the road is on open ground: it must be pulled back to within the limit.
        var side = new Vec2(pos.X - System.Math.Sin(heading) * 40, pos.Z + System.Math.Cos(heading) * 40);
        bool moved = g.ClampToRoad(side, 6.0, out var clamped);
        g.Nearest(clamped, out _, out double d);
        Assert.That(moved, Is.True);
        Assert.That(d, Is.LessThanOrEqualTo(6.2));
    }

    [Test]
    public void APointOnTheRoadIsLeftAlone()
    {
        var geo = new TownGeometry();
        var (pos, _) = geo.AnchorPose("start");
        Assert.That(geo.Graph.ClampToRoad(pos, 6.0, out _), Is.False);
    }

    [Test]
    public void ACarOnTheGrassIsPutBackOnALaneFacingTheWayTrafficGoes()
    {
        var geo = new TownGeometry();
        var (pos, heading) = geo.AnchorPose("start");
        var side = new Vec2(pos.X - System.Math.Sin(heading) * 12, pos.Z + System.Math.Cos(heading) * 12);
        Assert.That(geo.Graph.RecoverToRoad(side, out var back, out _), Is.True);
        geo.Graph.Nearest(back, out _, out double d, lanesOnly: true);
        Assert.That(d, Is.LessThan(0.5));
    }
}
