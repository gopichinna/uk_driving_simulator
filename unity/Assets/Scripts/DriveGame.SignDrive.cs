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

        private void OpenSignDrives()
        {
            _signDriveScroll = Vector2.zero;
            SetMode(Mode.SignDriveList);
        }

        private void DrawSignDriveList(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Sign drives", _bigStyle);
            y += H * 0.085f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Drive a short route that passes signs of one kind. A card shows each sign as you reach it. Follow the sat-nav.", _smallStyle);
            y += H * 0.1f;
            var drives = SignDrives;
            float rowH = H * 0.1f;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _signDriveScroll = GUI.BeginScrollView(view, _signDriveScroll, new Rect(0, 0, w - 30, System.Math.Max(1, drives.Count) * (rowH + 6)));
            if (drives.Count == 0) GUI.Label(new Rect(0, 0, w - 30, rowH), "No sign drives yet.", _textStyle);
            for (int i = 0; i < drives.Count; i++)
            {
                var d = drives[i];
                string label = $"{d.Title}\n{d.DistinctSignIds().Count} different signs · about {Mathf.Max(1, Mathf.RoundToInt((float)d.DurationS / 60f))} min";
                if (GUI.Button(new Rect(0, i * (rowH + 6), w - 30, rowH), label, _rowStyle) && !_scrollBlock) StartSignDrive(d);
            }
            GUI.EndScrollView();
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.SignsHome);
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
            GUI.Box(new Rect(W * 0.25f, H * 0.2f, W * 0.5f, H * 0.12f), line, _smallBoxStyle());
        }

        private void DrawSignDriveResult(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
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
            if (signs.Count >= 4 && GUI.Button(new Rect(W * 0.5f - bw * 1.6f, by, bw, bh), "Quiz these signs", _buttonStyle)) StartSignQuiz(signs);
            if (GUI.Button(new Rect(W * 0.5f - bw * 0.4f, by, bw, bh), "Drive it again", _buttonStyle)) BeginSignDrive(d);
            if (GUI.Button(new Rect(W * 0.5f + bw * 0.8f, by, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) { _signDrive = null; OpenSignDrives(); }
        }
    }
}
