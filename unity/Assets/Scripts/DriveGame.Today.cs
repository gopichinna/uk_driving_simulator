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

        private void OpenToday() { RememberUtilReturn(); _todayScroll = Vector2.zero; _plan2 = null; SetMode(Mode.Today); }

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

        /// <summary>The order signs are suggested in: everyone with the Full Licence gets all of them; a free player only the signs of the free groups.</summary>
        private List<string> FreeSignOrder()
        {
            if (Ent.Everything) return SignOrder;
            var free = new HashSet<string>();
            for (int g = 0; g < Signs.Groups.Count; g++) if (Ent.CanOpenSignGroup(g)) foreach (var id in Signs.Groups[g].SignIds) free.Add(id);
            return SignOrder.FindAll(id => free.Contains(id));
        }

        private List<PlanItem> BuildToday()
        {
            if (PlanIs14Day && Course14.DayCount > 0) return BuildFixedDay();
            var lessons = LessonsByStage();
            var next = lessons.FirstOrDefault(l => LessonSession.Playable(l) && (LessonSession.UnlockAll || LessonRules.UnlockedInOrder(LessonSession.Progress, l, lessons, LessonSession.Progression, LessonSession.Playable, LessonSession.StagePlayable)) && LessonSession.Progress.StarsFor(l.Id) == 0);
            var st = new PlanState
            {
                BudgetMinutes = TodayBudget, Experience = PlayerPrefs.GetInt("experience", 0), DueReviews = ReviewDueCount(), SignOrder = FreeSignOrder(), SignState = id => Mastery.State(id),
                NextLessonId = next?.Id ?? "", NextLessonTitle = next?.Title ?? "",
            };
            // A fault from a recent drive that is due for review picks the lesson that teaches it (fault_to_study.json), as long as that lesson can be played.
            foreach (var (ruleId, _) in LessonSession.DueReviews())
            {
                var entry = Study.For(ruleId);
                var lesson = entry == null ? null : lessons.FirstOrDefault(l => entry.LessonIds.Contains(l.Id) && LessonSession.Playable(l) && (LessonSession.UnlockAll || LessonRules.UnlockedInOrder(LessonSession.Progress, l, lessons, LessonSession.Progression, LessonSession.Playable, LessonSession.StagePlayable)));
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

        private (string icon, Color col) PlanArt(PlanKind k) => k switch
        {
            PlanKind.NewSigns or PlanKind.SignGroup => ("triangle", new Color(0.85f, 0.22f, 0.22f)),
            PlanKind.Lesson => ("wheel", new Color(0.15f, 0.68f, 0.35f)),
            PlanKind.HazardClip => ("video", new Color(0.5f, 0.42f, 0.9f)),
            PlanKind.Puzzle => ("plus", new Color(0.35f, 0.4f, 0.55f)),
            PlanKind.FlashCards or PlanKind.TheoryReview => ("book", new Color(0.18f, 0.52f, 0.9f)),
            _ => ("clipboard", new Color(0.13f, 0.62f, 0.3f)),
        };

        private void DrawToday(float W, float H)
        {
            KitBackground(W, H);
            float sideW = KitSideNav(W, H, "plan");
            string sub = PlanIs14Day && Course14.DayCount > 0 ? $"Day {PlanDay} of {Course14.DayCount}" : "A short plan for 5, 15 or 30 minutes";
            if (KitPageHeader(W, H, sideW, "Today's Plan", sub)) (_utilBack ?? (() => OpenCategory("drive")))();
            float x = sideW + W * 0.02f, w = W - x - W * 0.02f, y = H * 0.18f;
            bool fourteen = PlanIs14Day && Course14.DayCount > 0;
            if (Course14.DayCount > 0)
            {
                float barW = fourteen ? w * 0.5f : w * 0.55f, segW = barW / 2f;
                var bar = new Rect(x, y, barW, H * 0.065f);
                Pic(bar, UiArt.Tile((int)bar.width, (int)bar.height, new Color(0.13f, 0.18f, 0.33f), new Color(0.1f, 0.15f, 0.29f), bar.height * 0.3f));
                var sel = new Rect(x + (PlanIs14Day ? segW : 0), y, segW, bar.height);
                Pic(sel, UiArt.Tile((int)sel.width, (int)sel.height, Teal, Teal * 0.85f, sel.height * 0.3f));
                GUI.Label(new Rect(x, y, segW, bar.height), "Smart plan", KitText(H, 0.03f, !PlanIs14Day ? Navy : Color.white, true, TextAnchor.MiddleCenter));
                GUI.Label(new Rect(x + segW, y, segW, bar.height), "14-day plan", KitText(H, 0.03f, PlanIs14Day ? Navy : Color.white, true, TextAnchor.MiddleCenter));
                if (GUI.Button(new Rect(x, y, segW, bar.height), GUIContent.none, GUIStyle.none)) { PlanIs14Day = false; _plan2 = null; }
                if (GUI.Button(new Rect(x + segW, y, segW, bar.height), GUIContent.none, GUIStyle.none)) { PlanIs14Day = true; _plan2 = null; }
                if (fourteen)
                {
                    // Move between the days, forwards or back: Previous day, Day n of 14, Next day.
                    float nx = x + barW + w * 0.025f, cw2 = w * 0.14f;
                    GUI.enabled = PlanDay > 1;
                    if (KitChip(new Rect(nx, y, cw2, bar.height), "Previous day", false, H, "back")) { PlanDay--; _plan2 = null; }
                    GUI.enabled = true;
                    GUI.Label(new Rect(nx + cw2 + 6, y, w * 0.12f, bar.height), $"Day {PlanDay} of {Course14.DayCount}", KitText(H, 0.03f, Color.white, true, TextAnchor.MiddleCenter));
                    GUI.enabled = PlanDay < Course14.DayCount;
                    if (KitChip(new Rect(nx + cw2 + w * 0.12f + 12, y, cw2, bar.height), "Next day", false, H, "chevron")) { PlanDay++; _plan2 = null; }
                    GUI.enabled = true;
                }
                y += bar.height + H * 0.025f;
            }
            GUI.Label(new Rect(x, y, w * 0.3f, H * 0.075f), "How long have you got?", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.85f)));
            int[] budgets = { 5, 15, 30 };
            float cw = w * 0.17f;
            for (int i = 0; i < 3; i++)
                if (KitChip(new Rect(x + w * 0.31f + i * (cw + w * 0.012f), y, cw, H * 0.075f), $"{budgets[i]} min", TodayBudget == budgets[i], H, "clock")) { TodayBudget = budgets[i]; _plan2 = null; }
            y += H * 0.1f;

            _plan2 ??= BuildToday();
            float rowH = H * 0.115f, bottom = H * 0.03f;
            var view = new Rect(x, y, w, H - bottom - y);
            _touchScrollRect = view;
            _todayScroll = GUI.BeginScrollView(view, _todayScroll, new Rect(0, 0, w - 24, System.Math.Max(1, _plan2.Count) * (rowH + 8)));
            if (_plan2.Count == 0) GUI.Label(new Rect(0, 0, w - 24, rowH), "Nothing planned yet.", KitText(H, 0.034f, Color.white));
            for (int i = 0; i < _plan2.Count; i++)
            {
                var it = _plan2[i];
                var r = new Rect(0, i * (rowH + 8), w - 24, rowH);
                KitCard(r, H);
                var (icon, c) = PlanArt(it.Kind);
                float ts = rowH * 0.66f;
                KitIconTile(new Rect(r.x + rowH * 0.15f, r.y + (rowH - ts) / 2f, ts, ts), c, icon, H);
                float tx = r.x + rowH * 0.15f + ts + W * 0.016f;
                GUI.Label(new Rect(tx, r.y + rowH * 0.1f, r.width * 0.68f, rowH * 0.45f), $"{i + 1}. {it.Title}", KitText(H, 0.033f, Color.white, true));
                GUI.Label(new Rect(tx, r.y + rowH * 0.52f, r.width * 0.68f, rowH * 0.42f), it.Why, KitText(H, 0.025f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.UpperLeft));
                KitIcon(new Rect(r.xMax - r.width * 0.2f, r.y + rowH * 0.32f, rowH * 0.36f, rowH * 0.36f), "clock", new Color(1f, 1f, 1f, 0.7f));
                GUI.Label(new Rect(r.xMax - r.width * 0.2f + rowH * 0.45f, r.y, r.width * 0.1f, rowH), $"{it.Minutes} min", KitText(H, 0.027f, Color.white));
                float cb = rowH * 0.34f; var box = new Rect(r.xMax - cb - rowH * 0.2f, r.y + (rowH - cb) / 2f, cb, cb);
                Pic(box, UiArt.Tile((int)box.width, (int)box.height, new Color(1f, 1f, 1f, 0.16f), new Color(1f, 1f, 1f, 0.16f), cb * 0.2f));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) StartPlanItem(it);
            }
            GUI.EndScrollView();
        }
    }
}
