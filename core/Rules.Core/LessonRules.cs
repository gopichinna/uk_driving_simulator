using System;
using System.Collections.Generic;

namespace LToLocal.Rules
{
    /// <summary>Small pure rules the lesson screens call (see docs/specs/lesson-stars.md).</summary>
    public static class LessonRules
    {
        /// <summary>
        /// True when the player may press Next after a drive: it was completed and passed within the fault limits.
        /// A failed or abandoned drive offers only "Try again". Also use it for the "Well driven" / "Not quite yet" title.
        /// </summary>
        public static bool CanContinue(ScenarioResult result, LessonDef.ScenarioRef? scenario) =>
            scenario != null && result.Passed(scenario);

        /// <summary>
        /// The note shown when a lesson drive is stopped by a fault: "The drive stopped because of a dangerous fault: ..." (or "serious"),
        /// or "The drive stopped: ..." after a collision. A leading "Serious: " or "Dangerous: " on the message is dropped so the words are not doubled.
        /// </summary>
        public static string DriveStoppedNote(RuleEvent e)
        {
            string msg = (e.Message ?? "").Trim();
            foreach (var prefix in new[] { "Serious:", "Dangerous:" })
                if (msg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) { msg = msg.Substring(prefix.Length).TrimStart(); break; }
            if (e.RuleId.EndsWith("CRASH.COLLISION", StringComparison.Ordinal)) return "The drive stopped: " + msg;
            return (e.Severity == Severity.Dangerous ? "The drive stopped because of a dangerous fault: " : "The drive stopped because of a serious fault: ") + msg;
        }

        /// <summary>One plain sentence on what the player still needs for the next star (empty at 3 stars).</summary>
        public static string NextStarHint(LessonDef lesson, IReadOnlyList<ScenarioResult> results, bool quizAllCorrect)
        {
            switch (Stars.For(lesson, results, quizAllCorrect))
            {
                case 0: return "Finish every drive in the lesson to earn a star.";
                case 1: return "Pass each drive within its fault limits for 2 stars.";
                case 2: return "For 3 stars, drive with no faults at all and get every quiz answer right.";
                default: return "";
            }
        }

        /// <summary>
        /// Stricter, opt-in unlock inside a stage: a lesson also needs the lesson before it (by stage then Order, among those
        /// <paramref name="playable"/>) to have at least one star. The stage rule from progression.json still applies first.
        /// </summary>
        public static bool UnlockedInOrder(LessonProgress progress, LessonDef lesson, IReadOnlyList<LessonDef> all, Progression? progression,
            Func<LessonDef, bool>? playable = null, Func<int, bool>? stagePlayable = null)
        {
            if (!progress.Unlocked(lesson, all, progression, stagePlayable)) return false;
            LessonDef? before = null;
            foreach (var l in all)
            {
                if (l.Stage > lesson.Stage || (l.Stage == lesson.Stage && l.Order >= lesson.Order)) continue;   // anything earlier, in this stage or an earlier one
                if (playable != null && !playable(l)) continue;
                if (before == null || l.Stage > before.Stage || (l.Stage == before.Stage && l.Order > before.Order)) before = l;
            }
            return before == null || progress.StarsFor(before.Id) >= 1;
        }

        /// <summary>
        /// The faults that count for a drive. Stage 0 ("first steps") lessons only judge the rules the drive lists in
        /// <c>rulesJudged</c> (lesson 0 judges speed only), so wandering over the centre line while learning to steer does not fail it.
        /// A dangerous fault always counts. Later stages count everything.
        /// </summary>
        public static List<RuleEvent> JudgedEvents(IEnumerable<RuleEvent> events, LessonDef lesson, LessonDef.ScenarioRef? scenario)
        {
            var all = new List<RuleEvent>(events);
            if (lesson == null || scenario == null || lesson.Stage != 0 || scenario.RulesJudged.Count == 0) return all;
            return all.FindAll(e => e.Severity == Severity.Dangerous || scenario.RulesJudged.Contains(e.RuleId));
        }
    }
}
