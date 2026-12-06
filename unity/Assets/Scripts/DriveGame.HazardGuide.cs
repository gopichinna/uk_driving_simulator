using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The hazard guide: five cards on what a developing hazard is, then twelve types of hazard, each with what it looks like, the early signs, what to do, and a short example clip
    /// played with the hazard circled (no scoring).
    /// </summary>
    public sealed partial class DriveGame
    {
        private HazardGuide _hazGuide;
        private List<HazardClip> _tutClips;
        private int _guideCard;                 // 0..intro cards - 1 while reading the intro; then the list of types
        private bool _guideInIntro = true;
        private HazardGuide.HazardType _guideType;
        private Vector2 _guideScroll;
        private HazardGuide Guide => _hazGuide ??= Load("Content/hazard_types", HazardGuide.FromJson, new HazardGuide());

        private List<HazardClip> TutorialClips
        {
            get
            {
                if (_tutClips != null) return _tutClips;
                _tutClips = new List<HazardClip>();
                foreach (var a in Resources.LoadAll<TextAsset>("Content/hazard_tut"))
                    try { var c = HazardClip.FromJson(a.text); if (c.IsTutorial && c.Player.Count > 1 && c.Hazards.Count > 0) _tutClips.Add(c); }
                    catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Tutorial clip {a.name}: {e.Message}"); }
                return _tutClips;
            }
        }

        private readonly Dictionary<string, Texture2D> _guidePictures = new Dictionary<string, Texture2D>();
        private Texture2D GuidePicture(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (!_guidePictures.TryGetValue(name, out var t)) _guidePictures[name] = t = Resources.Load<Texture2D>("Content/hazard_guide/" + name);
            return t;
        }

        private void OpenHazardGuide() { _guideCard = 0; _guideInIntro = Guide.IntroCards.Count > 0; _guideScroll = Vector2.zero; SetMode(Mode.HazardGuide); }

        private void DrawHazardGuide(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            var g = Guide;
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            float bw = W * 0.22f, bh = H * 0.09f, by = H - bh - H * 0.03f;
            if (g.IntroCards.Count == 0 && g.Types.Count == 0)
            {
                GUI.Label(new Rect(x, y, w, H * 0.2f), "The hazard guide is not loaded yet.", _textStyle);
                if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenHazardMenu();
                return;
            }
            if (_guideInIntro)
            {
                var card = g.IntroCards[Mathf.Clamp(_guideCard, 0, g.IntroCards.Count - 1)];
                GUI.Label(new Rect(x, y, w, H * 0.08f), $"{card.Title}      {_guideCard + 1} of {g.IntroCards.Count}", _bigStyle);
                y += H * 0.1f;
                var pic = GuidePicture(card.Diagram);
                float side = H * 0.55f;
                if (pic != null) { Fill(new Rect(x - 4, y - 4, side + 8, side + 8), Color.white); GUI.DrawTexture(new Rect(x, y, side, side), pic, ScaleMode.ScaleToFit); }
                float tx = pic != null ? x + side + W * 0.03f : x;
                GUI.Label(new Rect(tx, y, W - tx - W * 0.08f, side), card.Body, _textStyle);
                if (_guideCard > 0 && GUI.Button(new Rect(W * 0.5f - bw * 1.6f, by, bw, bh), "Previous", _buttonStyle)) _guideCard--;
                if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bh), _guideCard + 1 >= g.IntroCards.Count ? "Hazard types" : "Next", _buttonStyle)) { if (_guideCard + 1 >= g.IntroCards.Count) _guideInIntro = false; else _guideCard++; }
                if (GUI.Button(new Rect(W * 0.5f + bw * 0.6f, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenHazardMenu();
                return;
            }
            if (_guideType != null)
            {
                var t = _guideType;
                GUI.Label(new Rect(x, y, w, H * 0.08f), t.Title, _bigStyle);
                y += H * 0.1f;
                var view = new Rect(x, y, w, by - y - H * 0.01f);
                _touchScrollRect = view;
                float cw = w - 30;
                string body = $"What it looks like\n{t.WhatItLooksLike}\n\nEarly signs\n- {string.Join("\n- ", t.EarlySigns)}\n\nWhat to do\n- {string.Join("\n- ", t.Actions)}" + (t.HcRules.Count > 0 ? $"\n\nHighway Code rules: {string.Join(", ", t.HcRules)}" : "");
                float need = _textStyle.CalcHeight(new GUIContent(body), cw) + 20;
                _guideScroll = GUI.BeginScrollView(view, _guideScroll, new Rect(0, 0, cw, need));
                GUI.Label(new Rect(0, 0, cw, need), body, _textStyle);
                GUI.EndScrollView();
                string tut = t.TutorialClipId;
                var clip = tut.Length > 0 ? TutorialClips.Find(c => c.Id == tut) : null;
                if (clip != null && GUI.Button(new Rect(W * 0.5f - bw * 1.6f, by, bw * 1.4f, bh), "Watch an example", _buttonStyle)) StartHazardClip(clip);
                if (GUI.Button(new Rect(W * 0.5f + bw * 0.2f, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) { _guideType = null; _guideScroll = Vector2.zero; }
                return;
            }
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Types of hazard", _bigStyle);
            y += H * 0.1f;
            float rowH = H * 0.09f;
            var list = new Rect(x, y, w, by - y - H * 0.01f);
            _touchScrollRect = list;
            _guideScroll = GUI.BeginScrollView(list, _guideScroll, new Rect(0, 0, w - 30, (g.Types.Count + 1) * (rowH + 6)));
            if (GUI.Button(new Rect(0, 0, w - 30, rowH), "What is a developing hazard? (the five cards)", _rowStyle) && !_scrollBlock) { _guideInIntro = true; _guideCard = 0; }
            for (int i = 0; i < g.Types.Count; i++)
                if (GUI.Button(new Rect(0, (i + 1) * (rowH + 6), w - 30, rowH), $"{i + 1}. {g.Types[i].Title}", _rowStyle) && !_scrollBlock) { _guideType = g.Types[i]; _guideScroll = Vector2.zero; }
            GUI.EndScrollView();
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenHazardMenu();
        }
    }
}
