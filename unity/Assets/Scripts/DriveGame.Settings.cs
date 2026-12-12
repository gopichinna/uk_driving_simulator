using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The Settings screen in the shared style: panels for Driving, Controls, Audio and feedback and Display, then the links (how to play, what's new, credits, bug report) and the tester tools.</summary>
    public sealed partial class DriveGame
    {
        private Mode _settingsReturn = Mode.Home;
        private Vector2 _settingsScroll;
        private bool _draggingSlider;

        private void OpenSettings() { if (_mode != Mode.Driving) RememberUtilReturn(); _settingsReturn = _mode == Mode.Driving ? Mode.Driving : Mode.Home; _settingsScroll = Vector2.zero; _confirmReset = false; SetMode(Mode.Settings); }

        // ---- small controls ----
        private float SettingsPanel(Rect r, string title, string icon, float H)
        {
            KitCard(r, H);
            KitIcon(new Rect(r.x + 20, r.y + H * 0.018f, H * 0.05f, H * 0.05f), icon, Color.white);
            GUI.Label(new Rect(r.x + 20 + H * 0.07f, r.y + H * 0.01f, r.width, H * 0.07f), title, KitText(H, 0.04f, Color.white, true));
            Fill(new Rect(r.x + 14, r.y + H * 0.08f, r.width - 28, 1.5f), new Color(1f, 1f, 1f, 0.12f));
            return r.y + H * 0.095f;
        }

        private bool SettingsToggle(Rect row, string label, string icon, bool value, float H)
        {
            if (icon.Length > 0) KitIcon(new Rect(row.x + 6, row.y + (row.height - H * 0.05f) / 2f, H * 0.05f, H * 0.05f), icon, new Color(1f, 1f, 1f, 0.85f));
            GUI.Label(new Rect(row.x + (icon.Length > 0 ? H * 0.08f : 6), row.y, row.width * 0.6f, row.height), label, KitText(H, 0.032f, Color.white));
            float tw = H * 0.12f, th = H * 0.058f; var tr = new Rect(row.xMax - tw - 6, row.y + (row.height - th) / 2f, tw, th);
            Pic(tr, UiArt.Tile((int)tr.width, (int)tr.height, value ? new Color(0.1f, 0.85f, 0.55f) : new Color(0.3f, 0.35f, 0.5f), value ? new Color(0.08f, 0.7f, 0.45f) : new Color(0.25f, 0.3f, 0.45f), th * 0.5f));
            float knob = th * 0.78f; Pic(new Rect(value ? tr.xMax - knob - th * 0.11f : tr.x + th * 0.11f, tr.y + (th - knob) / 2f, knob, knob), UiArt.Disc((int)knob, Color.white));
            return GUI.Button(row, GUIContent.none, GUIStyle.none) ? !value : value;
        }

        private int SettingsSegment(Rect row, string label, string icon, string[] options, int selected, float H)
        {
            if (icon.Length > 0) KitIcon(new Rect(row.x + 6, row.y + (row.height - H * 0.05f) / 2f, H * 0.05f, H * 0.05f), icon, new Color(1f, 1f, 1f, 0.85f));
            GUI.Label(new Rect(row.x + (icon.Length > 0 ? H * 0.08f : 6), row.y, row.width * 0.4f, row.height), label, KitText(H, 0.032f, Color.white));
            var segFont = KitText(H, 0.026f, Color.white, true, TextAnchor.MiddleCenter);
            float longest = 0; foreach (var o in options) longest = Mathf.Max(longest, segFont.CalcSize(new GUIContent(o)).x);
            float segW = Mathf.Min(longest + H * 0.09f, row.width * 0.66f / options.Length), sx = row.xMax - segW * options.Length, sh = row.height * 0.72f, sy = row.y + (row.height - sh) / 2f;
            Pic(new Rect(sx, sy, segW * options.Length, sh), UiArt.Tile((int)(segW * options.Length), (int)sh, new Color(0.1f, 0.15f, 0.29f), new Color(0.08f, 0.12f, 0.25f), sh * 0.45f));
            int result = selected;
            for (int i = 0; i < options.Length; i++)
            {
                var r = new Rect(sx + i * segW, sy, segW, sh);
                if (i == selected) { var pill = new Rect(r.x + 4, r.y + 3, r.width - 8, r.height - 6); Pic(pill, UiArt.Tile((int)pill.width, (int)pill.height, Teal, Teal * 0.85f, pill.height * 0.45f)); }
                GUI.Label(r, options[i], KitText(H, 0.026f, i == selected ? Navy : Color.white, true, TextAnchor.MiddleCenter));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) result = i;
            }
            return result;
        }

        private float SettingsSlider(Rect row, float value, float min, float max, float H)
        {
            var track = new Rect(row.x + 6, row.y + row.height * 0.38f, row.width - 12, H * 0.018f);
            float frac = Mathf.InverseLerp(min, max, value);
            Fill(track, new Color(1f, 1f, 1f, 0.15f)); Fill(new Rect(track.x, track.y, track.width * frac, track.height), Teal);
            float knob = H * 0.055f; Pic(new Rect(track.x + track.width * frac - knob / 2f, track.y + track.height / 2f - knob / 2f, knob, knob), UiArt.Disc((int)knob, Color.white));
            var hit = new Rect(track.x - 10, track.y - H * 0.03f, track.width + 20, H * 0.075f);
            var e = Event.current;
            if (e.type == EventType.MouseDown && hit.Contains(e.mousePosition)) _draggingSlider = true;
            if (e.type == EventType.MouseUp) _draggingSlider = false;
            if (_draggingSlider && (e.type == EventType.MouseDown || e.type == EventType.MouseDrag))
            {
                value = Mathf.Lerp(min, max, Mathf.Clamp01((e.mousePosition.x - track.x) / track.width));
                value = Mathf.Round(value * 20f) / 20f;
                e.Use();
            }
            return value;
        }

        private void DrawSettings(float W, float H)
        {
            KitBackground(W, H);
            float sideW = KitSideNav(W, H, "settings");
            if (KitPageHeader(W, H, sideW, "Settings", "Personalise your learning and driving experience.")) { if (_settingsReturn == Mode.Driving) SetMode(Mode.Driving); else (_utilBack ?? OpenHome)(); }
            float x = sideW + W * 0.02f, w = W - x - W * 0.02f, y0 = H * 0.18f, gap = W * 0.014f, cw = (w - 28f - gap) / 2f;   // 28 px of the width belongs to the scroll bar
            var view = new Rect(x - 4, y0, w + 8, H - y0 - H * 0.01f);
            _touchScrollRect = view;
            float rowH = H * 0.078f;
            _settingsScroll = GUI.BeginScrollView(view, _settingsScroll, new Rect(0, 0, w - 24f, H * 1.5f));
            float lx = 4, rx = 4 + cw + gap;

            // Driving.
            var drv = new Rect(lx, 0, cw, H * 0.67f);
            float y = SettingsPanel(drv, "Driving", "wheel", H) - 0;
            float sens = TouchControls.SteeringSensitivity;
            GUI.Label(new Rect(drv.x + 20, y, cw * 0.6f, rowH * 0.7f), "Steering sensitivity", KitText(H, 0.032f, Color.white));
            GUI.Label(new Rect(drv.xMax - cw * 0.3f - 20, y, cw * 0.3f, rowH * 0.7f), $"{Mathf.RoundToInt(sens * 100)}%", KitText(H, 0.034f, Color.white, true, TextAnchor.MiddleRight));
            float nv = SettingsSlider(new Rect(drv.x + 14, y + rowH * 0.5f, cw - 28, rowH), sens, 0.3f, 1.5f, H);
            if (!Mathf.Approximately(nv, sens)) TouchControls.SteeringSensitivity = nv;
            y += rowH * 1.5f;
            GUI.Label(new Rect(drv.x + 20, y - rowH * 0.2f, cw - 40, rowH * 0.5f), "Higher values make steering react faster (default 60%).", KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.65f)));
            y += rowH * 0.55f;
            int help = AssistSetting == AssistLevel.Full ? 0 : AssistSetting == AssistLevel.Light ? 1 : 2;
            int nh = SettingsSegment(new Rect(drv.x + 14, y, cw - 28, rowH), "Steering help", "", new[] { "Full", "Light", "Off" }, help, H);
            if (nh != help) AssistSetting = nh == 0 ? AssistLevel.Full : nh == 1 ? AssistLevel.Light : AssistLevel.Off;
            y += rowH;
            int coach = PlayerPrefs.GetInt("coach_level", (int)CoachLevel.Full);
            int nc = SettingsSegment(new Rect(drv.x + 14, y, cw - 28, rowH), "Coach hints", "", new[] { "Adaptive", "Light", "Off" }, 2 - Mathf.Clamp(coach, 0, 2), H);
            if (nc != 2 - Mathf.Clamp(coach, 0, 2)) { PlayerPrefs.SetInt("coach_level", 2 - nc); PlayerPrefs.Save(); }
            y += rowH;
            bool mirrors = SettingsToggle(new Rect(drv.x + 14, y, cw - 28, rowH), "Mirrors", "", MirrorRig.MirrorsOn, H);
            if (mirrors != MirrorRig.MirrorsOn) MirrorRig.MirrorsOn = mirrors;
            y += rowH;
            bool fun = SettingsToggle(new Rect(drv.x + 14, y, cw - 28, rowH), "Fun drive (no rules)", "", PlayerPrefs.GetInt("fun_drive", 0) == 1, H);
            if (fun != (PlayerPrefs.GetInt("fun_drive", 0) == 1)) { PlayerPrefs.SetInt("fun_drive", fun ? 1 : 0); PlayerPrefs.Save(); }
            y += rowH * 1.0f;
            GUI.Label(new Rect(drv.x + 20, y, cw - 40, rowH * 0.8f), "Free drive only: no faults, no road limit, drive anywhere. Lessons and tests always use the rules.", new GUIStyle(KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.65f))) { wordWrap = true });

            // Audio and feedback.
            var aud = new Rect(lx, drv.yMax + H * 0.025f, cw, H * 0.44f);
            y = SettingsPanel(aud, "Audio & Feedback", "play", H);
            bool snd = SettingsToggle(new Rect(aud.x + 14, y, cw - 28, rowH), "Sounds", "play", SoundOn, H); if (snd != SoundOn) { SoundOn = snd; ApplySoundSetting(); }
            y += rowH; bool voice = SettingsToggle(new Rect(aud.x + 14, y, cw - 28, rowH), "Coach voice", "user", VoiceOn, H); if (voice != VoiceOn) VoiceOn = voice;
            y += rowH; bool subs = SettingsToggle(new Rect(aud.x + 14, y, cw - 28, rowH), "Subtitles", "book", SubtitlesOn, H); if (subs != SubtitlesOn) SubtitlesOn = subs;
            y += rowH; bool vib = SettingsToggle(new Rect(aud.x + 14, y, cw - 28, rowH), "Vibration (device feedback)", "clock", Haptic.Enabled, H); if (vib != Haptic.Enabled) { Haptic.Enabled = vib; if (vib) Haptic.Tick(); }

            // Controls.
            var ctl = new Rect(rx, 0, cw, H * 0.3f);
            y = SettingsPanel(ctl, "Controls", "wheel", H);
            int steer = TouchControls.SteerWithButtons ? 0 : 1;
            int ns = SettingsSegment(new Rect(ctl.x + 14, y, cw - 28, rowH), "Steering control", "wheel", new[] { "Buttons", "Wheel" }, steer, H); if (ns != steer) TouchControls.SteerWithButtons = ns == 0;
            y += rowH * 1.05f;
            int hand = TouchControls.LeftHanded ? 1 : 0;
            int nl = SettingsSegment(new Rect(ctl.x + 14, y, cw - 28, rowH), "Control layout", "plus", new[] { "Right-handed", "Left-handed" }, hand, H); if (nl != hand) TouchControls.LeftHanded = nl == 1;

            // Display.
            var dsp = new Rect(rx, ctl.yMax + H * 0.025f, cw, H * 0.41f);
            y = SettingsPanel(dsp, "Display", "book", H);
            int ts = SettingsSegment(new Rect(dsp.x + 14, y, cw - 28, rowH), "Text size", "", new[] { "Normal", "Large", "Extra large" }, UiScale.Level, H); if (ts != UiScale.Level) UiScale.Level = ts;
            y += rowH * 1.05f;
            bool real = SettingsToggle(new Rect(dsp.x + 14, y, cw - 28, rowH), "Realistic graphics", "", GraphicsBoost.Enabled, H);
            if (real != GraphicsBoost.Enabled) GraphicsBoost.Enabled = real;
            y += rowH * 1.05f;
            int cc = SettingsSegment(new Rect(dsp.x + 14, y, cw - 28, rowH), "Car colour", "", CarPaint.Names, CarPaint.Index, H);
            if (cc != CarPaint.Index) { CarPaint.Index = cc; CarPaint.Apply(car); }

            // Tester tools.
            var tst = new Rect(rx, dsp.yMax + H * 0.025f, cw, H * 0.27f);
            y = SettingsPanel(tst, "Tester tools", "gear", H);
            int testState = LessonSession.UnlockAll ? 0 : LocalPurchaseProvider.Owned ? 2 : 1;
            int nt = SettingsSegment(new Rect(tst.x + 14, y, cw - 28, rowH), "Test as", "", new[] { "Open", "Free", "Paid" }, testState, H);
            if (nt != testState) { LessonSession.UnlockAll = nt == 0; LocalPurchaseProvider.Owned = nt == 2; _plan2 = null; }
            y += rowH * 1.05f;
            var rr = new Rect(tst.x + 14, y, cw - 28, rowH);
            if (KitButton(rr, _confirmReset ? "Tap again to clear all saved progress" : "Reset progress", H, false)) { if (_confirmReset) { ResetProgress(); _confirmReset = false; StartFirstRun(); } else _confirmReset = true; }

            // Links.
            float ly = aud.yMax + H * 0.03f, lh = H * 0.1f, lw2 = cw;
            var links = new (string label, string icon, System.Action act)[]
            {
                ("How to Play", "book", () => { _helpPage = 0; SetMode(Mode.Help); }),
                ("What's New", "star", () => OpenTextPage(Ui.Get("settings.whats_new", "What's new"), ResourceText("Content/changelog"), Mode.Settings)),
                ("Credits", "clipboard", OpenCredits),
                (_bugReportStatus.Length > 0 ? _bugReportStatus : "Copy bug report", "triangle", CopyBugReport),
            };
            for (int i = 0; i < links.Length; i++)
            {
                var r = new Rect(lx + (i % 2) * (lw2 + gap), ly + (i / 2) * (lh + H * 0.02f), lw2, lh);
                KitCard(r, H);
                KitIcon(new Rect(r.x + 24, r.y + lh * 0.25f, lh * 0.5f, lh * 0.5f), links[i].icon, Color.white);
                GUI.Label(new Rect(r.x + 24 + lh * 0.7f, r.y, r.width - lh, lh), links[i].label, KitText(H, 0.034f, Color.white, true, TextAnchor.MiddleLeft, true));
                KitIcon(new Rect(r.xMax - lh * 0.6f, r.y + lh * 0.3f, lh * 0.4f, lh * 0.4f), "chevron", Color.white);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) links[i].act();
            }
            GUI.EndScrollView();
        }
    }
}
