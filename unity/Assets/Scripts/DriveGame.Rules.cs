using System.Collections.Generic;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The Rules screen: every rule the game judges, grouped by topic, each with its card (what it says, why it matters, the common mistake).
    /// Opened from the Lessons menu.
    /// </summary>
    public sealed partial class DriveGame
    {
        private Vector2 _rulesScroll;
        private string _openRuleId = "";

        private static readonly Dictionary<string, string> TopicNames = new Dictionary<string, string>
        {
            ["POS"] = "Road position", ["SPD"] = "Speed", ["JCT"] = "Junctions", ["TL"] = "Traffic lights", ["RBT"] = "Roundabouts",
            ["SIG"] = "Signals", ["XNG"] = "Crossings", ["VRU"] = "Cyclists, walkers and horses", ["GAP"] = "Following distance",
            ["OBS"] = "Looking and observation", ["MWY"] = "Motorways", ["SCH"] = "Schools", ["OVT"] = "Overtaking", ["WX"] = "Weather",
            ["BUS"] = "Buses", ["EMG"] = "Emergency vehicles",
        };

        private static string TopicOf(string ruleId)
        {
            var parts = ruleId.Split('.');
            return parts.Length > 1 && TopicNames.TryGetValue(parts[1], out var n) ? n : "Other";
        }

        /// <summary>A rule that has no plain-English title yet still reads as words: "GB.HAZ.BUS_PULL_OUT" becomes "Bus pull out".</summary>
        private static string ReadableRuleId(string id)
        {
            string last = id.Substring(id.LastIndexOf('.') + 1).Replace('_', ' ').ToLowerInvariant();
            return last.Length == 0 ? id : char.ToUpperInvariant(last[0]) + last.Substring(1);
        }

        private void OpenRulesList()
        {
            _rulesScroll = Vector2.zero;
            SetMode(Mode.RulesList);
        }

        private void DrawRulesList(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.95f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), Ui.Get("menu.rules", "Rules"), _bigStyle);
            y += H * 0.09f;
            GUI.Label(new Rect(x, y, w, H * 0.06f), Ui.Get("rules.every_rule_the_game_checks_in_pl", "Every rule the game checks, in plain English. Tap one for a short card."), _smallStyle);
            y += H * 0.08f;

            var ids = Explainers.Ids();
            var groups = new List<KeyValuePair<string, List<string>>>();
            var placed = new HashSet<string>();
            foreach (var topic in Topics.Topics)            // the learner-friendly topics, in the order they are listed
            {
                var members = topic.RuleIds.FindAll(id => Explainers.For(id) != null);
                foreach (var id in members) placed.Add(id);
                if (members.Count > 0) groups.Add(new KeyValuePair<string, List<string>>(topic.Title, members));
            }
            var rest = ids.FindAll(id => !placed.Contains(id)); // rules without a topic yet: grouped by the area in their id
            if (rest.Count > 0)
            {
                var byArea = new SortedDictionary<string, List<string>>();
                foreach (var id in rest)
                {
                    string t = TopicOf(id);
                    if (!byArea.TryGetValue(t, out var l)) byArea[t] = l = new List<string>();
                    l.Add(id);
                }
                foreach (var kv in byArea) groups.Add(kv);
            }
            var byTopic = groups;
            float rowH = H * 0.075f, headH = H * 0.06f, content = 0;
            int topicIndex = 0;
            foreach (var kv in byTopic) { content += headH + (Ent.CanOpenRuleTopic(topicIndex) ? kv.Value.Count * (rowH + 4) : 0f); topicIndex++; }   // a locked topic is only its heading
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _rulesScroll = GUI.BeginScrollView(view, _rulesScroll, new Rect(0, 0, w - 30, content));
            float cy = 0;
            int ti = -1;
            foreach (var kv in byTopic)
            {
                ti++;
                bool topicLocked = !Ent.CanOpenRuleTopic(ti);
                GUI.color = new Color(1f, 0.85f, 0.4f);
                GUI.Label(new Rect(0, cy, w - 30, headH), kv.Key, _textStyle);
                GUI.color = Color.white;
                if (topicLocked)
                {
                    if (GUI.Button(new Rect(w - 30 - W * 0.2f, cy, W * 0.2f, headH * 0.92f), "Full Licence", _buttonStyle) && !_scrollBlock) OpenPaywall();
                    cy += headH;
                    continue;
                }
                string topicId = Topics.Topics.Find(t => t.Title == kv.Key)?.Id ?? "";
                string sheet = topicId.Length > 0 ? ResourceText("Content/revision/" + topicId) : "";
                if (sheet.Length > 0 && GUI.Button(new Rect(w - 30 - W * 0.16f, cy, W * 0.16f, headH * 0.92f), Ui.Get("rules.revise", "Revise"), _buttonStyle) && !_scrollBlock)
                    OpenTextPage(kv.Key + ": revision", sheet, Mode.RulesList);
                cy += headH;
                foreach (var id in kv.Value)
                {
                    string title = Rules.For(id)?.Title;
                    if (GUI.Button(new Rect(0, cy, w - 30, rowH), string.IsNullOrEmpty(title) ? ReadableRuleId(id) : title, _rowStyle) && !_scrollBlock)
                    {
                        _openRuleId = id;
                        _ruleCardReturn = Mode.RulesList;
                        SetMode(Mode.RuleCard);
                    }
                    cy += rowH + 4;
                }
            }
            GUI.EndScrollView();

            float bh = H * 0.09f, by = H - bh - H * 0.03f, gap = W * 0.015f, bw = (W * 0.94f - 3 * gap) / 4f;   // Back, Highway Code, Glossary, Flash-cards
            if (GUI.Button(new Rect(W * 0.03f, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenHome();
            if (HighwayCode.Rules.Count > 0 && GUI.Button(new Rect(W * 0.03f + (bw + gap), by, bw, bh), "Highway Code", _buttonStyle)) OpenHighwayCode();
            if (GlossaryData.Entries.Count > 0 && GUI.Button(new Rect(W * 0.03f + 2 * (bw + gap), by, bw, bh), "Glossary", _buttonStyle)) OpenGlossary();
            if (Deck.Cards.Count > 0 && GUI.Button(new Rect(W * 0.03f + 3 * (bw + gap), by, bw, bh), "Flash-cards", _buttonStyle)) StartFlashCards();
        }

        private void DrawRuleCard(float W, float H)
        {
            var card = Explainers.For(_openRuleId);
            if (card == null) { SetMode(_ruleCardReturn); return; }
            KitBackground(W, H);
            string title = Rules.For(_openRuleId)?.Title;
            if (KitTopBar(W, H, string.IsNullOrEmpty(title) ? ReadableRuleId(_openRuleId) : title, "book", out _)) SetMode(_ruleCardReturn);
            var blocks = new (string head, string body, Color col)[]
            {
                (Ui.Get("rules.the_rule", "The rule"), card.Rule, new Color(0.45f, 0.75f, 1f)),
                (Ui.Get("rules.why_it_matters", "Why it matters"), card.Why, new Color(0.4f, 0.95f, 0.8f)),
                (Ui.Get("rules.a_common_mistake", "A common mistake"), card.Mistake, new Color(1f, 0.75f, 0.3f)),
                (Ui.Get("rules.next_time", "Next time"), card.Tip, new Color(0.7f, 0.6f, 1f)),
            };
            var shown = new System.Collections.Generic.List<(string head, string body, Color col)>();
            foreach (var bl in blocks) if (!string.IsNullOrEmpty(bl.body)) shown.Add(bl);
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.16f, g = W * 0.014f, cw = (w - g) / 2f, ch = H * 0.31f;
            for (int i = 0; i < shown.Count; i++)
            {
                var r = new Rect(x + (i % 2) * (cw + g), y + (i / 2) * (ch + g), cw, ch);
                KitCard(r, H);
                Fill(new Rect(r.x + 14, r.y + 18, 6f, H * 0.045f), shown[i].col);
                GUI.Label(new Rect(r.x + 32, r.y + 10, r.width - 44, H * 0.065f), shown[i].head, KitText(H, 0.034f, shown[i].col, true));
                float size = 0.03f, avail = ch - H * 0.09f;
                while (size > 0.02f && KitText(H, size, Color.white, false, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(shown[i].body), r.width - 40) > avail) size -= 0.002f;
                GUI.Label(new Rect(r.x + 20, r.y + H * 0.08f, r.width - 40, avail), shown[i].body, KitText(H, size, new Color(1f, 1f, 1f, 0.92f), false, TextAnchor.UpperLeft, true));
            }
            if (!string.IsNullOrEmpty(card.HighwayCode)) GUI.Label(new Rect(x, H * 0.82f, w * 0.6f, H * 0.06f), "Highway Code " + card.HighwayCode, KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.7f)));
            if (KitButton(new Rect(W * 0.5f - W * 0.14f, H * 0.87f, W * 0.28f, H * 0.095f), Ui.Get("nav.back", "Back"), H, true, "back")) SetMode(_ruleCardReturn);
        }
    }
}
