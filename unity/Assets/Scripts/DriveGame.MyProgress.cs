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

        private void OpenMyProgress() { _progressText = BuildProgressText(); _progressScroll = Vector2.zero; SetMode(Mode.MyProgress); }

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
                d.WeakRules.Add(string.IsNullOrEmpty(title) ? ruleId : title);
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

        private void DrawMyProgress(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "How I am doing", _bigStyle);
            y += H * 0.1f;
            float bw = W * 0.22f, bh = H * 0.09f, by = H - bh - H * 0.03f;
            var view = new Rect(x, y, w, by - y - H * 0.01f);
            _touchScrollRect = view;
            float cw = w - 30, need = _textStyle.CalcHeight(new GUIContent(_progressText), cw) + 20;
            _progressScroll = GUI.BeginScrollView(view, _progressScroll, new Rect(0, 0, cw, need));
            GUI.Label(new Rect(0, 0, cw, need), _progressText, _textStyle);
            GUI.EndScrollView();
            if (GUI.Button(new Rect(W * 0.5f - bw * 2.2f, by, bw, bh), "Achievements", _buttonStyle)) OpenAchievements();
            if (GUI.Button(new Rect(W * 0.5f - bw * 1.1f, by, bw, bh), "Copy as text", _buttonStyle)) { GUIUtility.systemCopyBuffer = _progressText; }
            if (GUI.Button(new Rect(W * 0.5f + bw * 0.1f, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenLessonMenu();
        }
    }
}
