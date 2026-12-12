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

        private float _wipeUntil, _demistFrom = -99f;
        private Light _headlight;
        private AudioClip _hornClip;

        private AudioClip HornClip()
        {
            if (_hornClip != null) return _hornClip;
            const int rate = 22050; int n = (int)(rate * 0.45f);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate, env = Mathf.Min(1f, t / 0.02f) * Mathf.Min(1f, (0.45f - t) / 0.06f);   // quick attack, short release
                data[i] = 0.35f * env * (Mathf.Sin(2f * Mathf.PI * 420f * t) + 0.8f * Mathf.Sin(2f * Mathf.PI * 523f * t) + 0.2f * Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 420f * t)));   // two notes, a little buzz
            }
            _hornClip = AudioClip.Create("horn", n, 1, rate, false);
            _hornClip.SetData(data, 0);
            return _hornClip;
        }

        /// <summary>The effect of a control in the game: a horn sound, a wiper sweep, a headlight beam. (Hazards flash the indicators in the main update.)</summary>
        private void DashEffects(DashControl c)
        {
            if (c == DashControl.Horn && SoundOn && _sfx != null) _sfx.PlayOneShot(HornClip(), 0.8f);
            if (c == DashControl.WashWipe) _wipeUntil = Time.time + 3f;
            if (c == DashControl.FrontDemister && _dash.IsOn(c)) _demistFrom = Time.time;   // the windscreen mists up, then the fan clears it
        }

        /// <summary>Front demister: a pale mist over the windscreen that clears from the top over four seconds.</summary>
        private void DrawDemistClearing(float W, float H)
        {
            float t = Time.time - _demistFrom;
            if (t < 0f || t > 4f) return;
            float a = 0.38f * (1f - t / 4f), clearedTo = H * 0.8f * Mathf.Clamp01(t / 4f);
            var old = GUI.color; GUI.color = new Color(0.9f, 0.94f, 0.97f, a);
            GUI.DrawTexture(new Rect(0, clearedTo, W, H * 0.8f - clearedTo), Texture2D.whiteTexture);
            GUI.color = old;
        }

        /// <summary>The warning lamps a real dashboard shows while a control is on: green dipped, blue main beam, amber demisters and rear fog, flashing green hazards.</summary>
        private void DrawDashLamps(float x, float y, float size)
        {
            var lamps = new (DashControl c, Color colour)[]
            {
                (DashControl.DippedHeadlights, new Color(0.3f, 0.9f, 0.4f)), (DashControl.MainBeam, new Color(0.35f, 0.6f, 1f)),
                (DashControl.FrontDemister, new Color(1f, 0.7f, 0.15f)), (DashControl.RearDemister, new Color(1f, 0.7f, 0.15f)),
                (DashControl.RearFog, new Color(1f, 0.6f, 0.1f)), (DashControl.HazardLights, new Color(0.3f, 0.9f, 0.4f)),
            };
            var old = GUI.color;
            foreach (var (c, colour) in lamps)
            {
                if (!_dash.IsOn(c)) continue;
                if (c == DashControl.HazardLights && Mathf.Repeat(Time.time, 0.8f) > 0.4f) { x += size * 1.15f; continue; }   // flashes with the indicators
                var r = new Rect(x, y, size, size);
                Fill(r, new Color(0.04f, 0.05f, 0.06f, 0.8f));
                var icon = DashIcon(c);
                GUI.color = colour;
                if (icon != null) GUI.DrawTexture(new Rect(r.x + size * 0.12f, r.y + size * 0.12f, size * 0.76f, size * 0.76f), icon, ScaleMode.ScaleToFit);
                else GUI.DrawTexture(new Rect(r.x + size * 0.3f, r.y + size * 0.3f, size * 0.4f, size * 0.4f), Texture2D.whiteTexture);
                x += size * 1.15f;
            }
            GUI.color = old;
        }

        private void UpdateHeadlight()
        {
            if (car == null) return;
            if (_headlight == null)
            {
                var go = new GameObject("Headlight");
                go.transform.SetParent(car, false);
                go.transform.localPosition = new Vector3(0f, 0.8f, 1.6f);
                go.transform.localRotation = Quaternion.Euler(4f, 0f, 0f);
                _headlight = go.AddComponent<Light>();
                _headlight.type = LightType.Spot; _headlight.spotAngle = 60f; _headlight.color = new Color(1f, 0.96f, 0.85f); _headlight.shadows = LightShadows.None;
            }
            bool main = _dash.IsOn(DashControl.MainBeam), dipped = _dash.IsOn(DashControl.DippedHeadlights);
            _headlight.enabled = main || dipped;
            _headlight.range = main ? 70f : 38f; _headlight.intensity = main ? 5f : 3f;
        }

        /// <summary>Windscreen wipers sweeping while a wash/wipe lasts, with a light spray of water at the start.</summary>
        private void DrawWipers(float W, float H)
        {
            float left = _wipeUntil - Time.time;
            if (left <= 0) return;
            float t = 3f - left;
            if (t < 0.9f) { var old = GUI.color; GUI.color = new Color(0.85f, 0.93f, 1f, 0.16f * (1f - t / 0.9f)); GUI.DrawTexture(new Rect(0, 0, W, H * 0.8f), Texture2D.whiteTexture); GUI.color = old; }
            float angle = -75f + 150f * Mathf.Abs(Mathf.Sin(t * Mathf.PI));   // three sweeps in three seconds
            var pivot = new Vector2(W * 0.5f, H * 0.82f);
            var oldMatrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, pivot);
            var oldc = GUI.color; GUI.color = new Color(0.05f, 0.05f, 0.06f, 0.9f);
            GUI.DrawTexture(new Rect(pivot.x - 5, pivot.y - H * 0.5f, 10, H * 0.5f), Texture2D.whiteTexture);
            GUI.color = oldc;
            GUI.matrix = oldMatrix;
        }

        /// <summary>For the automatic smoke test: operate every control once, so the wipers, headlight, horn and hazard lights all run.</summary>
        public void PressAllDashControlsForTest() { foreach (var c in DashControls.All) PressDash(c); }

        private void PressDash(DashControl c)
        {
            _dash.Press(c);
            if (c == DashControl.Horn && !FunMode) { var hornEvents = new List<RuleEvent>(); _horseRule.OnHorn(new DriverFrame(_clock.SimTime, _curr, _indicator), _roadUsers, hornEvents); foreach (var e in hornEvents) { feedback?.Push(e); _driveEvents.Add(e); ShowFaultSubtitle(e); } }   // rule 215: no horn near horses
            DashEffects(c);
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
            if (ok) { Counters.Bump("smtm_correct"); CheckAchievements(); }   // "Show me, tell me" achievement
            if (!ok)
                _driveEvents.Add(new RuleEvent("GB.TEST.SHOW_ME_TELL_ME", RuleOutcome.Violation, Severity.Driving, _clock.SimTime,
                    $"You did not show the examiner the {DashControls.Label(_showMe.Wanted).ToLowerInvariant()} control in time: {_showMe.Question}", "Practical test: show me, tell me"));
            _showMe = null;
        }

        /// <summary>The dashboard row under the rear mirror: one glass button per control, always in view (lit while on), and the examiner's prompt in the mock test.</summary>
        private float _lightsDownAt;

        private void DrawDashPanel(float W, float H)
        {
            UpdateHeadlight();
            DrawWipers(W, H);
            DrawDemistClearing(W, H);
            HudStyles(H);
            // One row of seven square buttons under the steering buttons (bottom left; bottom right for left-handed play).
            // The two beams and the rear fog share the lights button: tap = off, dipped, main beam; hold = rear fog.
            var row = new[] { DashControl.WashWipe, DashControl.FrontDemister, DashControl.RearDemister, DashControl.DippedHeadlights, DashControl.HazardLights, DashControl.Horn, DashControl.Handbrake };
            int n = row.Length;
            float side = W * 0.035f, gap = W * 0.004f, rowW = n * side + (n - 1) * gap;
            bool wantExtra = _showMe != null && _showMe.Active && (_showMe.Wanted == DashControl.MainBeam || _showMe.Wanted == DashControl.RearFog || _showMe.Wanted == DashControl.DippedHeadlights);
            float x0 = TouchControls.LeftHanded ? W - W * 0.025f - rowW : W * 0.025f, y0 = H * 0.885f;
            for (int i = 0; i < n + (wantExtra ? 1 : 0); i++)
            {
                bool extra = i == n;
                var c = extra ? _showMe.Wanted : row[i];
                bool isLights = !extra && c == DashControl.DippedHeadlights;
                var r = extra ? new Rect(x0 + (TouchControls.LeftHanded ? -(side + gap) : n * (side + gap)), y0 - side - gap * 2f, side, side) : new Rect(x0 + i * (side + gap), y0, side, side);
                bool lit = isLights ? (_dash.IsOn(DashControl.DippedHeadlights) || _dash.IsOn(DashControl.MainBeam)) : _dash.IsOn(c);
                bool hazard = c == DashControl.HazardLights;
                var top = lit ? (hazard ? new Color(0.55f, 0.1f, 0.12f, 0.95f) : new Color(0.08f, 0.36f, 0.62f, 0.95f)) : new Color(0.04f, 0.09f, 0.16f, 0.92f);
                var edge = lit ? (hazard ? new Color(1f, 0.45f, 0.45f) : new Color(0.45f, 0.85f, 1f)) : new Color(0.2f, 0.5f, 0.82f, 0.9f);
                if (extra) edge = Color.Lerp(new Color(1f, 0.8f, 0.2f), new Color(1f, 1f, 0.6f), Mathf.PingPong(Time.time * 2f, 1f));
                GUI.DrawTexture(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), side * 0.17f, top, top * 0.75f, edge, lit || extra ? 2.2f : 1.6f));
                var shown = isLights && _dash.IsOn(DashControl.MainBeam) ? DashControl.MainBeam : c;
                var icon = DashIcon(shown);
                if (icon != null)
                {
                    float s2 = side * 0.62f;
                    GUI.color = lit ? (hazard ? new Color(1f, 0.75f, 0.75f) : new Color(0.8f, 0.95f, 1f)) : (hazard ? new Color(1f, 0.4f, 0.4f) : Color.white);
                    GUI.DrawTexture(new Rect(r.center.x - s2 / 2f, r.center.y - s2 / 2f, s2, s2), icon, ScaleMode.ScaleToFit);
                    GUI.color = Color.white;
                }
                if (isLights && _dash.IsOn(DashControl.RearFog)) GUI.DrawTexture(new Rect(r.xMax - side * 0.3f, r.y + side * 0.06f, side * 0.22f, side * 0.22f), UiArt.Disc((int)(side * 0.22f), new Color(1f, 0.65f, 0.1f)));   // an amber light: rear fog is on
                if (isLights)
                {
                    var ev = Event.current;
                    if (ev.type == EventType.MouseDown && r.Contains(ev.mousePosition)) { _lightsDownAt = Time.unscaledTime; ev.Use(); }
                    else if (ev.type == EventType.MouseUp && _lightsDownAt > 0f && r.Contains(ev.mousePosition))
                    {
                        bool longPress = Time.unscaledTime - _lightsDownAt > 0.5f; _lightsDownAt = 0f; ev.Use();
                        if (longPress) PressDash(DashControl.RearFog);
                        else if (_dash.IsOn(DashControl.MainBeam) || _dash.IsOn(DashControl.DippedHeadlights)) PressDash(DashControl.MainBeam);   // dipped to main beam to off
                        else PressDash(DashControl.DippedHeadlights);
                    }
                    else if (ev.type == EventType.MouseUp) _lightsDownAt = 0f;
                }
                else if (GUI.Button(r, GUIContent.none, GUIStyle.none)) PressDash(c);
            }
            _dashRowRect = new Rect(x0 - gap, y0 - (wantExtra ? side + gap * 3f : gap), rowW + 2 * gap + (wantExtra ? side + gap : 0f), side + 2 * gap + (wantExtra ? side + gap * 3f : 0f));
            TouchControls.HudRowRect = _dashRowRect;   // a tap here is not the start of a look swipe

            float py = H * 0.30f;   // the examiner's prompt sits under the mirrors, clear of the buttons
            if (_showMe != null && _showMe.Active)
            {
                var box = new Rect(W * 0.2f, py, W * 0.6f, H * 0.11f);
                GUI.Box(box, $"Examiner: {_showMe.Question}\nUse the dashboard buttons. {Mathf.CeilToInt((float)_showMe.TimeLeft(_clock.SimTime))} s", _smallBoxStyle());
            }
            else if (Time.time < _showMeResultUntil)
                GUI.Box(new Rect(W * 0.25f, py, W * 0.5f, H * 0.08f), _showMeResultText, _smallBoxStyle());
        }
    }
}
