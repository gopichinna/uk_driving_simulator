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

        private static int TodayBudget { get => PlayerPrefs.GetInt("daily_budget_min", 15); set { PlayerPrefs.SetInt("daily_budget_min", value); PlayerPrefs.Save(); } }

        private void OpenToday() { _todayScroll = Vector2.zero; _plan2 = null; SetMode(Mode.Today); }

        private List<PlanItem> BuildToday()
        {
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
                case PlanKind.TheoryReview: StartReviewDue(); break;
                case PlanKind.FlashCards: StartFlashCards(); break;
                case PlanKind.MiniMock: StartQuick(); break;
                case PlanKind.HazardClip: { var c = HazardClips.Find(x => x.Id == it.RefId); if (c != null) StartHazardClip(c); break; }
                case PlanKind.Lesson: { var l = LessonsByStage().Find(x => x.Id == it.RefId); if (l != null) { LessonSession.Begin(l); SetMode(Mode.LearnCard); } break; }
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
