using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LToLocal.Game
{
    /// <summary>A sign drive waiting for its map to load.</summary>
    public static class SignDriveSession
    {
        public static SignDrive Pending;
    }

    /// <summary>
    /// Sign drives (sign_drives.json): a short guided drive on a map that passes the signs of one group. The sat-nav takes you along the route, a card appears at each sign you
    /// approach (the picture, its name and what to do), and at the end you see which signs you met and can quiz yourself on them.
    /// </summary>
    public sealed partial class DriveGame
    {
        private List<SignDrive> _signDrives;
        private SignDrive _signDrive;
        private SatNav _signNav;
        private readonly List<string> _signDriveSeen = new List<string>();
        private string _lastSignNavKey = "";
        private Vector2 _signDriveScroll;

        private List<SignDrive> SignDrives => _signDrives ??= Load("Content/sign_drives", SignDrive.ListFromJson, new List<SignDrive>());

        private System.Action _signDriveBack;   // where "Back" goes: the menu the player came from

        private void OpenSignDrives(System.Action back = null)
        {
            _signDriveScroll = Vector2.zero;
            _signDriveBack = back ?? _signDriveBack ?? (() => OpenCategory("drive"));
            SetMode(Mode.SignDriveList);
        }

        private void DrawSignDriveList(float W, float H)
        {
            KitBackground(W, H);
            if (KitHeader(W, H, "Sign drives", "", true)) (_signDriveBack ?? (() => OpenCategory("drive")))();
            float x = W * 0.04f, w = W * 0.92f, y = H * 0.215f;
            GUI.Label(new Rect(x, y, w * 0.8f, H * 0.075f), "Drive a short route that passes signs of one kind. A card shows each sign as you reach it. Follow the sat-nav.", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
            y += H * 0.085f;
            var drives = SignDrives;
            float rowH = H * 0.105f;
            var view = new Rect(x, y, w, H - y - H * 0.02f);
            _touchScrollRect = view;
            _signDriveScroll = GUI.BeginScrollView(view, _signDriveScroll, new Rect(0, 0, w - 24, System.Math.Max(1, drives.Count) * (rowH + 8)));
            if (drives.Count == 0) GUI.Label(new Rect(0, 0, w - 24, rowH), "No sign drives yet.", KitText(H, 0.034f, Color.white));
            for (int i = 0; i < drives.Count; i++)
            {
                var d = drives[i];
                var r = new Rect(0, i * (rowH + 8), w - 24, rowH);
                KitCard(r, H);
                bool driveLocked = !Ent.CanPlaySignDrive(i);
                float ic = rowH * 0.66f;
                var ids = d.DistinctSignIds();
                var first = ids.Count > 0 ? Signs.Find(ids[0]) : null;
                var tex = first != null ? SignTexture(first.Image) : null;
                if (tex != null) GUI.DrawTexture(new Rect(r.x + rowH * 0.2f, r.y + (rowH - ic) / 2f, ic, ic), tex, ScaleMode.ScaleToFit);
                float tx = r.x + rowH * 0.2f + ic + W * 0.016f;
                GUI.Label(new Rect(tx, r.y + rowH * 0.1f, r.width * 0.62f, rowH * 0.45f), d.Title, KitText(H, 0.033f, Color.white, true));
                GUI.Label(new Rect(tx, r.y + rowH * 0.54f, r.width * 0.62f, rowH * 0.4f), $"{ids.Count} different sign{(ids.Count == 1 ? "" : "s")}", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.UpperLeft));
                KitIcon(new Rect(r.xMax - r.width * 0.25f, r.y + rowH * 0.32f, rowH * 0.36f, rowH * 0.36f), "clock", new Color(1f, 1f, 1f, 0.7f));
                GUI.Label(new Rect(r.xMax - r.width * 0.25f + rowH * 0.45f, r.y, r.width * 0.12f, rowH), $"≈ {Mathf.Max(1, Mathf.RoundToInt((float)d.DurationS / 60f))} min", KitText(H, 0.027f, Color.white));
                var pr = new Rect(r.xMax - rowH * 0.85f, r.y + rowH * 0.15f, rowH * 0.7f, rowH * 0.7f);
                if (driveLocked) { var fl = new Rect(r.xMax - r.width * 0.13f, r.y + rowH * 0.2f, r.width * 0.115f, rowH * 0.6f); Pic(fl, UiArt.Tile((int)fl.width, (int)fl.height, new Color(0.5f, 0.42f, 0.9f), new Color(0.38f, 0.32f, 0.75f), fl.height * 0.45f)); GUI.Label(fl, "Full Licence", KitText(H, 0.022f, Color.white, true, TextAnchor.MiddleCenter)); }
                else KitPlay(pr, new Color(0.1f, 0.78f, 0.7f));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) { if (driveLocked) OpenPaywall(); else StartSignDrive(d); }
            }
            GUI.EndScrollView();
        }

        private void StartSignDrive(SignDrive d)
        {
            string scene = LessonSession.SceneFor(d.Pack);
            if (SceneManager.GetActiveScene().name != scene && Application.CanStreamedLevelBeLoaded(scene))
            {
                SignDriveSession.Pending = d;
                SceneManager.LoadScene(scene);
                return;
            }
            BeginSignDrive(d);
        }

        private void BeginSignDrive(SignDrive d)
        {
            if (!(_course is WolverhamptonCourse wc)) { SetMode(Mode.SignsHome); return; }
            var lanes = new List<int>();
            foreach (var (linkId, forward) in d.Links)
                if (wc.Built.LinkLanes.TryGetValue(linkId, out var ll)) { var set = forward ? ll.forward : ll.backward; if (set.Count > 0) lanes.Add(set[0]); }
            if (lanes.Count < 2) { SetMode(Mode.SignsHome); return; }
            var first = wc.Graph.Segments[lanes[0]];
            var (p, h) = first.Path.Sample(System.Math.Min(6, first.Length * 0.2));
            wc.StartOverride = new CarState { X = p.X, Z = p.Z, Heading = h };
            var last = wc.Graph.Segments[lanes[lanes.Count - 1]];
            var end = last.Path.Sample(last.Length * 0.85).pos;
            LessonSession.End();
            _director = null; _nav = null;
            ResetDrive();
            _signNav = new SatNav(wc.Graph);
            _signNav.SetDestination(end, _curr);
            _signDrive = d;
            _signDriveSeen.Clear();
            _lastSignNavKey = "";
            SetMode(Mode.Driving);
        }

        /// <summary>Each simulation step of a sign drive: keep the sat-nav up to date, speak it, and finish on arrival.</summary>
        private void SignDriveStep()
        {
            if (_signDrive == null || _signNav == null) return;
            _signNav.Update(_curr, _clock.SimTime);
            var (what, dist) = _signNav.Next(_curr);
            if (VoiceOn && !_voice.isPlaying)
            {
                string key = SatNav.VoiceKey(what, dist);
                if (key != null && key != _lastSignNavKey) { _lastSignNavKey = key; PlayVoiceKey(key); }
            }
            if (_signNav.Arrived) EndSignDrive();
        }

        private void EndSignDrive()
        {
            _signNav = null;
            _signDriveScroll = Vector2.zero;
            SetMode(Mode.SignDriveResult);
        }

        private void DrawSignDriveHud(float W, float H)
        {
            if (_signDrive == null || _signNav == null) return;
            var (what, dist) = _signNav.Next(_curr);
            string line = $"{_signDrive.Title}\n{SatNav.Describe(what, dist)}   ·   signs seen: {_signDriveSeen.Count} of {_signDrive.DistinctSignIds().Count}";
            GUI.Box(new Rect(W * 0.25f, H * 0.395f, W * 0.5f, H * 0.12f), line, _smallBoxStyle());
        }

        private void DrawSignDriveResult(float W, float H)
        {
            KitBackground(W, H);
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            var d = _signDrive;
            if (d == null) { SetMode(Mode.SignsHome); return; }
            var all = d.DistinctSignIds();
            var met = _signDriveSeen.Distinct().ToList();
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Drive complete", _bigStyle);
            GUI.Label(new Rect(x, y + H * 0.085f, w, H * 0.06f), $"{d.Title}: you met {met.Count} of {all.Count} signs.", _textStyle);
            y += H * 0.16f;
            var signs = all.Select(id => Signs.Find(id)).Where(s => s != null).ToList();
            float ss = H * 0.2f, gap = W * 0.012f;
            int cols = Mathf.Max(1, (int)((w - 30) / (ss + gap)));
            var view = new Rect(x, y, w, H * 0.8f - y);
            _touchScrollRect = view;
            int rows = (signs.Count + cols - 1) / cols;
            _signDriveScroll = GUI.BeginScrollView(view, _signDriveScroll, new Rect(0, 0, w - 30, rows * (ss + H * 0.05f + gap)));
            for (int i = 0; i < signs.Count; i++)
            {
                var cell = new Rect((i % cols) * (ss + gap), (i / cols) * (ss + H * 0.05f + gap), ss, ss + H * 0.05f);
                bool seen = met.Contains(signs[i].Id);
                GUI.color = seen ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                if (GUI.Button(cell, GUIContent.none, _rowStyle) && !_scrollBlock) { _signOpen = signs[i]; _signCardReturn = Mode.SignDriveResult; SetMode(Mode.SignCard); }
                var tex = SignTexture(signs[i].Image);
                if (tex != null) GUI.DrawTexture(new Rect(cell.x + 6, cell.y + 4, ss - 12, ss - 12), tex, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(cell.x + 2, cell.y + ss - 8, ss - 4, H * 0.06f), signs[i].Title, _smallStyle);
                GUI.color = Color.white;
            }
            GUI.EndScrollView();
            float bw = W * 0.24f, bh = H * 0.09f, by = H - bh - H * 0.03f;
            if (signs.Count >= 4 && KitButton(new Rect(W * 0.5f - bw * 1.6f, by, bw, bh), "Quiz these signs", H, true)) StartSignQuiz(signs);
            if (KitButton(new Rect(W * 0.5f - bw * 0.4f, by, bw, bh), "Drive it again", H, true)) BeginSignDrive(d);
            if (KitButton(new Rect(W * 0.5f + bw * 0.8f, by, bw, bh), Ui.Get("nav.back", "Back"), H, false)) { _signDrive = null; OpenSignDrives(); }
        }
    }
}
