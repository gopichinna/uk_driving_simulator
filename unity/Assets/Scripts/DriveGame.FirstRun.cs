using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// First launch only (docs/specs/first-run-screens.md): welcome, the 18+ check, and the free-lessons offer. The words come from ui.json
    /// (onboarding.* and offer.free.*). Under-18s are told they cannot use the app and nothing is stored about them.
    /// </summary>
    public sealed partial class DriveGame
    {
        private const string FirstRunKey = "first_run_done";
        private int _firstRunStep;
        private bool _under18;

        private bool NeedsFirstRun => PlayerPrefs.GetInt(FirstRunKey, 0) == 0;

        private void StartFirstRun()
        {
            _firstRunStep = 0;
            _tutorialVoicePlayed = 0;
            _under18 = false;
            SetMode(Mode.FirstRun);
        }

        private int _tutorialVoicePlayed;
        private static readonly string[] TutorialVoice = { "", "voice.tutorial.steer", "voice.tutorial.pedals", "voice.tutorial.indicators", "voice.tutorial.look" };

        /// <summary>Reads the card aloud once when it first appears (if the coach voice is on).</summary>
        private void PlayTutorialVoice(int card)
        {
            if (_tutorialVoicePlayed == card || !VoiceOn || _voice == null) return;
            _tutorialVoicePlayed = card;
            if (!_voiceClips.TryGetValue(TutorialVoice[card], out var clip)) { clip = Resources.Load<AudioClip>($"Content/audio/voice/{TutorialVoice[card]}"); _voiceClips[TutorialVoice[card]] = clip; }
            if (clip == null) return;
            _voice.clip = clip;
            _voice.Play();
        }

        private int _expChoice;

        /// <summary>One of the first-launch pictures from your mockup (Assets/Resources/Onboarding), drawn smoothly and never stretched.</summary>
        private static Texture2D Onb(string name)
        {
            var t = Resources.Load<Texture2D>("Onboarding/" + name);
            if (t != null) { t.filterMode = FilterMode.Bilinear; t.wrapMode = TextureWrapMode.Clamp; }
            return t;
        }

        /// <summary>True shape (width / height) of each picture. Unity may resize a texture to a power of two, so the shape is given explicitly to keep the picture undistorted.</summary>
        private static Texture2D _onbFade;
        /// <summary>A smooth left-to-right fade from clear to dark navy, drawn over the right of the welcome picture so the words stay readable.</summary>
        private static Texture2D OnbFade()
        {
            if (_onbFade != null) return _onbFade;
            _onbFade = new Texture2D(64, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int x = 0; x < 64; x++) _onbFade.SetPixel(x, 0, new Color(0.03f, 0.08f, 0.22f, 0.5f * Mathf.SmoothStep(0f, 1f, x / 40f)));
            _onbFade.Apply(false, true);
            return _onbFade;
        }

        private static float OnbAspect(string name)
        {
            switch (name)
            {
                case "welcome_car_skyline": return 828f / 324f;
                case "pedals_brake_gas": return 827f / 324f;
                case "indicator_car": return 828f / 278f;
                case "look_around_street_hands": return 827f / 278f;
                case "age_check_id_card": return 828f / 309f;
                default: return 827f / 309f;
            }
        }

        private static void OnbPic(Rect box, string name, bool fill = true, float radius = 0f)
        {
            var t = Onb(name); if (t == null) return;
            var mode = fill ? ScaleMode.ScaleAndCrop : ScaleMode.ScaleToFit;
            GUI.DrawTexture(box, t, mode, true, OnbAspect(name), Color.white, Vector4.zero, radius > 0f ? new Vector4(radius, radius, radius, radius) : Vector4.zero);
        }

        private void FirstRunBack() { if (_firstRunStep > 0) { _firstRunStep--; _under18 = false; } }

        private void FirstRunDone(bool toLessons)
        {
            PlayerPrefs.SetInt(FirstRunKey, 1);
            PlayerPrefs.Save();
            if (toLessons) OpenLessonMenu(); else OpenHome();
        }

        private bool FirstRunHeader(float W, float H, string title, string sub)
        {
            bool back = false;
            if (_firstRunStep > 0)
            {
                KitIcon(new Rect(W * 0.03f, H * 0.045f, H * 0.075f, H * 0.075f), "back", Color.white);
                back = GUI.Button(new Rect(0, 0, W * 0.1f, H * 0.16f), GUIContent.none, GUIStyle.none);
            }
            GUI.Label(new Rect(W * 0.1f, H * 0.04f, W * 0.8f, H * 0.12f), title, KitText(H, 0.07f, Color.white, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(W * 0.1f, H * 0.155f, W * 0.8f, H * 0.07f), sub, KitText(H, 0.034f, new Color(1f, 1f, 1f, 0.85f), false, TextAnchor.MiddleCenter));
            return back;
        }

        private void FirstRunDots(float W, float H, int current, int count)
        {
            float d = H * 0.02f, gap = d * 1.8f, x0 = W * 0.5f - (count * gap) / 2f + gap / 2f - d / 2f;
            for (int i = 0; i < count; i++) Pic(new Rect(x0 + i * gap, H * 0.9f, d, d), UiArt.Disc((int)d + 1, i == current ? Teal : new Color(1f, 1f, 1f, 0.3f)));
        }

        private void FirstRunBullets(Rect panel, float H, string[] lines)
        {
            KitCard(panel, H);
            float rowH = panel.height / lines.Length;
            for (int i = 0; i < lines.Length; i++)
            {
                float cy = panel.y + i * rowH;
                Pic(new Rect(panel.x + 20, cy + rowH * 0.5f - H * 0.02f, H * 0.04f, H * 0.04f), UiArt.Disc((int)(H * 0.04f), new Color(0.2f, 0.8f, 0.45f)));
                KitIcon(new Rect(panel.x + 20 + H * 0.007f, cy + rowH * 0.5f - H * 0.013f, H * 0.026f, H * 0.026f), "check", Color.white);
                GUI.Label(new Rect(panel.x + 30 + H * 0.05f, cy, panel.width - H * 0.08f - 30, rowH), lines[i], KitText(H, 0.03f, Color.white, false, TextAnchor.MiddleLeft, true));
            }
        }

        private void DrawFirstRun(float W, float H)
        {
            Pic(new Rect(0, 0, W, H), UiArt.OnboardBg((int)(W / 4), (int)(H / 4)));
            var glow = new Color(0.2f, 0.55f, 1f);
            if (_firstRunStep > 0)   // every screen after the welcome sits in a glowing blue frame, as in the design
            {
                var fr = new Rect(W * 0.012f, H * 0.02f, W * 0.976f, H * 0.96f);
                Pic(fr, UiArt.Tile((int)(fr.width / 2), (int)(fr.height / 2), glow, new Color(0.1f, 0.3f, 0.65f), H * 0.02f));
                var fi = new Rect(fr.x + 3, fr.y + 3, fr.width - 6, fr.height - 6);
                Pic(fi, UiArt.Tile((int)(fi.width / 2), (int)(fi.height / 2), new Color(0.07f, 0.17f, 0.38f), new Color(0.03f, 0.07f, 0.18f), H * 0.018f));
            }
            if (_firstRunStep >= 3 && _firstRunStep <= 6) PlayTutorialVoice(new[] { 2, 1, 3, 4 }[_firstRunStep - 3]);
            float bh = H * 0.1f;
            switch (_firstRunStep)
            {
                case 0:
                {
                    Fill(new Rect(0, 0, W, H), new Color(0.04f, 0.1f, 0.26f));
                    OnbPic(new Rect(0, 0, W, H), "welcome_car_skyline");
                    GUI.DrawTexture(new Rect(W * 0.5f, 0, W * 0.5f, H), OnbFade(), ScaleMode.StretchToFill);   // fades the right of the picture so the words are easy to read
                    GUI.Label(new Rect(W * 0.62f, H * 0.14f, W * 0.36f, H * 0.3f), "Welcome to\nL to Local", KitText(H, 0.1f, Color.white, true, TextAnchor.UpperLeft, true));
                    GUI.Label(new Rect(W * 0.62f, H * 0.44f, W * 0.34f, H * 0.16f), Ui.Get("onboarding.welcome.body", "Learn UK road rules by driving short lessons with instant feedback."), KitText(H, 0.034f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.UpperLeft, true));
                    string[] chips = { "Learn", "Practice", "Pass" }; string[] icons = { "book", "wheel", "trophy" };
                    for (int i = 0; i < 3; i++) KitChip(new Rect(W * 0.62f + i * W * 0.121f, H * 0.64f, W * 0.115f, H * 0.085f), chips[i], false, H, icons[i]);
                    if (KitButton(new Rect(W * 0.62f, H * 0.78f, W * 0.34f, bh), Ui.Get("onboarding.welcome.btn_next", "Get started"), H, true, "play")) _firstRunStep++;
                    break;
                }
                case 1:
                {
                    if (FirstRunHeader(W, H, _under18 ? "You cannot use this app yet" : "Are you 18 or older?", _under18 ? Ui.Get("onboarding.age.under_18_notice", "You must be 18 or older to use this app.") : "This app is for learners aged 18 and over.")) FirstRunBack();
                    if (_under18)
                    {
                        if (KitButton(new Rect(W * 0.5f - W * 0.19f, H * 0.5f, W * 0.38f, bh), Ui.Get("firstrun.close_the_app", "Close the app"), H, true)) Application.Quit();
                        if (KitButton(new Rect(W * 0.5f - W * 0.19f, H * 0.64f, W * 0.38f, bh), Ui.Get("nav.back", "Back"), H, false)) _under18 = false;
                        break;
                    }
                    OnbPic(new Rect(W * 0.07f, H * 0.36f, W * 0.4f, W * 0.4f / 2.68f), "age_check_id_card", true, H * 0.02f);
                    if (KitButton(new Rect(W * 0.5f, H * 0.42f, W * 0.38f, bh), Ui.Get("onboarding.age.btn_confirm", "Yes, I am 18 or older"), H, true, "check")) _firstRunStep++;
                    if (KitButton(new Rect(W * 0.5f, H * 0.58f, W * 0.38f, bh * 0.9f), Ui.Get("firstrun.i_am_under_18", "No, I am under 18"), H, false)) _under18 = true;
                    break;
                }
                case 2:
                {
                    if (FirstRunHeader(W, H, Ui.Get("onboarding.experience.title", "How much driving have you done?"), "Pick what fits best so we can set up your starting tips.")) FirstRunBack();
                    string[] names = { "Brand new to\ndriving", "Had some\nUK lessons", "Driven before\n(new to the UK)" }; string[] ic = { "book", "wheel", "wheel" };
                    float cw = W * 0.26f, ch = H * 0.36f, gap = W * 0.02f, x0 = W * 0.5f - (3 * cw + 2 * gap) / 2f;
                    for (int i = 0; i < 3; i++)
                    {
                        var r = new Rect(x0 + i * (cw + gap), H * 0.3f, cw, ch);
                        bool sel = _expChoice == i;
                        if (sel) Pic(r, UiArt.Tile((int)r.width, (int)r.height, Teal, Teal, H * 0.03f));
                        KitTint(new Rect(r.x + (sel ? 4 : 0), r.y + (sel ? 4 : 0), r.width - (sel ? 8 : 0), r.height - (sel ? 8 : 0)), sel ? new Color(0.1f, 0.28f, 0.38f) : CardTop, sel ? new Color(0.08f, 0.22f, 0.32f) : CardBottom, H);
                        KitIcon(new Rect(r.x + cw / 2f - H * 0.05f, r.y + ch * 0.12f, H * 0.1f, H * 0.1f), ic[i], Color.white);
                        GUI.Label(new Rect(r.x, r.y + ch * 0.45f, r.width, ch * 0.5f), names[i], KitText(H, 0.034f, Color.white, true, TextAnchor.UpperCenter, true));
                        if (sel) { Pic(new Rect(r.xMax - H * 0.07f, r.y + H * 0.012f, H * 0.05f, H * 0.05f), UiArt.Disc((int)(H * 0.05f), Teal)); KitIcon(new Rect(r.xMax - H * 0.062f, r.y + H * 0.02f, H * 0.034f, H * 0.034f), "check", Navy); }
                        if (GUI.Button(r, GUIContent.none, GUIStyle.none)) _expChoice = i;
                    }
                    if (KitButton(new Rect(W * 0.5f + (3 * cw + 2 * gap) / 2f - W * 0.2f, H * 0.78f, W * 0.2f, bh), "Next", H, true, "play")) { PlayerPrefs.SetInt("experience", _expChoice); PlayerPrefs.Save(); _plan2 = null; _firstRunStep++; }
                    break;
                }
                case 3: case 4: case 5: case 6:
                {
                    int card = new[] { 2, 1, 3, 4 }[_firstRunStep - 3];
                    bool buttons = TouchControls.SteerWithButtons;
                    string title = card == 2 ? "Accelerate and Brake" : card == 1 ? (buttons ? "Steer with  <  and  >" : "Steer with the wheel") : card == 3 ? "Use your Indicators" : "Look Around";
                    string sub = card == 2 ? "Use the pedals to control your speed." : card == 1 ? (buttons ? "Use the steering controls to keep your car in lane." : "Drag the wheel to keep your car in lane.") : card == 3 ? "Signal before you turn or change lanes." : "Swipe the screen to look left or right at junctions and blind spots.";
                    if (FirstRunHeader(W, H, title, sub)) FirstRunBack();
                    float py = H * 0.28f, ph = H * 0.5f;
                    var left = card == 4 ? new Rect(W * 0.19f, py, W * 0.62f, W * 0.62f / 2.97f) : new Rect(W * 0.07f, py, W * 0.5f, ph);
                    if (card == 2 || card == 3) { float ih = W * 0.5f / (card == 2 ? 2.55f : 2.98f); left = new Rect(left.x, py + (ph - ih) / 2f, left.width, ih); }
                    if (card == 1) KitCard(left, H);
                    if (card == 2)
                    {
                        OnbPic(left, "pedals_brake_gas", true, H * 0.02f);
                        FirstRunBullets(new Rect(left.xMax + W * 0.02f, py, W * 0.93f - left.xMax - W * 0.02f, ph), H, new[] { "Right pedal (Gas)\nto move forward", "Left pedal (Brake)\nto slow down or stop" });
                    }
                    else if (card == 1)
                    {
                        float bs = ph * 0.45f;
                        if (buttons)
                        {
                            var lb = new Rect(left.x + left.width * 0.08f, left.y + ph * 0.28f, bs, bs); var rb = new Rect(left.xMax - left.width * 0.08f - bs, lb.y, bs, bs);
                            foreach (var b in new[] { lb, rb }) { Pic(b, UiArt.Tile((int)b.width / 2, (int)b.height / 2, Teal, Teal, H * 0.025f)); Pic(new Rect(b.x + 4, b.y + 4, b.width - 8, b.height - 8), UiArt.Tile((int)b.width / 2, (int)b.height / 2, new Color(0.05f, 0.2f, 0.3f), new Color(0.03f, 0.12f, 0.2f), H * 0.022f)); }
                            KitIcon(new Rect(lb.x + bs * 0.2f, lb.y + bs * 0.2f, bs * 0.6f, bs * 0.6f), "back", Teal); KitIcon(new Rect(rb.x + bs * 0.2f, rb.y + bs * 0.2f, bs * 0.6f, bs * 0.6f), "chevron", Teal);
                        }
                        Pic(new Rect(left.center.x - bs * 0.6f, left.y + ph * 0.2f, bs * 1.2f, bs * 1.2f), UiArt.Wheel(200));
                        int pick = SettingsSegment(new Rect(left.x + left.width * 0.2f, left.yMax - ph * 0.2f, left.width * 0.6f, ph * 0.16f), "Steering", "", new[] { "Buttons", "Wheel" }, buttons ? 0 : 1, H);
                        if ((pick == 0) != buttons) TouchControls.SteerWithButtons = pick == 0;
                        FirstRunBullets(new Rect(left.xMax + W * 0.02f, py, W * 0.93f - left.xMax - W * 0.02f, ph), H, buttons ? new[] { "Hold  <  to steer left", "Hold  >  to steer right", "Lane assist helps you stay centred" } : new[] { "Drag the wheel left to steer left", "Drag it right to steer right", "Lane assist helps you stay centred" });
                    }
                    else if (card == 3)
                    {
                        OnbPic(left, "indicator_car", true, H * 0.02f);
                        FirstRunBullets(new Rect(left.xMax + W * 0.02f, py, W * 0.93f - left.xMax - W * 0.02f, ph), H, new[] { "Tap left indicator\nbefore turning left", "Tap right indicator\nbefore turning right", "Use early and clearly" });
                    }
                    else
                    {
                        OnbPic(left, "look_around_street_hands", true, H * 0.02f);
                    }
                    FirstRunDots(W, H, _firstRunStep - 3, 4);
                    if (KitButton(new Rect(W * 0.93f - W * 0.18f, H * 0.82f, W * 0.18f, bh * 0.85f), _firstRunStep < 6 ? Ui.Get("tutorial.btn_next", "Next") : Ui.Get("tutorial.btn_start", "Next"), H, true, "play")) _firstRunStep++;
                    break;
                }
                default:
                {
                    if (FirstRunHeader(W, H, "Try 3 Lessons Free", Ui.Get("offer.free.body", "Drive the first three Great Britain lessons free, with no account needed."))) FirstRunBack();
                    OnbPic(new Rect(W * 0.06f, H * 0.32f, W * 0.4f, W * 0.4f / 2.68f), "free_lessons_clipboard_car", true, H * 0.02f);
                    FirstRunBullets(new Rect(W * 0.5f, H * 0.3f, W * 0.42f, H * 0.34f), H, new[] { "Try real driving lessons", "Learn key UK rules", "See how it works" });
                    if (KitButton(new Rect(W * 0.1f, H * 0.76f, W * 0.26f, bh), "Skip for now", H, false)) FirstRunDone(false);
                    if (KitButton(new Rect(W * 0.38f, H * 0.76f, W * 0.52f, bh), Ui.Get("offer.free.btn_start", "Start free lessons"), H, true, "play")) FirstRunDone(true);
                    break;
                }
            }
        }
    }
}
