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
            Counters.Set("signs_learned", Signs.Signs.Count(s => SignIsDone(s.Id)));   // known from the quizzes, or marked done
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
            var r = new Rect(W * 0.3f, H * 0.13f, W * 0.4f, H * 0.12f);   // below the top bar
            Fill(r, new Color(0.1f, 0.25f, 0.12f, 0.92f));
            var icon = AchIcon(_achShowing);
            if (icon != null) GUI.DrawTexture(new Rect(r.x + 6, r.y + 6, r.height - 12, r.height - 12), icon, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(r.x + r.height, r.y + 2, r.width - r.height - 6, r.height * 0.4f), "Achievement unlocked", _smallStyle);
            GUI.Label(new Rect(r.x + r.height, r.y + r.height * 0.38f, r.width - r.height - 6, r.height * 0.6f), _achShowing.Name, _textStyle);
        }

        private void OpenAchievements() { RememberUtilReturn(); CheckAchievements(); _achScroll = Vector2.zero; SetMode(Mode.Achievements); }

        private void DrawAchievements(float W, float H)
        {
            KitBackground(W, H);
            float sideW = KitSideNav(W, H, "achievements");
            if (KitPageHeader(W, H, sideW, "Achievements", "Track your milestones and see how far you've come.", $"{Ach.UnlockedCount} of {Ach.All.Count} unlocked", "trophy")) (_utilBack ?? OpenHome)();
            float x = sideW + W * 0.02f, w = W - x - W * 0.02f, y = H * 0.18f;

            // Your progress: a trophy, a count and a bar.
            var card = new Rect(x, y, w, H * 0.155f);
            Pic(card, UiArt.Tile((int)card.width, (int)card.height, new Color(0.1f, 0.2f, 0.38f), new Color(0.08f, 0.15f, 0.3f), H * 0.03f));
            float ts = card.height * 0.8f;
            Pic(new Rect(card.x + card.height * 0.2f, card.y + (card.height - ts) / 2f, ts, ts), UiArt.Disc((int)ts, new Color(1f, 0.8f, 0.2f, 0.12f)));
            KitIcon(new Rect(card.x + card.height * 0.2f + ts * 0.15f, card.y + (card.height - ts) / 2f + ts * 0.15f, ts * 0.7f, ts * 0.7f), "trophy", new Color(1f, 0.8f, 0.2f));
            float tx = card.x + card.height * 1.25f;
            GUI.Label(new Rect(tx, card.y + card.height * 0.12f, w * 0.4f, card.height * 0.3f), "Your Progress", KitText(H, 0.04f, Color.white, true));
            GUI.Label(new Rect(tx, card.y + card.height * 0.4f, w * 0.4f, card.height * 0.25f), $"{Ach.UnlockedCount} / {Ach.All.Count} achievements", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.85f)));
            float frac = Ach.All.Count > 0 ? Ach.UnlockedCount / (float)Ach.All.Count : 0f;
            var bar = new Rect(tx, card.y + card.height * 0.72f, card.xMax - tx - w * 0.08f, card.height * 0.1f);
            Fill(bar, new Color(1f, 1f, 1f, 0.15f)); Fill(new Rect(bar.x, bar.y, bar.width * frac, bar.height), Teal);
            GUI.Label(new Rect(bar.xMax + 10, card.y + card.height * 0.55f, w * 0.07f, card.height * 0.4f), $"{Mathf.RoundToInt(frac * 100)}%", KitText(H, 0.035f, Color.white, true));
            y += card.height + H * 0.025f;

            float rowH = H * 0.105f;
            var view = new Rect(x, y, w, H - y - H * 0.02f);
            _touchScrollRect = view;
            _achScroll = GUI.BeginScrollView(view, _achScroll, new Rect(0, 0, w - 24, Ach.All.Count * (rowH + 6)));
            for (int i = 0; i < Ach.All.Count; i++)
            {
                var a = Ach.All[i];
                bool got = Ach.IsUnlocked(a.Id);
                var r = new Rect(0, i * (rowH + 6), w - 24, rowH);
                if (got) KitTint(r, new Color(0.14f, 0.45f, 0.3f), new Color(0.1f, 0.35f, 0.24f), H); else KitCard(r, H);
                var icon = AchIcon(a);
                float isz = rowH * 0.78f;
                if (icon != null) { Pic(new Rect(r.x + rowH * 0.2f, r.y + (rowH - isz) / 2f, isz, isz), UiArt.Disc((int)isz, Color.white)); GUI.DrawTexture(new Rect(r.x + rowH * 0.2f + isz * 0.08f, r.y + (rowH - isz) / 2f + isz * 0.08f, isz * 0.84f, isz * 0.84f), icon, ScaleMode.ScaleToFit); }
                if (a.Min > 1) GUI.Label(new Rect(r.x + rowH * 0.2f, r.y + (rowH - isz) / 2f, isz, isz), a.Min.ToString(), KitText(H, a.Min >= 100 ? 0.024f : 0.032f, Color.white, true, TextAnchor.MiddleCenter));   // the target number on the badge
                float itx = r.x + rowH * 0.2f + isz + W * 0.02f;
                GUI.Label(new Rect(itx, r.y + rowH * 0.1f, r.width * 0.6f, rowH * 0.42f), a.Name, KitText(H, 0.034f, Color.white, true));
                GUI.Label(new Rect(itx, r.y + rowH * 0.5f, r.width * 0.6f, rowH * 0.42f), a.Description, new GUIStyle(KitText(H, 0.027f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.UpperLeft)) { fontStyle = FontStyle.Italic });
                int have = Mathf.Min(Counters.Get(a.Counter), a.Min);
                GUI.Label(new Rect(r.xMax - r.width * 0.26f, r.y + rowH * 0.12f, r.width * 0.17f, rowH * 0.4f), got ? "Unlocked" : $"{have} / {a.Min}", KitText(H, 0.032f, got ? new Color(0.6f, 1f, 0.7f) : Color.white, true, TextAnchor.MiddleLeft));
                var pb = new Rect(r.xMax - r.width * 0.26f, r.y + rowH * 0.62f, r.width * 0.17f, rowH * 0.1f);
                Fill(pb, new Color(1f, 1f, 1f, 0.15f)); Fill(new Rect(pb.x, pb.y, pb.width * (a.Min > 0 ? have / (float)a.Min : 0f), pb.height), got ? new Color(0.5f, 1f, 0.7f) : Teal);
                KitIcon(new Rect(r.xMax - rowH * 0.6f, r.y + rowH * 0.3f, rowH * 0.4f, rowH * 0.4f), "chevron", new Color(1f, 1f, 1f, 0.7f));
            }
            GUI.EndScrollView();
        }
    }
}
