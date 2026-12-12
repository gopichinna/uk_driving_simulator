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
}
