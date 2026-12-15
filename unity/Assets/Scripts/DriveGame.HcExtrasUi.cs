using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The look of the rest of the Highway Code section: Rules in the app, the Quiz (flash-cards), Stopping distances, Who goes first? and the text page.</summary>
    public sealed partial class DriveGame
    {
        // ---------------- Rules in the app ----------------

        private void DrawRulesList(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, Ui.Get("menu.rules", "Rules in the app"), "wheel", out _)) OpenHighwayCode();
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.06f), Ui.Get("rules.every_rule_the_game_checks_in_pl", "Every rule the game checks, in plain English. Tap one for a short card."), KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f)));

            var ids = Explainers.Ids();
            var groups = new List<KeyValuePair<string, List<string>>>();
            var placed = new HashSet<string>();
            foreach (var topic in Topics.Topics)
            {
                var members = topic.RuleIds.FindAll(id => Explainers.For(id) != null);
                foreach (var id in members) placed.Add(id);
                if (members.Count > 0) groups.Add(new KeyValuePair<string, List<string>>(topic.Title, members));
            }
            var rest = ids.FindAll(id => !placed.Contains(id));
            if (rest.Count > 0)
            {
                var byArea = new SortedDictionary<string, List<string>>();
                foreach (var id in rest) { string t = TopicOf(id); if (!byArea.TryGetValue(t, out var l)) byArea[t] = l = new List<string>(); l.Add(id); }
                foreach (var kv in byArea) groups.Add(kv);
            }
            var view = new Rect(x, H * 0.2f, w, H * 0.66f);
            _touchScrollRect = view;
            float rowH = H * 0.095f, gap = H * 0.011f, headH = H * 0.075f, colW = (w - 24 - W * 0.014f) / 2f;
            // Lay everything out first, then draw only what is on screen.
            var items = new List<(Rect r, string id, int topic, string head, bool locked, string sheet)>();
            float y = 0;
            for (int ti = 0; ti < groups.Count; ti++)
            {
                var kv = groups[ti];
                bool locked = !Ent.CanOpenRuleTopic(ti);
                string topicId = Topics.Topics.Find(t => t.Title == kv.Key)?.Id ?? "";
                string sheet = topicId.Length > 0 && !locked ? ResourceText("Content/revision/" + topicId) : "";
                items.Add((new Rect(0, y, w - 24, headH), null, ti, kv.Key, locked, sheet));
                y += headH + gap * 0.5f;
                if (locked) continue;
                for (int i = 0; i < kv.Value.Count; i++)
                    items.Add((new Rect((i % 2) * (colW + W * 0.014f), y + (i / 2) * (rowH + gap), colW, rowH), kv.Value[i], ti, null, false, ""));
                y += ((kv.Value.Count + 1) / 2) * (rowH + gap) + gap;
            }
            _rulesScroll = GUI.BeginScrollView(view, _rulesScroll, new Rect(0, 0, w - 24, y + 6));
            foreach (var (r, id, ti, head, locked, sheet) in items)
            {
                if (r.yMax < _rulesScroll.y - 4 || r.y > _rulesScroll.y + view.height + 4) continue;
                if (id == null)
                {
                    Pic(new Rect(r.x + 4, r.y + r.height * 0.36f, r.height * 0.28f, r.height * 0.28f), UiArt.Disc((int)(r.height * 0.28f), HcDots[ti % HcDots.Length]));
                    GUI.Label(new Rect(r.x + r.height * 0.5f, r.y, r.width * 0.7f, r.height), head, KitText(H, 0.034f, TqGold, true));
                    if (locked && KitButton(new Rect(r.xMax - W * 0.2f, r.y + r.height * 0.08f, W * 0.2f, r.height * 0.84f), "Full Licence", H, true, "lock") && !_scrollBlock) OpenPaywall();
                    else if (sheet.Length > 0 && KitButton(new Rect(r.xMax - W * 0.16f, r.y + r.height * 0.08f, W * 0.16f, r.height * 0.84f), Ui.Get("rules.revise", "Revise"), H, false, "book") && !_scrollBlock) OpenTextPage(head + ": revision", sheet, Mode.RulesList);
                    continue;
                }
                string title = Rules.For(id)?.Title;
                if (TqMenuRow(r, "R", HcDots[ti % HcDots.Length] * 0.8f, string.IsNullOrEmpty(title) ? ReadableRuleId(id) : title, "Rule card", "", false, H)) { _openRuleId = id; _ruleCardReturn = Mode.RulesList; SetMode(Mode.RuleCard); }
            }
            GUI.EndScrollView();

            float bh = H * 0.095f, by = H - bh - H * 0.025f, bw = w * 0.26f;
            if (HighwayCode.Rules.Count > 0 && KitButton(new Rect(x, by, bw, bh), "Highway Code", H, false, "book")) OpenHighwayCode();
            if (GlossaryData.Entries.Count > 0 && KitButton(new Rect(x + bw + w * 0.02f, by, bw, bh), "Glossary", H, false, "clipboard")) OpenGlossary();
            if (Deck.Cards.Count > 0 && KitButton(new Rect(x + w - bw, by, bw, bh), "Quiz", H, true, "play")) StartFlashCards();
        }

        // ---------------- Quiz (flash-cards) ----------------

        private void DrawFlash(float W, float H)
        {
            KitBackground(W, H);
            bool done = _flashSession.Count > 0 && _flashIndex >= _flashSession.Count;
            if (KitTopBar(W, H, "Quiz", "check", out _)) OpenHighwayCode();
            float x = W * 0.12f, w = W * 0.76f;
            if (_flashSession.Count == 0)
            {
                GUI.Label(new Rect(x, H * 0.3f, w, H * 0.2f), "No flash-cards found.", KitText(H, 0.036f, Color.white, false, TextAnchor.MiddleCenter));
                return;
            }
            if (done)
            {
                var res = new Rect(x, H * 0.17f, w, H * 0.55f);
                TqCard(res, 2, H);
                float rs = res.height * 0.62f;
                var ring = new Rect(res.x + res.width * 0.08f, res.y + (res.height - rs) / 2f, rs, rs);
                Pic(ring, UiArt.ProgressRing((int)rs, (float)_flashKnew / _flashSession.Count, TqOk, new Color(1f, 1f, 1f, 0.12f)));
                GUI.Label(ring, $"{_flashKnew}/{_flashSession.Count}", KitText(H, 0.07f, Color.white, true, TextAnchor.MiddleCenter));
                float tx = ring.xMax + res.width * 0.06f;
                GUI.Label(new Rect(tx, res.y + res.height * 0.2f, res.xMax - tx - 30, H * 0.1f), "Done", KitText(H, 0.06f, Color.white, true));
                GUI.Label(new Rect(tx, res.y + res.height * 0.2f + H * 0.11f, res.xMax - tx - 30, H * 0.2f), $"You knew {_flashKnew} of {_flashSession.Count}. The ones you did not know will come back.", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.85f), false, TextAnchor.UpperLeft, true));
                float bw0 = W * 0.26f, bh0 = H * 0.1f;
                if (KitButton(new Rect(W * 0.5f - bw0 - W * 0.01f, H * 0.8f, bw0, bh0), Ui.Get("nav.back", "Back"), H, false, "back")) OpenHighwayCode();
                if (KitButton(new Rect(W * 0.5f + W * 0.01f, H * 0.8f, bw0, bh0), "Another 10", H, true, "play")) StartFlashCards();
                return;
            }
            var card = _flashSession[_flashIndex];
            // Progress.
            GUI.Label(new Rect(W - W * 0.02f - W * 0.2f, H * 0.018f, W * 0.2f, H * 0.082f), $"Card {_flashIndex + 1} of {_flashSession.Count}", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleRight));
            Fill(new Rect(0, H * 0.105f - 3f, W * (_flashIndex + 1f) / _flashSession.Count, 3f), Teal);
            var cr = new Rect(x, H * 0.16f, w, H * 0.5f);
            TqCard(cr, _flashFlipped ? 2 : 1, H);
            GUI.Label(new Rect(cr.x + 28, cr.y + 14, cr.width - 56, H * 0.06f), _flashFlipped ? "ANSWER" : "QUESTION", KitText(H, 0.026f, _flashFlipped ? TqOk : TqPick, true));
            string text = _flashFlipped ? card.Back : card.Front;
            float size = 0.05f;
            while (size > 0.03f && KitText(H, size, Color.white, true, TextAnchor.MiddleCenter, true).CalcHeight(new GUIContent(text), cr.width - 80) > cr.height - H * 0.14f) size -= 0.004f;
            GUI.Label(new Rect(cr.x + 40, cr.y + H * 0.07f, cr.width - 80, cr.height - H * 0.12f), text, KitText(H, size, Color.white, true, TextAnchor.MiddleCenter, true));
            if (GUI.Button(cr, GUIContent.none, GUIStyle.none)) _flashFlipped = true;
            string hint = !_flashFlipped ? "Tap the card to see the answer" : card.HighwayCode.Length > 0 ? "Highway Code rule " + card.HighwayCode : "";
            GUI.Label(new Rect(x, cr.yMax + H * 0.01f, w, H * 0.06f), hint, KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleCenter));
            float bw = W * 0.26f, bh = H * 0.1f, by = H * 0.82f;
            GUI.enabled = _flashFlipped;
            if (KitButton(new Rect(W * 0.5f - bw - W * 0.01f, by, bw, bh), "Not yet", H, false, "back")) FlashAnswer(false);
            if (KitButton(new Rect(W * 0.5f + W * 0.01f, by, bw, bh), "Knew it", H, true, "check")) FlashAnswer(true);
            GUI.enabled = true;
        }

        // ---------------- Stopping distances ----------------

        private void DrawStopping(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, "Stopping distances", "clock", out _)) SetMode(Mode.HcHome);
            var sd = Stopping;
            float x = W * 0.05f, w = W * 0.9f;
            if (sd.Speeds.Count == 0) { GUI.Label(new Rect(x, H * 0.3f, w, H * 0.1f), "Not loaded yet.", KitText(H, 0.036f, Color.white, false, TextAnchor.MiddleCenter)); return; }
            float factor = _stopRoad == 0 ? 1f : _stopRoad == 1 ? (float)sd.WetFactor : (float)sd.IceFactor;
            var d = sd.At(_stopSpeed, factor);
            var row = sd.Speeds[_stopSpeed];

            // Left: speed and road.
            var left = new Rect(x, H * 0.14f, w * 0.38f, H * 0.62f);
            KitCard(left, H);
            GUI.Label(new Rect(left.x + 24, left.y + 12, left.width - 48, H * 0.05f), "SPEED", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.7f), true));
            GUI.Label(new Rect(left.x + 24, left.y + H * 0.05f, left.width - 48, H * 0.12f), $"{row.Mph} mph", KitText(H, 0.09f, Color.white, true, TextAnchor.MiddleLeft));
            float v = SettingsSlider(new Rect(left.x + 14, left.y + H * 0.2f, left.width - 28, H * 0.12f), _stopSpeed, 0, sd.Speeds.Count - 1, H);
            _stopSpeed = Mathf.Clamp(Mathf.RoundToInt(v), 0, sd.Speeds.Count - 1);
            GUI.Label(new Rect(left.x + 24, left.y + H * 0.35f, left.width - 48, H * 0.05f), "ROAD", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.7f), true));
            string[] roads = { "Dry road", "Wet road (x2)", "Ice or snow (up to x10)" };
            for (int i = 0; i < 3; i++)
                if (KitChip(new Rect(left.x + 20, left.y + H * 0.41f + i * H * 0.065f, left.width - 40, H * 0.055f), roads[i], _stopRoad == i, H)) _stopRoad = i;

            // Right: the bars.
            var right = new Rect(left.xMax + W * 0.016f, left.y, w - left.width - W * 0.016f, left.height);
            KitCard(right, H);
            float maxM = (float)(sd.Speeds[sd.Speeds.Count - 1].ThinkingM + sd.Speeds[sd.Speeds.Count - 1].BrakingM * sd.IceFactor);
            float scale = (right.width - 60) / maxM, barH = H * 0.09f, bx = right.x + 30, by = right.y + H * 0.06f;
            Fill(new Rect(bx, by, right.width - 60, barH), new Color(1f, 1f, 1f, 0.08f));
            Pic(new Rect(bx, by, Mathf.Max(4f, (float)d.thinkingM * scale), barH), UiArt.Tile(40, 20, new Color(1f, 0.85f, 0.35f), new Color(0.9f, 0.65f, 0.15f), 3f));
            Pic(new Rect(bx + (float)d.thinkingM * scale, by, Mathf.Max(4f, (float)d.brakingM * scale), barH), UiArt.Tile(40, 20, new Color(1f, 0.5f, 0.45f), new Color(0.85f, 0.25f, 0.3f), 3f));
            float ly = by + barH + H * 0.015f;
            Pic(new Rect(bx, ly + H * 0.012f, H * 0.025f, H * 0.025f), UiArt.Disc((int)(H * 0.025f), new Color(1f, 0.8f, 0.3f)));
            GUI.Label(new Rect(bx + H * 0.035f, ly, right.width * 0.45f, H * 0.05f), $"Thinking {d.thinkingM:0} m", KitText(H, 0.028f, Color.white));
            Pic(new Rect(bx + right.width * 0.45f, ly + H * 0.012f, H * 0.025f, H * 0.025f), UiArt.Disc((int)(H * 0.025f), new Color(1f, 0.4f, 0.35f)));
            GUI.Label(new Rect(bx + right.width * 0.45f + H * 0.035f, ly, right.width * 0.4f, H * 0.05f), $"Braking {d.brakingM:0} m", KitText(H, 0.028f, Color.white));
            GUI.Label(new Rect(bx, ly + H * 0.07f, right.width - 60, H * 0.1f), $"{d.totalM:0} metres", KitText(H, 0.075f, Color.white, true));
            GUI.Label(new Rect(bx, ly + H * 0.17f, right.width - 60, H * 0.05f), $"about {d.carLengths} car lengths", KitText(H, 0.034f, TqGold, true));
            if (_stopLastSpeed != _stopSpeed && sd.SliderFacts.Count > 0) { _stopLastSpeed = _stopSpeed; _stopFact = sd.SliderFacts[_stopSpeed % sd.SliderFacts.Count]; }
            GUI.Label(new Rect(bx, ly + H * 0.24f, right.width - 60, H * 0.13f), _stopFact, KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.92f), false, TextAnchor.UpperLeft, true));
            if (sd.ThinkingFactors.Count > 0) GUI.Label(new Rect(bx, right.yMax - H * 0.1f, right.width - 60, H * 0.09f), sd.ThinkingFactors[0], KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.UpperLeft, true));

            float bw = W * 0.26f, bh = H * 0.095f;
            if (KitButton(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.025f, bw, bh), Ui.Get("nav.back", "Back"), H, false, "back")) SetMode(Mode.HcHome);
        }

        // ---------------- Who goes first? ----------------

        private void DrawWgf(float W, float H)
        {
            KitBackground(W, H);
            float bw = W * 0.24f, bh = H * 0.095f;
            if (_wgfRound == null || _wgfRound.Count == 0)
            {
                if (KitTopBar(W, H, "Who goes first?", "triangle", out _)) SetMode(Mode.HcHome);
                GUI.Label(new Rect(W * 0.1f, H * 0.3f, W * 0.8f, H * 0.2f), "No puzzles yet.", KitText(H, 0.036f, Color.white, false, TextAnchor.MiddleCenter));
                return;
            }
            if (_wgfIndex >= _wgfRound.Count)
            {
                if (KitTopBar(W, H, "Who goes first?", "triangle", out _)) SetMode(Mode.HcHome);
                int total = _wgfRound.Count;
                var res = new Rect(W * 0.1f, H * 0.17f, W * 0.8f, H * 0.52f);
                KitOutlined(res, Teal, new Color(0.07f, 0.27f, 0.3f), new Color(0.05f, 0.16f, 0.22f), H * 0.04f, 3f);
                float rs = res.height * 0.7f; var ring = new Rect(res.x + res.width * 0.07f, res.y + (res.height - rs) / 2f, rs, rs);
                Pic(ring, UiArt.ProgressRing((int)rs, (float)_wgfScore / total, TqOk, new Color(1f, 1f, 1f, 0.12f)));
                GUI.Label(ring, $"{_wgfScore}/{total}", KitText(H, 0.07f, Color.white, true, TextAnchor.MiddleCenter));
                for (int ti = 0; ti < 4; ti++)   // little tick marks around the top of the ring
                {
                    float ang = ti == 0 ? -58f : ti == 1 ? -36f : ti == 2 ? 36f : 58f, r1 = rs * 0.54f, r2 = rs * 0.62f;
                    var tick = new Rect(ring.center.x - 2f, ring.center.y - r2, 4f, r2 - r1);
                    var oldMatrix = GUI.matrix;
                    GUIUtility.RotateAroundPivot(ang, ring.center);
                    Fill(tick, ti == 1 || ti == 3 ? Teal : TqGold);
                    GUI.matrix = oldMatrix;
                }
                float divX = ring.xMax + res.width * 0.06f;
                Fill(new Rect(divX, res.y + res.height * 0.2f, 2f, res.height * 0.6f), new Color(1f, 1f, 1f, 0.25f));
                float tx = divX + res.width * 0.04f, tw = res.xMax - tx - res.width * 0.04f;
                GUI.Label(new Rect(tx, res.y + res.height * 0.18f, tw, H * 0.1f), "Round complete!", KitText(H, KitFitSize(H, 0.058f, "Round complete!", tw, true), Color.white, true));
                string got = $"You got {_wgfScore} of {total} right.";
                GUI.Label(new Rect(tx, res.y + res.height * 0.18f + H * 0.105f, tw, H * 0.07f), got, KitText(H, KitFitSize(H, 0.036f, got, tw, false), new Color(1f, 1f, 1f, 0.9f)));
                string praise = _wgfScore >= total ? "Perfect score!" : _wgfScore * 10 >= total * 8 ? "Great round!" : _wgfScore * 2 >= total ? "Good effort!" : "Keep practising!";
                float ph = H * 0.075f, pic = ph * 0.55f, pTextW = KitText(H, 0.03f, Color.white, true).CalcSize(new GUIContent(praise)).x;
                float pw = Mathf.Min(tw, pTextW + pic + ph * 0.9f);
                var pill = new Rect(tx, res.y + res.height * 0.18f + H * 0.2f, pw, ph);
                KitOutlined(pill, Teal, new Color(0.06f, 0.24f, 0.27f), new Color(0.05f, 0.18f, 0.24f), ph * 0.5f, 2f);
                KitIcon(new Rect(pill.x + ph * 0.3f, pill.y + (ph - pic) / 2f, pic, pic), "trophy", TqGold);
                GUI.Label(new Rect(pill.x + ph * 0.3f + pic + ph * 0.2f, pill.y, pw - pic - ph * 0.6f, ph), praise, KitText(H, KitFitSize(H, 0.03f, praise, pw - pic - ph * 0.6f, true), Color.white, true));
                float rbw = W * 0.25f, rbh = H * 0.1f, rby = res.yMax + H * 0.06f;
                if (KitButton(new Rect(W * 0.5f - rbw - W * 0.01f, rby, rbw, rbh), Ui.Get("nav.back", "Back"), H, false, "back")) SetMode(Mode.HcHome);
                if (KitButton(new Rect(W * 0.5f + W * 0.01f, rby, rbw * 1.1f, rbh), "Play again", H, true, "refresh")) OpenWgf();
                return;
            }
            var p = _wgfRound[_wgfIndex];
            if (KitTopBar(W, H, "Who goes first?", "triangle", out _)) SetMode(Mode.HcHome);
            GUI.Label(new Rect(W - W * 0.02f - W * 0.2f, H * 0.018f, W * 0.2f, H * 0.082f), $"{_wgfIndex + 1} of {_wgfRound.Count}", KitText(H, 0.032f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleRight));
            Fill(new Rect(0, H * 0.105f - 3f, W * (_wgfIndex + 1f) / _wgfRound.Count, 3f), Teal);

            // Left: the junction, with its key.
            float side = H * 0.5f, sx = W * 0.05f, sy = H * 0.14f;
            Pic(new Rect(sx - 6, sy - 6, side + 12, side + 12), UiArt.Tile(60, 60, new Color(1f, 1f, 1f, 0.2f), new Color(1f, 1f, 1f, 0.1f), 8f));
            DrawWgfScene(new Rect(sx, sy, side, side), p);
            var legend = new Rect(sx - 6, sy + side + H * 0.02f, side + 12, H * 0.2f);
            KitCard(legend, H);
            GUI.Label(new Rect(legend.x + 14, legend.y + 6, legend.width - 28, legend.height - 12), string.Join("\n", p.Actors.Select(WgfPuzzle.Describe)), KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.UpperLeft, true));

            // Right: the question and the answers.
            float rx = sx + side + W * 0.03f, rw = W - rx - W * 0.05f, y = sy;
            var qc = new Rect(rx, y, rw, H * 0.15f);
            KitCard(qc, H);
            float qs = 0.032f;
            while (qs > 0.024f && KitText(H, qs, Color.white, true, TextAnchor.MiddleLeft, true).CalcHeight(new GUIContent(p.Prompt), qc.width - 50) > qc.height - 16) qs -= 0.002f;
            GUI.Label(new Rect(qc.x + 25, qc.y + 8, qc.width - 50, qc.height - 16), p.Prompt, KitText(H, qs, Color.white, true, TextAnchor.MiddleLeft, true));
            y += qc.height + H * 0.012f;
            bool answered = _wgfPicked >= 0;
            float oh = H * 0.075f;
            for (int i = 0; i < p.Options.Count; i++)
            {
                int st = answered ? (i == p.AnswerIndex ? 2 : i == _wgfPicked ? 3 : 0) : 0;
                if (TqOptionRow(new Rect(rx, y, rw, oh), i, p.Options[i], st, "", H) && !answered) { _wgfPicked = i; if (i == p.AnswerIndex) _wgfScore++; }
                y += oh + H * 0.009f;
            }
            if (answered)
            {
                bool ok = _wgfPicked == p.AnswerIndex;
                var ec = new Rect(rx, y + H * 0.004f, rw, Mathf.Min(H * 0.17f, H * 0.86f - y));
                if (ec.height > H * 0.06f)
                {
                    TqCard(ec, 0, H);
                    Fill(new Rect(ec.x + 12, ec.y + 12, 5f, ec.height - 24f), ok ? TqOk : TqGold);
                    GUI.Label(new Rect(ec.x + 30, ec.y + 4, ec.width - 44, ec.height - 8), (ok ? "Correct. " : "Not quite. ") + p.Reason + (p.HcRule.Length > 0 ? $"  (Highway Code rule {p.HcRule})" : ""), KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.92f), false, TextAnchor.MiddleLeft, true));
                }
                if (KitButton(new Rect(W - bw - W * 0.05f, H - bh - H * 0.025f, bw, bh), _wgfIndex + 1 >= _wgfRound.Count ? "Finish" : "Next", H, true, "play")) { _wgfIndex++; _wgfPicked = -1; }
            }
        }

        // ---------------- a page of text (revision sheets, knowledge cards, what's new) ----------------

        private void DrawTextPage(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, _pageTitle, "book", out _)) SetMode(_pageReturn);
            float x = W * 0.05f, w = W * 0.9f;
            var view = new Rect(x, H * 0.14f, w, H * 0.7f);
            _touchScrollRect = view;
            KitCard(view, H);
            float cw = w - 24 - 60, bh = _textStyle.CalcHeight(new GUIContent(_pageBody), cw) + 20;
            var inner = new Rect(view.x + 6, view.y + 6, view.width - 12, view.height - 12);
            _pageScroll = GUI.BeginScrollView(inner, _pageScroll, new Rect(0, 0, inner.width - 24, bh + 20));
            GUI.Label(new Rect(24, 10, inner.width - 24 - 48, bh), _pageBody, KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.95f), false, TextAnchor.UpperLeft, true));
            GUI.EndScrollView();
            float bw = W * 0.26f, bth = H * 0.095f;
            if (KitButton(new Rect(W * 0.5f - bw / 2, H - bth - H * 0.025f, bw, bth), Ui.Get("nav.back", "Back"), H, true, "back")) SetMode(_pageReturn);
        }
    }
}
