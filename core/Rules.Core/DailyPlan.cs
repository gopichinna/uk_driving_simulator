#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    public enum PlanKind { TheoryReview, NewSigns, FlashCards, Lesson, HazardClip, MiniMock, SignGroup, Puzzle, TheorySet }

    public sealed class PlanItem
    {
        public PlanKind Kind;
        public int Count;
        public string RefId = "", Title = "", Why = "";
        public int Minutes;
    }

    /// <summary>What the planner needs to know about the learner (everything is local to the phone).</summary>
    public sealed class PlanState
    {
        public int BudgetMinutes = 15;
        /// <summary>From the first-launch question: 0 = new to driving, 1 = a few lessons so far, 2 = has driven before (for example abroad).</summary>
        public int Experience;
        public int DueReviews;
        public List<string> SignOrder = new List<string>();
        public Func<string, MasteryState> SignState = _ => MasteryState.NotSeen;
        public string NextLessonId = "", NextLessonTitle = "";
        /// <summary>A lesson picked because of a recent driving fault (from fault_to_study.json); wins over the next lesson in order.</summary>
        public string FaultLessonId = "", FaultLessonTitle = "", FaultWhy = "";
        public List<(string id, string title, int best, int possible)> Clips = new List<(string, string, int, int)>();
    }

    /// <summary>
    /// The "Today" plan (docs/specs/daily-plan.md): a short list of things to do in 5, 15 or 30 minutes, weakest first. It is a pure function of the state, so the same day gives the same plan.
    /// </summary>
    public static class DailyPlan
    {
        public static List<PlanItem> Build(PlanState s)
        {
            var plan = new List<PlanItem>();
            int budget = s.BudgetMinutes <= 5 ? 5 : s.BudgetMinutes >= 30 ? 30 : 15;
            int dueCap = budget == 5 ? 5 : budget == 15 ? 10 : 15;
            int signCount = budget == 5 ? 5 : budget == 15 ? 8 : 12;
            var signs = s.SignOrder.Where(id => s.SignState(id) != MasteryState.Known).Take(signCount).ToList();

            if (s.DueReviews > 0) plan.Add(new PlanItem { Kind = PlanKind.TheoryReview, Count = Math.Min(dueCap, s.DueReviews), Title = "Review questions that are due", Why = "Coming back to them at growing gaps is how they stick.", Minutes = 3 });

            if (budget == 5)
            {
                if (s.DueReviews == 0 && signs.Count > 0) plan.Add(SignsItem(signs));
                plan.Add(new PlanItem { Kind = PlanKind.FlashCards, Count = 10, Title = "10 flash-cards", Why = "A quick check of the rules.", Minutes = 2 });
                return plan;
            }

            if (signs.Count > 0) plan.Add(SignsItem(signs));
            string lessonId = s.FaultLessonId.Length > 0 ? s.FaultLessonId : s.NextLessonId;
            string lessonTitle = s.FaultLessonId.Length > 0 ? s.FaultLessonTitle : s.NextLessonTitle;
            if (lessonId.Length > 0)
                plan.Add(new PlanItem { Kind = PlanKind.Lesson, RefId = lessonId, Title = lessonTitle, Why = s.FaultLessonId.Length > 0 ? (s.FaultWhy.Length > 0 ? s.FaultWhy : "You made a fault on this recently.") : "Your next lesson.", Minutes = 5 });
            var clip = WeakestClip(s.Clips);
            bool experienced = s.Experience >= 2;   // someone who has driven before needs the UK rules, signs and hazard practice more than the basics
            if (clip != null && (lessonId.Length == 0 || budget == 30 || experienced))
                plan.Add(new PlanItem { Kind = PlanKind.HazardClip, RefId = clip.Value.id, Title = clip.Value.title, Why = clip.Value.best < 0 ? "You have not tried this one." : "Your lowest score so far.", Minutes = 2 });
            if (budget == 15 && experienced) plan.Add(new PlanItem { Kind = PlanKind.MiniMock, Count = 10, Title = "10-question mini mock test", Why = "You have driven before: check the UK rules.", Minutes = 5 });
            else if (budget == 15) plan.Add(new PlanItem { Kind = PlanKind.FlashCards, Count = 5, Title = "5 flash-cards", Why = "A quick check of the rules.", Minutes = 2 });
            else plan.Add(new PlanItem { Kind = PlanKind.MiniMock, Count = 15, Title = "15-question mini mock test", Why = "Like the real theory test, but shorter.", Minutes = 8 });
            return plan;
        }

        private static PlanItem SignsItem(List<string> ids) => new PlanItem { Kind = PlanKind.NewSigns, Count = ids.Count, RefId = string.Join(",", ids), Title = $"Learn {ids.Count} signs", Why = "The signs most often tested come first.", Minutes = 3 };

        /// <summary>The clip with the lowest share of its points (a clip you never tried counts lowest); ties go to the earlier id.</summary>
        private static (string id, string title, int best, int possible)? WeakestClip(List<(string id, string title, int best, int possible)> clips)
        {
            if (clips.Count == 0) return null;
            return clips.OrderBy(c => c.best < 0 ? -1.0 : c.possible > 0 ? (double)c.best / c.possible : 0).ThenBy(c => c.id, StringComparer.Ordinal).First();
        }
    }
}
