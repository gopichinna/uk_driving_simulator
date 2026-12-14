using LToLocal.Rules;

namespace Rules.Core.Tests;

public class ScenarioLimitTests
{
    private static ScenarioDef Make(string json) => ScenarioDef.FromJson(json);

    [Test]
    public void ADriveThatEndsAtAFinishPointIsExpectedToTakeAboutThatLong()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":90,\"events\":[{\"type\":\"finish_at\",\"anchor\":\"x\",\"offsetM\":160}]}");
        Assert.That(s.EndsAtPlace, Is.True);
        Assert.That(s.ExpectedSeconds, Is.InRange(25, 35));
        Assert.That(s.LimitSeconds, Is.EqualTo(90));
    }

    [Test]
    public void AFinishAfterTimeShorterThanTheLimitWins()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":300,\"events\":[{\"type\":\"finish_after_s\",\"seconds\":180}]}");
        Assert.That(s.EndsAtPlace, Is.False);
        Assert.That(s.LimitSeconds, Is.EqualTo(180));
        Assert.That(s.ExpectedSeconds, Is.EqualTo(180));
        Assert.That(new ScenarioDirector(s).TimeLeft, Is.EqualTo(180));
    }

    [Test]
    public void ATimedDriveWhereTheCarNeverMovedIsNotCompleted()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":20,\"events\":[]}");
        var d = new ScenarioDirector(s);
        var car = new LToLocal.Sim.CarState { X = 10, Z = 10 };
        for (int i = 0; i < 25 * 50 && !d.Finished; i++) d.Step(0.02, null!, car);
        Assert.That(d.Finished, Is.True);
        Assert.That(d.Completed, Is.False);
        Assert.That(d.Note, Does.Contain("hardly moved"));
    }

    [Test]
    public void ATimedDriveWhereTheCarMovedIsCompletedWhenTimeIsUp()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":20,\"events\":[]}");
        var d = new ScenarioDirector(s);
        var car = new LToLocal.Sim.CarState { X = 10, Z = 10 };
        for (int i = 0; i < 25 * 50 && !d.Finished; i++) { car.Z += 0.1; d.Step(0.02, null!, car); }
        Assert.That(d.Completed, Is.True);
    }

    [Test]
    public void BeingPlacedAtTheStartIsNotDriving()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":20,\"events\":[]}");
        var d = new ScenarioDirector(s);
        d.Start(null!, new LToLocal.Sim.CarState { X = 0, Z = 0 });
        var car = new LToLocal.Sim.CarState { X = 500, Z = 500 };   // the course moves the car to its anchor after the director starts
        for (int i = 0; i < 25 * 50 && !d.Finished; i++) d.Step(0.02, null!, car);
        Assert.That(d.Completed, Is.False);
    }
}
