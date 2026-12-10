using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The glossary: driving words in plain English (content/countries/gb/glossary.json), searchable, each with a short example.</summary>
    public sealed partial class DriveGame
    {
        private Glossary _glossary;
        private Glossary GlossaryData => _glossary ??= Load("Content/glossary", Glossary.FromJson, new Glossary());
        private string _glossSearch = "";
        private Vector2 _glossScroll;
        private string _glossOpenId = "";

        private void OpenGlossary() { _glossSearch = ""; _glossOpenId = ""; _glossScroll = Vector2.zero; SetMode(Mode.Glossary); }

        private IEnumerable<SignInfo> RelatedSigns(Glossary.Entry e) { foreach (var id in e.SignIds) { var sg = Signs.Find(id); if (sg != null && sg.Image.Length > 0) yield return sg; } }

        private float RelatedHeight(Glossary.Entry e, float tw, float thumb)
        {
            float h = 0;
            if (e.HcRules.Count > 0) h += _smallStyle.CalcHeight(new GUIContent("Highway Code: " + string.Join(", ", e.HcRules)), tw) + 4f;
            if (System.Linq.Enumerable.Any(RelatedSigns(e))) h += thumb + 8f;
            return h;
        }

        private void DrawRelated(Glossary.Entry e, float x, float y, float tw, float thumb)
        {
            if (e.HcRules.Count > 0)
            {
                string t = "Highway Code: " + string.Join(", ", e.HcRules);
                float h = _smallStyle.CalcHeight(new GUIContent(t), tw); GUI.Label(new Rect(x, y, tw, h), t, _smallStyle); y += h + 4f;
            }
            float sx = x;
            foreach (var sg in System.Linq.Enumerable.Take(RelatedSigns(e), 5))
            {
                var r = new Rect(sx, y, thumb, thumb);
                var tex = SignTexture(sg.Image);
                if (tex != null) GUI.DrawTexture(r, tex, ScaleMode.ScaleToFit);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) { _signOpen = sg; _signCardReturn = Mode.Glossary; SetMode(Mode.SignCard); }   // tap a sign to see its card
                sx += thumb + 10f;
            }
        }

        private void DrawGlossary(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Glossary", _bigStyle);
            y += H * 0.09f;
            _glossSearch = GUI.TextField(new Rect(x, y, w, H * 0.075f), _glossSearch, _textStyle);
            y += H * 0.09f;
            var list = GlossaryData.Search(_glossSearch);
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            if (list.Count == 0)
                GUI.Label(view, GlossaryData.Entries.Count == 0 ? "The glossary is not loaded yet." : "No words match. Try a shorter search.", _smallStyle);
            else
            {
                float tw = w - 40f;
                var termStyle = new GUIStyle(_textStyle) { fontStyle = FontStyle.Bold };
                float total = 0;
                var heights = new float[list.Count];
                float thumb = H * 0.14f;
                for (int i = 0; i < list.Count; i++)
                {
                    var e = list[i];
                    heights[i] = termStyle.CalcHeight(new GUIContent(e.Term), tw) + _textStyle.CalcHeight(new GUIContent(e.Meaning), tw)
                        + (e.Example.Length > 0 ? _smallStyle.CalcHeight(new GUIContent("For example: " + e.Example), tw) : 0f) + H * 0.03f;
                    if (e.Id == _glossOpenId) heights[i] += RelatedHeight(e, tw, thumb);
                    total += heights[i] + 8f;
                }
                _glossScroll = GUI.BeginScrollView(view, _glossScroll, new Rect(0, 0, w - 30, total));
                float cy = 0;
                for (int i = 0; i < list.Count; i++)
                {
                    var e = list[i];
                    bool open = e.Id == _glossOpenId;
                    var card = new Rect(0, cy, w - 30, heights[i]);
                    Fill(card, open ? new Color(0.5f, 0.85f, 1f, 0.14f) : new Color(1f, 1f, 1f, 0.06f));
                    if (GUI.Button(new Rect(card.x, card.y, card.width, card.height - (open ? RelatedHeight(e, tw, thumb) : 0f)), GUIContent.none, GUIStyle.none) && !_scrollBlock) _glossOpenId = open ? "" : e.Id;   // tap a word to open it (its signs and rules), tap again to close
                    float ty = cy + H * 0.012f;
                    float th = termStyle.CalcHeight(new GUIContent(e.Term), tw); GUI.Label(new Rect(10, ty, tw, th), e.Term + (open ? "" : "   ›"), termStyle); ty += th;
                    float mh = _textStyle.CalcHeight(new GUIContent(e.Meaning), tw); GUI.Label(new Rect(10, ty, tw, mh), e.Meaning, _textStyle); ty += mh;
                    if (e.Example.Length > 0) { float eh = _smallStyle.CalcHeight(new GUIContent("For example: " + e.Example), tw); GUI.Label(new Rect(10, ty, tw, eh), "For example: " + e.Example, _smallStyle); ty += eh; }
                    if (open) DrawRelated(e, 10, ty, tw, thumb);
                    cy += heights[i] + 8f;
                }
                GUI.EndScrollView();
            }
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.RulesList);
        }
    }
}
