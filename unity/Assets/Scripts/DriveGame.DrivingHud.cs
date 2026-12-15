using System.Collections.Generic;
using LToLocal.Sim;
using UnityEngine;
using UnityEngine.SceneManagement;
using LToLocal.Rules;

namespace LToLocal.Game
{
    /// <summary>
    /// The look of the driving screen: a top bar (home, name, what you are doing, help, settings, menu), the dashboard row under the rear mirror, glass panels for the speed and the
    /// indicators. Styles are made once, because new ones every frame make garbage that shows as a stutter on a phone.
    /// </summary>
    public sealed partial class DriveGame
    {
        private GUIStyle _hudTitle, _hudPill, _hudSpeed, _hudSign, _hudMenuItem;
        private static readonly Color HudEdge = new Color(0.6f, 0.78f, 1f, 0.55f);
        private static readonly Color HudTop = new Color(0.07f, 0.14f, 0.3f, 0.82f), HudBottom = new Color(0.04f, 0.09f, 0.21f, 0.86f);
        private Rect _dashRowRect;

        private static void HudGlassPic(Rect r, float radiusFrac = 0.28f, bool lit = false, Color? tint = null)
        {
            var top = lit ? new Color(0.12f, 0.35f, 0.62f, 0.92f) : (tint ?? HudTop);
            var bottom = lit ? new Color(0.07f, 0.22f, 0.45f, 0.92f) : (tint.HasValue ? tint.Value * 0.8f : HudBottom);
            GUI.DrawTexture(r, UiArt.Glass((int)(r.width / 2f), (int)(r.height / 2f), Mathf.Min(r.width, r.height) * radiusFrac / 2f, top, bottom, lit ? new Color(0.45f, 0.8f, 1f, 0.95f) : HudEdge, lit ? 2f : 1.5f));
        }

        private void HudStyles(float H)
        {
            _hudTitle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            _hudPill ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            _hudSpeed ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _hudSign ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _hudMenuItem ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            _hudPill.wordWrap = false; _hudTitle.wordWrap = false;
            _hudTitle.fontSize = Mathf.RoundToInt(H * 0.04f); _hudTitle.normal.textColor = Color.white;
            _hudPill.fontSize = Mathf.RoundToInt(H * 0.034f); _hudPill.normal.textColor = Color.white;
            _hudSpeed.fontSize = Mathf.RoundToInt(H * 0.07f); _hudSpeed.normal.textColor = Color.white;
            _hudMenuItem.fontSize = Mathf.RoundToInt(H * 0.034f); _hudMenuItem.normal.textColor = Color.white;
        }

        /// <summary>A short, plain map name for the top bar: no speed limits or "(beta)" in brackets, and a shorter name for the long ones.</summary>
        private static string ShortCourseName(string full)
        {
            string n = full ?? "";
            int i = n.IndexOf('(');
            if (i > 0) n = n.Substring(0, i);
            n = n.Trim();
            if (n.StartsWith("Wolverhampton")) return "Wolverhampton";
            if (n.StartsWith("Town centre")) return "Town centre";
            if (n.Length > 26) n = n.Substring(0, 25).TrimEnd() + "…";
            return n;
        }

        private string DrivingModeName()
        {
            if (LessonSession.Lesson != null) return LessonSession.Lesson.Title;
            if (LessonSession.MockTest) return "Mock driving test";
            if (_signDrive != null && _signNav != null) return "Sign drive";
            return "Free drive";
        }

        private bool HudButton(Rect r, string icon, bool lit = false)
        {
            HudGlassPic(r, 0.3f, lit);
            float s = Mathf.Min(r.width, r.height) * 0.56f;
            KitIcon(new Rect(r.center.x - s / 2f, r.center.y - s / 2f, s, s), icon, Color.white);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>The bar across the top: home, the name, what you are driving, help, settings and the menu of extras (view, reset, course, finish).</summary>
        private void DrawDrivingTopBar(float W, float H)
        {
            HudStyles(H);
            float bh = H * HudLayout.TopBar, b = bh * 0.78f, y = (bh - b) / 2f, gap = W * 0.008f;
            Fill(new Rect(0, 0, W, bh), new Color(0.04f, 0.09f, 0.22f, 0.88f));
            Fill(new Rect(0, bh - 2f, W, 2f), new Color(0.3f, 0.6f, 1f, 0.45f));
            if (HudButton(new Rect(W * 0.015f, y, b * 1.2f, b), "home")) OpenHome();
            GUI.Label(new Rect(W * 0.015f + b * 1.2f + gap * 1.5f, 0, W * 0.2f, bh), "L to Local", _hudTitle);

            float x = W - W * 0.015f - b;
            if (HudButton(new Rect(x, y, b, b), "gear")) OpenSettings();
            x -= b + gap;
            // "?" opens How to Play and comes straight back.
            var q = new Rect(x, y, b, b);
            HudGlassPic(q, 0.3f);
            GUI.Label(q, "?", new GUIStyle(_hudTitle) { alignment = TextAnchor.MiddleCenter });
            if (GUI.Button(q, GUIContent.none, GUIStyle.none)) { _helpPage = 0; _helpFromDrive = true; SetMode(Mode.Help); }
            x -= b + gap;
            // The menu of extras: three bars.
            var m = new Rect(x, y, b, b);
            HudGlassPic(m, 0.3f, _menuOpen);
            for (int i = 0; i < 3; i++) Fill(new Rect(m.x + b * 0.26f, m.y + b * (0.3f + i * 0.17f), b * 0.48f, b * 0.07f), Color.white);
            if (GUI.Button(m, GUIContent.none, GUIStyle.none)) { _menuOpen = !_menuOpen; }
            // Where you are: the short name of the map, with a pin.
            string place = ShortCourseName(_course.DisplayName);
            bool canPick = !LessonSession.Active && _signNav == null;
            float lw = Mathf.Min(W * 0.27f, _hudPill.CalcSize(new GUIContent(place)).x + b * (canPick ? 2.3f : 1.7f));
            var loc = new Rect(m.x - gap * 2.5f - lw, y, lw, b);
            HudGlassPic(loc, 0.5f, true);
            KitIcon(new Rect(loc.x + b * 0.32f, loc.y + b * 0.2f, b * 0.6f, b * 0.6f), "pin", Color.white);
            GUI.Label(new Rect(loc.x + b * 1.05f, loc.y, loc.width - b * 1.15f, loc.height), place, _hudPill);
            if (canPick)
            {
                KitIcon(new Rect(loc.xMax - b * 0.7f, loc.y + b * 0.3f, b * 0.4f, b * 0.4f), "chevron", new Color(1f, 1f, 1f, 0.8f));
                if (GUI.Button(loc, GUIContent.none, GUIStyle.none)) { _mapPickerOpen = !_mapPickerOpen; _menuOpen = false; }
            }
            else _mapPickerOpen = false;
            _pickerAnchor = loc;

            // The lesson or mode chip: sized from the measured title, in the free space between the home button's name and the map chip.
            // A long title widens the chip, then shrinks the font a step at a time; it is never cut off.
            string name = DrivingModeName();
            float freeL = W * 0.015f + b * 1.2f + gap * 1.5f + _hudTitle.CalcSize(new GUIContent("L to Local")).x + gap * 3f, freeR = loc.x - gap * 2f;
            float avail = Mathf.Max(b * 3f, freeR - freeL);
            var pillStyle = new GUIStyle(_hudPill);
            int baseFont = pillStyle.fontSize;
            float need = pillStyle.CalcSize(new GUIContent(name)).x + b * 1.6f + 2f;
            for (int step = 1; step <= 4 && need > avail; step++)
            {
                pillStyle.fontSize = Mathf.Max(8, Mathf.RoundToInt(baseFont * (1f - 0.075f * step)));
                need = pillStyle.CalcSize(new GUIContent(name)).x + b * 1.6f + 2f;
            }
            float pw = Mathf.Min(need, avail);
            float px = Mathf.Clamp(W * 0.37f, freeL, Mathf.Max(freeL, freeR - pw));
            var pill = new Rect(px, y, pw, b);
            HudGlassPic(pill, 0.5f);
            KitIcon(new Rect(pill.x + b * 0.32f, pill.y + b * 0.22f, b * 0.56f, b * 0.56f), "wheel", Color.white);
            GUI.Label(new Rect(pill.x + b * 1.0f, pill.y, pill.width - b * 1.1f, pill.height), name, pillStyle);
            TouchControls.HudBarRect = new Rect(0, 0, W, bh);

            if (_menuOpen)
            {
                string viewLabel = s_view == View.Chase ? Ui.Get("hud.view_seat", "Seat view") : Ui.Get("hud.view_chase", "Chase view");
                var items = new (string label, string icon, System.Action act)[]
                {
                    (viewLabel, "video", () => s_view = s_view == View.Chase ? View.Cockpit : View.Chase),
                    (Ui.Get("hud.reset", "Reset"), "back", ResetDrive),
                    (Ui.Get("hud.finish_drive", "Finish"), "check", () => { if (!FinishLessonPart()) OpenDebrief(); }),
                };
                float iw = W * 0.2f, ih = H * 0.085f, g = H * 0.01f;
                var panel = new Rect(W - W * 0.015f - iw - H * 0.01f, bh + H * 0.01f, iw + H * 0.02f, items.Length * (ih + g) + g + H * 0.01f);
                HudGlassPic(panel, 0.08f);
                for (int i = 0; i < items.Length; i++)
                {
                    var r = new Rect(panel.x + H * 0.01f, panel.y + g + H * 0.005f + i * (ih + g), iw, ih);
                    HudGlassPic(r, 0.4f);
                    KitIcon(new Rect(r.x + ih * 0.25f, r.y + ih * 0.22f, ih * 0.56f, ih * 0.56f), items[i].icon, Color.white);
                    GUI.Label(new Rect(r.x + ih * 1.0f, r.y, r.width - ih * 1.1f, r.height), items[i].label, _hudMenuItem);
                    if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { _menuOpen = false; items[i].act(); }
                }
                TouchControls.HudRowRect = Rect.MinMaxRect(Mathf.Min(TouchControls.HudRowRect.xMin, panel.xMin), 0, Mathf.Max(TouchControls.HudRowRect.xMax, panel.xMax), Mathf.Max(TouchControls.HudRowRect.yMax, panel.yMax));
            }
        }

        /// <summary>The speed panel at the bottom: the limit sign, a divider and your speed.</summary>
        private void DrawSpeedPanel(float W, float H)
        {
            HudStyles(H);
            double limit = _course.SpeedLimitMph(_curr);
            var p = new Rect(W * 0.5f - H * 0.33f, H * 0.865f, H * 0.66f, H * 0.12f);
            HudGlassPic(p, 0.3f);
            float ds = p.height * 0.72f; var sr = new Rect(p.x + p.height * 0.18f, p.y + (p.height - ds) / 2f, ds, ds);
            bool over = _curr.SpeedMph > limit + 0.5;
            GUI.DrawTexture(sr, UiArt.Disc((int)ds, over ? new Color(1f, 0.35f, 0.35f) : new Color(0.9f, 0.1f, 0.12f)));
            GUI.DrawTexture(new Rect(sr.x + ds * 0.13f, sr.y + ds * 0.13f, ds * 0.74f, ds * 0.74f), UiArt.Disc((int)(ds * 0.74f), Color.white));
            _hudSign.fontSize = Mathf.RoundToInt(ds * 0.4f); _hudSign.normal.textColor = Color.black;
            GUI.Label(sr, limit.ToString("0"), _hudSign);
            Fill(new Rect(sr.xMax + p.height * 0.18f, p.y + p.height * 0.18f, 2f, p.height * 0.64f), new Color(1f, 1f, 1f, 0.3f));
            GUI.Label(new Rect(sr.xMax + p.height * 0.25f, p.y, p.xMax - sr.xMax - p.height * 0.35f, p.height), $"{_curr.SpeedMph:0} mph", _hudSpeed);
        }

        /// <summary>The two indicator buttons above the pedals: dark glass with an arrow, flashing green while on. Taps are read from the raw touches in TouchControls.</summary>
        private void DrawIndicatorButtons()
        {
            bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
            for (int i = 0; i < 2; i++)
            {
                var r = i == 0 ? TouchControls.IndicatorLeftRect : TouchControls.IndicatorRightRect;
                bool on = (i == 0 ? _indicator < 0 : _indicator > 0) && blink;
                var fill = on ? new Color(0.1f, 0.5f, 0.28f, 0.96f) : new Color(0.04f, 0.09f, 0.16f, 0.92f);
                GUI.DrawTexture(r, UiArt.Glass((int)(r.width / 2), (int)(r.height / 2), r.height * 0.18f, fill, fill * 0.8f, on ? new Color(0.5f, 1f, 0.6f) : new Color(0.2f, 0.5f, 0.82f, 0.95f), 1.8f));
                float s = Mathf.Min(r.width, r.height) * 0.62f;
                var a = new Rect(r.center.x - s / 2f, r.center.y - s / 2f, s, s);
                var old = GUI.matrix;
                if (i == 1) GUIUtility.RotateAroundPivot(180f, a.center);
                KitIcon(a, "back", on ? new Color(0.6f, 1f, 0.7f) : Color.white);
                GUI.matrix = old;
            }
        }

        private GUIStyle _cardTitle, _cardPill;

        private static Color FaultColour(RuleEvent e) => e.Outcome == RuleOutcome.GoodPractice ? new Color(0.35f, 0.9f, 0.65f)
            : e.Severity == Severity.Dangerous ? new Color(1f, 0.38f, 0.48f) : e.Severity == Severity.Serious ? new Color(1f, 0.55f, 0.28f) : new Color(1f, 0.78f, 0.25f);

        /// <summary>When a rule is judged: a small card at the top, between the left and middle mirrors, with just the rule name and how serious it was. The explaining sentence is the subtitle. Tap the card for the full explanation.</summary>
        private void DrawFaultCards(float W, float H)
        {
            if (feedback == null || feedback.Active.Count == 0) return;
            HudStyles(H);
            _cardTitle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, wordWrap = true, clipping = TextClipping.Clip };
            _cardPill ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            _cardTitle.fontSize = Mathf.RoundToInt(H * 0.026f); _cardTitle.normal.textColor = Color.white;
            _cardPill.fontSize = Mathf.RoundToInt(H * 0.022f);
            var active = feedback.Active;
            float left = W * HudLayout.SideMargin + W * HudLayout.SideW + W * 0.012f;                       // right edge of the left mirror
            float right = (W - W * HudLayout.RearW) / 2f - W * 0.012f;                          // left edge of the middle mirror
            float w = right - left, h0 = H * 0.08f, gap = H * 0.008f, x = left, y = H * HudLayout.MirrorTop + H * 0.005f, pad = H * 0.014f;
            Rect union = default; RuleEvent dismiss = null; int shown = 0;
            for (int i = active.Count - 1; i >= 0 && shown < 2; i--, shown++)   // newest first, at most two
            {
                var (e, shownAt) = active[i];
                float fade = Mathf.Clamp01((feedback.showSeconds - (Time.time - shownAt)) / 0.4f);
                var accent = FaultColour(e); bool good = e.Outcome == RuleOutcome.GoodPractice;
                string title = Rules.For(e.RuleId)?.Title; if (string.IsNullOrEmpty(title)) title = ReadableRuleId(e.RuleId);
                string sev = good ? "Good" : SeverityWord(e.Severity);
                float ic = h0 * 0.4f;
                float tx = x + pad * 1.6f + ic, tw = x + w - tx - h0 * 0.4f;
                // The card is as tall as its text needs (the rule name can wrap onto two or three lines in a narrow card), never less than the base height.
                _cardTitle.fontSize = Mathf.RoundToInt(H * 0.026f);
                float titleH = FitText(_cardTitle, title, tw, H * 0.14f), sevH = Mathf.Ceil(_cardPill.CalcHeight(new GUIContent(sev), tw));
                float h = Mathf.Max(h0, titleH + sevH + pad * 1.2f);
                var r = new Rect(x, y, w, h);
                GUI.color = new Color(1f, 1f, 1f, fade);
                GUI.DrawTexture(r, UiArt.Glass((int)(w / 2), (int)(h / 2), h * 0.2f, new Color(accent.r * 0.2f + 0.04f, accent.g * 0.15f + 0.05f, accent.b * 0.1f + 0.07f, 0.92f), new Color(accent.r * 0.12f + 0.03f, accent.g * 0.09f + 0.04f, accent.b * 0.06f + 0.06f, 0.92f), accent, 2.5f));
                KitIcon(new Rect(r.x + pad, r.y + (h - ic) / 2f, ic, ic), good ? "check" : "triangle", accent);
                float ty = r.y + (h - titleH - sevH) / 2f;
                GUI.Label(new Rect(tx, ty, tw, titleH), title, _cardTitle);
                _cardPill.normal.textColor = accent;
                GUI.Label(new Rect(tx, ty + titleH, tw, sevH), sev, _cardPill);
                var xr = new Rect(r.xMax - h0 * 0.36f, r.y + h0 * 0.04f, h0 * 0.32f, h0 * 0.32f);
                GUI.Label(xr, "×", new GUIStyle(_cardPill) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.04f), normal = { textColor = new Color(1f, 1f, 1f, 0.9f * fade) } });
                if (GUI.Button(new Rect(xr.x - pad, xr.y - pad * 0.5f, xr.width + pad * 1.5f, xr.height + pad), GUIContent.none, GUIStyle.none)) dismiss = e;
                if (Explainers.For(e.RuleId) != null && GUI.Button(new Rect(r.x, r.y, r.width - h0 * 0.45f, r.height), GUIContent.none, GUIStyle.none))
                { feedback.Dismiss(e); _openRuleId = e.RuleId; _ruleCardReturn = Mode.Driving; SetMode(Mode.RuleCard); }
                GUI.color = Color.white;
                TouchControls.HudRects.Add(r);
                y += h + gap;
            }
            if (dismiss != null) feedback.Dismiss(dismiss);
            // (each card was added to TouchControls.HudRects as it was drawn)
        }

        /// <summary>The sentence that explains a fault, shown as a subtitle with the voice.</summary>
        private void ShowFaultSubtitle(RuleEvent e)
        {
            if (string.IsNullOrEmpty(e.Message)) return;
            _subText = e.Message.Length > 240 ? e.Message.Substring(0, 237) + "…" : e.Message;
            _subUntil = Time.time + 5f;
        }

        private bool _mapPickerOpen;
        private Rect _pickerAnchor;

        private static string MapName(string scene) => scene switch
        {
            "Town" => "Town centre", "Coventry" => "Coventry", "DualCarriageway" => "Dual carriageway", "Motorway" => "M54 motorway", "Queslett" => "Queslett roundabout",
            "RingRoadPractice" => "Ring road", "Roundabout" => "Single-lane roundabout", "RuralPractice" => "Country roads", "SuburbPractice" => "Suburb",
            "TwoLaneRoundabout" => "Two-lane roundabout", "Wolverhampton" => "Wolverhampton", "WolverhamptonTestArea" => "Wolverhampton test", _ => scene,
        };

        /// <summary>Tap the place name at the top right and pick another map straight away.</summary>
        private void DrawMapPicker(float W, float H, Rect anchor)
        {
            int count = SceneManager.sceneCountInBuildSettings;
            var names = new List<(int index, string name)>();
            for (int i = 0; i < count; i++) names.Add((i, System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i))));
            if (names.Count == 0) return;
            int cols = 2, rows = (names.Count + cols - 1) / cols;
            float ih = H * 0.072f, g = H * 0.008f, iw = W * 0.2f, pad = H * 0.012f;
            var panel = new Rect(Mathf.Min(W - W * 0.015f - (iw * cols + g * (cols - 1) + pad * 2), anchor.xMax - (iw * cols + g * (cols - 1) + pad * 2)), anchor.yMax + H * 0.01f, iw * cols + g * (cols - 1) + pad * 2, rows * (ih + g) + pad * 2 - g + H * 0.055f);
            HudGlassPic(panel, 0.06f);
            GUI.Label(new Rect(panel.x + pad * 2, panel.y + pad * 0.6f, panel.width - pad * 4, H * 0.05f), "Choose a map", new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.03f), normal = { textColor = TqGold } });
            int active = SceneManager.GetActiveScene().buildIndex;
            for (int k = 0; k < names.Count; k++)
            {
                var r = new Rect(panel.x + pad + (k % cols) * (iw + g), panel.y + H * 0.055f + pad + (k / cols) * (ih + g), iw, ih);
                HudGlassPic(r, 0.4f, names[k].index == active);
                GUI.Label(new Rect(r.x + ih * 0.3f, r.y, r.width - ih * 0.4f, r.height), MapName(names[k].name), _hudMenuItem);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { _mapPickerOpen = false; if (names[k].index != active) SceneManager.LoadScene(names[k].index); }
            }
            TouchControls.HudRects.Add(panel);
        }

        /// <summary>A small card between the middle and right mirrors while you do a sign drive: the next turn, how far, and how many signs you have met.</summary>
        private void DrawSignDriveCard(float W, float H)
        {
            if (_signDrive == null || _signNav == null) return;
            HzStyles(H);
            var (what, dist) = _signNav.Next(_curr);
            float rearW = W * HudLayout.RearW, left = (W + rearW) / 2f + W * 0.01f, right = W * (1f - HudLayout.SideMargin - HudLayout.SideW) - W * 0.01f;
            var r = new Rect(left, H * HudLayout.MirrorTop, right - left, H * 0.12f);
            HudGlassPic(r, 0.14f);
            float ic = r.height * 0.5f;
            var disc = new Rect(r.x + r.height * 0.14f, r.y + (r.height - ic) / 2f, ic, ic);
            Pic(disc, UiArt.Disc((int)ic, Teal));
            float s = ic * 0.6f; var ir = new Rect(disc.center.x - s / 2f, disc.center.y - s / 2f, s, s);
            var old = GUI.matrix;
            if (what == Manoeuvre.TurnRight) GUIUtility.RotateAroundPivot(180f, ir.center);
            else if (what == Manoeuvre.StraightOn) GUIUtility.RotateAroundPivot(90f, ir.center);
            KitIcon(ir, what == Manoeuvre.Arrive ? "check" : what == Manoeuvre.StraightOn ? "back" : "back", Navy);
            GUI.matrix = old;
            string when = dist < 30 ? "Now" : $"In {Mathf.Round((float)dist / 10f) * 10:0} m";
            string line = what == Manoeuvre.TurnLeft ? "Turn left" : what == Manoeuvre.TurnRight ? "Turn right" : what == Manoeuvre.StraightOn ? "Straight on" : dist < 30 ? "You have arrived" : "Follow the road";
            float tx = disc.xMax + r.height * 0.14f, tw = r.xMax - tx - r.height * 0.1f;
            GUI.Label(new Rect(tx, r.y + r.height * 0.06f, tw, r.height * 0.34f), what == Manoeuvre.Arrive && dist >= 30 ? $"{Mathf.Round((float)dist / 10f) * 10:0} m" : when, new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.03f) });
            GUI.Label(new Rect(tx, r.y + r.height * 0.38f, tw, r.height * 0.3f), line, new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.026f), fontStyle = FontStyle.Normal, normal = { textColor = new Color(1f, 1f, 1f, 0.9f) } });
            GUI.Label(new Rect(tx, r.y + r.height * 0.67f, tw, r.height * 0.28f), $"Signs seen {_signDriveSeen.Count} of {_signDrive.DistinctSignIds().Count}", new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.022f), fontStyle = FontStyle.Normal, normal = { textColor = TqGold } });
            TouchControls.HudRects.Add(r);
        }

        // ---------------- reverse, crashes and fun drive ----------------

        /// <summary>Fun drive (Settings): free drive with no rules, no faults and no road limit. Lessons, tests and sign drives never use it.</summary>
        private bool FunMode => PlayerPrefs.GetInt("fun_drive", 0) == 1 && !LessonSession.Active && _director == null && _nav == null && _signDrive == null;

        private readonly List<Vec2> _hitPeople = new List<Vec2>();

        /// <summary>Is the player's car touching another car, a bike or a person?</summary>
        private bool HitSomething(out string what)
        {
            what = "";
            var me = new Vec2(_curr.X, _curr.Z);
            foreach (var u in _roadUsers)
            {
                if (CrashCheck.BoxesOverlap(me, _curr.Heading, CrashCheck.CarLengthM, CrashCheck.CarWidthM, u.Position, u.Heading, u.LengthM, u.IsCyclist ? 0.7 : 1.8))
                {
                    // Someone running into the back of you while you are stopped is not your fault (and not "you hit" a vehicle).
                    var toThem = u.Position - me;
                    bool behind = toThem.X * System.Math.Sin(_curr.Heading) + toThem.Z * System.Math.Cos(_curr.Heading) < 0;
                    if (behind && _curr.SpeedMps < 1.0 && !_reverse) continue;   // (but reversing into someone is your fault)
                    if (CrashCheck.IsSeparating(me, _curr.Heading, _reverse ? -_curr.SpeedMps : _curr.SpeedMps, u.Position, u.Heading, u.SpeedMps)) continue;   // they are driving away from you: you were passed or left behind, not hit
                    what = u.IsCyclist ? "cyclist" : "vehicle"; return true;
                }
            }
            _course.GetPedestrians(_hitPeople);
            foreach (var p in _hitPeople)
                if (CrashCheck.BoxHitsCircle(me, _curr.Heading, CrashCheck.CarLengthM, CrashCheck.CarWidthM, p, 0.35)) { what = "pedestrian"; return true; }
            return false;
        }

        /// <summary>A switch beside the brake: D (drive) or R (reverse). In R the gas pedal drives the car backwards, slowly.</summary>
        private void DrawReverseSwitch(float W, float H)
        {
            if (ShowCockpit) return;   // the cluster has its own gear button
            float w = W * 0.07f, h = H * 0.16f, x = TouchControls.LeftHanded ? W * 0.2f : W * 0.7f, y = H * 0.79f;
            var r = new Rect(x, y, w, h);
            HudGlassPic(r, 0.3f, _reverse);
            GUI.Label(new Rect(r.x, r.y + h * 0.06f, w, h * 0.5f), _reverse ? "R" : "D", new GUIStyle(_hudTitle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.07f), normal = { textColor = _reverse ? Color.white : new Color(1f, 1f, 1f, 0.9f) } });
            GUI.Label(new Rect(r.x, r.y + h * 0.58f, w, h * 0.36f), _reverse ? "Reverse" : "Drive", new GUIStyle(_hudPill) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.026f), fontStyle = FontStyle.Normal, normal = { textColor = new Color(1f, 1f, 1f, 0.85f) } });
            TouchControls.HudRects.Add(r);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                if (_curr.SpeedMps < 0.5) _reverse = !_reverse;
                else { _subText = "Stop the car first, then switch gear."; _subUntil = Time.time + 2f; }
            }
        }

        /// <summary>The soft message after a crash, before the drive starts again.</summary>
        private void DrawCrashCard(float W, float H)
        {
            if (_crashUntil <= 0 || Time.time >= _crashUntil) return;
            HzStyles(H);
            var r = new Rect(W * 0.3f, H * 0.3f, W * 0.4f, H * 0.2f);
            HudGlassPic(r, 0.14f, false, new Color(0.45f, 0.1f, 0.15f, 0.93f));
            GUI.Label(new Rect(r.x + 28, r.y + H * 0.015f, r.width - 56, H * 0.075f), $"You hit a {_crashWhat}", new GUIStyle(_hudTitle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * 0.05f) });
            GUI.Label(new Rect(r.x + 28, r.y + H * 0.09f, r.width - 56, H * 0.09f), "Take your time and watch for other road users. Starting again from the beginning.", new GUIStyle(_hudPill) { alignment = TextAnchor.UpperCenter, wordWrap = true, fontSize = Mathf.RoundToInt(H * 0.028f), fontStyle = FontStyle.Normal, normal = { textColor = new Color(1f, 1f, 1f, 0.92f) } });
        }
    }
}
