using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The look of the hazard perception screens: the clip list, the overlay while a clip plays, the results and the guide. The logic is in DriveGame.Hazard.cs and DriveGame.HazardGuide.cs.</summary>
    public sealed partial class DriveGame
    {
        private static readonly Color HzRed = new Color(0.85f, 0.25f, 0.32f);
        private GUIStyle _hzLabel, _hzBody, _hzSmall;

        private void HzStyles(float H)
        {
            HudStyles(H);
            _hzLabel ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
            _hzBody ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true, clipping = TextClipping.Clip };
            _hzSmall ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
            _hzLabel.fontSize = Mathf.RoundToInt(H * 0.036f); _hzLabel.normal.textColor = Color.white;
            _hzBody.fontSize = Mathf.RoundToInt(H * 0.034f); _hzBody.normal.textColor = Color.white;
            _hzSmall.fontSize = Mathf.RoundToInt(H * 0.03f); _hzSmall.normal.textColor = Color.white;
        }

        /// <summary>A glass button over a big touch area while a clip plays.</summary>
        private bool HzGlassButton(Rect area, string text, string icon, float H, bool lit = false)
        {
            var r = new Rect(area.x + area.width * 0.04f, area.y + area.height * 0.12f, area.width * 0.92f, area.height * 0.76f);
            HudGlassPic(r, 0.4f, lit);
            float s = r.height * 0.42f, tx = r.x;
            if (icon.Length > 0) { KitIcon(new Rect(r.x + r.width * 0.1f, r.center.y - s / 2f, s, s), icon, Color.white); tx = r.x + r.width * 0.1f + s * 0.7f; }
            GUI.Label(new Rect(tx, r.y, r.xMax - tx, r.height), text, _hzLabel);
            return GUI.Button(area, GUIContent.none, GUIStyle.none);
        }

        // ---------------- the clip list ----------------

        private void DrawHazardMenu(float W, float H)
        {
            KitBackground(W, H);
            GUI.enabled = !_hzPopup;   // the first-time pop-up sits on top
            if (KitTopBar(W, H, "Hazard clips", "video", out _)) OpenCategory("hazard");
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.09f), "Watch a short drive. Tap anywhere as soon as you see something start to develop that could make you slow down, stop or change direction. Tap early for more points. Tapping all the time scores nothing.", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
            var clips = HazardClips;
            var view = new Rect(x, H * 0.235f, w, H * 0.6f);
            _touchScrollRect = view;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f;
            int rows = (clips.Count + 1) / 2;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 24, Mathf.Max(1, rows) * (rowH + gap) + 6));
            if (clips.Count == 0) GUI.Label(new Rect(0, 0, w - 24, rowH), "No clips yet. They are on their way.", KitText(H, 0.034f, Color.white));
            for (int i = 0; i < clips.Count; i++)
            {
                int best = PlayerPrefs.GetInt(HazardBestKey(clips[i].Id), -1);
                int possible = clips[i].Hazards.Count * HazardScoring.MaxPoints;
                bool locked = !Ent.CanPlayHazardClip(i), full = best >= possible - 1 && best >= 0;
                string sub = locked ? "Full Licence" : best < 0 ? "Not tried" : $"Best {best}/{possible}";
                var r = new Rect((i % 2) * (colW + W * 0.014f), (i / 2) * (rowH + gap), colW, rowH);
                if (TqMenuRow(r, (i + 1).ToString(), locked ? new Color(0.35f, 0.4f, 0.55f) : full ? new Color(0.15f, 0.65f, 0.4f) : HzRed, clips[i].Title, sub, full && !locked ? "check" : "", locked, H)) { if (locked) OpenPaywall(); else StartHazardClip(clips[i]); }
            }
            GUI.EndScrollView();
            float bh = H * 0.095f, by = H - bh - H * 0.025f;
            if (Guide.Types.Count > 0 && KitButton(new Rect(x, by, w * 0.3f, bh), "Hazard guide", H, false, "book")) OpenHazardGuide();
            if (clips.Count >= 3 && KitButton(new Rect(x + w - w * 0.4f, by, w * 0.4f, bh), $"Hazard test ({System.Math.Min(14, clips.Count)} clips)", H, true, "play")) { if (Ent.CanTakeHazardTest) StartHazardTest(); else OpenPaywall(); }
            GUI.enabled = true;
            if (_hzPopup) _touchScrollRect = Rect.zero;
            DrawHazardPopup(W, H);
        }

        // ---------------- while a clip plays ----------------

        /// <summary>A glass card with a bulb-style mark and words: hints, examples and the "show me" replay.</summary>
        private void HzCard(Rect r, string text, float H, string head = "")
        {
            HudGlassPic(r, 0.1f);
            float pad = H * 0.022f;
            KitIcon(new Rect(r.x + pad, r.y + pad, H * 0.05f, H * 0.05f), "star", TqGold);
            if (head.Length > 0) GUI.Label(new Rect(r.x + pad * 2.4f + H * 0.05f, r.y + pad * 0.6f, r.width - pad * 4f - H * 0.05f, H * 0.055f), head, new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.03f), normal = { textColor = TqGold } });
            _hzBody.alignment = TextAnchor.UpperLeft; _hzBody.fontSize = Mathf.RoundToInt(H * 0.03f);
            float top = r.y + (head.Length > 0 ? H * 0.075f : pad);
            GUI.Label(new Rect(r.x + pad * 2.4f + H * 0.05f, top, r.width - pad * 4f - H * 0.05f, r.yMax - top - pad * 0.5f), text, _hzBody);
            _hzBody.alignment = TextAnchor.MiddleCenter;
        }

        private void DrawHazardHelp(float W, float H)
        {
            HzStyles(H);
            if (_hazClip.IsTutorial && _hazShowing == null)
            {
                // An example: the hazard is circled as soon as it starts to develop, with what to do about it.
                var th = _hazClip.Hazards[0];
                if (_hazTime >= th.WindowStartS - 1.0)
                {
                    HzCard(new Rect(W * 0.22f, H * 0.03f, W * 0.56f, H * 0.2f), th.Hint + "\n" + th.Explanation, H, "Example");
                    DrawHazardRing(th, "Here", W, H);
                }
                return;
            }
            if (_hazShowing != null)
            {
                HzCard(new Rect(W * 0.22f, H * 0.03f, W * 0.56f, H * 0.2f), _hazShowing.Explanation, H, "Here is the hazard, slowed down");
                DrawHazardRing(_hazShowing, "Watch here", W, H);
                return;
            }
            if (Time.time < _hazHintUntil)
            {
                HzCard(new Rect(W * 0.22f, H * 0.03f, W * 0.56f, H * 0.15f), _hazHintText, H, "Hint");
                var next = _hazClip.Hazards.OrderBy(h => h.WindowStartS).FirstOrDefault(h => _hazTime <= h.WindowEndS);
                if (next != null && _hazTime >= next.WindowStartS - 1.0) DrawHazardRing(next, "", W, H);   // once it starts to develop, show where
            }
        }

        private void DrawHazardPlay(float W, float H)
        {
            HzStyles(H);
            if (_hazFlash > 0) { GUI.color = new Color(1f, 0.85f, 0.2f, _hazFlash * 1.2f); GUI.DrawTexture(new Rect(0, 0, W, H * 0.02f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, H * 0.98f, W, H * 0.02f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, 0, W * 0.01f, H), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(W * 0.99f, 0, W * 0.01f, H), Texture2D.whiteTexture); GUI.color = Color.white; }
            if (HzGlassButton(HazardExitRect, _hazShowing != null ? "Results" : "Exit", "back", H)) { if (_hazShowing != null) { _hazShowing = null; SetMode(Mode.HazardResult); } else { HazardSession.EndTest(); if (_hazClip.IsTutorial) OpenHazardGuide(); else OpenHazardMenu(); } return; }
            if (_hazShowing == null)
            {
                if (HzGlassButton(HazardViewRect, _hazChaseView ? "Seat view" : "Chase view", "video", H)) { _hazChaseView = !_hazChaseView; _chasePos = Vector3.zero; }   // names the view it switches to, like the driving screen's button
                if (_hazTime >= _hazStart && !HazardSession.TestActive && !_hazClip.IsTutorial && HzGlassButton(HazardHintRect, "Hint", "star", H)) ShowHazardHint();
            }
            DrawHazardHelp(W, H);
            if (_hazTime < _hazStart)
            {
                var card = new Rect(W * 0.2f, H * 0.3f, W * 0.6f, H * 0.36f);
                HudGlassPic(card, 0.08f);
                if (HazardSession.TestActive) GUI.Label(new Rect(card.x, card.y + H * 0.02f, card.width, H * 0.06f), $"Clip {HazardSession.TestIndex + 1} of {HazardSession.TestQueue.Count}", new GUIStyle(_hzLabel) { normal = { textColor = Teal } });
                _hzBody.fontSize = Mathf.RoundToInt(H * 0.04f);
                GUI.Label(new Rect(card.x + H * 0.04f, card.y + H * 0.08f, card.width - H * 0.08f, card.height * 0.5f), _hazClip.IntroText.Length > 0 ? _hazClip.IntroText : "Get ready.", _hzBody);
                _hzBody.fontSize = Mathf.RoundToInt(H * 0.028f); _hzBody.normal.textColor = new Color(1f, 1f, 1f, 0.8f);
                GUI.Label(new Rect(card.x + H * 0.04f, card.yMax - card.height * 0.32f, card.width - H * 0.08f, card.height * 0.25f), "Tap anywhere when you see a hazard start to develop.", _hzBody);
                _hzBody.normal.textColor = Color.white;
            }
            else
            {
                var tip = new Rect(W * 0.3f, H * 0.865f, W * 0.4f, H * 0.075f);
                HudGlassPic(tip, 0.5f);
                GUI.Label(tip, "Tap anywhere when you see a hazard", new GUIStyle(_hzBody) { fontSize = Mathf.RoundToInt(H * 0.032f) });
                if (HazardSession.TestActive)
                {
                    var cp = new Rect(W * 0.4f, H * 0.03f, W * 0.2f, H * 0.07f);
                    HudGlassPic(cp, 0.5f);
                    GUI.Label(cp, $"Clip {HazardSession.TestIndex + 1} of {HazardSession.TestQueue.Count}", new GUIStyle(_hzBody) { fontSize = Mathf.RoundToInt(H * 0.032f) });
                }
                float p = Mathf.Clamp01((float)((_hazTime - _hazStart) / System.Math.Max(1, _hazEnd - _hazStart)));
                Fill(new Rect(W * 0.2f, H * 0.962f, W * 0.6f, H * 0.012f), new Color(1f, 1f, 1f, 0.18f));
                Fill(new Rect(W * 0.2f, H * 0.962f, W * 0.6f * p, H * 0.012f), Teal);
            }
        }

        // ---------------- results ----------------

        private Color HzPointsColour(int pts, int max) => pts >= max - 1 ? TqOk : pts > 0 ? TqGold : TqBad;

        private void DrawHazardResult(float W, float H)
        {
            KitBackground(W, H);
            int points = HazardScoring.Total(_hazResults), possible = _hazClip.Hazards.Count * HazardScoring.MaxPoints;
            if (KitTopBar(W, H, _hazClip.Title, "video", out _)) OpenHazardMenu();
            bool pass = HazardScoring.Passed(points, possible); Color pc = pass ? TqOk : TqGold;
            var pill = new Rect(W - W * 0.02f - W * 0.2f, H * 0.018f, W * 0.2f, H * 0.082f);
            Pic(pill, UiArt.Glass((int)(pill.width / 2), (int)(pill.height / 2), 0.5f * pill.height * 0.5f, pc * new Color(1f, 1f, 1f, 0.22f), pc * new Color(1f, 1f, 1f, 0.22f), pc, 1.5f));
            GUI.Label(pill, $"{points} / {possible}", KitText(H, 0.04f, pc, true, TextAnchor.MiddleCenter));
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.14f;
            int hpct = possible > 0 ? Mathf.RoundToInt(100f * points / possible) : 0;
            y = DrawResultCard(new Rect(x, y, w, H * 0.2f), H, points, possible, Mathf.RoundToInt(5f * points / Mathf.Max(1, possible)), ResultHeadline(hpct), Time.unscaledTime - _resultOpenedAt) + H * 0.012f;
            float blockH = H * 0.24f, gap = H * 0.014f;
            bool nextRoom = _hazResults.Count == 1;   // one hazard: there is room under it for "What to do next"; with more, the list needs the space
            var view = new Rect(x, y, w, nextRoom ? blockH + gap + 4f : H * 0.84f - y);
            _touchScrollRect = view;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 24, _hazResults.Count * (blockH + gap)));
            for (int i = 0; i < _hazResults.Count; i++)
            {
                var r = _hazResults[i];
                var h = _hazClip.Hazards.Find(z => z.Id == r.HazardId);
                var card = new Rect(0, i * (blockH + gap), w - 24, blockH);
                Color c = HzPointsColour(r.Points, HazardScoring.MaxPoints);
                TqCard(card, r.Points >= HazardScoring.MaxPoints - 1 ? 2 : r.Points > 0 ? 0 : 3, H);
                float d = blockH * 0.5f; var badge = new Rect(card.x + blockH * 0.14f, card.y + blockH * 0.14f, d, d);
                Pic(badge, UiArt.Disc((int)d, c));
                GUI.Label(badge, r.Points.ToString(), KitText(H, 0.06f, Navy, true, TextAnchor.MiddleCenter));
                GUI.Label(new Rect(badge.x, badge.yMax + 2f, d, H * 0.05f), $"of {HazardScoring.MaxPoints}", KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleCenter));
                float tx = badge.xMax + blockH * 0.18f, btnW = W * 0.17f, tw = card.xMax - tx - btnW - blockH * 0.25f;
                GUI.Label(new Rect(tx, card.y + blockH * 0.06f, tw, H * 0.06f), $"Hazard {i + 1}  ·  {r.Note}", KitText(H, 0.032f, c, true));
                if (h != null) GUI.Label(new Rect(tx, card.y + H * 0.075f, tw, blockH - H * 0.09f), h.Explanation, KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.UpperLeft, true));
                if (h != null && KitButton(new Rect(card.xMax - btnW - blockH * 0.12f, card.y + blockH * 0.3f, btnW, H * 0.09f), r.Points == 0 ? "Show me" : "Show again", H, r.Points == 0, "video") && !_scrollBlock) StartHazardShow(h);
            }
            GUI.EndScrollView();
            if (nextRoom)
            {
                var toClips = (Ui.Get("result.btn.back_to_clips", "Back to clip library"), (System.Action)OpenHazardMenu);
                var again = (Ui.Get("result.btn.try_again", "Try again"), (System.Action)(() => BeginHazardClip(_hazClip)));
                var review = (Ui.Get("result.btn.review_clip", "Review clip"), (System.Action)(() => BeginHazardClip(_hazClip)));
                DrawResultNext(new Rect(x, view.yMax + H * 0.01f, w, H * 0.865f - view.yMax - H * 0.01f), H, ResultNextText("hazard_clip", pass), ResultHelpText(),
                    pass ? new (string label, System.Action action)[] { toClips, review } : new (string label, System.Action action)[] { again, toClips }, ResultHelpButtons());
            }
            float bh = H * 0.095f, by = H - bh - H * 0.025f, bw = W * 0.26f;
            if (KitButton(new Rect(W * 0.5f - bw - W * 0.01f, by, bw, bh), "Watch again", H, false, "play")) BeginHazardClip(_hazClip);
            if (KitButton(new Rect(W * 0.5f + W * 0.01f, by, bw, bh), "All clips", H, true, "video")) OpenHazardMenu();
        }

        private void DrawHazardTestResult(float W, float H)
        {
            KitBackground(W, H);
            var scores = HazardSession.TestScores;
            int points = scores.Sum(s => s.points), possible = scores.Sum(s => s.clip.Hazards.Count) * HazardScoring.MaxPoints;
            bool pass = HazardScoring.Passed(points, possible); Color pc = pass ? TqOk : TqGold;
            if (KitTopBar(W, H, "Hazard test result", "trophy", out _)) { HazardSession.EndTest(); OpenHazardMenu(); }
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.14f;
            var sum = new Rect(x, y, w, H * 0.19f);
            int tpct = possible > 0 ? Mathf.RoundToInt(100f * points / possible) : 0;
            string thead = (pass ? Ui.Get("a11y.cue.pass", "Pass") + ": " : Ui.Get("a11y.cue.not_yet", "Not yet") + ": ") + ResultHeadline(tpct);
            y = DrawResultCard(sum, H, points, possible, Mathf.RoundToInt(5f * points / Mathf.Max(1, possible)), thead, Time.unscaledTime - _resultOpenedAt);
            GUI.Label(new Rect(x, y + H * 0.004f, w, H * 0.06f), "Like the real test, you were not told how you did until the end. Tap a clip to practise it with help.", KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
            y += H * 0.066f;
            var view = new Rect(x, y, w, H * 0.83f - y);
            _touchScrollRect = view;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 24, ((scores.Count + 1) / 2) * (rowH + gap) + 6));
            for (int i = 0; i < scores.Count; i++)
            {
                var (clip, pts) = scores[i]; int max = clip.Hazards.Count * HazardScoring.MaxPoints;
                var r = new Rect((i % 2) * (colW + W * 0.014f), (i / 2) * (rowH + gap), colW, rowH);
                if (TqMenuRow(r, (i + 1).ToString(), HzPointsColour(pts, max) * 0.8f, clip.Title, $"{pts} / {max}", "", false, H)) { HazardSession.EndTest(); StartHazardClip(clip); }
            }
            GUI.EndScrollView();
            float bh = H * 0.095f, by = H - bh - H * 0.025f, bw = W * 0.26f;
            if (KitButton(new Rect(W * 0.5f - bw - W * 0.01f, by, bw, bh), "All clips", H, false, "video")) { HazardSession.EndTest(); OpenHazardMenu(); }
            if (KitButton(new Rect(W * 0.5f + W * 0.01f, by, bw, bh), "Take another", H, true, "play")) StartHazardTest();
        }

        // ---------------- the guide ----------------

        private void DrawHazardGuide(float W, float H)
        {
            KitBackground(W, H);
            var g = Guide;
            float x = W * 0.05f, w = W * 0.9f, bh = H * 0.095f, by = H - bh - H * 0.025f, bw = W * 0.22f;
            if (g.IntroCards.Count == 0 && g.Types.Count == 0)
            {
                if (KitTopBar(W, H, "Hazard guide", "book", out _)) (_guideBack ?? OpenHazardMenu)();
                GUI.Label(new Rect(x, H * 0.3f, w, H * 0.2f), "The hazard guide is not loaded yet.", KitText(H, 0.036f, Color.white, false, TextAnchor.MiddleCenter));
                return;
            }
            if (_guideInIntro)
            {
                var card = g.IntroCards[Mathf.Clamp(_guideCard, 0, g.IntroCards.Count - 1)];
                if (KitTopBar(W, H, $"{card.Title}", "book", out _)) (_guideBack ?? OpenHazardMenu)();
                GUI.Label(new Rect(W - W * 0.02f - W * 0.15f, H * 0.018f, W * 0.15f, H * 0.082f), $"{_guideCard + 1} of {g.IntroCards.Count}", KitText(H, 0.032f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleRight));
                var pic = GuidePicture(card.Diagram);
                float side = H * 0.56f, y = H * 0.15f;
                if (pic != null)
                {
                    var frame = new Rect(x, y, side + 16, side + 16);
                    Fill(frame, Color.white);
                    GUI.DrawTexture(new Rect(x + 8, y + 8, side, side), pic, ScaleMode.ScaleToFit);
                }
                float tx = pic != null ? x + side + 16 + W * 0.02f : x;
                var tc = new Rect(tx, y, x + w - tx, side + 16);
                KitCard(tc, H);
                float size = 0.034f;
                while (size > 0.024f && KitText(H, size, Color.white, false, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(card.Body), tc.width - 56) > tc.height - 40) size -= 0.002f;
                GUI.Label(new Rect(tc.x + 28, tc.y + 20, tc.width - 56, tc.height - 40), card.Body, KitText(H, size, Color.white, false, TextAnchor.UpperLeft, true));
                if (_guideCard > 0 && KitButton(new Rect(x, by, bw, bh), "Previous", H, false, "back")) _guideCard--;
                if (KitButton(new Rect(x + w - bw * 1.3f, by, bw * 1.3f, bh), _guideCard + 1 >= g.IntroCards.Count ? "Hazard types" : "Next", H, true, "play")) { if (_guideCard + 1 >= g.IntroCards.Count) _guideInIntro = false; else _guideCard++; }
                return;
            }
            if (_guideType != null)
            {
                var t = _guideType;
                if (KitTopBar(W, H, t.Title, "video", out _)) { _guideType = null; _guideScroll = Vector2.zero; }
                var view = new Rect(x, H * 0.14f, w, by - H * 0.14f - H * 0.012f);
                _touchScrollRect = view;
                float cw = w - 24, pad = 26f;
                var blocks = new List<(string head, string body, Color col)>
                {
                    ("What it looks like", t.WhatItLooksLike, TqPick),
                    ("Early signs", "•  " + string.Join("\n•  ", t.EarlySigns), TqGold),
                    ("What to do", "•  " + string.Join("\n•  ", t.Actions), TqOk),
                };
                if (t.HcRules.Count > 0) blocks.Add(("Highway Code rules", string.Join(", ", t.HcRules), new Color(0.7f, 0.6f, 1f)));
                var heights = new List<float>(); float total = 0;
                foreach (var b in blocks) { float hh = KitText(H, 0.028f, Color.white, false, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(b.body), cw - pad * 2) + H * 0.1f; heights.Add(hh); total += hh + H * 0.012f; }
                _guideScroll = GUI.BeginScrollView(view, _guideScroll, new Rect(0, 0, cw, total + 6));
                float cy = 0;
                for (int i = 0; i < blocks.Count; i++)
                {
                    var r = new Rect(0, cy, cw, heights[i]);
                    KitCard(r, H);
                    Fill(new Rect(r.x + 14, r.y + 16, 6f, H * 0.045f), blocks[i].col);
                    GUI.Label(new Rect(r.x + 32, r.y + 8, r.width - 48, H * 0.06f), blocks[i].head, KitText(H, 0.034f, blocks[i].col, true));
                    GUI.Label(new Rect(r.x + pad, r.y + H * 0.075f, r.width - pad * 2, r.height - H * 0.08f), blocks[i].body, KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.92f), false, TextAnchor.UpperLeft, true));
                    cy += heights[i] + H * 0.012f;
                }
                GUI.EndScrollView();
                string tut = t.TutorialClipId;
                var clip = tut.Length > 0 ? TutorialClips.Find(c => c.Id == tut) : null;
                if (KitButton(new Rect(x, by, bw, bh), Ui.Get("nav.back", "Back"), H, false, "back")) { _guideType = null; _guideScroll = Vector2.zero; }
                if (clip != null && KitButton(new Rect(x + w - bw * 1.5f, by, bw * 1.5f, bh), "Watch an example", H, true, "play")) StartHazardClip(clip);
                return;
            }
            if (KitTopBar(W, H, "Types of hazard", "video", out _)) (_guideBack ?? OpenHazardMenu)();
            var list = new Rect(x, H * 0.14f, w, by - H * 0.14f - H * 0.012f);
            _touchScrollRect = list;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f;
            _guideScroll = GUI.BeginScrollView(list, _guideScroll, new Rect(0, 0, w - 24, rowH + gap + ((g.Types.Count + 1) / 2) * (rowH + gap) + 6));
            if (TqMenuRow(new Rect(0, 0, w - 24, rowH), "?", new Color(0.25f, 0.5f, 0.95f), "What is a developing hazard?", "The five cards", "", false, H)) { _guideInIntro = true; _guideCard = 0; }
            for (int i = 0; i < g.Types.Count; i++)
            {
                var r = new Rect((i % 2) * (colW + W * 0.014f), rowH + gap + (i / 2) * (rowH + gap), colW, rowH);
                if (TqMenuRow(r, (i + 1).ToString(), HzRed, g.Types[i].Title, "", "", false, H)) { _guideType = g.Types[i]; _guideScroll = Vector2.zero; }
            }
            GUI.EndScrollView();
        }
    }
}
