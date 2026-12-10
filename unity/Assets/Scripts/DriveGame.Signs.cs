using System.Linq;
using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// "Signs and markings": every sign, marking and signal in the Highway Code, with its picture, what it means and what to do. A home screen of themed groups (or
    /// categories), a grid of pictures, a card for each sign, and a quiz made from the signs in a group. Data: Content/signs.json and sign_groups.json.
    /// </summary>
    public sealed partial class DriveGame
    {
        private SignCatalogue _signs;
        private Vector2 _signsScroll, _signListScroll;
        private string _signGroupTitle = "";
        private List<SignInfo> _signList = new List<SignInfo>();
        private SignInfo _signOpen;
        private Mode _signCardReturn = Mode.SignList;
        private string _signSearch = "";

        private SignCatalogue Signs
        {
            get
            {
                if (_signs != null) return _signs;
                string json = ResourceText("Content/signs");
                _signs = json.Length == 0 ? SignCatalogue.Empty : SignCatalogue.FromJson(json, ResourceText("Content/sign_groups"));
                try
                {
                    var keys = LToLocal.Sim.MiniJson.Obj(LToLocal.Sim.MiniJson.Parse(ResourceText("Content/sign_image_keys")));
                    foreach (var sg in _signs.Signs) if (keys.TryGetValue(sg.Image, out var k) && k is string ks) sg.ImageKey = ks;
                }
                catch (System.Exception) { /* without fingerprints, signs that use the same picture file are still kept apart */ }
                return _signs;
            }
        }

        /// <summary>Search results: everyone sees the signs of the free groups; the Full Licence searches all 307.</summary>
        private List<SignInfo> SearchableSigns(SignCatalogue cat, string query)
        {
            var found = cat.Search(query);
            if (Ent.Everything) return found;
            var free = new HashSet<string>();
            for (int i = 0; i < cat.Groups.Count; i++) if (Ent.CanOpenSignGroup(i)) foreach (var id in cat.Groups[i].SignIds) free.Add(id);
            return found.Where(sg => free.Contains(sg.Id)).ToList();
        }

        private void OpenSigns()
        {
            _signsScroll = Vector2.zero;
            SetMode(Mode.SignsHome);
        }

        private void OpenSignList(string title, List<SignInfo> list)
        {
            _signGroupTitle = title;
            _signList = list;
            _signListScroll = Vector2.zero;
            SetMode(Mode.SignList);
        }

        private void DrawSignsHome(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Signs and markings", _bigStyle);
            y += H * 0.085f;
            var cat = Signs;
            if (cat.Signs.Count == 0)
            {
                GUI.Label(new Rect(x, y, w, H * 0.2f), "No signs found yet. They are on their way.", _textStyle);
            }
            else
            {
                GUI.Label(new Rect(x, y, w, H * 0.05f), $"{cat.Signs.Count} signs. Pick a group to learn, or search.", _smallStyle);
                y += H * 0.055f;
                _signSearch = GUI.TextField(new Rect(x, y, w * 0.6f, H * 0.075f), _signSearch, _textStyle);
                if (GUI.Button(new Rect(x + w * 0.62f, y, w * 0.38f, H * 0.075f), "Search", _buttonStyle) && _signSearch.Trim().Length > 0)
                    OpenSignList($"Search: {_signSearch.Trim()}", SearchableSigns(cat, _signSearch));
                y += H * 0.09f;

                var rows = new List<(string title, string sub, System.Func<List<SignInfo>> list, bool locked)>();
                int drivesRow = SignDrives.Count > 0 ? 1 : 0;
                int groupIndex = 0;
                foreach (var g in cat.Groups)
                {
                    var grp = g;
                    rows.Add((g.Title, $"{g.SignIds.Count} signs" + (g.Summary.Length > 0 ? " · " + g.Summary : ""), () => cat.InGroup(grp), !Ent.CanOpenSignGroup(groupIndex)));
                    groupIndex++;
                }
                var lookalikes = cat.Signs.Where(sg => sg.ConfusedWith.Count > 0).ToList();   // the signs people mix up: "Quiz these signs" asks them with their look-alikes as the wrong answers
                if (lookalikes.Count >= 4) rows.Insert(0, ("Look-alike signs", $"{lookalikes.Count} signs · tell apart the ones that are easy to mix up", () => lookalikes, !Ent.Everything));
                if (rows.Count == 0)
                    foreach (var c in cat.Categories)
                    {
                        var category = c;
                        rows.Add((c, $"{cat.InCategory(c).Count} signs", () => cat.InCategory(category), false));
                    }

                float rowH = H * 0.1f;
                var view = new Rect(x, y, w, H * 0.86f - y);
                _touchScrollRect = view;
                _signsScroll = GUI.BeginScrollView(view, _signsScroll, new Rect(0, 0, w - 30, (rows.Count + drivesRow) * (rowH + 6)));
                if (drivesRow == 1 && GUI.Button(new Rect(0, 0, w - 30, rowH), $"Sign drives     {SignDrives.Count} short drives: learn signs where you meet them", _rowStyle) && !_scrollBlock) OpenSignDrives(() => SetMode(Mode.SignsHome));
                for (int i = 0; i < rows.Count; i++)
                    if (GUI.Button(new Rect(0, (i + drivesRow) * (rowH + 6), w - 30, rowH), rows[i].locked ? $"{rows[i].title}\nFull Licence" : $"{rows[i].title}\n{rows[i].sub}", _rowStyle) && !_scrollBlock)
                    { if (rows[i].locked) OpenPaywall(); else OpenSignList(rows[i].title, rows[i].list()); }
                GUI.EndScrollView();
            }
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenHome();
        }

        private string _signQuizGroup = "";
        private SignMastery _signMastery;
        private const string MasteryKey = "sign_mastery";
        private SignMastery Mastery => _signMastery ??= SignMastery.Parse(PlayerPrefs.GetString(MasteryKey, ""));
        private void SaveMastery() { PlayerPrefs.SetString(MasteryKey, Mastery.Serialize()); PlayerPrefs.Save(); }

        /// <summary>A small badge on a sign: a green tick (known), an amber dot (learning), or a grey ring (not seen yet).</summary>
        private void DrawMasteryBadge(Rect cell, string signId)
        {
            var st = Mastery.State(signId);
            float r = Mathf.Min(cell.width, cell.height) * 0.16f;
            var at = new Rect(cell.xMax - r * 1.3f, cell.y + r * 0.3f, r, r);
            var old = GUI.color;
            GUI.color = st == MasteryState.Known ? new Color(0.35f, 0.9f, 0.5f) : st == MasteryState.Learning ? new Color(1f, 0.75f, 0.25f) : new Color(0.7f, 0.7f, 0.7f, 0.6f);
            GUI.DrawTexture(at, RingTexture());
            if (st != MasteryState.NotSeen) GUI.DrawTexture(new Rect(at.x + r * 0.25f, at.y + r * 0.25f, r * 0.5f, r * 0.5f), Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void DrawSignList(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.06f, w = W * 0.88f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), $"{_signGroupTitle}     {Mastery.CountKnown(_signList.Select(z => z.Id))} of {_signList.Count} known", _bigStyle);
            y += H * 0.09f;
            int cols = 4;
            float gap = W * 0.012f, cw = (w - 30 - gap * (cols - 1)) / cols, ch = cw * 1.25f;
            int rows = (_signList.Count + cols - 1) / cols;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _signListScroll = GUI.BeginScrollView(view, _signListScroll, new Rect(0, 0, w - 30, rows * (ch + gap)));
            for (int i = 0; i < _signList.Count; i++)
            {
                var cell = new Rect((i % cols) * (cw + gap), (i / cols) * (ch + gap), cw, ch);
                var s = _signList[i];
                if (GUI.Button(cell, GUIContent.none, _rowStyle) && !_scrollBlock) { _signOpen = s; _signCardReturn = Mode.SignList; SetMode(Mode.SignCard); }
                var tex = SignTexture(s.Image);
                if (tex != null) GUI.DrawTexture(new Rect(cell.x + cw * 0.12f, cell.y + ch * 0.04f, cw * 0.76f, ch * 0.62f), tex, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(cell.x + 4, cell.y + ch * 0.68f, cw - 8, ch * 0.3f), s.Title, _smallStyle);
                DrawMasteryBadge(cell, s.Id);
            }
            GUI.EndScrollView();

            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.1f, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.SignsHome);
            if (_signList.Count >= 4 && GUI.Button(new Rect(W * 0.9f - bw * 1.4f, H - bh - H * 0.03f, bw * 1.4f, bh), "Quiz these signs", _buttonStyle))
                StartSignQuiz(_signList);
        }

        private void DrawSignCard(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            var s = _signOpen;
            if (s != null && Mastery.Seen(s.Id)) SaveMastery();   // opening a sign card counts as seeing it
            if (s == null) { SetMode(Mode.SignsHome); return; }
            float x = W * 0.06f, w = W * 0.88f, y = H * 0.04f;
            float side = H * 0.5f;
            var tex = SignTexture(s.Image);
            if (tex != null) GUI.DrawTexture(new Rect(x, y, side, side), tex, ScaleMode.ScaleToFit);
            float tx = x + side + W * 0.03f, tw = w - side - W * 0.03f, ty = y;
            GUI.Label(new Rect(tx, ty, tw, H * 0.1f), s.Title, _bigStyle);
            ty += H * 0.11f;
            if (s.Category.Length > 0) { GUI.color = new Color(1f, 0.85f, 0.4f); GUI.Label(new Rect(tx, ty, tw, H * 0.05f), s.Category + (s.Subcategory.Length > 0 ? " · " + s.Subcategory : ""), _smallStyle); GUI.color = Color.white; ty += H * 0.06f; }
            void Block(string head, string text)
            {
                if (string.IsNullOrEmpty(text)) return;
                GUI.color = new Color(0.6f, 0.85f, 1f);
                GUI.Label(new Rect(tx, ty, tw, H * 0.05f), head, _smallStyle);
                GUI.color = Color.white;
                ty += H * 0.05f;
                float bh = _textStyle.CalcHeight(new GUIContent(text), tw);
                GUI.Label(new Rect(tx, ty, tw, bh), text, _textStyle);
                ty += bh + H * 0.02f;
            }
            Block("What it means", s.Meaning);
            Block("What to do", s.WhatToDo);
            if (s.HighwayCode.Length > 0) GUI.Label(new Rect(tx, ty, tw, H * 0.05f), "Highway Code " + s.HighwayCode, _smallStyle);

            // Look-alikes: the signs it is most often confused with.
            float ly = y + side + H * 0.03f;
            if (s.ConfusedWith.Count > 0)
            {
                GUI.Label(new Rect(x, ly, w, H * 0.05f), "Often confused with", _smallStyle);
                float lx = x, sz = H * 0.16f;
                foreach (var id in s.ConfusedWith)
                {
                    var other = Signs.Find(id);
                    if (other == null) continue;
                    var t2 = SignTexture(other.Image);
                    var r = new Rect(lx, ly + H * 0.05f, sz, sz);
                    if (GUI.Button(r, GUIContent.none, _rowStyle)) { _signOpen = other; }
                    if (t2 != null) GUI.DrawTexture(new Rect(r.x + 4, r.y + 4, r.width - 8, r.height - 8), t2, ScaleMode.ScaleToFit);
                    lx += sz + W * 0.01f;
                }
            }
            float bw = W * 0.22f, bhh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bhh - H * 0.03f, bw, bhh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(_signCardReturn);
        }

        /// <summary>A ten-question quiz made from the signs in a list (pictures and meanings), run like any short theory test.</summary>
        private void StartSignQuiz(List<SignInfo> from)
        {
            _signQuizGroup = _signGroupTitle;   // remembered so a pass can count towards the "sign quizzes passed" achievements
            var set = Signs.MakeQuiz(from, 10, System.Environment.TickCount);
            if (set.Questions.Count == 0) return;
            _theorySetNumber = 0;
            _theoryIsCustom = true;
            _theory = new TheoryTestSession(set, System.Environment.TickCount);
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }
    }
}
