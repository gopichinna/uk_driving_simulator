using System.Linq;
using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The look of the signs section: the list of groups (with search), a group's grid of pictures, and a sign's page with Done, Previous and Next so a whole group can be worked through.</summary>
    public sealed partial class DriveGame
    {
        private HashSet<string> _signDone;
        private int _signGroupIndex = -1;   // which group the open list is (-1: a search or the look-alikes), so "Next group" knows where to go

        // ---------------- "I have done this" ----------------

        private HashSet<string> SignDoneSet => _signDone ??= new HashSet<string>(PlayerPrefs.GetString("sign_done", "").Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries));
        /// <summary>A sign counts as done when you marked it, or when the quizzes have shown you know it.</summary>
        private bool SignIsDone(string id) => SignDoneSet.Contains(id) || Mastery.State(id) == MasteryState.Known;
        private void ToggleSignDone(string id)
        {
            if (!SignDoneSet.Remove(id)) SignDoneSet.Add(id);
            PlayerPrefs.SetString("sign_done", string.Join(";", SignDoneSet));
            PlayerPrefs.Save();
            SyncDerivedCounters(); CheckAchievements();
        }
        private int SignsDoneIn(IEnumerable<SignInfo> list) => list.Count(sg => SignIsDone(sg.Id));

        private void OpenSignList(string title, List<SignInfo> list, int groupIndex)
        {
            _signListBackAction = null;   // openers that came from a tile set their own way back after this call
            _signGroupIndex = groupIndex;
            OpenSignList(title, list);
            _signGroupIndex = groupIndex;
        }

        // ---------------- the groups ----------------

        /// <summary>"Find a sign": a big search box and a hint; searching opens the matching signs.</summary>
        private void DrawSignFind(float W, float H)
        {
            if (KitTopBar(W, H, "Find a sign", "search", out _)) { _signFindView = false; OpenCategory("signs"); return; }
            float x = W * 0.05f, w = W * 0.9f;
            var cat = Signs;
            SearchBox(new Rect(x, H * 0.2f, w, H * 0.1f), H, ref _signSearch, $"Search {cat.Signs.Count} signs by name", () => { if (_signSearch.Trim().Length > 0) { OpenSignList($"Search: {_signSearch.Trim()}", SearchableSigns(cat, _signSearch), -1); _signListBackAction = OpenSignFind; } });
            GUI.Label(new Rect(x, H * 0.34f, w, H * 0.2f), "Type part of a sign's name, for example \"give way\", \"school\" or \"no entry\", then tap Search.", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
        }

        private void DrawSignsHome(float W, float H)
        {
            KitBackground(W, H);
            if (_signStudyView) { DrawStudyPath(W, H); return; }
            if (_signFindView) { DrawSignFind(W, H); return; }
            if (KitTopBar(W, H, "Signs and markings", "triangle", out _)) OpenCategory("signs");
            float x = W * 0.05f, w = W * 0.9f;
            var cat = Signs;
            if (cat.Signs.Count == 0) { GUI.Label(new Rect(x, H * 0.3f, w, H * 0.2f), "No signs found yet. They are on their way.", KitText(H, 0.036f, Color.white, false, TextAnchor.MiddleCenter)); return; }
            var rows = new List<(string title, string sub, string lead, Color col, System.Func<List<SignInfo>> list, bool locked, int index, System.Action custom)>();   // the groups only: study path, sign drives and look-alikes have their own tiles
            for (int gi = 0; gi < cat.Groups.Count; gi++)
            {
                var grp = cat.Groups[gi]; var members = cat.InGroup(grp); int done = SignsDoneIn(members);
                rows.Add((grp.Title, $"{done} of {members.Count} done", (gi + 1).ToString(), done >= members.Count && members.Count > 0 ? new Color(0.15f, 0.65f, 0.4f) : new Color(0.25f, 0.5f, 0.95f), () => cat.InGroup(grp), !Ent.CanOpenSignGroup(gi), gi, null));
            }
            var view = new Rect(x, H * 0.15f, w, H * 0.83f);
            _touchScrollRect = view;
            float rowH = H * 0.1f, gap = H * 0.012f, colW = (w - 24 - W * 0.014f) / 2f;
            _signsScroll = GUI.BeginScrollView(view, _signsScroll, new Rect(0, 0, w - 24, ((rows.Count + 1) / 2) * (rowH + gap) + 6));
            for (int i = 0; i < rows.Count; i++)
            {
                var r = new Rect((i % 2) * (colW + W * 0.014f), (i / 2) * (rowH + gap), colW, rowH);
                if (r.yMax < _signsScroll.y - 4 || r.y > _signsScroll.y + view.height + 4) continue;
                var row = rows[i];
                bool allDone = row.sub.StartsWith("0 of") == false && row.col.g > 0.6f && row.index >= 0;
                if (TqMenuRow(r, row.lead, row.locked ? new Color(0.35f, 0.4f, 0.55f) : row.col, row.title, row.locked ? "Full Licence" : row.sub, allDone ? "check" : "", row.locked, H))
                {
                    if (row.locked) OpenPaywall();
                    else if (row.custom != null) row.custom();
                    else OpenSignList(row.title, row.list(), row.index);
                }
            }
            GUI.EndScrollView();
        }

        // ---------------- the signs in a group ----------------

        private void DrawSignList(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, _signGroupTitle, "triangle", out _)) { var back = _signListBackAction; _signListBackAction = null; if (back != null) back(); else SetMode(Mode.SignsHome); }
            int done = SignsDoneIn(_signList);
            GUI.Label(new Rect(W - W * 0.02f - W * 0.3f, H * 0.018f, W * 0.3f, H * 0.082f), $"{done} of {_signList.Count} done", KitText(H, 0.032f, done >= _signList.Count && done > 0 ? TqOk : new Color(1f, 1f, 1f, 0.85f), true, TextAnchor.MiddleRight));
            float x = W * 0.05f, w = W * 0.9f;
            int cols = 5;
            float gap = W * 0.01f, cw = (w - 24 - gap * (cols - 1)) / cols, ch = cw * 1.12f;
            int rows = (_signList.Count + cols - 1) / cols;
            var view = new Rect(x, H * 0.14f, w, H * 0.72f);
            if (rows <= 2) ch = Mathf.Min(ch, (view.height - gap * (rows - 1) - 6f) / Mathf.Max(1, rows));   // a short group fits on one screen, as two rows of cards
            _touchScrollRect = view;
            _signListScroll = GUI.BeginScrollView(view, _signListScroll, new Rect(0, 0, w - 24, rows * (ch + gap) + 6));
            for (int i = 0; i < _signList.Count; i++)
            {
                var cell = new Rect((i % cols) * (cw + gap), (i / cols) * (ch + gap), cw, ch);
                if (cell.yMax < _signListScroll.y - 4 || cell.y > _signListScroll.y + view.height + 4) continue;
                var s = _signList[i]; bool isDone = SignIsDone(s.Id);
                if (isDone) KitOutlined(cell, TqOk, CardTop, CardBottom, H * 0.02f, 2f); else KitCard(cell, H);
                var tex = SignTexture(s.Image);
                float picH = ch * 0.56f, picS = Mathf.Min(cw * 0.78f, picH);
                if (tex != null) GUI.DrawTexture(new Rect(cell.center.x - picS / 2f, cell.y + ch * 0.07f + (picH - picS) / 2f, picS, picS), tex, ScaleMode.ScaleToFit);
                var capStyle = KitText(H, 0.022f, Color.white, false, TextAnchor.UpperCenter, true);
                float capW = cw - 16f, capMax = ch * 0.3f, capH = FitText(capStyle, s.Title, capW, capMax);
                GUI.Label(new Rect(cell.x + 8, cell.y + ch * 0.66f, capW, Mathf.Min(capH, capMax + 4f)), s.Title, capStyle);
                if (isDone) { Pic(new Rect(cell.xMax - H * 0.055f, cell.y + H * 0.01f, H * 0.045f, H * 0.045f), UiArt.Disc((int)(H * 0.045f), TqOk)); KitIcon(new Rect(cell.xMax - H * 0.05f, cell.y + H * 0.015f, H * 0.035f, H * 0.035f), "check", Navy); }
                if (GUI.Button(cell, GUIContent.none, GUIStyle.none) && !_scrollBlock) { _signOpen = s; _signCardReturn = Mode.SignList; SetMode(Mode.SignCard); }
            }
            GUI.EndScrollView();
            float bh = H * 0.095f, by = H - bh - H * 0.025f, bw = W * 0.26f, qw = W * 0.36f;
            if (KitButton(new Rect(x, by, bw, bh), Ui.Get("nav.back", "Back"), H, false, "back")) SetMode(Mode.SignsHome);
            if (_studyGroup != null && _studyGroup.Quiz.Count > 0) { if (KitButton(new Rect(x + w - qw, by, qw, bh), "Quiz this group", H, true, "play")) StartStudyQuiz(_studyGroup); }
            else if (_signList.Count >= 4 && KitButton(new Rect(x + w - qw, by, qw, bh), "Quiz these signs", H, true, "play")) StartSignQuiz(_signList);
        }

        // ---------------- one sign ----------------

        private void DrawSignCard(float W, float H)
        {
            KitBackground(W, H);
            var s = _signOpen;
            if (s == null) { SetMode(Mode.SignsHome); return; }
            if (Mastery.Seen(s.Id)) SaveMastery();   // opening a sign card counts as seeing it
            if (KitTopBar(W, H, s.Title, "triangle", out _)) SetMode(_signCardReturn);
            bool isDone = SignIsDone(s.Id);
            int idx = _signList.FindIndex(z => z.Id == s.Id);
            if (idx >= 0) GUI.Label(new Rect(W - W * 0.02f - W * 0.2f, H * 0.018f, W * 0.2f, H * 0.082f), $"{idx + 1} of {_signList.Count}", KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleRight));
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.14f, side = H * 0.5f;
            // The picture.
            var pic = new Rect(x, y, side * 0.92f, side);
            TqCard(pic, isDone ? 2 : 0, H);
            Fill(new Rect(pic.x + 18, pic.y + 18, pic.width - 36, pic.height - 36), Color.white);
            var tex = SignTexture(s.Image);
            if (tex != null) GUI.DrawTexture(new Rect(pic.x + 26, pic.y + 26, pic.width - 52, pic.height - 52), tex, ScaleMode.ScaleToFit);
            if (isDone) { var tag = new Rect(pic.x + pic.width * 0.2f, pic.yMax - H * 0.05f, pic.width * 0.6f, H * 0.06f); KitTint(tag, new Color(0.15f, 0.65f, 0.4f), new Color(0.1f, 0.5f, 0.3f), H); GUI.Label(tag, "Done", KitText(H, 0.03f, Color.white, true, TextAnchor.MiddleCenter)); }
            // The words.
            float tx = pic.xMax + W * 0.02f, tw = x + w - tx, ty = y;
            if (s.Category.Length > 0) { GUI.Label(new Rect(tx, ty, tw, H * 0.05f), s.Category + (s.Subcategory.Length > 0 ? " · " + s.Subcategory : ""), KitText(H, 0.026f, TqGold, true)); ty += H * 0.058f; }
            float avail = y + side - ty;
            void Block(string head, string text, Color col, float hh)
            {
                if (string.IsNullOrEmpty(text)) return;
                var c = new Rect(tx, ty, tw, hh); KitCard(c, H);
                Fill(new Rect(c.x + 12, c.y + 14, 5f, H * 0.04f), col);
                GUI.Label(new Rect(c.x + 28, c.y + 6, c.width - 40, H * 0.055f), head, KitText(H, 0.03f, col, true));
                float size = 0.03f;
                while (size > 0.022f && KitText(H, size, Color.white, false, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(text), c.width - 40) > hh - H * 0.07f) size -= 0.002f;
                GUI.Label(new Rect(c.x + 20, c.y + H * 0.065f, c.width - 40, hh - H * 0.07f), text, KitText(H, size, new Color(1f, 1f, 1f, 0.95f), false, TextAnchor.UpperLeft, true));
                ty += hh + H * 0.012f;
            }
            bool both = !string.IsNullOrEmpty(s.Meaning) && !string.IsNullOrEmpty(s.WhatToDo);
            float bhh = both ? (avail - H * 0.012f) / 2f : avail;
            Block("What it means", s.Meaning, TqPick, bhh);
            Block("What to do", s.WhatToDo, TqOk, bhh);
            // Look-alikes.
            float ly = y + side + H * 0.02f;
            if (s.HighwayCode.Length > 0) GUI.Label(new Rect(tx, y + side - H * 0.0f, tw, 0), "", KitText(H, 0.02f, Color.white));
            if (s.ConfusedWith.Count > 0)
            {
                GUI.Label(new Rect(x, ly, W * 0.3f, H * 0.05f), "Often confused with", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f), true));
                float lx = x + W * 0.17f, sz = H * 0.11f;
                foreach (var id in s.ConfusedWith)
                {
                    var other = Signs.Find(id); if (other == null) continue;
                    var r = new Rect(lx, ly - H * 0.01f, sz, sz);
                    Pic(r, UiArt.Glass((int)(sz / 2), (int)(sz / 2), 0.5f * sz * 0.15f, new Color(1f, 1f, 1f, 0.95f), new Color(0.9f, 0.93f, 1f, 0.95f), new Color(1f, 1f, 1f, 0.3f), 1.5f));
                    var t2 = SignTexture(other.Image);
                    if (t2 != null) GUI.DrawTexture(new Rect(r.x + 5, r.y + 5, r.width - 10, r.height - 10), t2, ScaleMode.ScaleToFit);
                    if (GUI.Button(r, GUIContent.none, GUIStyle.none)) _signOpen = other;
                    lx += sz + W * 0.01f;
                }
            }
            if (s.HighwayCode.Length > 0) GUI.Label(new Rect(x + w - W * 0.3f, ly, W * 0.3f, H * 0.05f), "Highway Code " + s.HighwayCode, KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.MiddleRight));

            // Previous, Done and Next: work through the whole group without going back to the list.
            float bh = H * 0.095f, by = H - bh - H * 0.025f, bw = W * 0.24f, gap = W * 0.012f;
            bool hasPrev = idx > 0, hasNext = idx >= 0 && idx < _signList.Count - 1;
            var cat = Signs;
            int nextGroup = _signGroupIndex >= 0 && idx == _signList.Count - 1 && _signGroupIndex + 1 < cat.Groups.Count && Ent.CanOpenSignGroup(_signGroupIndex + 1) ? _signGroupIndex + 1 : -1;
            if (hasPrev && KitButton(new Rect(x, by, bw, bh), "Previous", H, false, "back")) { _signOpen = _signList[idx - 1]; _signListScroll = Vector2.zero; }
            if (KitButton(new Rect(W * 0.5f - bw / 2f, by, bw, bh), isDone ? "Done ✓" : "Mark as done", H, false, isDone ? "check" : "")) ToggleSignDone(s.Id);
            var next = new Rect(x + w - bw * 1.25f, by, bw * 1.25f, bh);
            if (hasNext) { if (KitButton(next, "Next sign", H, true, "play")) { if (!isDone) { } _signOpen = _signList[idx + 1]; } }
            else if (nextGroup >= 0)
            {
                var g = cat.Groups[nextGroup];
                if (KitButton(next, "Next group", H, true, "play")) { var list = cat.InGroup(g); if (list.Count > 0) { OpenSignList(g.Title, list, nextGroup); _signOpen = list[0]; _signCardReturn = Mode.SignList; SetMode(Mode.SignCard); } }
                GUI.Label(new Rect(next.x - W * 0.04f, by - H * 0.05f, next.width + W * 0.04f, H * 0.045f), g.Title, KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleRight));
            }
            else if (idx >= 0 && KitButton(next, "Finish", H, true, "check")) SetMode(_signCardReturn);
        }
    }
}
