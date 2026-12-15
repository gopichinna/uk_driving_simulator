using System.Linq;
using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The look of the theory test: the list of tests, a question, the review grid, the result and the answer review. The logic is in DriveGame.Theory.cs and Rules.Core.</summary>
    public sealed partial class DriveGame
    {
        private static readonly Color TqOk = new Color(0.4f, 0.92f, 0.62f), TqBad = new Color(1f, 0.5f, 0.48f), TqPick = new Color(0.5f, 0.75f, 1f), TqGold = new Color(1f, 0.82f, 0.35f);

        // ---------------- shared pieces ----------------

        /// <summary>A card with a coloured edge (state 0 plain, 1 picked, 2 right, 3 wrong).</summary>
        private void TqCard(Rect r, int state, float H)
        {
            Color c = state == 2 ? TqOk : state == 3 ? TqBad : state == 1 ? TqPick : new Color(1f, 1f, 1f, 0.14f);
            Color top = state == 0 ? CardTop : new Color(c.r * 0.22f + 0.05f, c.g * 0.22f + 0.07f, c.b * 0.22f + 0.12f, 1f);
            Color bottom = state == 0 ? CardBottom : new Color(c.r * 0.14f + 0.04f, c.g * 0.14f + 0.06f, c.b * 0.14f + 0.1f, 1f);
            GUI.DrawTexture(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), 0.5f * Mathf.Min(r.height * 0.22f, H * 0.03f), top, bottom, c, state == 0 ? 1.5f : 3f));
        }

        private Color TqColour(int state) => state == 2 ? TqOk : state == 3 ? TqBad : state == 1 ? TqPick : new Color(1f, 1f, 1f, 0.85f);

        /// <summary>One answer as a row: a lettered badge, the words, and (after a learning quiz) "Right answer" or "Your answer". Returns true when tapped.</summary>
        /// <summary>A word that says "right" or "wrong" so an answer never depends on green and red alone (empty for an unmarked answer).</summary>
        private static List<string> MockWrongRuleIds(TheoryTestSession t)
        {
            var rules = new List<string>();
            foreach (int i in t.WrongQuestions()) { var rid = t.Set.Questions[i].RuleId; if (!string.IsNullOrEmpty(rid) && !rules.Contains(rid)) rules.Add(rid); }
            return rules;
        }

        private static string QuizCue(int state) => state == 2 ? Ui.Get("a11y.cue.quiz_correct", "[Correct]") : state == 3 ? Ui.Get("a11y.cue.quiz_wrong", "[Wrong]") : "";

        private bool TqOptionRow(Rect r, int i, string text, int state, string tag, float H)
        {
            if (tag.Length == 0) tag = QuizCue(state);   // a blank tag (one space) is kept blank: the practice screen draws a tick there
            TqCard(r, state, H);
            float d = r.height * 0.58f;
            var badge = new Rect(r.x + r.height * 0.2f, r.y + (r.height - d) / 2f, d, d);
            Pic(badge, UiArt.Disc((int)d, state == 0 ? new Color(1f, 1f, 1f, 0.16f) : TqColour(state)));
            GUI.Label(badge, ((char)('A' + i)).ToString(), KitText(H, 0.032f, state == 0 ? Color.white : Navy, true, TextAnchor.MiddleCenter));
            float tx = badge.xMax + r.height * 0.22f, tagW = 0f;
            var tagStyle = KitText(H, 0.024f, TqColour(state), true, TextAnchor.MiddleRight);
            if (tag.Length > 0) tagW = Mathf.Max(r.width * 0.2f, tagStyle.CalcSize(new GUIContent(tag)).x + r.height * 0.3f);   // wide enough for the words on any screen
            GUI.Label(new Rect(tx, r.y, r.xMax - tx - tagW - r.height * 0.2f, r.height), text, KitText(H, 0.029f, Color.white, false, TextAnchor.MiddleLeft, true));
            if (tag.Length > 0) GUI.Label(new Rect(r.xMax - tagW - r.height * 0.1f, r.y, tagW, r.height), tag, tagStyle);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>A coloured round button in the top bar of the theory screens.</summary>
        private bool TqTopButton(Rect r, string icon, bool lit, float H)
        {
            Pic(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), 0.5f * r.height * 0.3f, lit ? new Color(0.5f, 0.38f, 0.08f, 0.95f) : new Color(0.1f, 0.18f, 0.34f, 0.95f), lit ? new Color(0.4f, 0.3f, 0.05f, 0.95f) : new Color(0.07f, 0.12f, 0.26f, 0.95f), lit ? TqGold : new Color(1f, 1f, 1f, 0.3f), 1.5f));
            float s = r.height * 0.55f;
            KitIcon(new Rect(r.center.x - s / 2f, r.center.y - s / 2f, s, s), icon, lit ? TqGold : Color.white);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>The bar across the top of a question: back (leave), "Question n of N", a progress line, the clock and the flag.</summary>
        private void TqQuestionBar(float W, float H, string title, float progress, bool low, bool flagged, System.Action onFlag, bool showClock, double timeLeft)
        {
            float bh = H * 0.105f;
            Fill(new Rect(0, 0, W, bh), new Color(0.06f, 0.11f, 0.22f));
            Fill(new Rect(0, bh - 3f, W, 3f), new Color(1f, 1f, 1f, 0.08f));
            Fill(new Rect(0, bh - 3f, W * Mathf.Clamp01(progress), 3f), Teal);
            KitIcon(new Rect(W * 0.015f, bh * 0.2f, bh * 0.6f, bh * 0.6f), "back", Color.white);
            if (GUI.Button(new Rect(0, 0, W * 0.07f, bh), GUIContent.none, GUIStyle.none)) _theoryConfirmExit = true;
            GUI.Label(new Rect(W * 0.075f, 0, W * 0.4f, bh), title, KitText(H, 0.04f, Color.white, true));
            float bs = bh * 0.7f, y = (bh - bs) / 2f, x = W - W * 0.02f - bs;
            if (onFlag != null) { if (TqTopButton(new Rect(x, y, bs, bs), "star", flagged, H)) onFlag(); x -= bs * 0.25f + bs * 2.2f; }
            else x -= bs * 2.2f - bs;
            if (showClock)
            {
                var cr = new Rect(x + bs * 0.0f, y, bs * 2.2f, bs);
                Color cc = low ? TqBad : Color.white;
                Pic(cr, UiArt.Glass((int)(cr.width / 2), (int)(cr.height / 2), 0.5f * cr.height * 0.5f, new Color(0.1f, 0.18f, 0.34f, 0.95f), new Color(0.07f, 0.12f, 0.26f, 0.95f), low ? TqBad : new Color(1f, 1f, 1f, 0.3f), 1.5f));
                KitIcon(new Rect(cr.x + bs * 0.25f, cr.y + bs * 0.22f, bs * 0.56f, bs * 0.56f), "clock", cc);
                GUI.Label(new Rect(cr.x + bs * 0.9f, cr.y, cr.width - bs * 1.0f, cr.height), TheoryClock(timeLeft), KitText(H, 0.032f, cc, true));
            }
        }

        /// <summary>The question, its picture, and the answers. state says how to show each answer. Returns the y under the answers.</summary>
        private float TqBody(float W, float H, TheoryTestSession t, int qi, float y, bool revealed, int picked, int right, bool clickable, bool showTags)
        {
            var q = t.Set.Questions[qi];
            float x = W * 0.05f, w = W * 0.9f, pad = H * 0.022f;
            var qTex = SignTexture(q.Image);
            float img = qTex != null ? H * 0.17f : 0f, tw = w - pad * 2f - (img > 0 ? img + pad : 0f);
            float qsize = 0.034f;
            while (qsize > 0.026f && KitText(H, qsize, Color.white, true, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(q.Text), tw) > H * 0.2f) qsize -= 0.002f;
            float th = KitText(H, qsize, Color.white, true, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(q.Text), tw);
            float ch = Mathf.Max(th, img) + pad * 2f;
            var card = new Rect(x, y, w, ch);
            KitCard(card, H);
            GUI.Label(new Rect(card.x + pad, card.y + pad, tw, th + 4f), q.Text, KitText(H, qsize, Color.white, true, TextAnchor.UpperLeft, true));
            if (qTex != null) GUI.DrawTexture(new Rect(card.xMax - pad - img, card.y + (ch - img) / 2f, img, img), qTex, ScaleMode.ScaleToFit);
            y += ch + H * 0.014f;

            var shown = t.ShownOptions(qi); var images = t.ShownOptionImages(qi);
            int StateOf(int i) => revealed ? (i == right ? 2 : i == picked ? 3 : 0) : (i == picked ? 1 : 0);
            string TagOf(int i) => showTags && revealed ? (i == right ? "Right answer" : i == picked ? "Your answer" : "") : "";
            if (images.Count == shown.Count && shown.Count > 0)
            {
                // Picture answers: two across.
                float gap = W * 0.016f, cw = (w - gap) / 2f, cellH = (revealed ? H * 0.165f : H * 0.2f);
                for (int i = 0; i < shown.Count; i++)
                {
                    var cell = new Rect(x + (i % 2) * (cw + gap), y + (i / 2) * (cellH + gap * 0.6f), cw, cellH);
                    int st = StateOf(i);
                    TqCard(cell, st, H);
                    var tex = SignTexture(images[i]);
                    if (tex != null) GUI.DrawTexture(new Rect(cell.x + cell.width * 0.22f, cell.y + cell.height * 0.07f, cell.width * 0.56f, cell.height * 0.86f), tex, ScaleMode.ScaleToFit);
                    float d = H * 0.06f; var badge = new Rect(cell.x + H * 0.015f, cell.y + H * 0.015f, d, d);
                    Pic(badge, UiArt.Disc((int)d, st == 0 ? new Color(1f, 1f, 1f, 0.2f) : TqColour(st)));
                    GUI.Label(badge, ((char)('A' + i)).ToString(), KitText(H, 0.032f, st == 0 ? Color.white : Navy, true, TextAnchor.MiddleCenter));
                    string tag = TagOf(i);
                    if (tag.Length == 0) tag = QuizCue(st);
                    if (tag.Length > 0) GUI.Label(new Rect(cell.xMax - cw * 0.4f - H * 0.015f, cell.y + H * 0.012f, cw * 0.4f, H * 0.05f), tag, KitText(H, 0.022f, TqColour(st), true, TextAnchor.MiddleRight));
                    if (clickable && GUI.Button(cell, GUIContent.none, GUIStyle.none)) t.Choose(i);
                }
                y += 2 * (cellH + gap * 0.6f);
            }
            else
            {
                float rowH = H * 0.082f, gap = H * 0.011f;
                for (int i = 0; i < shown.Count; i++)
                {
                    if (TqOptionRow(new Rect(x, y, w, rowH), i, shown[i], StateOf(i), TagOf(i), H) && clickable) t.Choose(i);
                    y += rowH + gap;
                }
            }
            return y;
        }

        private void TqExplanation(float W, float H, TheorySetDef.Question q, float y, bool good)
        {
            string why = q.Explanation + (q.HighwayCodeRule.Length > 0 ? $"  (Highway Code rule {q.HighwayCodeRule})" : "");
            float h = Mathf.Min(H * 0.13f, H * 0.86f - y);
            if (h < H * 0.06f) return;
            var r = new Rect(W * 0.05f, y, W * 0.9f, h);
            TqCard(r, 0, H);
            Fill(new Rect(r.x + 14, r.y + 14, 5f, h - 28f), good ? TqOk : TqGold);
            GUI.Label(new Rect(r.x + 32, r.y + 4, r.width - 48, r.height - 8), why, KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.MiddleLeft, true));
        }

        private void TheoryExitDialog(float W, float H)
        {
            GUI.enabled = true;
            if (!_theoryConfirmExit) return;
            Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.7f));
            var card = new Rect(W * 0.25f, H * 0.28f, W * 0.5f, H * 0.42f);
            KitCard(card, H, true);
            GUI.Label(new Rect(card.x + 30, card.y + H * 0.04f, card.width - 60, H * 0.12f), "Leave this test?", KitText(H, 0.048f, Color.white, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(card.x + 30, card.y + H * 0.15f, card.width - 60, H * 0.1f), "Your answers will not be saved.", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleCenter));
            float bw = card.width * 0.42f, bh = H * 0.1f, by = card.yMax - bh - H * 0.04f;
            if (KitButton(new Rect(card.x + card.width * 0.05f, by, bw, bh), Ui.Get("theory.keep_going", "Keep going"), H, true)) _theoryConfirmExit = false;
            if (KitButton(new Rect(card.xMax - card.width * 0.05f - bw, by, bw, bh), Ui.Get("theory.leave_test", "Leave test"), H, false)) { _theoryConfirmExit = false; (_theoryLeave ?? OpenTheoryMenu)(); }
        }

        // ---------------- the list of tests ----------------

        private bool TqMenuRow(Rect r, string lead, Color leadCol, string title, string sub, string subIcon, bool locked, float H)
        {
            if (title.Length > 47) title = title.Substring(0, 45).TrimEnd() + "…";   // never cut off mid-letter
            KitCard(r, H);
            float s = r.height * 0.7f; var tile = new Rect(r.x + r.height * 0.15f, r.y + (r.height - s) / 2f, s, s);
            KitTint(tile, leadCol, leadCol * 0.7f, H);
            if (locked) KitIcon(new Rect(tile.x + s * 0.2f, tile.y + s * 0.2f, s * 0.6f, s * 0.6f), "lock", Color.white);
            else if (subIcon == "check") KitIcon(new Rect(tile.x + s * 0.2f, tile.y + s * 0.2f, s * 0.6f, s * 0.6f), "check", Color.white);
            else GUI.Label(tile, lead, KitText(H, lead.Length > 2 ? 0.026f : 0.04f, Color.white, true, TextAnchor.MiddleCenter));
            float tx = tile.xMax + r.height * 0.2f;
            GUI.Label(new Rect(tx, r.y + r.height * 0.08f, r.width - tx + r.x - r.height * 0.9f, r.height * 0.48f), title, KitText(H, title.Length > 30 ? 0.024f : title.Length > 22 ? 0.027f : 0.03f, Color.white, true, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(tx, r.y + r.height * 0.5f, r.width - tx + r.x - r.height * 0.9f, r.height * 0.4f), sub, KitText(H, 0.024f, locked ? TqGold : new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.MiddleLeft));
            KitIcon(new Rect(r.xMax - r.height * 0.7f, r.y + r.height * 0.25f, r.height * 0.5f, r.height * 0.5f), "chevron", new Color(1f, 1f, 1f, 0.7f));
            return GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock;
        }

        private void DrawTheoryMenu(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, Ui.Get("theory.title", "Practice tests"), "clipboard", out _)) OpenCategory("theory");
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.085f), "50 questions, 57 minutes. You need 43 right to pass, like the real test. You can change answers and flag questions before you finish.", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
            var view = new Rect(x, H * 0.23f, w, H * 0.6f);
            _touchScrollRect = view;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f, headH = H * 0.06f;
            int topicRows = (TopicSets.Count + 1) / 2, testRows = (MockCount + 1) / 2;
            float content = rowH + gap + headH + testRows * (rowH + gap) + (TopicSets.Count > 0 ? headH + topicRows * (rowH + gap) : 0) + (HazardClips.Count > 0 ? rowH + gap : 0) + 10;
            _theoryScroll = GUI.BeginScrollView(view, _theoryScroll, new Rect(0, 0, w - 24, content));
            float y = 0;
            if (TqMenuRow(new Rect(0, y, w - 24, rowH), "P", new Color(0.1f, 0.7f, 0.6f), Ui.Get("theory.practice.title", "Practice"), Ui.Get("theory.practice.menu_sub", "Revise by category. Answers straight away."), "", false, H)) OpenPractice(OpenTheoryMenu);
            y += rowH + gap;
            GUI.Label(new Rect(0, y, w, headH), Ui.Get("theory.mock.title", "Mock tests"), KitText(H, 0.032f, TqGold, true));
            y += headH;
            for (int n = 1; n <= MockCount; n++)
            {
                int best = TheoryBest(n); bool locked = !Ent.CanTakeTheorySet(n), passed = best >= 43;
                string sub = locked ? "Full Licence" : best < 0 ? "Not tried" : passed ? $"Best {best}/50 · Passed" : $"Best {best}/50";
                var r = new Rect(((n - 1) % 2) * (colW + W * 0.014f), y + ((n - 1) / 2) * (rowH + gap), colW, rowH);
                if (TqMenuRow(r, n.ToString(), locked ? new Color(0.35f, 0.4f, 0.55f) : passed ? new Color(0.15f, 0.65f, 0.4f) : new Color(0.25f, 0.5f, 0.95f), $"{Ui.Get("theory.mock.name", "Mock test")} {n}", sub, passed && !locked ? "check" : "", locked, H)) { if (locked) OpenPaywall(); else StartMock(n); }
            }
            y += testRows * (rowH + gap);
            if (HazardClips.Count > 0)
            {
                if (TqMenuRow(new Rect(0, y, w - 24, rowH), "▶", new Color(0.85f, 0.25f, 0.3f), "Hazard awareness practice", $"{HazardClips.Count} clips", "", false, H)) OpenHazardClips();
                y += rowH + gap;
            }
            if (TopicSets.Count > 0)
            {
                GUI.Label(new Rect(0, y, w, headH), Ui.Get("theory.short_tests_by_topic", "Short tests by topic"), KitText(H, 0.032f, TqGold, true));
                y += headH;
                int k = 0;
                foreach (var topic in TopicSets)
                {
                    bool locked = !Ent.CanTakeTheorySet(k + 1);
                    var r = new Rect((k % 2) * (colW + W * 0.014f), y + (k / 2) * (rowH + gap), colW, rowH);
                    if (TqMenuRow(r, "Q", locked ? new Color(0.35f, 0.4f, 0.55f) : new Color(0.15f, 0.65f, 0.7f), topic.Title, locked ? "Full Licence" : topic.Questions.Count + " questions", "", locked, H)) { if (locked) OpenPaywall(); else StartTopic(topic); }
                    k++;
                }
            }
            GUI.EndScrollView();

            float bw = W * 0.28f, bh = H * 0.095f, by = H - bh - H * 0.025f;
            int due = ReviewDueCount();
            GUI.enabled = due > 0;
            if (KitButton(new Rect(x, by, bw, bh), due > 0 ? $"Review due ({due})" : "Review: none due", H, false, "clock")) StartReviewDue();
            GUI.enabled = true;
            if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.quick_10", "Quick 10"), H, true, "play")) StartQuick();
        }

        // ---------------- a question ----------------

        private void DrawTheory(float W, float H)
        {
            var t = _theory;
            KitBackground(W, H);
            GUI.enabled = !_theoryConfirmExit;
            bool low = t.TimeLeftS < 300;
            TqQuestionBar(W, H, $"Question {t.Index + 1} of {t.Count}", (t.Index + 1f) / t.Count, low, t.Flags[t.Index], () => t.ToggleFlag(), true, t.TimeLeftS);
            // Learning quizzes tell you at once; the numbered practice tests keep the answers for the end.
            bool revealed = _theoryIsCustom && t.Answers[t.Index] != TheoryTestSession.NoAnswer;
            int right = revealed ? t.CorrectShownIndex(t.Index) : -1;
            float y = H * 0.13f;
            float after = TqBody(W, H, t, t.Index, y, revealed, t.Answers[t.Index] == TheoryTestSession.NoAnswer ? -1 : t.Answers[t.Index], right, !revealed, true);
            if (revealed) TqExplanation(W, H, t.Set.Questions[t.Index], after + H * 0.004f, t.IsCorrect(t.Index));

            float bw = W * 0.2f, bh = H * 0.085f, by = H - bh - H * 0.025f, gap = W * 0.015f, x = W * 0.05f, w = W * 0.9f;
            GUI.enabled = t.Index > 0 && !_theoryConfirmExit;
            if (KitButton(new Rect(x, by, bw, bh), Ui.Get("nav.previous", "Previous"), H, false, "back")) t.Previous();
            GUI.enabled = !_theoryConfirmExit;
            if (KitButton(new Rect(x + bw + gap, by, bw, bh), Ui.Get("theory.review", "Review"), H, false, "bars")) { _theoryConfirmFinish = false; SetMode(Mode.TheoryReview); }
            if (t.Index < t.Count - 1) { if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("nav.next", "Next"), H, true, "play")) t.Next(); }
            else if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.finish", "Finish"), H, true, "check")) { _theoryConfirmFinish = false; SetMode(Mode.TheoryReview); }
            TheoryExitDialog(W, H);
        }

        // ---------------- review before finishing ----------------

        private void DrawTheoryReview(float W, float H)
        {
            var t = _theory;
            KitBackground(W, H);
            GUI.enabled = !_theoryConfirmExit;
            TqQuestionBar(W, H, Ui.Get("theory.review_your_answers", "Review your answers"), 1f, t.TimeLeftS < 300, false, null, true, t.TimeLeftS);
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.13f;
            // Three counts.
            string[] lab = { "Answered", "Flagged", "Not answered" }; int[] num = { t.AnsweredCount, t.FlaggedCount, t.UnansweredCount };
            Color[] col = { TqPick, TqGold, TqBad };
            float tw = (w - 2 * W * 0.014f) / 3f;
            for (int i = 0; i < 3; i++)
            {
                var r = new Rect(x + i * (tw + W * 0.014f), y, tw, H * 0.09f);
                KitTint(r, col[i] * 0.75f, col[i] * 0.5f, H);
                GUI.Label(new Rect(r.x + r.height * 0.3f, r.y, r.height, r.height), num[i].ToString(), KitText(H, 0.055f, Color.white, true, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(r.x + r.height * 1.3f, r.y, r.width - r.height * 1.4f, r.height), lab[i], KitText(H, 0.03f, Color.white, false, TextAnchor.MiddleLeft));
            }
            y += H * 0.105f;
            GUI.Label(new Rect(x, y, w, H * 0.05f), "Tap a number to go back to that question.", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.75f)));
            y += H * 0.06f;
            int cols = 10; float gap = W * 0.008f, cell = (w - (cols - 1) * gap) / cols, ch = H * 0.085f;
            for (int i = 0; i < t.Count; i++)
            {
                var r = new Rect(x + (i % cols) * (cell + gap), y + (i / cols) * (ch + gap), cell, ch);
                bool none = t.Answers[i] == TheoryTestSession.NoAnswer; Color c = t.Flags[i] ? TqGold : none ? TqBad : TqPick;
                Pic(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), 0.5f * r.height * 0.25f, new Color(c.r * 0.3f + 0.05f, c.g * 0.3f + 0.07f, c.b * 0.3f + 0.1f, 1f), new Color(c.r * 0.2f + 0.04f, c.g * 0.2f + 0.05f, c.b * 0.2f + 0.08f, 1f), c, 2f));
                GUI.Label(r, (i + 1).ToString(), KitText(H, 0.03f, Color.white, true, TextAnchor.MiddleCenter));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { t.GoTo(i); SetMode(Mode.Theory); }
            }
            float bw = W * 0.28f, bh = H * 0.095f, by = H - bh - H * 0.025f;
            if (KitButton(new Rect(x, by, bw, bh), Ui.Get("theory.back_to_questions", "Back to questions"), H, false, "back")) SetMode(Mode.Theory);
            if (!_theoryConfirmFinish)
            {
                if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.finish_test", "Finish test"), H, true, "check")) _theoryConfirmFinish = true;
            }
            else
            {
                GUI.Label(new Rect(x + w * 0.2f, by - H * 0.065f, w * 0.8f, H * 0.055f), t.UnansweredCount > 0 ? $"{t.UnansweredCount} unanswered will count as wrong. Finish now?" : "Finish and see your result?", KitText(H, 0.028f, TqGold, true, TextAnchor.MiddleRight));
                if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.yes_finish", "Yes, finish"), H, true, "check")) FinishTheory();
            }
            TheoryExitDialog(W, H);
        }

        // ---------------- result ----------------

        private void DrawTheoryResult(float W, float H)
        {
            var t = _theory;
            KitBackground(W, H);
            if (KitTopBar(W, H, "Your result", "trophy", out _)) (_theoryLeave ?? OpenTheoryMenu)();
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.15f, ph = H * 0.66f;
            var left = new Rect(x, y, w * 0.4f, ph);
            float tfrac = (float)t.Score / Mathf.Max(1, t.Count);
            string thead = (t.Passed ? Ui.Get("a11y.cue.pass", "Pass") + ". " : Ui.Get("a11y.cue.not_yet", "Not yet") + ". ") + ResultHeadline(Mathf.RoundToInt(tfrac * 100f));
            DrawResultCard(left, H, t.Score, t.Count, Mathf.RoundToInt(tfrac * 5f), thead, Time.unscaledTime - _resultOpenedAt);
            string why = (t.TimedOut ? "Time ran out. " : "") + $"You needed {t.Set.PassMark}." + (_theoryIsCustom ? "" : $" Best on this test: {TheoryBest(_theorySetNumber)}/{t.Count}.");
            GUI.Label(new Rect(left.x, left.yMax + H * 0.004f, left.width, H * 0.06f), why, KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperCenter, true));

            var right = new Rect(left.xMax + W * 0.016f, y, w - left.width - W * 0.016f, H * 0.34f);   // the topics to work on; "what to do next" sits under it
            KitCard(right, H);
            GUI.Label(new Rect(right.x + 28, right.y + 8, right.width - 56, H * 0.065f), Ui.Get("theory.topics_to_work_on", "Topics to work on"), KitText(H, 0.04f, Color.white, true));
            float ty = right.y + H * 0.085f; int shown = 0;
            foreach (var tr in t.Topics())
            {
                if (tr.Wrong == 0 || shown >= 3) break;
                string title = Rules.For(tr.RuleId)?.Title;
                float frac = tr.Total == 0 ? 0f : (float)tr.Correct / tr.Total;
                GUI.Label(new Rect(right.x + 28, ty, right.width * 0.62f, H * 0.055f), string.IsNullOrEmpty(title) ? tr.RuleId : title, KitText(H, 0.027f, Color.white, false, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(right.xMax - 28 - right.width * 0.15f, ty, right.width * 0.15f, H * 0.055f), $"{tr.Correct}/{tr.Total}", KitText(H, 0.027f, TqBad, true, TextAnchor.MiddleRight));
                Fill(new Rect(right.x + 28, ty + H * 0.052f, right.width - 56, 5f), new Color(1f, 1f, 1f, 0.12f));
                Fill(new Rect(right.x + 28, ty + H * 0.052f, (right.width - 56) * frac, 5f), frac >= 0.7f ? TqOk : TqGold);
                ty += H * 0.08f; shown++;
            }
            if (shown == 0) GUI.Label(new Rect(right.x + 28, ty, right.width - 56, H * 0.1f), Ui.Get("theory.nothing_every_answer_was_right", "Nothing. Every answer was right."), KitText(H, 0.03f, TqOk, true, TextAnchor.UpperLeft, true));

            float bw = W * 0.28f, bh = H * 0.095f, by = H - bh - H * 0.025f, gap = W * 0.014f;
            bool anyWrong = t.WrongQuestions().Count > 0;
            DrawResultNext(new Rect(right.x, right.yMax + H * 0.012f, right.width, ph - right.height - H * 0.012f), H, ResultNextText("mock", t.Passed), ResultHelpText(),
                new (string label, System.Action action)[] { (Ui.Get("result.btn.review_answers", "Review answers"), () => { _theoryWrongIndex = 0; _theoryReviewAll = !anyWrong; SetMode(Mode.TheoryWrong); }) }, ResultHelpButtons(MockWrongRuleIds(t), Mode.TheoryResult));
            if (KitButton(new Rect(x, by, bw, bh), anyWrong ? Ui.Get("theory.see_wrong_answers", "See wrong answers") : "Review all questions", H, false, "search")) { _theoryWrongIndex = 0; _theoryReviewAll = !anyWrong; SetMode(Mode.TheoryWrong); }
            if (KitButton(new Rect(x + bw + gap, by, bw, bh), anyWrong ? Ui.Get("theory.practise_wrong", "Practise wrong ones") : (_theoryIsCustom ? "Another 10" : "Try again"), H, true, "play"))
            {
                if (anyWrong) StartWrongAnswers(); else if (_theoryAgain != null) _theoryAgain(); else if (_theoryIsCustom) StartQuick(); else StartTheory(_theorySetNumber);
            }
            if (KitButton(new Rect(x + 2 * (bw + gap), by, bw, bh), _theoryLeaveLabel, H, false, "clipboard")) (_theoryLeave ?? OpenTheoryMenu)();
        }

        // ---------------- the answers after a test ----------------

        private void DrawTheoryWrong(float W, float H)
        {
            var t = _theory;
            var list = _theoryReviewAll ? Enumerable.Range(0, t.Count).ToList() : t.WrongQuestions();
            if (list.Count == 0) { if (_theoryReviewAll) _theoryReviewAll = false; SetMode(Mode.TheoryResult); return; }
            _theoryWrongIndex = Mathf.Clamp(_theoryWrongIndex, 0, list.Count - 1);
            int qi = list[_theoryWrongIndex];
            KitBackground(W, H);
            bool answered = t.Answers[qi] != TheoryTestSession.NoAnswer, rightAnswer = answered && t.IsCorrect(qi);
            string status = !answered ? "not answered" : rightAnswer ? "right" : "wrong";
            float bh0 = H * 0.105f;
            Fill(new Rect(0, 0, W, bh0), new Color(0.06f, 0.11f, 0.22f)); Fill(new Rect(0, bh0 - 3f, W, 3f), Teal);
            KitIcon(new Rect(W * 0.015f, bh0 * 0.2f, bh0 * 0.6f, bh0 * 0.6f), "back", Color.white);
            if (GUI.Button(new Rect(0, 0, W * 0.07f, bh0), GUIContent.none, GUIStyle.none)) SetMode(Mode.TheoryResult);
            GUI.Label(new Rect(W * 0.075f, 0, W * 0.5f, bh0), $"{(_theoryReviewAll ? "Question" : "Wrong answer")} {_theoryWrongIndex + 1} of {list.Count}", KitText(H, 0.04f, Color.white, true));
            var st = new Rect(W - W * 0.02f - W * 0.2f, bh0 * 0.17f, W * 0.2f, bh0 * 0.66f);
            Color sc = rightAnswer ? TqOk : TqBad;
            Pic(st, UiArt.Glass((int)(st.width / 2), (int)(st.height / 2), 0.5f * st.height * 0.5f, sc * new Color(1f, 1f, 1f, 0.22f), sc * new Color(1f, 1f, 1f, 0.22f), sc, 1.5f));
            GUI.Label(st, $"You were {status}", KitText(H, 0.026f, sc, true, TextAnchor.MiddleCenter));
            int right = t.CorrectShownIndex(qi);
            float after = TqBody(W, H, t, qi, H * 0.13f, true, answered ? t.Answers[qi] : -1, right, false, true);
            if (!answered) { GUI.Label(new Rect(W * 0.05f, after, W * 0.9f, H * 0.05f), Ui.Get("theory.you_did_not_answer_this_one", "You did not answer this one."), KitText(H, 0.026f, TqGold, true)); after += H * 0.05f; }
            TqExplanation(W, H, t.Set.Questions[qi], after + H * 0.004f, rightAnswer);

            float bw = W * 0.2f, bh = H * 0.085f, by = H - bh - H * 0.025f, gap = W * 0.015f, x = W * 0.05f, w = W * 0.9f;
            GUI.enabled = _theoryWrongIndex > 0;
            if (KitButton(new Rect(x, by, bw, bh), Ui.Get("nav.previous", "Previous"), H, false, "back")) _theoryWrongIndex--;
            GUI.enabled = true;
            if (KitButton(new Rect(x + bw + gap, by, bw * 1.2f, bh), _theoryReviewAll ? "Wrong only" : "All questions", H, false)) { _theoryReviewAll = !_theoryReviewAll; _theoryWrongIndex = 0; }
            if (KitButton(new Rect(x + 2 * bw + 2.2f * gap + bw * 0.2f, by, bw, bh), Ui.Get("theory.result", "Result"), H, false, "trophy")) SetMode(Mode.TheoryResult);
            GUI.enabled = _theoryWrongIndex < list.Count - 1;
            if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("nav.next", "Next"), H, true, "play")) _theoryWrongIndex++;
            GUI.enabled = true;
        }
    }
}
