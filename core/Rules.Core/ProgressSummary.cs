#nullable enable
using System.Collections.Generic;
using System.Text;

namespace LToLocal.Rules
{
    /// <summary>Everything the "How I am doing" summary shows (docs/specs/progress-summary.md). Nothing here identifies the learner: no name, email, address or location.</summary>
    public sealed class ProgressData
    {
        public string Date = "";
        public int LessonsDone, LessonsTotal, ThreeStarLessons, StageUnlocked;
        public string CoachLevel = "Full";
        public List<string> WeakRules = new List<string>();
        public int SignsKnown, SignsLearning, SignsTotal;
        public int TheorySetsTried, TheorySetsPassed, TheorySets, PassMark = 43, QuestionsPerTest = 50, DueReviews;
        public int BestHazardPoints, HazardPointsPossible, HazardClipsTried;
        /// <summary>The last mock driving tests, newest first.</summary>
        public List<MockTestHistory.Entry> MockTests = new List<MockTestHistory.Entry>();
    }

    public static class ProgressSummary
    {
        /// <summary>Plain text, short enough to read on one screen and to paste into a message.</summary>
        public static string Build(ProgressData d)
        {
            var sb = new StringBuilder();
            sb.AppendLine("L to Local: how I am doing");
            sb.AppendLine($"Great Britain · {d.Date}");
            sb.AppendLine();
            sb.AppendLine("Driving lessons");
            sb.AppendLine($"  Lessons completed: {d.LessonsDone} of {d.LessonsTotal} ({d.ThreeStarLessons} with 3 stars)");
            sb.AppendLine($"  Stage reached: {d.StageUnlocked}   ·   Coach hints: {d.CoachLevel}");
            sb.AppendLine();
            sb.AppendLine("Rules to work on");
            if (d.WeakRules.Count == 0) sb.AppendLine("  Nothing flagged right now.");
            foreach (var r in d.WeakRules) sb.AppendLine($"  - {r}");
            sb.AppendLine();
            sb.AppendLine("Signs and markings");
            sb.AppendLine($"  Known: {d.SignsKnown} of {d.SignsTotal}   ·   Still learning: {d.SignsLearning}");
            sb.AppendLine();
            sb.AppendLine("Theory and hazard awareness");
            sb.AppendLine($"  Mock theory tests passed (at least {d.PassMark} of {d.QuestionsPerTest}): {d.TheorySetsPassed} of {d.TheorySets} (tried {d.TheorySetsTried})");
            sb.AppendLine($"  Questions due for review: {d.DueReviews}");
            sb.AppendLine(d.HazardClipsTried == 0 ? "  Hazard clips: none tried yet" : $"  Hazard clips tried: {d.HazardClipsTried}   ·   best single clip: {d.BestHazardPoints} of {d.HazardPointsPossible}");
            sb.AppendLine();
            sb.AppendLine("Mock driving tests (latest first)");
            if (d.MockTests.Count == 0) sb.AppendLine("  None taken yet.");
            foreach (var t in d.MockTests)
                sb.AppendLine($"  {t.Date}: {(t.Passed ? "Pass" : "Not yet")}, {t.Driving} driving faults (15 allowed), {t.Serious} serious, {t.Dangerous} dangerous" + (t.Categories.Count > 0 ? $". Marked: {string.Join(", ", t.Categories)}" : ""));
            sb.AppendLine();
            sb.AppendLine("Made on this phone. Nothing was sent anywhere.");
            return sb.ToString();
        }
    }
}
