using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The car controls panel (docs/specs/car-controls-panel.md): a "Controls" chip beside the top button bar opens nine dashboard controls. In the mock driving test the examiner asks for one
    /// ("show me how you switch on the rear demister"); the learner has a few seconds to operate it. Missing it is one driving fault, as in the real test.
    /// </summary>
    public sealed partial class DriveGame
    {
        private readonly DashPanel _dash = new DashPanel();
        private bool _dashOpen;
        private ShowMeCheck _showMe;
        private bool _showMeDone;
        private float _showMeResultUntil;
        private string _showMeResultText = "";
        private readonly Dictionary<DashControl, Texture2D> _dashIcons = new Dictionary<DashControl, Texture2D>();

        private Texture2D DashIcon(DashControl c)
        {
            if (!_dashIcons.TryGetValue(c, out var t)) _dashIcons[c] = t = Resources.Load<Texture2D>("Content/icons_car/" + DashControls.IconName(c));
            return t;
        }

        private void PressDash(DashControl c)
        {
            _dash.Press(c);
            _showMe?.Press(c, _clock.SimTime);
        }

        /// <summary>Each simulation step during a mock test: ask for a control once, on a calm straight stretch, and judge the answer.</summary>
        private void ShowMeStep()
        {
            if (_showMe != null)
            {
                _showMe.Update(_clock.SimTime);
                if (!_showMe.Active) FinishShowMe();
                return;
            }
            if (_showMeDone || _clock.SimTime - _mockStart < 75 || _curr.SpeedMps < 3 || System.Math.Abs(_curr.SteerAngleRad) > 0.05 || _stopBannerUntil > Time.time) return;
            var options = SafetyQuestions.Questions.Where(q => q.IsShowMe && DashControls.ForShowMeQuestion(q.Id).HasValue).ToList();
            if (options.Count == 0) { _showMeDone = true; return; }
            var q = options[new System.Random((int)(System.DateTime.Now.Ticks & 0x7fffffff)).Next(options.Count)];
            _showMe = new ShowMeCheck(DashControls.ForShowMeQuestion(q.Id).Value, q.Question, _clock.SimTime);
            _showMeDone = true;
            _dashOpen = false;
        }

        private void FinishShowMe()
        {
            bool ok = _showMe.Outcome == ShowMeCheck.Result.Passed;
            _showMeResultText = ok ? "Good. That is the right control." : $"Not in time: that was the {DashControls.Label(_showMe.Wanted).ToLowerInvariant()} control.";
            _showMeResultUntil = Time.time + 4f;
            if (!ok)
                _driveEvents.Add(new RuleEvent("GB.TEST.SHOW_ME_TELL_ME", RuleOutcome.Violation, Severity.Driving, _clock.SimTime,
                    $"You did not show the examiner the {DashControls.Label(_showMe.Wanted).ToLowerInvariant()} control in time: {_showMe.Question}", "Practical test: show me, tell me"));
            _showMe = null;
        }

        /// <summary>The Controls chip, the nine-control panel and the examiner's prompt. Drawn next to the top button bar; <paramref name="lastSlot"/> is the rightmost bar button.</summary>
        private void DrawDashPanel(float W, float H, Rect lastSlot, float by, float bh)
        {
            var chip = new Rect(lastSlot.xMax + W * 0.01f, by, W * 0.078f, bh);
            GUI.color = _dashOpen ? new Color(0.5f, 0.85f, 1f) : Color.white;
            if (GUI.Button(chip, "Controls", _buttonStyle)) _dashOpen = !_dashOpen;
            GUI.color = Color.white;

            if (_dashOpen)
            {
                float cell = W * 0.085f, ch = H * 0.12f, gap = 6f;
                float startX = W * 0.5f - (5 * cell + 4 * gap) / 2f, y0 = by + bh + H * 0.02f;
                var panelBox = new Rect(startX - 8, y0 - 8, 5 * cell + 4 * gap + 16, 2 * ch + gap + 16);
                Fill(panelBox, new Color(0.05f, 0.06f, 0.08f, 0.85f));
                for (int i = 0; i < DashControls.All.Length; i++)
                {
                    var c = DashControls.All[i];
                    var r = new Rect(startX + (i % 5) * (cell + gap), y0 + (i / 5) * (ch + gap), cell, ch);
                    bool lit = _dash.IsOn(c);
                    GUI.color = lit ? new Color(0.5f, 1f, 0.6f) : Color.white;
                    if (GUI.Button(r, GUIContent.none, _rowStyle)) PressDash(c);
                    var icon = DashIcon(c);
                    if (icon != null) GUI.DrawTexture(new Rect(r.x + cell * 0.2f, r.y + 4, cell * 0.6f, ch * 0.55f), icon, ScaleMode.ScaleToFit);
                    var lab = new GUIStyle(_smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.022f), fontStyle = FontStyle.Normal };
                    GUI.Label(new Rect(r.x, r.y + ch * 0.6f, cell, ch * 0.4f), DashControls.Label(c), lab);
                    GUI.color = Color.white;
                }
                // A tap on the panel is not the start of a look swipe.
                TouchControls.HudBarRect = Rect.MinMaxRect(Mathf.Min(TouchControls.HudBarRect.xMin, panelBox.xMin), TouchControls.HudBarRect.yMin, Mathf.Max(TouchControls.HudBarRect.xMax, chip.xMax, panelBox.xMax), panelBox.yMax);
            }
            else TouchControls.HudBarRect = Rect.MinMaxRect(TouchControls.HudBarRect.xMin, TouchControls.HudBarRect.yMin, Mathf.Max(TouchControls.HudBarRect.xMax, chip.xMax), TouchControls.HudBarRect.yMax);

            if (_showMe != null && _showMe.Active)
            {
                var box = new Rect(W * 0.2f, H * 0.06f, W * 0.6f, H * 0.11f);
                GUI.Box(box, $"Examiner: {_showMe.Question}\nOpen Controls. {Mathf.CeilToInt((float)_showMe.TimeLeft(_clock.SimTime))} s", _smallBoxStyle());
            }
            else if (Time.time < _showMeResultUntil)
                GUI.Box(new Rect(W * 0.25f, H * 0.06f, W * 0.5f, H * 0.08f), _showMeResultText, _smallBoxStyle());
        }
    }
}
