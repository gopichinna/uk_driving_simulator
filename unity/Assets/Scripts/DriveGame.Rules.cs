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
            foreach (var kv in byTopic) content += headH + kv.Value.Count * (rowH + 4);
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _rulesScroll = GUI.BeginScrollView(view, _rulesScroll, new Rect(0, 0, w - 30, content));
            float cy = 0;
            foreach (var kv in byTopic)
            {
                GUI.color = new Color(1f, 0.85f, 0.4f);
                GUI.Label(new Rect(0, cy, w - 30, headH), kv.Key, _textStyle);
                GUI.color = Color.white;
                string topicId = Topics.Topics.Find(t => t.Title == kv.Key)?.Id ?? "";
                string sheet = topicId.Length > 0 ? ResourceText("Content/revision/" + topicId) : "";
                if (sheet.Length > 0 && GUI.Button(new Rect(w - 30 - W * 0.16f, cy, W * 0.16f, headH * 0.92f), Ui.Get("rules.revise", "Revise"), _buttonStyle) && !_scrollBlock)
                    OpenTextPage(kv.Key + ": revision", sheet, Mode.RulesList);
                cy += headH;
                foreach (var id in kv.Value)
                {
                    string title = Rules.For(id)?.Title;
                    if (GUI.Button(new Rect(0, cy, w - 30, rowH), string.IsNullOrEmpty(title) ? id : title, _rowStyle) && !_scrollBlock)
                    {
                        _openRuleId = id;
                        _ruleCardReturn = Mode.RulesList;
                        SetMode(Mode.RuleCard);
                    }
                    cy += rowH + 4;
                }
            }
            GUI.EndScrollView();

            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenLessonMenu();
            if (HighwayCode.Rules.Count > 0 && GUI.Button(new Rect(W * 0.1f, H - bh - H * 0.03f, bw * 1.3f, bh), "Highway Code", _buttonStyle)) OpenHighwayCode();
            if (Deck.Cards.Count > 0 && GUI.Button(new Rect(W * 0.9f - bw * 1.3f, H - bh - H * 0.03f, bw * 1.3f, bh), "Flash-cards", _buttonStyle)) StartFlashCards();
        }

        private void DrawRuleCard(float W, float H)
        {
            var card = Explainers.For(_openRuleId);
            if (card == null) { SetMode(_ruleCardReturn); return; }
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.95f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            string title = Rules.For(_openRuleId)?.Title;
            GUI.Label(new Rect(x, y, w, H * 0.1f), string.IsNullOrEmpty(title) ? _openRuleId : title, _bigStyle);
            y += H * 0.12f;
            void Block(string head, string body)
            {
                if (string.IsNullOrEmpty(body)) return;
                GUI.color = new Color(1f, 0.85f, 0.4f);
                GUI.Label(new Rect(x, y, w, H * 0.06f), head, _textStyle);
                GUI.color = Color.white;
                y += H * 0.065f;
                float bh = _textStyle.CalcHeight(new GUIContent(body), w);
                GUI.Label(new Rect(x, y, w, bh), body, _textStyle);
                y += bh + H * 0.03f;
            }
            Block(Ui.Get("rules.the_rule", "The rule"), card.Rule);
            Block(Ui.Get("rules.why_it_matters", "Why it matters"), card.Why);
            Block(Ui.Get("rules.a_common_mistake", "A common mistake"), card.Mistake);
            Block(Ui.Get("rules.next_time", "Next time"), card.Tip);
            if (!string.IsNullOrEmpty(card.HighwayCode)) GUI.Label(new Rect(x, y, w, H * 0.06f), "Highway Code " + card.HighwayCode, _smallStyle);

            float bwid = W * 0.22f, bhei = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bwid / 2, H - bhei - H * 0.03f, bwid, bhei), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(_ruleCardReturn);
        }
    }
}
