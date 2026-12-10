using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The frame shared by Home, Progress, History and Achievements: a navigation column on the left (logo and six items) and a skyline header.</summary>
    public sealed partial class DriveGame
    {
        private struct Overall { public int LessonsDone, LessonsTotal, TheoryPassed, TheoryTotal, ClipsTried, ClipsTotal, SignsKnown, SignsTotal, CodeKnown, CodeTotal; public float Fraction; }

        private Overall OverallNumbers()
        {
            SyncDerivedCounters();
            var o = new Overall
            {
                LessonsDone = Counters.Get("lessons_completed"), LessonsTotal = LessonsByStage().Count, TheoryPassed = Counters.Get("theory_tests_passed"), TheoryTotal = 20,
                ClipsTried = Counters.Get("hazard_clips_completed"), ClipsTotal = HazardClips.Count, SignsKnown = Counters.Get("signs_learned"), SignsTotal = Signs.Signs.Count, CodeKnown = HcDoneSet().Count, CodeTotal = HighwayCode.Rules.Count,
            };
            float F(int a, int b) => b > 0 ? Mathf.Clamp01(a / (float)b) : 0f;
            o.Fraction = (F(o.LessonsDone, o.LessonsTotal) + F(o.TheoryPassed, o.TheoryTotal) + F(o.ClipsTried, o.ClipsTotal) + F(o.SignsKnown, o.SignsTotal) + F(o.CodeKnown, o.CodeTotal)) / 5f;
            return o;
        }

        /// <summary>How far through one part of the app you are, as a whole percentage ("drive", "theory", "hazard", "code" or "signs").</summary>
        private int CategoryPercent(string id)
        {
            var o = OverallNumbers();
            float F(int a, int b) => b > 0 ? Mathf.Clamp01(a / (float)b) : 0f;
            float f = id == "drive" ? F(o.LessonsDone, o.LessonsTotal) : id == "theory" ? F(o.TheoryPassed, o.TheoryTotal) : id == "hazard" ? F(o.ClipsTried, o.ClipsTotal) : id == "code" ? F(o.CodeKnown, o.CodeTotal) : F(o.SignsKnown, o.SignsTotal);
            return Mathf.RoundToInt(f * 100f);
        }

        /// <summary>The left column: Home and the five parts of the app. <paramref name="selected"/> is "home", "drive", "theory", "hazard", "code" or "signs" (anything else highlights nothing). Returns its width.</summary>
        private float KitSideNav(float W, float H, string selected)
        {
            float sideW = W * 0.2f;
            Fill(new Rect(0, 0, sideW, H), new Color(0.055f, 0.095f, 0.2f, 1f));
            Fill(new Rect(sideW, 0, 2f, H), new Color(1f, 1f, 1f, 0.05f));
            float logo = H * 0.115f;
            Pic(new Rect(sideW / 2f - logo / 2f, H * 0.022f, logo, logo * 0.9f), UiArt.Icon("logo", 256, Color.white));
            GUI.Label(new Rect(0, H * 0.14f, sideW, H * 0.06f), "L to Local", new GUIStyle(_bigStyle) { alignment = TextAnchor.MiddleCenter, fontSize = UiScale.Font(H, 0.046f), normal = { textColor = Color.white } });
            GUI.Label(new Rect(0, H * 0.192f, sideW, H * 0.04f), "Learn • Practice • Pass", new GUIStyle(_smallStyle) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Normal, fontSize = UiScale.Font(H, 0.026f), normal = { textColor = new Color(1f, 1f, 1f, 0.8f) } });
            float ny = H * 0.255f, nh = H * 0.092f, ngap = H * 0.013f, nx = W * 0.012f, nw = sideW - 2 * nx;
            var nav = new (string key, string icon, string label, System.Action act)[]
            {
                ("home", "home", "Home", OpenHome), ("drive", "wheel", "Learn to Drive", () => OpenCategory("drive")), ("theory", "clipboard", "Theory Test", () => OpenCategory("theory")),
                ("hazard", "video", "Hazard", () => OpenCategory("hazard")), ("code", "book", "Highway Code", () => OpenCategory("code")), ("signs", "triangle", "Road Signs", () => OpenCategory("signs")),
            };
            for (int i = 0; i < nav.Length; i++)
            {
                var r = new Rect(nx, ny + i * (nh + ngap), nw, nh);
                bool sel = nav[i].key == selected;
                Pic(r, UiArt.Tile((int)r.width, (int)r.height, sel ? new Color(0.18f, 0.5f, 1f) : new Color(0.1f, 0.15f, 0.29f), sel ? new Color(0.1f, 0.4f, 0.95f) : new Color(0.09f, 0.14f, 0.27f), H * 0.02f));
                float ic = nh * 0.46f;
                Pic(new Rect(r.x + nw * 0.07f, r.y + (nh - ic) / 2f, ic, ic), UiArt.Icon(nav[i].icon, 128, new Color(1f, 1f, 1f, sel ? 1f : 0.85f)));
                float tx = r.x + nw * 0.07f + ic + nw * 0.07f;
                GUI.Label(new Rect(tx, r.y, r.xMax - tx, nh), nav[i].label, new GUIStyle(_textStyle) { fontStyle = FontStyle.Bold, fontSize = UiScale.Font(H, nav[i].label.Length > 14 ? 0.0235f : 0.032f), alignment = TextAnchor.MiddleLeft, wordWrap = false, clipping = TextClipping.Clip, normal = { textColor = Color.white } });
                if (!sel && GUI.Button(r, GUIContent.none, GUIStyle.none)) nav[i].act();
            }
            return sideW;
        }

        private System.Action _utilBack;

        /// <summary>Remember the page you are on, so Back from Progress, History, Achievements, Settings or Today's Plan returns to it (moving between those pages keeps the first one).</summary>
        private void RememberUtilReturn()
        {
            var m = _mode; var cat = _category;
            if (m == Mode.Category) _utilBack = () => OpenCategory(cat);
            else if (m == Mode.HcHome || m == Mode.HcLearn) _utilBack = OpenHighwayCode;
            else if (m == Mode.Home) _utilBack = OpenHome;
            else if (m != Mode.History && m != Mode.Achievements && m != Mode.MyProgress && m != Mode.Settings && m != Mode.Today) _utilBack = OpenHome;
        }

        /// <summary>Achievements, History and Settings: three buttons at the top right of every page that has the left column. The one for the page you are on is lit. Returns the left edge of the buttons.</summary>
        private float KitUtilButtons(float W, float H)
        {
            string cur = _mode == Mode.History ? "history" : _mode == Mode.Achievements ? "achievements" : _mode == Mode.Settings ? "settings" : "";
            var items = new (string icon, string key, System.Action act)[] { ("trophy", "achievements", OpenAchievements), ("clock", "history", OpenHistory), ("gear", "settings", OpenSettings) };
            float b = H * 0.085f, gap = W * 0.007f, x0 = W - W * 0.018f - 3 * b - 2 * gap, y = H * 0.037f;
            for (int i = 0; i < 3; i++)
            {
                var r = new Rect(x0 + i * (b + gap), y, b, b);
                bool lit = items[i].key == cur;
                HudGlassPic(r, 0.3f, lit);
                KitIcon(new Rect(r.x + b * 0.22f, r.y + b * 0.22f, b * 0.56f, b * 0.56f), items[i].icon, Color.white);
                if (!lit && GUI.Button(r, GUIContent.none, GUIStyle.none)) items[i].act();
            }
            return x0;
        }

        /// <summary>The skyline header for pages next to the navigation column: back arrow, title, a line under it, optionally a chip, and the Achievements, History and Settings buttons.</summary>
        private bool KitPageHeader(float W, float H, float sideW, string title, string subtitle, string chipText = "", string chipIcon = "")
        {
            float hh = H * 0.16f;
            Pic(new Rect(sideW + 2f, 0, W - sideW - 2f, hh), UiArt.Banner((int)(W - sideW), (int)hh));
            var back = new Rect(sideW + W * 0.012f, hh * 0.2f, hh * 0.32f, hh * 0.32f);
            KitIcon(back, "back", Color.white);
            GUI.Label(new Rect(sideW + W * 0.05f, hh * 0.08f, W * 0.4f, hh * 0.5f), title, KitText(H, title.Length > 16 ? 0.055f : 0.07f, Color.white, true));
            GUI.Label(new Rect(sideW + W * 0.05f, hh * 0.56f, W * 0.42f, hh * 0.3f), subtitle, KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.85f)));
            float util = KitUtilButtons(W, H);
            if (chipText.Length > 0)
            {
                float cw = W * 0.2f;
                var cr = new Rect(util - cw - W * 0.012f, hh * 0.18f, cw, hh * 0.4f);
                KitChip(cr, chipText, false, H, chipIcon);
            }
            return GUI.Button(new Rect(sideW, 0, W * 0.06f, hh * 0.7f), GUIContent.none, GUIStyle.none);
        }

        /// <summary>The progress strip under the header (Home and every section page): a ring, a title, and a row of numbers, each with an optional bar (a bar of -1 means none). Returns true when tapped.</summary>
        private bool DrawProgressStrip(Rect strip, float frac, string title, string sub, (string value, string label, float bar)[] stats, float H)
        {
            Pic(strip, UiArt.Tile((int)strip.width, (int)strip.height, new Color(0.1f, 0.17f, 0.34f), new Color(0.08f, 0.13f, 0.27f), H * 0.03f));
            Pic(new Rect(strip.x + 2, strip.y + 2, strip.width - 4, strip.height - 4), UiArt.Tile((int)strip.width - 4, (int)strip.height - 4, new Color(0.08f, 0.14f, 0.3f), new Color(0.07f, 0.12f, 0.25f), H * 0.028f));
            float rs = strip.height * 0.88f;
            Pic(new Rect(strip.x + strip.height * 0.12f, strip.y + (strip.height - rs) / 2f, rs, rs), UiArt.ProgressRing((int)rs, frac, Teal, new Color(1f, 1f, 1f, 0.12f)));
            GUI.Label(new Rect(strip.x + strip.height * 0.12f, strip.y, rs, strip.height), $"{Mathf.RoundToInt(frac * 100)}%", KitText(H, 0.036f, Color.white, true, TextAnchor.MiddleCenter));
            float sx = strip.x + strip.height * 1.15f;
            GUI.Label(new Rect(sx, strip.y + strip.height * 0.2f, strip.width * 0.16f, strip.height * 0.35f), title, KitText(H, 0.032f, Color.white, true));
            GUI.Label(new Rect(sx, strip.y + strip.height * 0.52f, strip.width * 0.16f, strip.height * 0.3f), sub, KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.7f)));
            float cx0 = strip.x + strip.width * 0.27f, cw = (strip.xMax - strip.height * 0.7f - cx0) / Mathf.Max(1, stats.Length);
            for (int i = 0; i < stats.Length; i++)
            {
                float cx = cx0 + i * cw;
                Fill(new Rect(cx - 6, strip.y + strip.height * 0.18f, 2f, strip.height * 0.64f), new Color(1f, 1f, 1f, 0.12f));
                GUI.Label(new Rect(cx + 8, strip.y + strip.height * 0.1f, cw - 16, strip.height * 0.42f), stats[i].value, KitText(H, 0.042f, Color.white, true));
                if (stats[i].bar >= 0f)
                {
                    Fill(new Rect(cx + 8, strip.y + strip.height * 0.55f, cw - 24, 4f), new Color(1f, 1f, 1f, 0.14f));
                    Fill(new Rect(cx + 8, strip.y + strip.height * 0.55f, (cw - 24) * Mathf.Clamp01(stats[i].bar), 4f), Teal);
                }
                GUI.Label(new Rect(cx + 8, strip.y + strip.height * 0.6f, cw - 12, strip.height * 0.32f), stats[i].label, KitText(H, 0.021f, new Color(1f, 1f, 1f, 0.75f)));
            }
            KitIcon(new Rect(strip.xMax - strip.height * 0.55f, strip.y + strip.height * 0.28f, strip.height * 0.44f, strip.height * 0.44f), "chevron", Color.white);
            return GUI.Button(strip, GUIContent.none, GUIStyle.none);
        }

        /// <summary>The strip for one section page: its own numbers only.</summary>
        private bool DrawSectionStrip(Rect strip, string id, float H)
        {
            var o = OverallNumbers();
            float F(int a, int b) => b > 0 ? Mathf.Clamp01(a / (float)b) : 0f;
            float frac = CategoryPercent(id) / 100f;
            string title = "Your Progress", sub = CategoryTitle(id);
            (string, string, float)[] stats;
            switch (id)
            {
                case "drive":
                    stats = new[] { ($"{o.LessonsDone} / {o.LessonsTotal}", "Lessons completed", F(o.LessonsDone, o.LessonsTotal)), ($"{Counters.Get("lessons_three_stars")}", "3-star lessons", -1f), ($"{MockHistory.Entries.Count(e => e.Passed)}", "Mock tests", -1f), ($"{Counters.Get("streak_days")}", "Day streak", -1f) };
                    break;
                case "theory":
                    int best = 0; for (int n = 1; n <= TheorySetCount; n++) best = Mathf.Max(best, TheoryBest(n));
                    stats = new[] { ($"{o.TheoryPassed} / {o.TheoryTotal}", "Tests passed", F(o.TheoryPassed, o.TheoryTotal)), (best < 0 ? "-" : $"{best} / 50", "Best score", best < 0 ? 0f : best / 50f), ($"{Counters.Get("theory_questions_reviewed")}", "Reviewed", -1f), ($"{ReviewDueCount()}", "Due for review", -1f) };
                    break;
                case "hazard":
                    stats = new[] { ($"{o.ClipsTried} / {o.ClipsTotal}", "Clips tried", F(o.ClipsTried, o.ClipsTotal)), ($"{Counters.Get("best_hazard_score")} / {HazardScoring.MaxPoints}", "Best clip score", F(Counters.Get("best_hazard_score"), HazardScoring.MaxPoints)) };
                    break;
                case "code":
                    stats = new[] { ($"{o.CodeKnown} / {o.CodeTotal}", "Rules done", F(o.CodeKnown, o.CodeTotal)), ($"{FlashKnown.Count} / {Deck.Cards.Count}", "Quiz cards known", F(FlashKnown.Count, Deck.Cards.Count)), ($"{HcBookmarkSet().Count}", "Bookmarked", -1f) };
                    break;
                default:
                    stats = new[] { ($"{o.SignsKnown} / {o.SignsTotal}", "Signs done", F(o.SignsKnown, o.SignsTotal)), ($"{Counters.Get("sign_quizzes_passed")}", "Quizzes passed", -1f), ($"{Counters.Get("lookalikes_cleared")}", "Look-alikes", -1f), ($"{Counters.Get("signs_seen_driving")}", "Signs seen driving", -1f) };
                    break;
            }
            return DrawProgressStrip(strip, frac, title, sub, stats, H);
        }
    }
}
