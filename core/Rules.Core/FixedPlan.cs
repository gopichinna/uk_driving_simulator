#nullable enable
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>The 14-day plan (content/progress/daily_plan_days.json): for each day, what to do in 5, 15 or 30 minutes, in the order Hydrogen set so the learner meets signs, lessons, hazards, puzzles and theory in a sensible order.</summary>
    public sealed class FixedPlan
    {
        private readonly Dictionary<int, Dictionary<int, List<PlanItem>>> _days = new Dictionary<int, Dictionary<int, List<PlanItem>>>();
        public int DayCount => _days.Count == 0 ? 0 : System.Linq.Enumerable.Max(_days.Keys);

        public List<PlanItem> Items(int day, int budgetMinutes)
        {
            int b = budgetMinutes <= 5 ? 5 : budgetMinutes >= 30 ? 30 : 15;
            return _days.TryGetValue(day, out var plans) && plans.TryGetValue(b, out var items) ? items : new List<PlanItem>();
        }

        public static FixedPlan FromJson(string json)
        {
            var plan = new FixedPlan();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("days") is List<object?> days)
                foreach (var o in days)
                {
                    if (!(o is Dictionary<string, object?> d) || !(d.Get("day") is double dayNo) || !(d.Get("plans") is Dictionary<string, object?> plans)) continue;
                    var byBudget = new Dictionary<int, List<PlanItem>>();
                    foreach (var kv in plans)
                    {
                        if (!int.TryParse(kv.Key, out int budget) || !(kv.Value is List<object?> list)) continue;
                        var items = new List<PlanItem>();
                        foreach (var x in list)
                            if (x is Dictionary<string, object?> it && KindOf(it.Get("kind") as string) is PlanKind k)
                                items.Add(new PlanItem { Kind = k, RefId = it.Get("id") as string ?? "", Minutes = it.Get("minutes") is double m ? (int)m : 3 });
                        byBudget[budget] = items;
                    }
                    plan._days[(int)dayNo] = byBudget;
                }
            return plan;
        }

        private static PlanKind? KindOf(string? kind) => kind switch
        {
            "signGroup" => PlanKind.SignGroup, "puzzle" => PlanKind.Puzzle, "lesson" => PlanKind.Lesson, "hazardClip" => PlanKind.HazardClip, "theorySet" => PlanKind.TheorySet, _ => (PlanKind?)null,
        };

        /// <summary>The theory set number in an id like "gb-theory-set-07" (7), or 0.</summary>
        public static int TheorySetNumber(string id)
        {
            int i = id.LastIndexOf('-');
            return i >= 0 && int.TryParse(id.Substring(i + 1), out int n) ? n : 0;
        }
    }
}
