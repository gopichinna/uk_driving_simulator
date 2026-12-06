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

        private void DrawFirstRun(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 1f));
            float x = W * 0.12f, w = W * 0.76f, y = H * 0.14f;
            string title, body, button;
            switch (_firstRunStep)
            {
                case 0:
                    title = Ui.Get("onboarding.welcome.title", "Welcome to L to Local");
                    body = Ui.Get("onboarding.welcome.body", "Learn UK road rules by driving short lessons with instant feedback.");
                    button = Ui.Get("onboarding.welcome.btn_next", "Get started");
                    break;
                case 1:
                    title = Ui.Get("onboarding.age.title", "Age check");
                    body = _under18 ? Ui.Get("onboarding.age.under_18_notice", "You must be 18 or older to use this app.") : Ui.Get("onboarding.age.body", "This app is for learners aged 18 and over.");
                    button = Ui.Get("onboarding.age.btn_confirm", "I am 18 or older");
                    break;
                case 2: case 3: case 4: case 5:   // the four "How to drive" cards (docs/specs/drive-tutorial.md)
                {
                    int card = _firstRunStep - 1;
                    title = Ui.Get($"tutorial.card.{card}.title", new[] { "", "Steer with < and >", "Gas and brake", "Indicators", "Swipe to look" }[card]);
                    body = Ui.Get($"tutorial.card.{card}.body", new[] { "", "Hold < or > on the left to steer. Lane assist helps keep you centred.", "Press the right pedal to go and the left pedal to slow or stop.", "Tap the left or right indicator before turning or changing lanes.", "Swipe the screen to look left or right at junctions and blind spots." }[card]);
                    button = _firstRunStep < 5 ? Ui.Get("tutorial.btn_next", "Next") : Ui.Get("tutorial.btn_start", "Start driving");
                    PlayTutorialVoice(card);
                    break;
                }
                default:
                    title = Ui.Get("offer.free.title", "Try 3 lessons free");
                    body = Ui.Get("offer.free.body", "Drive the first three Great Britain lessons free, with no account needed.");
                    button = Ui.Get("offer.free.btn_start", "Start free lessons");
                    break;
            }
            GUI.Label(new Rect(x, y, w, H * 0.1f), title, _bigStyle);
            y += H * 0.13f;
            float bh = _textStyle.CalcHeight(new GUIContent(body), w);
            GUI.Label(new Rect(x, y, w, bh), body, _textStyle);

            float bw = W * 0.34f, bth = H * 0.1f, by = H * 0.7f;
            if (_firstRunStep == 1 && _under18)
            {
                if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bth), Ui.Get("firstrun.close_the_app", "Close the app"), _buttonStyle)) Application.Quit();
                if (GUI.Button(new Rect(W * 0.5f - bw / 2, by + bth * 1.2f, bw, bth * 0.8f), Ui.Get("nav.back", "Back"), _buttonStyle)) _under18 = false;
            }
            else
            {
                if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bth), button, _buttonStyle))
                {
                    if (_firstRunStep < 6) _firstRunStep++;
                    else
                    {
                        PlayerPrefs.SetInt(FirstRunKey, 1);
                        PlayerPrefs.Save();
                        OpenLessonMenu();
                    }
                }
                if (_firstRunStep == 1 && GUI.Button(new Rect(W * 0.5f - bw / 2, by + bth * 1.2f, bw, bth * 0.8f), Ui.Get("firstrun.i_am_under_18", "I am under 18"), _buttonStyle)) _under18 = true;
            }
            GUI.Label(new Rect(x, H - H * 0.07f, w, H * 0.05f), Ui.Get("firstrun.map_data_openstreetmap_contribut", "Map data © OpenStreetMap contributors"), _smallStyle);
        }
    }
}
