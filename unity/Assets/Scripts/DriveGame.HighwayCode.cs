using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The Highway Code browser: all 307 rules by section, searchable by number or words, each with a plain-English summary, how strong it is (MUST, SHOULD...), the signs
    /// and game rules that teach it, any knowledge card for it, and a link to GOV.UK. Opened from the Rules screen.
    /// </summary>
    public sealed partial class DriveGame
    {
        private HighwayCodeCatalogue _hc;
        private List<KnowledgeCard> _knowledge;
        private Vector2 _hcScroll, _hcListScroll, _hcRuleScroll, _kcScroll;
        private string _hcSearch = "", _hcListTitle = "";
        private List<HcRule> _hcList = new List<HcRule>();
        private HcRule _hcOpen;
        private Mode _hcRuleReturn = Mode.HcList;

        private HighwayCodeCatalogue HighwayCode => _hc ??= Load("Content/hc_rules", HighwayCodeCatalogue.FromJson, HighwayCodeCatalogue.Empty);
        private List<KnowledgeCard> KnowledgeCards => _knowledge ??= Load("Content/knowledge_cards", KnowledgeCard.ListFromJson, new List<KnowledgeCard>());

        private void OpenHighwayCode()
        {
            _hcScroll = Vector2.zero;
            SetMode(Mode.HcHome);
        }

        private void OpenHcList(string title, List<HcRule> list)
        {
            _hcListTitle = title; _hcList = list; _hcListScroll = Vector2.zero;
            SetMode(Mode.HcList);
        }

        private void OpenHcRule(HcRule rule, Mode back)
        {
            _hcOpen = rule; _hcRuleReturn = back; _hcRuleScroll = Vector2.zero;
            SetMode(Mode.HcRule);
        }

        private static string ShortSection(string s)
        {
            int i = s.LastIndexOf(" (", System.StringComparison.Ordinal);
            return i > 0 ? s.Substring(0, i) : s;
        }

        private void DrawHcHome(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Highway Code", _bigStyle);
            y += H * 0.085f;
            var cat = HighwayCode;
            if (cat.Rules.Count == 0) { GUI.Label(new Rect(x, y, w, H * 0.2f), "The Highway Code is not loaded yet.", _textStyle); }
            else
            {
                GUI.Label(new Rect(x, y, w, H * 0.05f), $"{cat.Rules.Count} rules in plain English. Type a rule number or a word.", _smallStyle);
                y += H * 0.055f;
                _hcSearch = GUI.TextField(new Rect(x, y, w * 0.6f, H * 0.075f), _hcSearch, _textStyle);
                if (GUI.Button(new Rect(x + w * 0.62f, y, w * 0.38f, H * 0.075f), "Search", _buttonStyle) && _hcSearch.Trim().Length > 0)
                    OpenHcList($"Search: {_hcSearch.Trim()}", cat.Search(_hcSearch));
                y += H * 0.09f;

                var sections = cat.Sections.ToList();
                int extra = (KnowledgeCards.Count > 0 ? 1 : 0) + 2;   // knowledge cards, the stopping distances and the who-goes-first puzzles
                float rowH = H * 0.085f;
                var view = new Rect(x, y, w, H * 0.86f - y);
                _touchScrollRect = view;
                _hcScroll = GUI.BeginScrollView(view, _hcScroll, new Rect(0, 0, w - 30, (sections.Count + extra) * (rowH + 6)));
                for (int i = 0; i < sections.Count; i++)
                {
                    var rules = cat.InSection(sections[i]);
                    if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), $"{ShortSection(sections[i])}     {rules.Count} rules", _rowStyle) && !_scrollBlock) OpenHcList(ShortSection(sections[i]), rules);
                }
                if (extra == 1 && GUI.Button(new Rect(0, sections.Count * (rowH + 6), w - 30, rowH), $"Knowledge cards     {KnowledgeCards.Count} short cards for rules you cannot drive", _rowStyle) && !_scrollBlock)
                { _kcScroll = Vector2.zero; SetMode(Mode.KnowledgeList); }
                int stopRow = sections.Count + (KnowledgeCards.Count > 0 ? 1 : 0);
                if (GUI.Button(new Rect(0, stopRow * (rowH + 6), w - 30, rowH), "Stopping distances     drag the speed and see how far you need", _rowStyle) && !_scrollBlock) OpenStopping();
                if (GUI.Button(new Rect(0, (stopRow + 1) * (rowH + 6), w - 30, rowH), $"Who goes first?     {WgfAll.Count} junction puzzles", _rowStyle) && !_scrollBlock) OpenWgf();
                GUI.EndScrollView();
            }
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenRulesList();
        }

        private void DrawHcList(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), _hcListTitle, _bigStyle);
            y += H * 0.09f;
            float rowH = H * 0.1f;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _hcListScroll = GUI.BeginScrollView(view, _hcListScroll, new Rect(0, 0, w - 30, System.Math.Max(1, _hcList.Count) * (rowH + 6)));
            if (_hcList.Count == 0) GUI.Label(new Rect(0, 0, w - 30, rowH), "No rules found.", _textStyle);
            for (int i = 0; i < _hcList.Count; i++)
            {
                var r = _hcList[i];
                if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), $"Rule {r.Number}   {r.ForceLabel}\n{r.Title}", _rowStyle) && !_scrollBlock) OpenHcRule(r, Mode.HcList);
            }
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.HcHome);
        }

        private readonly Dictionary<string, Texture2D> _ruleDiagrams = new Dictionary<string, Texture2D>();
        private Dictionary<string, string> _diagramCaptions;
        private Texture2D RuleDiagram(string name)
        {
            if (!_ruleDiagrams.TryGetValue(name, out var t)) _ruleDiagrams[name] = t = Resources.Load<Texture2D>("Content/diagrams/" + name);
            return t;
        }
        private string RuleDiagramCaption(string name)
        {
            if (_diagramCaptions == null)
            {
                _diagramCaptions = new Dictionary<string, string>();
                var a = Resources.Load<TextAsset>("Content/diagrams_manifest");
                if (a != null && MiniJson.Obj(MiniJson.Parse(a.text)).Get("diagrams") is List<object> list)
                    foreach (var o in list) if (o is Dictionary<string, object> d && d.Get("id") is string id) _diagramCaptions[id] = d.Get("caption") as string ?? "";
            }
            return _diagramCaptions.TryGetValue(name, out var c) ? c : "";
        }

        private void DrawHcRule(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            var r = _hcOpen;
            if (r == null) { SetMode(Mode.HcHome); return; }
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), $"Rule {r.Number}: {r.Title}", _bigStyle);
            y += H * 0.09f;
            var view = new Rect(x, y, w, H * 0.8f - y);
            _touchScrollRect = view;
            float cw = w - 30, cy = 0;
            // Measure the content first so the scroll area fits it.
            float Need(string text, GUIStyle st) => st.CalcHeight(new GUIContent(text), cw) + 8;
            var cards = KnowledgeCards.Where(c => c.Numbers().Contains(r.Number)).ToList();
            float diagH = r.Diagram.Length > 0 && RuleDiagram(r.Diagram) != null ? H * 0.5f : 0;
            float total = Need(r.Summary, _textStyle) + diagH + H * 0.12f + (r.AppRuleIds.Count + r.SignIds.Count > 0 ? H * 0.34f : 0) + cards.Sum(c => Need(c.Rule + " " + c.Why + " " + c.Tip, _smallStyle) + H * 0.04f) + H * 0.12f;
            _hcRuleScroll = GUI.BeginScrollView(view, _hcRuleScroll, new Rect(0, 0, cw, total));
            GUI.color = r.Force == "must" || r.Force == "must_not" ? new Color(1f, 0.55f, 0.45f) : r.Force == "info" ? new Color(0.7f, 0.85f, 1f) : new Color(1f, 0.85f, 0.4f);
            GUI.Label(new Rect(0, cy, cw, H * 0.05f), $"{r.ForceLabel}   ·   {ShortSection(r.Section)}", _smallStyle);
            GUI.color = Color.white;
            cy += H * 0.055f;
            float sh = Need(r.Summary, _textStyle);
            GUI.Label(new Rect(0, cy, cw, sh), r.Summary, _textStyle);
            cy += sh + H * 0.02f;
            if (diagH > 0)
            {
                var pic = RuleDiagram(r.Diagram);
                float side = H * 0.4f;
                Fill(new Rect((cw - side) / 2 - 4, cy - 4, side + 8, side + 8), Color.white);
                GUI.DrawTexture(new Rect((cw - side) / 2, cy, side, side), pic, ScaleMode.ScaleToFit);
                cy += side + H * 0.01f;
                GUI.Label(new Rect(0, cy, cw, H * 0.08f), RuleDiagramCaption(r.Diagram), _smallStyle);
                cy += H * 0.09f;
            }

            string how = r.Status == "driven" ? "You are judged on this rule when you drive." : r.Status == "taught" ? "Taught in lessons, signs and questions." : r.Status == "theory_only" ? "Practised in theory questions and cards." : "Not taught by driving in this app yet.";
            GUI.Label(new Rect(0, cy, cw, H * 0.05f), how, _smallStyle);
            cy += H * 0.06f;

            if (r.AppRuleIds.Count + r.SignIds.Count > 0)
            {
                GUI.color = new Color(0.6f, 0.85f, 1f);
                GUI.Label(new Rect(0, cy, cw, H * 0.05f), "Learn it in the app", _smallStyle);
                GUI.color = Color.white;
                cy += H * 0.055f;
                foreach (var id in r.AppRuleIds.Take(3))
                {
                    var ruleText = Rules.For(id);
                    string label = ruleText != null && ruleText.Title.Length > 0 ? ruleText.Title : ReadableRuleId(id);
                    if (Explainers.For(id) != null && GUI.Button(new Rect(0, cy, cw, H * 0.07f), "Rule card: " + label, _rowStyle) && !_scrollBlock)
                    { _openRuleId = id; _ruleCardReturn = Mode.HcRule; SetMode(Mode.RuleCard); }
                    cy += H * 0.075f;
                }
                float sx = 0, ss = H * 0.15f;
                foreach (var sid in r.SignIds.Take(6))
                {
                    var sign = Signs.Find(sid);
                    if (sign == null) continue;
                    var cell = new Rect(sx, cy, ss, ss);
                    if (GUI.Button(cell, GUIContent.none, _rowStyle) && !_scrollBlock) { _signOpen = sign; _signCardReturn = Mode.HcRule; SetMode(Mode.SignCard); }
                    var tex = SignTexture(sign.Image);
                    if (tex != null) GUI.DrawTexture(new Rect(cell.x + 4, cell.y + 4, ss - 8, ss - 8), tex, ScaleMode.ScaleToFit);
                    sx += ss + W * 0.01f;
                }
                if (r.SignIds.Count > 0) cy += ss + H * 0.02f;
            }
            foreach (var c in cards)
            {
                GUI.color = new Color(1f, 0.85f, 0.4f);
                GUI.Label(new Rect(0, cy, cw, H * 0.04f), "Knowledge card", _smallStyle);
                GUI.color = Color.white;
                cy += H * 0.04f;
                string t = c.Rule + "\n" + c.Why + (c.Mistake.Length > 0 ? "\nCommon mistake: " + c.Mistake : "") + (c.Tip.Length > 0 ? "\nTip: " + c.Tip : "");
                float th = Need(t, _smallStyle);
                GUI.Label(new Rect(0, cy, cw, th), t, _smallStyle);
                cy += th + H * 0.02f;
            }
            GUI.EndScrollView();

            float bw = W * 0.2f, bh = H * 0.09f, by = H - bh - H * 0.03f;
            if (GUI.Button(new Rect(W * 0.5f - bw * 1.6f, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(_hcRuleReturn);
            if (r.Url.Length > 0 && GUI.Button(new Rect(W * 0.5f - bw * 0.5f, by, bw * 2.1f, bh), "Read it on GOV.UK", _buttonStyle)) Application.OpenURL(r.Url);
        }

        private void DrawKnowledgeList(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Knowledge cards", _bigStyle);
            y += H * 0.09f;
            var list = KnowledgeCards;
            float rowH = H * 0.1f;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _kcScroll = GUI.BeginScrollView(view, _kcScroll, new Rect(0, 0, w - 30, list.Count * (rowH + 6)));
            for (int i = 0; i < list.Count; i++)
                if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), $"{list[i].Rule}\n{list[i].HighwayCode}", _rowStyle) && !_scrollBlock)
                    OpenTextPage("Knowledge card", $"{list[i].Rule}\n\n## Why it matters\n{list[i].Why}\n\n## A common mistake\n{list[i].Mistake}\n\n## Tip\n{list[i].Tip}\n\n{list[i].HighwayCode}", Mode.KnowledgeList);
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.HcHome);
        }
    }
}
