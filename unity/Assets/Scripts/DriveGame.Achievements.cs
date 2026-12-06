using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Achievements (content/progress/achievements.json): small rewards for real progress. Counters that the app already knows (signs known, lessons, theory passes) are read when we check; the rest
    /// are kept on the phone as they happen (<see cref="CounterStore"/>). A toast shows each new unlock; the Achievements screen lists all 30.
    /// </summary>
    public sealed partial class DriveGame
    {
        private CounterStore _counters;
        private AchievementSet _ach;
        private readonly Queue<AchievementDef> _achToasts = new Queue<AchievementDef>();
        private AchievementDef _achShowing;
        private float _achUntil;
        private Vector2 _achScroll;
        private readonly Dictionary<string, Texture2D> _achIcons = new Dictionary<string, Texture2D>();

        private CounterStore Counters => _counters ??= CounterStore.Parse(PlayerPrefs.GetString("counters", ""));
        private AchievementSet Ach
        {
            get
            {
                if (_ach != null) return _ach;
                _ach = Load("Content/achievements", AchievementSet.FromJson, new AchievementSet());
                _ach.Restore(PlayerPrefs.GetString("ach_unlocked", ""));
                return _ach;
            }
        }

        private void SaveCounters() { PlayerPrefs.SetString("counters", Counters.Serialize()); PlayerPrefs.SetString("ach_unlocked", Ach.Serialize()); PlayerPrefs.Save(); }

        /// <summary>Counters that can be read straight from what the app already stores.</summary>
        private void SyncDerivedCounters()
        {
            var lessons = LessonsByStage();
            int done = 0, three = 0;
            foreach (var l in lessons) { int s = LessonSession.Progress.StarsFor(l.Id); if (s > 0) done++; if (s >= 3) three++; }
            Counters.Set("lessons_completed", done); Counters.Set("lessons_three_stars", three);
            Counters.Set("signs_learned", Signs.Signs.Count(s => Mastery.State(s.Id) == MasteryState.Known));
            int passed = 0; for (int n = 1; n <= 20; n++) if (TheoryBest(n) >= 43) passed++;
            Counters.Set("theory_tests_passed", passed);
            Counters.Set("hazard_clips_completed", HazardClips.Count(c => PlayerPrefs.GetInt(HazardBestKey(c.Id), -1) >= 0));
            Counters.Set("coach_faded_light", PlayerPrefs.GetInt("coach_level", 2) == 1 ? 1 : 0);
        }

        /// <summary>Call after anything that can earn one: it unlocks what is due and queues a toast for each.</summary>
        private void CheckAchievements()
        {
            if (Ach.All.Count == 0) return;
            SyncDerivedCounters();
            var fresh = Ach.Check(Counters);
            SaveCounters();
            foreach (var a in fresh) _achToasts.Enqueue(a);
        }

        /// <summary>Practice streak: consecutive days with the app opened (the best run is kept).</summary>
        private void UpdateStreak()
        {
            int today = LessonSession.Today, last = PlayerPrefs.GetInt("last_active_day", -1), streak = PlayerPrefs.GetInt("streak_now", 0);
            if (last == today) return;
            streak = last == today - 1 ? streak + 1 : 1;
            PlayerPrefs.SetInt("last_active_day", today); PlayerPrefs.SetInt("streak_now", streak);
            Counters.SetMax("streak_days", streak);
            SaveCounters();
        }

        private Texture2D AchIcon(AchievementDef a)
        {
            if (!_achIcons.TryGetValue(a.Id, out var t)) _achIcons[a.Id] = t = Resources.Load<Texture2D>("Content/icons_ach/" + a.IconName);
            return t;
        }

        private void DrawAchievementToast(float W, float H)
        {
            if (_achShowing == null || Time.time > _achUntil)
            {
                _achShowing = null;
                if (_achToasts.Count == 0) return;
                _achShowing = _achToasts.Dequeue(); _achUntil = Time.time + 5f;
            }
            Styles(H);
            var r = new Rect(W * 0.3f, H * 0.015f, W * 0.4f, H * 0.12f);
            Fill(r, new Color(0.1f, 0.25f, 0.12f, 0.92f));
            var icon = AchIcon(_achShowing);
            if (icon != null) GUI.DrawTexture(new Rect(r.x + 6, r.y + 6, r.height - 12, r.height - 12), icon, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(r.x + r.height, r.y + 2, r.width - r.height - 6, r.height * 0.4f), "Achievement unlocked", _smallStyle);
            GUI.Label(new Rect(r.x + r.height, r.y + r.height * 0.38f, r.width - r.height - 6, r.height * 0.6f), _achShowing.Name, _textStyle);
        }

        private void OpenAchievements() { CheckAchievements(); _achScroll = Vector2.zero; SetMode(Mode.Achievements); }

        private void DrawAchievements(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.06f, w = W * 0.88f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), $"Achievements     {Ach.UnlockedCount} of {Ach.All.Count}", _bigStyle);
            y += H * 0.1f;
            float bw = W * 0.22f, bh = H * 0.09f, by = H - bh - H * 0.03f;
            float rowH = H * 0.13f;
            var view = new Rect(x, y, w, by - y - H * 0.01f);
            _touchScrollRect = view;
            _achScroll = GUI.BeginScrollView(view, _achScroll, new Rect(0, 0, w - 30, Ach.All.Count * (rowH + 6)));
            for (int i = 0; i < Ach.All.Count; i++)
            {
                var a = Ach.All[i];
                bool got = Ach.IsUnlocked(a.Id);
                var r = new Rect(0, i * (rowH + 6), w - 30, rowH);
                GUI.color = got ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                Fill(r, got ? new Color(0.1f, 0.22f, 0.13f, 0.9f) : new Color(0.12f, 0.13f, 0.16f, 0.9f));
                var icon = AchIcon(a);
                if (icon != null) GUI.DrawTexture(new Rect(r.x + 8, r.y + 8, rowH - 16, rowH - 16), icon, ScaleMode.ScaleToFit);
                int have = Mathf.Min(Counters.Get(a.Counter), a.Min);
                GUI.Label(new Rect(r.x + rowH, r.y + 4, r.width - rowH - 10, rowH * 0.4f), $"{a.Name}{(got ? "   unlocked" : $"   {have} of {a.Min}")}", _textStyle);
                GUI.Label(new Rect(r.x + rowH, r.y + rowH * 0.45f, r.width - rowH - 10, rowH * 0.55f), a.Description, _smallStyle);
                GUI.color = Color.white;
            }
            GUI.EndScrollView();
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.MyProgress);
        }
    }
}
