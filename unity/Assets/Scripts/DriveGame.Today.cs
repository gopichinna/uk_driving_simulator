using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"Today": a short plan for 5, 15 or 30 minutes, chosen from what is due, what is new and what you scored lowest on (see <see cref="DailyPlan"/>).</summary>
    public sealed partial class DriveGame
    {
        private List<string> _signOrder;
        private List<PlanItem> _plan2;
        private Vector2 _todayScroll;

        private List<string> SignOrder => _signOrder ??= Load("Content/sign_order", json =>
        {
            var ids = new List<string>();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("order") is List<object> list)
                foreach (var o in list) if (o is Dictionary<string, object> d && d.Get("signId") is string id) ids.Add(id);
            return ids;
        }, new List<string>());

        private FixedPlan _fixedPlan;
        private FixedPlan Course14 => _fixedPlan ??= Load("Content/daily_plan_days", FixedPlan.FromJson, new FixedPlan());
        private static bool PlanIs14Day { get => PlayerPrefs.GetInt("plan_mode", 0) == 1; set { PlayerPrefs.SetInt("plan_mode", value ? 1 : 0); PlayerPrefs.Save(); } }
        private static int PlanDay { get => Mathf.Clamp(PlayerPrefs.GetInt("plan_day", 1), 1, 14); set { PlayerPrefs.SetInt("plan_day", Mathf.Clamp(value, 1, 14)); PlayerPrefs.Save(); } }

        private static int TodayBudget { get => PlayerPrefs.GetInt("daily_budget_min", 15); set { PlayerPrefs.SetInt("daily_budget_min", value); PlayerPrefs.Save(); } }

        private void OpenToday() { _todayScroll = Vector2.zero; _plan2 = null; SetMode(Mode.Today); }

        /// <summary>The 14-day plan for today's day and the chosen time, with readable titles.</summary>
        private List<PlanItem> BuildFixedDay()
        {
            var items = Course14.Items(PlanDay, TodayBudget);
            foreach (var it in items)
            {
                switch (it.Kind)
                {
                    case PlanKind.SignGroup: it.Title = "Signs: " + (Signs.Groups.Find(g => g.Id == it.RefId)?.Title ?? it.RefId); it.Why = "A themed set of signs."; break;
                    case PlanKind.Puzzle: it.Title = "Who goes first? puzzle " + it.RefId.Replace("wgf_", ""); it.Why = "A junction puzzle."; break;
                    case PlanKind.Lesson: it.Title = "Lesson: " + (LessonsByStage().Find(l => l.Id == it.RefId)?.Title ?? it.RefId); it.Why = "A driving lesson."; break;
                    case PlanKind.HazardClip: it.Title = "Hazard clip: " + (HazardClips.Find(c => c.Id == it.RefId)?.Title ?? it.RefId); it.Why = "Spot the developing hazard."; break;
                    case PlanKind.TheorySet: it.Title = "Theory practice test " + FixedPlan.TheorySetNumber(it.RefId); it.Why = "Questions like the real test."; break;
                }
            }
            return items;
        }

        private List<PlanItem> BuildToday()
        {
            if (PlanIs14Day && Course14.DayCount > 0) return BuildFixedDay();
            var lessons = LessonsByStage();
            var next = lessons.FirstOrDefault(l => LessonSession.Playable(l) && (LessonSession.UnlockAll || LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable)) && LessonSession.Progress.StarsFor(l.Id) == 0);
            var st = new PlanState
            {
                BudgetMinutes = TodayBudget, DueReviews = ReviewDueCount(), SignOrder = SignOrder, SignState = id => Mastery.State(id),
                NextLessonId = next?.Id ?? "", NextLessonTitle = next?.Title ?? "",
            };
            // A fault from a recent drive that is due for review picks the lesson that teaches it (fault_to_study.json), as long as that lesson can be played.
            foreach (var (ruleId, _) in LessonSession.DueReviews())
            {
                var entry = Study.For(ruleId);
                var lesson = entry == null ? null : lessons.FirstOrDefault(l => entry.LessonIds.Contains(l.Id) && LessonSession.Playable(l) && (LessonSession.UnlockAll || LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable)));
                if (lesson == null) continue;
                string rule = Rules.For(ruleId)?.Title;
                st.FaultLessonId = lesson.Id; st.FaultLessonTitle = lesson.Title;
                st.FaultWhy = $"You made a fault on this recently: {(string.IsNullOrEmpty(rule) ? ruleId : rule)}.";
                break;
            }
            foreach (var c in HazardClips) st.Clips.Add((c.Id, c.Title, PlayerPrefs.GetInt(HazardBestKey(c.Id), -1), c.Hazards.Count * HazardScoring.MaxPoints));
            return DailyPlan.Build(st);
        }

        private void StartPlanItem(PlanItem it)
        {
            switch (it.Kind)
            {
                case PlanKind.SignGroup:
                {
                    var g = Signs.Groups.Find(x => x.Id == it.RefId);
                    var list = g?.SignIds.Select(id => Signs.Find(id)).Where(s => s != null).ToList();
                    if (list != null && list.Count > 0) { _signGroupTitle = g.Title; _signList = list; _signListScroll = Vector2.zero; SetMode(Mode.SignList); }
                    break;
                }
                case PlanKind.Puzzle: OpenWgfOne(it.RefId); break;
                case PlanKind.TheorySet:
                {
                    int n = FixedPlan.TheorySetNumber(it.RefId);
                    if (n >= 1) { if (Ent.CanTakeTheorySet(n)) StartTheory(n); else OpenPaywall(); }
                    break;
                }
                case PlanKind.TheoryReview: StartReviewDue(); break;
                case PlanKind.FlashCards: StartFlashCards(); break;
                case PlanKind.MiniMock: StartQuick(); break;
                case PlanKind.HazardClip: { int ci = HazardClips.FindIndex(x => x.Id == it.RefId); if (ci >= 0) { if (Ent.CanPlayHazardClip(ci)) StartHazardClip(HazardClips[ci]); else OpenPaywall(); } break; }
                case PlanKind.Lesson: { var l = LessonsByStage().Find(x => x.Id == it.RefId); if (l != null) { if (Ent.CanPlayLesson(l.FreeTier)) { LessonSession.Begin(l); SetMode(Mode.LearnCard); } else OpenPaywall(); } break; }
                case PlanKind.NewSigns:
                {
                    var list = it.RefId.Split(',').Select(id => Signs.Find(id)).Where(s => s != null).ToList();
                    if (list.Count == 0) break;
                    _signGroupTitle = "Today's signs"; _signList = list; _signListScroll = Vector2.zero;
                    SetMode(Mode.SignList);
                    break;
                }
            }
        }

        private void DrawToday(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Today", _bigStyle);
            y += H * 0.09f;
            if (Course14.DayCount > 0)
            {
                float mw = w * 0.2f;
                GUI.color = !PlanIs14Day ? new Color(0.5f, 0.85f, 1f) : Color.white;
                if (GUI.Button(new Rect(x + w * 0.3f, H * 0.02f, mw, H * 0.065f), "Smart plan", _buttonStyle)) { PlanIs14Day = false; _plan2 = null; }
                GUI.color = PlanIs14Day ? new Color(0.5f, 0.85f, 1f) : Color.white;
                if (GUI.Button(new Rect(x + w * 0.3f + mw + 10, H * 0.02f, mw, H * 0.065f), "14-day plan", _buttonStyle)) { PlanIs14Day = true; _plan2 = null; }
                GUI.color = Color.white;
                if (PlanIs14Day)
                {
                    GUI.Label(new Rect(x + w * 0.3f + 2 * (mw + 10), H * 0.02f, w * 0.2f, H * 0.065f), $"Day {PlanDay} of {Course14.DayCount}", _textStyle);
                    if (PlanDay < Course14.DayCount && GUI.Button(new Rect(x + w * 0.3f + 2 * (mw + 10) + w * 0.19f, H * 0.02f, mw * 0.8f, H * 0.065f), "Next day", _buttonStyle)) { PlanDay++; _plan2 = null; }
                }
            }
            GUI.Label(new Rect(x, y, w * 0.3f, H * 0.07f), "How long have you got?", _smallStyle);
            int[] budgets = { 5, 15, 30 };
            float bw = w * 0.17f;
            for (int i = 0; i < 3; i++)
            {
                GUI.color = TodayBudget == budgets[i] ? new Color(0.5f, 0.85f, 1f) : Color.white;
                if (GUI.Button(new Rect(x + w * 0.32f + i * (bw + 10), y - H * 0.01f, bw, H * 0.08f), $"{budgets[i]} min", _buttonStyle)) { TodayBudget = budgets[i]; _plan2 = null; }
            }
            GUI.color = Color.white;
            y += H * 0.1f;
            _plan2 ??= BuildToday();
            float rowH = H * 0.12f;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _todayScroll = GUI.BeginScrollView(view, _todayScroll, new Rect(0, 0, w - 30, System.Math.Max(1, _plan2.Count) * (rowH + 6)));
            if (_plan2.Count == 0) GUI.Label(new Rect(0, 0, w - 30, rowH), "Nothing planned yet.", _textStyle);
            for (int i = 0; i < _plan2.Count; i++)
            {
                var it = _plan2[i];
                if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), $"{i + 1}. {it.Title}     about {it.Minutes} min\n{it.Why}", _rowStyle) && !_scrollBlock) StartPlanItem(it);
            }
            GUI.EndScrollView();
            float b2 = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - b2 / 2, H - bh - H * 0.03f, b2, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenLessonMenu();
        }
    }
}
