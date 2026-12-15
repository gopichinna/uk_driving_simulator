using System.Collections.Generic;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The shared "result and celebration" card shown when the player finishes something (lesson, practice, mock test, hazard clips).
    /// A card with the score, stars that pop in one by one, a ring that fills, a share strip, and an optional "What to do next" block.
    /// </summary>
    public sealed partial class DriveGame
    {
        private float _resultOpenedAt;       // Time.unscaledTime when the current result screen opened (set in SetMode)
        private bool _resultChimed;          // the celebration chime plays once per screen
        private int _resultTab;              // 0 = Review, 1 = Get help

        private static string ResultHeadline(int percent) =>
            percent >= 100 ? Ui.Get("result.headline.top", "Top score, well done") :
            percent >= 80 ? Ui.Get("result.headline.good", "Great work") :
            percent >= 50 ? Ui.Get("result.headline.ok", "Good effort, keep going") :
            Ui.Get("result.headline.low", "Keep practising, you will get there");

        private static float ResultEaseOut(float t) { t = Mathf.Clamp01(t); float u = 1f - t; return 1f - u * u * u; }

        /// <summary>Scale 0 to 1 with a little overshoot (a pop).</summary>
        private static float ResultPop(float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            const float c1 = 1.70158f, c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        /// <summary>
        /// Draws the result card inside <paramref name="area"/> and returns the y below it. A wide, short area gets a one-row layout;
        /// a taller area gets a stacked layout. <paramref name="animT"/> is seconds since the screen opened.
        /// </summary>
        private float DrawResultCard(Rect area, float H, int score, int total, int stars, string headline, float animT, int maxStars = 5)
        {
            float frac = total > 0 ? Mathf.Clamp01((float)score / total) : 0f;
            int pct = Mathf.RoundToInt(frac * 100f);
            stars = Mathf.Clamp(stars, 0, maxStars);
            Color rc = frac >= 0.8f ? Teal : frac >= 0.5f ? TqGold : TqBad;
            Color gold = new Color(1f, 0.8f, 0.2f), dim = new Color(1f, 1f, 1f, 0.22f), soft = new Color(1f, 1f, 1f, 0.8f);
            KitCard(area, H, frac >= 0.8f);

            if (!_resultChimed && animT > 0.25f)
            {
                _resultChimed = true;
                if (stars > 0 && SoundOn && _sfx != null && _chimeGood != null) _sfx.PlayOneShot(_chimeGood, 0.5f);
            }
            // The ring fills over about 1 s, in 20 steps so only a few textures are made.
            float q = Mathf.Round(ResultEaseOut(animT) * 20f) / 20f;
            float ringFrac = q >= 1f ? frac : frac * q;
            string scoreText = $"{Ui.Get("result.score", "Your score")} {score}/{total}";
            string shareLabel = Ui.Get("result.share_title", "Share your success");
            bool wide = area.width > area.height * 2f;
            float h = area.height;

            if (wide)
            {
                float pad = h * 0.1f, rs = h * 0.8f;
                var ringR = new Rect(area.x + pad, area.y + (h - rs) / 2f, rs, rs);
                DrawResultRing(ringR, ringFrac, pct, rc, H);
                float shareW = area.width * 0.24f, mx = ringR.xMax + pad, mw = area.xMax - pad - shareW - pad - mx;
                GUI.Label(new Rect(mx, area.y + h * 0.06f, mw, h * 0.28f), headline, KitText(H, 0.032f, Color.white, true, TextAnchor.MiddleLeft, true));
                float ss = Mathf.Min(h * 0.28f, mw / (maxStars * 1.15f));
                DrawResultStars(new Rect(mx, area.y + h * 0.38f, ss * 1.15f * maxStars, ss), stars, maxStars, animT, gold, dim);
                GUI.Label(new Rect(mx, area.y + h * 0.7f, mw, h * 0.24f), scoreText, KitText(H, 0.028f, soft, false, TextAnchor.MiddleLeft));
                float sx = area.xMax - pad - shareW;
                GUI.Label(new Rect(sx, area.y + h * 0.1f, shareW, h * 0.36f), shareLabel, KitText(H, 0.024f, soft, true, TextAnchor.MiddleCenter, true));
                if (KitButton(new Rect(sx, area.y + h * 0.5f, shareW, h * 0.34f), Ui.Get("result.btn.share", "Share"), H, false, "")) ShareResult(score, total);
            }
            else
            {
                float pad = area.width * 0.06f, cy = area.y + h * 0.03f;
                GUI.Label(new Rect(area.x + pad, cy, area.width - 2f * pad, h * 0.12f), headline, KitText(H, 0.028f, Color.white, true, TextAnchor.MiddleCenter, true));
                cy += h * 0.13f;
                float ss = Mathf.Min(h * 0.1f, (area.width - 2f * pad) / (maxStars * 1.15f)), rowW = ss * 1.15f * maxStars;
                DrawResultStars(new Rect(area.center.x - rowW / 2f, cy, rowW, ss), stars, maxStars, animT, gold, dim);
                cy += ss + h * 0.02f;
                float rs = Mathf.Min(area.width * 0.6f, h * 0.36f);
                DrawResultRing(new Rect(area.center.x - rs / 2f, cy, rs, rs), ringFrac, pct, rc, H);
                cy += rs + h * 0.01f;
                GUI.Label(new Rect(area.x + pad, cy, area.width - 2f * pad, h * 0.08f), scoreText, KitText(H, 0.028f, soft, false, TextAnchor.MiddleCenter));
                if (KitButton(new Rect(area.x + pad, area.yMax - h * 0.17f, area.width - 2f * pad, h * 0.13f), shareLabel, H, false, "")) ShareResult(score, total);
            }
            return area.yMax;
        }

        private void DrawResultRing(Rect r, float ringFrac, int pct, Color rc, float H)
        {
            Pic(r, UiArt.ProgressRing(Mathf.Max(8, (int)r.width), ringFrac, rc, new Color(1f, 1f, 1f, 0.12f)));
            GUI.Label(r, pct + "%", KitText(H, 0.04f, Color.white, true, TextAnchor.MiddleCenter));
        }

        /// <summary>A row of stars; earned ones pop in one after the other, the rest stay dim.</summary>
        private void DrawResultStars(Rect row, int stars, int maxStars, float animT, Color gold, Color dim)
        {
            float s = row.height, step = s * 1.15f;
            for (int i = 0; i < maxStars; i++)
            {
                var cell = new Rect(row.x + i * step, row.y, s, s);
                if (i >= stars) { KitIcon(cell, "star", dim); continue; }
                float k = ResultPop((animT - (0.2f + i * 0.2f)) / 0.35f);
                if (k <= 0.01f) { KitIcon(cell, "star", dim); continue; }
                float sz = s * k;
                KitIcon(new Rect(cell.center.x - sz / 2f, cell.center.y - sz / 2f, sz, sz), "star", gold);
            }
        }

        /// <summary>Opens the phone's share sheet with a short text. No name, email or other personal data. Does nothing outside Android.</summary>
        private void ShareResult(int score, int total)
        {
            string text = Ui.Get("result.share_text", "I scored {a}/{b} in L to Local", ("a", score), ("b", total));
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var intent = new AndroidJavaObject("android.content.Intent"))
                {
                    intent.Call<AndroidJavaObject>("setAction", "android.intent.action.SEND");
                    intent.Call<AndroidJavaObject>("setType", "text/plain");
                    intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text);
                    using (var intentClass = new AndroidJavaClass("android.content.Intent"))
                    using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Share"))
                        activity.Call("startActivity", chooser);
                }
            }
            catch (System.Exception e) { Debug.LogWarning("[LToLocal] Share failed: " + e.Message); }
#else
            Debug.Log("[LToLocal] Share (Android only): " + text);
#endif
        }

        /// <summary>
        /// "What to do next": a card with two tabs, Review and Get help. Each tab has a short text and a row of buttons
        /// (the first button is the primary one). Returns the y below the card.
        /// </summary>
        private float DrawResultNext(Rect area, float H, string reviewText, string helpText, (string label, System.Action action)[] reviewButtons, (string label, System.Action action)[] helpButtons)
        {
            KitCard(area, H);
            float pad = area.height * 0.06f, cy = area.y + pad;
            GUI.Label(new Rect(area.x + pad, cy, area.width - 2f * pad, H * 0.05f), Ui.Get("result.next_title", "What to do next"), KitText(H, 0.03f, Teal, true));
            cy += H * 0.055f;
            float tabH = Mathf.Min(area.height * 0.2f, H * 0.065f), tabW = area.width * 0.22f;
            if (KitChip(new Rect(area.x + pad, cy, tabW, tabH), Ui.Get("result.review", "Review"), _resultTab == 0, H)) _resultTab = 0;
            if (KitChip(new Rect(area.x + pad + tabW + pad * 0.5f, cy, tabW, tabH), Ui.Get("result.get_help", "Get help"), _resultTab == 1, H)) _resultTab = 1;
            cy += tabH + pad * 0.5f;
            string body = _resultTab == 0 ? reviewText : helpText;
            var buttons = _resultTab == 0 ? reviewButtons : helpButtons;
            float btnH = Mathf.Min(area.height * 0.26f, H * 0.085f), btnY = area.yMax - pad - btnH;
            float room = Mathf.Max(0f, btnY - cy - pad * 0.3f), bodyW = area.width - 2f * pad;
            // Fit the sentence in the room above the buttons on any screen: shrink the text a step at a time instead of cutting it off.
            GUIStyle bodyStyle = null;
            foreach (float size in new[] { 0.026f, 0.024f, 0.022f, 0.02f, 0.018f })
            {
                bodyStyle = KitText(H, size, new Color(1f, 1f, 1f, 0.85f), false, TextAnchor.UpperLeft, true);
                if (bodyStyle.CalcHeight(new GUIContent(body ?? ""), bodyW) <= room) break;
            }
            GUI.Label(new Rect(area.x + pad, cy, bodyW, room), body ?? "", bodyStyle);
            if (buttons != null && buttons.Length > 0)
            {
                float bw = (area.width - pad * (buttons.Length + 1)) / buttons.Length;
                for (int i = 0; i < buttons.Length; i++)
                    if (KitButton(new Rect(area.x + pad + i * (bw + pad), btnY, bw, btnH), buttons[i].label, H, i == 0, "")) buttons[i].action?.Invoke();
            }
            return area.yMax;
        }

        /// <summary>The "what to do next" sentence for a finish type ("lesson", "practice", "mock", "hazard_clip", "hazard_test").</summary>
        private static string ResultNextText(string kind, bool pass) => Ui.Get($"result.next.{kind}.{(pass ? "pass" : "not_yet")}", pass ? "Well done. Review your answers to sharpen up." : "Review what you missed, then try again.");

        private static string ResultHelpText() => Ui.Get("result.get_help_text", "Read the Highway Code rules for the topics you missed.");

        /// <summary>The Help tab's one button: opens the in-app Highway Code.</summary>
        private (string label, System.Action action)[] ResultHelpButtons() => new (string label, System.Action action)[] { (Ui.Get("result.btn.highway_code", "Highway Code"), OpenHighwayCode) };

        /// <summary>The Help tab's button for a result that knows which rules the player needs: opens those rules in the in-app Highway Code (Back returns to the result).</summary>
        private (string label, System.Action action)[] ResultHelpButtons(IReadOnlyList<string> ruleIds, Mode back)
        {
            if (ruleIds == null || ruleIds.Count == 0) return ResultHelpButtons();
            return new (string label, System.Action action)[] { (Ui.Get("result.btn.highway_code", "Highway Code"), () => OpenHighwayCodeFor(ruleIds, "", back)) };
        }
    }
}
