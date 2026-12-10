using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"How I am doing": a one-page summary made on the phone, to read, show an instructor or parent, or copy as text. Nothing is sent anywhere.</summary>
    public sealed partial class DriveGame
    {
        private string _progressText = "";
        private Vector2 _progressScroll;

        private void OpenMyProgress() { RememberUtilReturn(); _progressText = BuildProgressText(); _progressScroll = Vector2.zero; SetMode(Mode.MyProgress); }

        private string BuildProgressText()
        {
            var lessons = LessonsByStage();
            var d = new ProgressData { Date = System.DateTime.Now.ToString("d MMM yyyy"), LessonsTotal = lessons.Count };
            foreach (var l in lessons)
            {
                int stars = LessonSession.Progress.StarsFor(l.Id);
                if (stars > 0) d.LessonsDone++;
                if (stars >= 3) d.ThreeStarLessons++;
                if (LessonSession.UnlockAll || LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable)) d.StageUnlocked = System.Math.Max(d.StageUnlocked, l.Stage);
            }
            int coach = PlayerPrefs.GetInt("coach_level", (int)CoachLevel.Full);
            d.CoachLevel = coach == 2 ? "adaptive" : coach == 1 ? "light" : "off";
            foreach (var (ruleId, _) in LessonSession.DueReviews().Take(5))
            {
                string title = Rules.For(ruleId)?.Title;
                d.WeakRules.Add(string.IsNullOrEmpty(title) ? ReadableRuleId(ruleId) : title);
            }
            var ids = Signs.Signs.Select(s => s.Id).ToList();
            d.SignsTotal = ids.Count;
            foreach (var id in ids) { var st = Mastery.State(id); if (st == MasteryState.Known) d.SignsKnown++; else if (st == MasteryState.Learning) d.SignsLearning++; }
            d.TheorySets = 20;
            for (int n = 1; n <= d.TheorySets; n++) { int best = TheoryBest(n); if (best >= 0) d.TheorySetsTried++; if (best >= d.PassMark) d.TheorySetsPassed++; }
            d.DueReviews = ReviewDueCount();
            foreach (var c in HazardClips)
            {
                int best = PlayerPrefs.GetInt(HazardBestKey(c.Id), -1);
                if (best < 0) continue;
                d.HazardClipsTried++;
                if (best > d.BestHazardPoints) { d.BestHazardPoints = best; d.HazardPointsPossible = c.Hazards.Count * HazardScoring.MaxPoints; }
            }
            d.MockTests = MockHistory.Latest(3);
            if (d.HazardPointsPossible == 0) d.HazardPointsPossible = HazardScoring.MaxPoints;
            return ProgressSummary.Build(d);
        }

        private int _progressTab;

        private void DrawMyProgress(float W, float H)
        {
            KitBackground(W, H);
            float sideW = KitSideNav(W, H, "progress");
            string date = System.DateTime.Now.ToString("d MMM yyyy");
            if (KitPageHeader(W, H, sideW, "Progress", "Your detailed learning progress", date, "calendar")) (_utilBack ?? OpenHome)();
            float x = sideW + W * 0.02f, w = W - x - W * 0.02f, y = H * 0.175f;
            string[] tabs = { "Overview", "Driving Lessons", "Theory Test", "Hazard", "Road Signs" };
            float tx = x;
            for (int i = 0; i < tabs.Length; i++)
            {
                float tw = w * (i == 0 ? 0.135f : i == 1 ? 0.195f : i == 2 ? 0.165f : i == 3 ? 0.125f : 0.15f);
                if (KitChip(new Rect(tx, y, tw - 8, H * 0.07f), tabs[i], _progressTab == i, H)) { _progressTab = i; _progressScroll = Vector2.zero; }
                tx += tw;
            }
            if (KitChip(new Rect(x + w - w * 0.17f, y, w * 0.17f, H * 0.07f), "Copy as text", false, H, "clipboard")) GUIUtility.systemCopyBuffer = _progressText;
            y += H * 0.095f;
            var o = OverallNumbers();
            var area = new Rect(x, y, w, H - y - H * 0.03f);
            _touchScrollRect = area;
            if (_progressTab == 0) DrawProgressOverview(area, H, o);
            else DrawProgressDetail(area, H, W, o);
        }

        private void DrawProgressOverview(Rect area, float H, Overall o)
        {
            float gap = H * 0.025f, topH = area.height * 0.42f;
            var top = new Rect(area.x, area.y, area.width, topH);
            KitCard(top, H);
            float rs = topH * 0.8f;
            Pic(new Rect(top.x + topH * 0.1f, top.y + (topH - rs) / 2f, rs, rs), UiArt.ProgressRing((int)rs, o.Fraction, Teal, new Color(1f, 1f, 1f, 0.12f)));
            GUI.Label(new Rect(top.x + topH * 0.1f, top.y, rs, topH), $"{Mathf.RoundToInt(o.Fraction * 100)}%", KitText(H, 0.06f, Color.white, true, TextAnchor.MiddleCenter));
            float lx = top.x + topH * 0.1f + rs + area.width * 0.02f;
            GUI.Label(new Rect(lx, top.y + topH * 0.3f, area.width * 0.25f, topH * 0.22f), "Overall Progress", KitText(H, 0.04f, Color.white, true));
            GUI.Label(new Rect(lx, top.y + topH * 0.52f, area.width * 0.25f, topH * 0.2f), "Your learning at a glance", KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.7f)));
            Fill(new Rect(top.x + area.width * 0.46f, top.y + topH * 0.12f, 2f, topH * 0.76f), new Color(1f, 1f, 1f, 0.12f));
            var rows = new (string icon, string label, string value)[]
            {
                ("wheel", "Lessons completed", $"{o.LessonsDone} / {o.LessonsTotal}"), ("clipboard", "Mock theory tests passed", $"{o.TheoryPassed} / {o.TheoryTotal}"),
                ("video", "Hazard clips tried", $"{o.ClipsTried} / {o.ClipsTotal}"), ("triangle", "Signs known", $"{o.SignsKnown} / {o.SignsTotal}"),
            };
            float rx = top.x + area.width * 0.49f, rw = top.xMax - rx - 24f, rh = topH / 4.4f;
            for (int i = 0; i < 4; i++)
            {
                float ry = top.y + topH * 0.1f + i * rh;
                KitIcon(new Rect(rx, ry + rh * 0.2f, rh * 0.6f, rh * 0.6f), rows[i].icon, Color.white);
                GUI.Label(new Rect(rx + rh * 0.8f, ry, rw * 0.6f, rh), rows[i].label, KitText(H, 0.03f, Color.white));
                GUI.Label(new Rect(rx + rw * 0.55f, ry, rw * 0.45f, rh), rows[i].value, KitText(H, 0.032f, Color.white, true, TextAnchor.MiddleRight));
            }

            float by = area.y + topH + gap, bh = area.height - topH - gap, half = (area.width - gap) / 2f;
            var left = new Rect(area.x, by, half * 1.05f, bh); var right = new Rect(left.xMax + gap, by, area.width - left.width - gap, bh);
            KitCard(left, H); KitCard(right, H);
            KitIcon(new Rect(left.x + 20, left.y + bh * 0.08f, bh * 0.14f, bh * 0.14f), "bars", Color.white);
            GUI.Label(new Rect(left.x + 20 + bh * 0.2f, left.y + bh * 0.05f, left.width, bh * 0.2f), "Learning Summary", KitText(H, 0.035f, Color.white, true));
            int stage = 0; var lessons = LessonsByStage();
            foreach (var l in lessons) if (LessonSession.UnlockAll || LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable)) stage = Mathf.Max(stage, l.Stage);
            int coach = PlayerPrefs.GetInt("coach_level", (int)CoachLevel.Full);
            int weak = LessonSession.DueReviews().Count;
            var sums = new (string label, string value)[] { ("Stage reached", stage.ToString()), ("Coach hints", coach == 2 ? "Adaptive" : coach == 1 ? "Light" : "Off"), ("Rules to work on", weak == 0 ? "None" : weak.ToString()), ("Questions for review", ReviewDueCount().ToString()) };
            float srh = bh * 0.165f;
            for (int i = 0; i < 4; i++)
            {
                float ry = left.y + bh * 0.27f + i * srh;
                Fill(new Rect(left.x + 20, ry - 2, left.width - 40, 1.5f), new Color(1f, 1f, 1f, 0.1f));
                GUI.Label(new Rect(left.x + 24, ry, left.width * 0.6f, srh), sums[i].label, KitText(H, 0.03f, Color.white));
                GUI.Label(new Rect(left.x + left.width * 0.5f, ry, left.width * 0.5f - 28, srh), sums[i].value, KitText(H, 0.03f, Color.white, true, TextAnchor.MiddleRight));
            }
            KitIcon(new Rect(right.x + 20, right.y + bh * 0.08f, bh * 0.14f, bh * 0.14f), "star", new Color(1f, 0.8f, 0.2f));
            GUI.Label(new Rect(right.x + 20 + bh * 0.2f, right.y + bh * 0.05f, right.width, bh * 0.2f), "Activity", KitText(H, 0.035f, Color.white, true));
            int streak = PlayerPrefs.GetInt("streak_now", 0);
            string spent = LearningTime.Format(LearnTime.LastDays(TodayNumber, 7));
            float tileW = (right.width - 60f) / 2f, tileH = bh * 0.55f, ty = right.y + bh * 0.32f;
            var t1 = new Rect(right.x + 20, ty, tileW, tileH); var t2 = new Rect(t1.xMax + 20, ty, tileW, tileH);
            KitTint(t1, new Color(0.14f, 0.2f, 0.38f), new Color(0.1f, 0.15f, 0.3f), H); KitTint(t2, new Color(0.14f, 0.2f, 0.38f), new Color(0.1f, 0.15f, 0.3f), H);
            GUI.Label(new Rect(t1.x, t1.y + tileH * 0.15f, tileW, tileH * 0.4f), $"{streak} day{(streak == 1 ? "" : "s")}", KitText(H, 0.045f, Color.white, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(t1.x, t1.y + tileH * 0.55f, tileW, tileH * 0.3f), "learning streak", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(t2.x, t2.y + tileH * 0.15f, tileW, tileH * 0.4f), spent, KitText(H, 0.045f, Color.white, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(t2.x + 10, t2.y + tileH * 0.52f, tileW - 20, tileH * 0.46f), "total learning time (last 7 days)", KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.UpperCenter, true));
        }

        private void DrawProgressDetail(Rect area, float H, float W, Overall o)
        {
            var rowsList = new System.Collections.Generic.List<(string title, string right, bool good)>();
            if (_progressTab == 1)
            {
                var lessons = LessonsByStage();
                foreach (var grp in lessons.GroupBy(l => l.Stage).OrderBy(g => g.Key))
                {
                    var ps = LessonSession.Progression?.StageOf(grp.Key);
                    int done = grp.Count(l => LessonSession.Progress.StarsFor(l.Id) > 0), stars = grp.Sum(l => LessonSession.Progress.StarsFor(l.Id));
                    rowsList.Add(($"Stage {grp.Key}: {ps?.Title ?? StageName(grp.Key)}", $"{done} of {grp.Count()} lessons  ·  {stars} of {grp.Count() * 3} stars", done == grp.Count()));
                }
            }
            else if (_progressTab == 2)
            {
                for (int n = 1; n <= 20; n++) { int best = TheoryBest(n); rowsList.Add(($"Practice test {n}", best < 0 ? "Not tried" : best >= 43 ? $"Best {best} / 50  ·  Passed" : $"Best {best} / 50", best >= 43)); }
            }
            else if (_progressTab == 3)
            {
                foreach (var c in HazardClips) { int best = PlayerPrefs.GetInt(HazardBestKey(c.Id), -1); int poss = c.Hazards.Count * HazardScoring.MaxPoints; rowsList.Add((c.Title, best < 0 ? "Not tried" : $"Best {best} / {poss}", best >= 0 && best * 100 >= poss * 59)); }
            }
            else
            {
                foreach (var g in Signs.Groups)
                {
                    int known = g.SignIds.Count(id => Mastery.State(id) == MasteryState.Known), learning = g.SignIds.Count(id => Mastery.State(id) == MasteryState.Learning);
                    rowsList.Add((g.Title, $"{known} known  ·  {learning} learning  ·  {g.SignIds.Count} signs", known == g.SignIds.Count && known > 0));
                }
            }
            float rowH = H * 0.085f;
            _progressScroll = GUI.BeginScrollView(area, _progressScroll, new Rect(0, 0, area.width - 24, System.Math.Max(1, rowsList.Count) * (rowH + 6)));
            for (int i = 0; i < rowsList.Count; i++)
            {
                var r = new Rect(0, i * (rowH + 6), area.width - 24, rowH);
                if (rowsList[i].good) KitTint(r, new Color(0.15f, 0.45f, 0.3f), new Color(0.1f, 0.36f, 0.24f), H); else KitCard(r, H);
                GUI.Label(new Rect(r.x + 20, r.y, r.width * 0.55f, rowH), rowsList[i].title, KitText(H, 0.031f, Color.white, true));
                GUI.Label(new Rect(r.x + r.width * 0.45f, r.y, r.width * 0.54f, rowH), rowsList[i].right, KitText(H, 0.029f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.MiddleRight));
            }
            GUI.EndScrollView();
        }
    }
}
