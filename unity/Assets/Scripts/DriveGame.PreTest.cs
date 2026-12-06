using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The start of the mock driving test, as in the real one: the examiner welcomes you, reminds you of the eyesight check (not possible in a game), and asks one "tell me"
    /// vehicle safety question. Say your answer out loud, tap to see the model answer, and say whether you knew it: a wrong answer is one driving fault, as in the real test.
    /// </summary>
    public sealed partial class DriveGame
    {
        private int _preStep;
        private VehicleSafetyQuestion _preQuestion;
        private bool _preKnew = true;
        private VehicleSafetyQuestions _vsq;

        private VehicleSafetyQuestions SafetyQuestions => _vsq ??= Load("Content/show_me_tell_me", VehicleSafetyQuestions.FromJson, VehicleSafetyQuestions.Empty);

        private static bool HazardPlayPending() => HazardSession.Pending != null;

        private void OpenPreTest()
        {
            _preStep = 0;
            _preKnew = true;
            _showMe = null; _showMeDone = false; _dashOpen = false;   // a fresh test: the examiner will ask for one control
            _preQuestion = SafetyQuestions.Pick(true, (int)(System.DateTime.Now.Ticks & 0x7fffffff));
            _mockSay.RemoveAll(s => s.key == "examiner.welcome");
            SetMode(Mode.PreTest);
            PlayVoiceKey("examiner.welcome");
        }

        private void DrawPreTest(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 1f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.08f;
            string title, body, button;
            if (_preStep == 0 || _preQuestion == null)
            {
                title = "Your mock driving test";
                body = "Welcome. Take a breath and drive as you normally would. In the real test you start by reading a number plate from 20 metres: that is not possible in a game, so we go straight on. The examiner will give you directions, and you will follow a route on your own. Next, one question about the car.";
                button = _preQuestion == null ? "Start the test" : "Ask me the question";
            }
            else if (_preStep == 1)
            {
                title = "Tell me";
                body = _preQuestion.Question + "\n\nSay your answer out loud, then tap to see the answer.";
                button = "Show the answer";
            }
            else
            {
                title = "The answer";
                body = _preQuestion.Explanation + (_preQuestion.HowToShow.Length > 0 ? "\n\n" + _preQuestion.HowToShow : "");
                button = "I knew it";
            }
            GUI.Label(new Rect(x, y, w, H * 0.1f), title, _bigStyle);
            y += H * 0.12f;
            // The picture for the answer (where to look or what to touch), when there is one.
            Texture2D pic = _preStep == 2 && _preQuestion != null && _preQuestion.Image.Length > 0 ? Resources.Load<Texture2D>("Content/smtm/" + System.IO.Path.GetFileNameWithoutExtension(_preQuestion.Image)) : null;
            float textW = pic != null ? w * 0.58f : w;
            float bh = _textStyle.CalcHeight(new GUIContent(body), textW);
            GUI.Label(new Rect(x, y, textW, bh), body, _textStyle);
            if (pic != null) GUI.DrawTexture(new Rect(x + w * 0.62f, y, w * 0.38f, w * 0.38f), pic, ScaleMode.ScaleToFit);

            float bw = W * 0.3f, bth = H * 0.1f, by = H * 0.8f;
            if (_preStep == 2)
            {
                if (GUI.Button(new Rect(W * 0.5f - bw * 1.1f, by, bw, bth), "I knew it", _buttonStyle)) { _preKnew = true; FinishPreTest(); }
                if (GUI.Button(new Rect(W * 0.5f + bw * 0.1f, by, bw, bth), "Not yet", _buttonStyle)) { _preKnew = false; FinishPreTest(); }
            }
            else if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bth), button, _buttonStyle))
            {
                if (_preQuestion == null) FinishPreTest(); else _preStep++;
            }
        }

        private void FinishPreTest()
        {
            SetMode(Mode.Driving);
            if (!_preKnew && _preQuestion != null)
                _driveEvents.Add(new RuleEvent("GB.TEST.SHOW_ME_TELL_ME", RuleOutcome.Violation, Severity.Driving, 0,
                    $"You could not answer the vehicle safety question: {_preQuestion.Question} {_preQuestion.Explanation}", "Practical test: show me, tell me"));
        }
    }
}
