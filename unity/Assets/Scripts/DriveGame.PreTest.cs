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
            KitBackground(W, H);
            string title, body, button;
            if (_preStep == 0 || _preQuestion == null)
            {
                title = "Your Mock Driving Test";
                body = "Welcome. Take a breath and drive as you normally would. In the real test you start by reading a number plate from 20 metres: that is not possible in a game, so we go straight on. The examiner will give you directions, and you will follow a route on your own. Next, one question about the car.";
                button = _preQuestion == null ? "Start mock test" : "Ask me the question";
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
            bool intro = _preStep == 0 || _preQuestion == null;
            if (KitTopBar(W, H, title, _preStep == 0 ? "clipboard" : "wheel", out _)) { LessonSession.End(); _nav = null; OpenCategory("drive"); }
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.16f, bhh = H * 0.1f;
            if (intro)
            {
                var card = new Rect(x, y, w * 0.6f, H * 0.5f);
                KitCard(card, H);
                GUI.Label(new Rect(card.x + 24, card.y + 12, card.width - 48, H * 0.07f), "About this test", KitText(H, 0.04f, Color.white, true));
                GUI.Label(new Rect(card.x + 24, card.y + H * 0.09f, card.width - 48, card.height - H * 0.1f), body, KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.UpperLeft, true));
                var art = new Rect(x + w * 0.63f, y, w * 0.37f, H * 0.5f);
                KitTint(art, new Color(0.25f, 0.5f, 0.95f), new Color(0.1f, 0.25f, 0.6f), H);
                float plate = H * 0.17f; var pc = new Vector2(art.center.x, art.y + art.height * 0.3f);
                Matrix4x4 m = GUI.matrix; GUIUtility.RotateAroundPivot(-8f, pc);
                var pr = new Rect(pc.x - plate / 2f, pc.y - plate / 2f, plate, plate);
                Pic(pr, UiArt.Tile((int)plate, (int)plate, Color.white, new Color(0.92f, 0.94f, 0.98f), plate * 0.08f));
                GUI.Label(pr, "L", new GUIStyle(_bigStyle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(plate * 0.8f), normal = { textColor = new Color(0.85f, 0.1f, 0.1f) } });
                GUI.matrix = m;
                float car = art.height * 0.4f;
                Pic(new Rect(art.center.x - car * 0.55f, art.yMax - car - art.height * 0.06f, car * 1.1f, car), UiArt.Illustration("car", 160));
                string[] facts = { "Real test style", "Fixed route", "About 35 min", "Car questions" };
                string[] icons = { "clipboard", "triangle", "clock", "wheel" };
                float cw = (w - 3 * w * 0.012f) / 4f;
                for (int i = 0; i < 4; i++) KitChip(new Rect(x + i * (cw + w * 0.012f), H * 0.7f, cw, H * 0.075f), facts[i], false, H, icons[i]);
                if (KitButton(new Rect(W * 0.5f - W * 0.2f, H * 0.82f, W * 0.4f, H * 0.11f), button, H, true, "play")) { if (_preQuestion == null) FinishPreTest(); else _preStep++; }
                return;
            }
            Texture2D pic = _preStep == 2 && _preQuestion != null && _preQuestion.Image.Length > 0 ? Resources.Load<Texture2D>("Content/smtm/" + System.IO.Path.GetFileNameWithoutExtension(_preQuestion.Image)) : null;
            var qc = new Rect(x, y, pic != null ? w * 0.6f : w, H * 0.56f);
            KitCard(qc, H);
            GUI.Label(new Rect(qc.x + 28, qc.y + 16, qc.width - 56, qc.height - 32), body, KitText(H, 0.036f, Color.white, false, TextAnchor.UpperLeft, true));
            if (pic != null)
            {
                var pr = new Rect(x + w * 0.63f, y, w * 0.37f, H * 0.56f);
                KitCard(pr, H);
                GUI.DrawTexture(new Rect(pr.x + 12, pr.y + 12, pr.width - 24, pr.height - 24), pic, ScaleMode.ScaleToFit);
            }
            float bw = W * 0.3f, by = H * 0.82f;
            if (_preStep == 2)
            {
                if (KitButton(new Rect(W * 0.5f - bw - W * 0.01f, by, bw, bhh), "I knew it", H, true, "check")) { _preKnew = true; FinishPreTest(); }
                if (KitButton(new Rect(W * 0.5f + W * 0.01f, by, bw, bhh), "Not yet", H, false)) { _preKnew = false; FinishPreTest(); }
            }
            else if (KitButton(new Rect(W * 0.5f - bw / 2, by, bw, bhh), button, H, true, "play")) _preStep++;
        }

        private void FinishPreTest()
        {
            SetMode(Mode.Driving);
            if (_preKnew && _preQuestion != null) { Counters.Bump("smtm_correct"); CheckAchievements(); }   // "Show me, tell me" achievement
            if (!_preKnew && _preQuestion != null)
                _driveEvents.Add(new RuleEvent("GB.TEST.SHOW_ME_TELL_ME", RuleOutcome.Violation, Severity.Driving, 0,
                    $"You could not answer the vehicle safety question: {_preQuestion.Question} {_preQuestion.Explanation}", "Practical test: show me, tell me"));
        }
    }
}
