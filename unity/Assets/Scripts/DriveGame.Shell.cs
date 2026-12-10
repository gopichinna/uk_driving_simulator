using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The frame shared by Home, Progress, History and Achievements: a navigation column on the left (logo and six items) and a skyline header.</summary>
    public sealed partial class DriveGame
    {
        private struct Overall { public int LessonsDone, LessonsTotal, TheoryPassed, TheoryTotal, ClipsTried, ClipsTotal, SignsKnown, SignsTotal; public float Fraction; }

        private Overall OverallNumbers()
        {
            SyncDerivedCounters();
            var o = new Overall
            {
                LessonsDone = Counters.Get("lessons_completed"), LessonsTotal = LessonsByStage().Count, TheoryPassed = Counters.Get("theory_tests_passed"), TheoryTotal = 20,
                ClipsTried = Counters.Get("hazard_clips_completed"), ClipsTotal = HazardClips.Count, SignsKnown = Counters.Get("signs_learned"), SignsTotal = Signs.Signs.Count,
            };
            float F(int a, int b) => b > 0 ? Mathf.Clamp01(a / (float)b) : 0f;
            o.Fraction = (F(o.LessonsDone, o.LessonsTotal) + F(o.TheoryPassed, o.TheoryTotal) + F(o.ClipsTried, o.ClipsTotal) + F(o.SignsKnown, o.SignsTotal)) / 4f;
            return o;
        }

        /// <summary>The left column. <paramref name="selected"/> is "home", "plan", "progress", "history", "achievements" or "settings". Returns its width.</summary>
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
                ("home", "home", "Home", OpenHome), ("plan", "calendar", "Today's Plan", OpenToday), ("progress", "bars", "Progress", OpenMyProgress),
                ("history", "clock", "History", OpenHistory), ("achievements", "trophy", "Achievements", OpenAchievements), ("settings", "gear", "Settings", OpenSettings),
            };
            for (int i = 0; i < nav.Length; i++)
            {
                var r = new Rect(nx, ny + i * (nh + ngap), nw, nh);
                bool sel = nav[i].key == selected;
                Pic(r, UiArt.Tile((int)r.width, (int)r.height, sel ? new Color(0.18f, 0.5f, 1f) : new Color(0.1f, 0.15f, 0.29f), sel ? new Color(0.1f, 0.4f, 0.95f) : new Color(0.09f, 0.14f, 0.27f), H * 0.02f));
                float ic = nh * 0.46f;
                Pic(new Rect(r.x + nw * 0.07f, r.y + (nh - ic) / 2f, ic, ic), UiArt.Icon(nav[i].icon, 128, new Color(1f, 1f, 1f, sel ? 1f : 0.85f)));
                float tx = r.x + nw * 0.07f + ic + nw * 0.07f;
                GUI.Label(new Rect(tx, r.y, r.xMax - tx, nh), nav[i].label, new GUIStyle(_textStyle) { fontStyle = FontStyle.Bold, fontSize = UiScale.Font(H, 0.034f), alignment = TextAnchor.MiddleLeft, normal = { textColor = Color.white } });
                if (!sel && GUI.Button(r, GUIContent.none, GUIStyle.none)) nav[i].act();
            }
            return sideW;
        }

        /// <summary>The skyline header for pages next to the navigation column: back arrow, title, a line under it, and optionally a chip on the right.</summary>
        private bool KitPageHeader(float W, float H, float sideW, string title, string subtitle, string chipText = "", string chipIcon = "")
        {
            float hh = H * 0.16f;
            Pic(new Rect(sideW + 2f, 0, W - sideW - 2f, hh), UiArt.Banner((int)(W - sideW), (int)hh));
            var back = new Rect(sideW + W * 0.012f, hh * 0.2f, hh * 0.32f, hh * 0.32f);
            KitIcon(back, "back", Color.white);
            GUI.Label(new Rect(sideW + W * 0.05f, hh * 0.08f, W * 0.5f, hh * 0.5f), title, KitText(H, 0.07f, Color.white, true));
            GUI.Label(new Rect(sideW + W * 0.05f, hh * 0.56f, W * 0.55f, hh * 0.3f), subtitle, KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.85f)));
            if (chipText.Length > 0)
            {
                var cr = new Rect(W - W * 0.27f - W * 0.015f, hh * 0.18f, W * 0.27f, hh * 0.4f);
                KitChip(cr, chipText, false, H, chipIcon);
            }
            return GUI.Button(new Rect(sideW, 0, W * 0.06f, hh * 0.7f), GUIContent.none, GUIStyle.none);
        }
    }
}
