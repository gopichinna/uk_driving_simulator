using System.Linq;
using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>History: what the learner finished in the last 30 days (tests, quizzes, hazard clips, lessons, mock driving tests), newest first, grouped by day.</summary>
    public sealed partial class DriveGame
    {
        private ActivityLog _activity;
        private ActivityLog Activity => _activity ??= ActivityLog.Parse(PlayerPrefs.GetString("activity_log", ""));
        private Vector2 _historyScroll;

        private void LogActivity(string kind, string title, string detail, int passed = -1)
        {
            Activity.Add(TodayNumber, kind, title, detail, passed);
            PlayerPrefs.SetString("activity_log", Activity.Serialize());
            PlayerPrefs.Save();
        }

        private void OpenHistory() { RememberUtilReturn(); _historyScroll = Vector2.zero; SetMode(Mode.History); }

        private static string KindWord(string kind) => kind switch
        {
            "theory" => "Theory test", "quiz" => "Quiz", "hazard" => "Hazard clip", "hazardtest" => "Hazard test", "lesson" => "Lesson", "mockdrive" => "Mock driving test", _ => "Activity",
        };

        private int _historyFilter, _historyRange = 30;

        private static int FilterOf(string kind) => kind switch { "lesson" or "mockdrive" => 1, "theory" => 2, "hazard" or "hazardtest" => 3, "quiz" => 4, _ => 0 };

        private void DrawHistory(float W, float H)
        {
            KitBackground(W, H);
            float sideW = KitSideNav(W, H, "history");
            if (KitPageHeader(W, H, sideW, "History", "What you finished in the last 30 days.")) (_utilBack ?? OpenHome)();
            float x = sideW + W * 0.02f, w = W - x - W * 0.02f, y = H * 0.18f;

            // Filter chips and the time range.
            string[] names = { "All activity", "Lessons", "Theory tests", "Hazard clips", "Quizzes" };
            string[] icons = { "star", "wheel", "clipboard", "video", "check" };
            float cx = x;
            var chipFont = KitText(H, 0.024f, Color.white, true);
            for (int i = 0; i < names.Length; i++)
            {
                float cw = chipFont.CalcSize(new GUIContent(names[i])).x + H * 0.07f * 1.25f;
                if (KitChip(new Rect(cx, y, cw, H * 0.07f), names[i], _historyFilter == i, H, icons[i])) { _historyFilter = i; _historyScroll = Vector2.zero; }
                cx += cw + W * 0.006f;
            }
            if (KitChip(new Rect(W - W * 0.02f - w * 0.17f, y, w * 0.17f, H * 0.07f), $"Last {_historyRange} days", false, H, "calendar")) _historyRange = _historyRange == 30 ? 7 : _historyRange == 7 ? 14 : 30;
            y += H * 0.095f;

            // Four count tiles.
            var all = Activity.ByDay(TodayNumber).SelectMany(d => d.items.Select(e => (day: d.day, e))).Where(t => TodayNumber - t.day < _historyRange).ToList();
            var tiles = new (string label, string icon, Color top, Color bottom, int filter)[]
            {
                ("Lessons", "wheel", new Color(0.12f, 0.4f, 0.85f), new Color(0.08f, 0.28f, 0.65f), 1), ("Theory tests", "clipboard", new Color(0.12f, 0.6f, 0.3f), new Color(0.08f, 0.45f, 0.22f), 2),
                ("Hazard clips", "video", new Color(0.78f, 0.18f, 0.25f), new Color(0.58f, 0.12f, 0.18f), 3), ("Quizzes", "check", new Color(0.5f, 0.4f, 0.85f), new Color(0.37f, 0.3f, 0.68f), 4),
            };
            float gap = W * 0.012f, tw = (w - 3 * gap) / 4f, th = H * 0.11f;
            for (int i = 0; i < 4; i++)
            {
                var r = new Rect(x + i * (tw + gap), y, tw, th);
                Pic(r, UiArt.Tile((int)r.width, (int)r.height, tiles[i].top, tiles[i].bottom, H * 0.025f));
                KitIconTile(new Rect(r.x + th * 0.15f, r.y + th * 0.15f, th * 0.7f, th * 0.7f), tiles[i].top * 1.1f, tiles[i].icon, H);
                GUI.Label(new Rect(r.x + th * 1.0f, r.y + th * 0.08f, tw - th, th * 0.5f), all.Count(t => FilterOf(t.e.Kind) == tiles[i].filter).ToString(), KitText(H, 0.045f, Color.white, true));
                GUI.Label(new Rect(r.x + th * 1.0f, r.y + th * 0.52f, tw - th, th * 0.4f), tiles[i].label, KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.9f)));
            }
            y += th + H * 0.03f;

            var shown = all.Where(t => _historyFilter == 0 || FilterOf(t.e.Kind) == _historyFilter).ToList();
            var area = new Rect(x, y, w, H - y - H * 0.03f);
            _touchScrollRect = area;
            if (shown.Count == 0)
            {
                KitCard(area, H);
                float ds = area.height * 0.7f;
                Pic(new Rect(area.x + area.width * 0.12f, area.y + (area.height - ds) / 2f, ds, ds), UiArt.Disc((int)ds, new Color(0.16f, 0.25f, 0.45f)));
                Pic(new Rect(area.x + area.width * 0.12f + ds * 0.15f, area.y + (area.height - ds) / 2f + ds * 0.15f, ds * 0.7f, ds * 0.7f), UiArt.Illustration("clipboard", 160));
                float tx = area.x + area.width * 0.12f + ds + area.width * 0.04f;
                GUI.Label(new Rect(tx, area.y + area.height * 0.12f, area.width * 0.5f, area.height * 0.2f), "No history yet", KitText(H, 0.045f, Color.white, true));
                GUI.Label(new Rect(tx, area.y + area.height * 0.32f, area.width * 0.5f, area.height * 0.3f), "Finish a lesson, take a theory test, try a hazard clip or complete a quiz and it will show here.", KitText(H, 0.03f, Color.white, false, TextAnchor.UpperLeft, true));
                if (KitButton(new Rect(tx, area.y + area.height * 0.66f, area.width * 0.28f, area.height * 0.22f), "Start learning", H, true, "play")) OpenHome();
            }
            else
            {
                float rowH = H * 0.075f, headH = H * 0.06f, total = 0;
                var groups = shown.GroupBy(t => t.day).OrderByDescending(g => g.Key).ToList();
                foreach (var g in groups) total += headH + g.Count() * (rowH + 4);
                _historyScroll = GUI.BeginScrollView(area, _historyScroll, new Rect(0, 0, area.width - 24, total));
                float cy = 0;
                foreach (var g in groups)
                {
                    var date = new System.DateTime(2020, 1, 1).AddDays(g.Key);
                    GUI.Label(new Rect(0, cy, area.width, headH), ActivityLog.DayLabel(g.Key, TodayNumber, _ => date.ToString("dddd d MMM")), KitText(H, 0.032f, new Color(1f, 0.85f, 0.4f), true));
                    cy += headH;
                    foreach (var t in g.Reverse())
                    {
                        var r = new Rect(0, cy, area.width - 24, rowH);
                        KitCard(r, H);
                        GUI.Label(new Rect(r.x + 20, r.y, r.width * 0.6f, rowH), $"{KindWord(t.e.Kind)}: {t.e.Title}", KitText(H, 0.03f, Color.white, true));
                        string result = t.e.Passed == 1 ? "Passed" : t.e.Passed == 0 ? "Not passed" : "";
                        GUI.Label(new Rect(r.x + r.width * 0.5f, r.y, r.width * 0.5f - 20, rowH), result.Length > 0 ? $"{t.e.Detail}   {result}" : t.e.Detail, KitText(H, 0.03f, t.e.Passed == 1 ? new Color(0.5f, 1f, 0.6f) : t.e.Passed == 0 ? new Color(1f, 0.55f, 0.5f) : Color.white, false, TextAnchor.MiddleRight));
                        cy += rowH + 4;
                    }
                }
                GUI.EndScrollView();
            }
        }

        // ---- Learning time: seconds spent in the app while you are using it (it pauses after a minute with no touch). ----
        private LearningTime _learnTime;
        private LearningTime LearnTime => _learnTime ??= LearningTime.Parse(PlayerPrefs.GetString("learning_time", ""));
        private float _lastTouchAt, _learnSaveAt;

        private void TrackLearningTime(float dt)
        {
            if (Input.touchCount > 0 || Input.GetMouseButton(0) || Input.anyKey) _lastTouchAt = Time.unscaledTime;
            if (!Application.isFocused || Time.unscaledTime - _lastTouchAt > 60f || dt > 1f) return;
            LearnTime.Add(TodayNumber, dt);
            if (Time.unscaledTime > _learnSaveAt) { _learnSaveAt = Time.unscaledTime + 15f; SaveLearningTime(); }
        }

        private void SaveLearningTime() { if (_learnTime == null) return; PlayerPrefs.SetString("learning_time", _learnTime.Serialize()); PlayerPrefs.Save(); }
    }
}
