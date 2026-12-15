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

    /// <summary>A world with a "start" anchor and a "finish" anchor 100 m north, recording what the director asked it to place.</summary>
    private sealed class FakeWorld : IScenarioWorld
    {
        public double ParkedOffset = double.NaN, CyclistOffset = double.NaN, SlowOffset = double.NaN;
        public bool TryLocate(string name, out LToLocal.Sim.Vec2 position, out double heading)
        {
            heading = 0;
            position = name == "finish" ? new LToLocal.Sim.Vec2(0, 100) : new LToLocal.Sim.Vec2(0, 0);
            return name == "start" || name == "finish";
        }
        public void SetTrafficDensity(double value01) { }
        public void PedestrianWaits(string crossing) { }
        public void PedestrianStepsOut(string crossing) { }
        public void CarEmerges(string junction, double gapS, in LToLocal.Sim.CarState player) { }
        public void ParkedCar(string anchor, double offsetM) => ParkedOffset = offsetM;
        public void CyclistAhead(string anchor, double offsetM, double speedMph) => CyclistOffset = offsetM;
        public bool LightsTurnAmber(in LToLocal.Sim.CarState player) => false;
        public int ExitTaken(in LToLocal.Sim.CarState player) => 0;
        public void SlowVehicleAhead(int lane, double speedMph, double offsetM, in LToLocal.Sim.CarState player) => SlowOffset = offsetM;
    }

    [Test]
    public void RunningOutOfTimeBeforeTheFinishPointIsNotCompleted()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":20,\"events\":[{\"type\":\"finish_at\",\"anchor\":\"finish\",\"offsetM\":50}]}");
        var d = new ScenarioDirector(s);
        var world = new FakeWorld();
        var car = new LToLocal.Sim.CarState { X = 0, Z = 0 };
        d.Start(world, car);
        for (int i = 0; i < 25 * 50 && !d.Finished; i++) { car.Z += 0.02; d.Step(0.02, world, car); }   // 1 m/s: 20 m in 20 s, nowhere near the finish
        Assert.That(d.Finished, Is.True);
        Assert.That(d.Completed, Is.False);
        Assert.That(d.Note, Is.EqualTo("You ran out of time before the finish. Try again and keep moving."));
    }

    [Test]
    public void ReachingTheFinishPointInTimeStillCompletes()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":60,\"events\":[{\"type\":\"finish_at\",\"anchor\":\"finish\",\"offsetM\":50}]}");
        var d = new ScenarioDirector(s);
        var world = new FakeWorld();
        var car = new LToLocal.Sim.CarState { X = 0, Z = 0 };
        d.Start(world, car);
        for (int i = 0; i < 40 * 50 && !d.Finished; i++) { car.Z += 0.1; d.Step(0.02, world, car); }   // 5 m/s: reaches 50 m from the anchor well within the limit
        Assert.That(d.Completed, Is.True);
    }

    [Test]
    public void ActorsAreNeverPlacedWithin25MetresOfTheStart()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":60,\"events\":[" +
            "{\"type\":\"parked_car\",\"anchor\":\"start\",\"offsetM\":2}," +
            "{\"type\":\"cyclist_ahead\",\"anchor\":\"start\",\"offsetM\":-10,\"speedMph\":10}," +
            "{\"type\":\"slow_vehicle_ahead\",\"lane\":0,\"offsetM\":5}]}");
        var d = new ScenarioDirector(s);
        var world = new FakeWorld();
        d.Start(world, new LToLocal.Sim.CarState { X = 0, Z = 0 });
        Assert.That(world.ParkedOffset, Is.GreaterThanOrEqualTo(25));
        Assert.That(world.CyclistOffset, Is.GreaterThanOrEqualTo(25));
        Assert.That(world.SlowOffset, Is.GreaterThanOrEqualTo(25));
    }

    [Test]
    public void AnOffsetAlreadyFarEnoughIsLeftAlone()
    {
        var s = Make("{\"scenarioId\":\"a\",\"durationS\":60,\"events\":[{\"type\":\"parked_car\",\"anchor\":\"start\",\"offsetM\":60}]}");
        var d = new ScenarioDirector(s);
        var world = new FakeWorld();
        d.Start(world, new LToLocal.Sim.CarState { X = 0, Z = 0 });
        Assert.That(world.ParkedOffset, Is.EqualTo(60));
    }

    [Test]
    public void TheStoppedNoteMatchesTheSeverityAndDoesNotDoubleTheWords()
    {
        var dangerous = new RuleEvent("GB.JUNC.X", RuleOutcome.Violation, Severity.Dangerous, 1, "Dangerous: you pulled out in front of a car.", "x");
        var serious = new RuleEvent("GB.SPD.X", RuleOutcome.Violation, Severity.Serious, 1, "Serious: you were speeding.", "x");
        var plain = new RuleEvent("GB.SPD.Y", RuleOutcome.Violation, Severity.Serious, 1, "You were too fast.", "x");
        var crash = new RuleEvent("GB.CRASH.COLLISION", RuleOutcome.Violation, Severity.Dangerous, 1, "You hit a vehicle.", "x");
        Assert.That(LessonRules.DriveStoppedNote(dangerous), Is.EqualTo("The drive stopped because of a dangerous fault: you pulled out in front of a car."));
        Assert.That(LessonRules.DriveStoppedNote(serious), Is.EqualTo("The drive stopped because of a serious fault: you were speeding."));
        Assert.That(LessonRules.DriveStoppedNote(plain), Is.EqualTo("The drive stopped because of a serious fault: You were too fast."));
        Assert.That(LessonRules.DriveStoppedNote(crash), Is.EqualTo("The drive stopped: You hit a vehicle."));
    }
}
