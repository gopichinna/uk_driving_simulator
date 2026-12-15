using System.Collections.Generic;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LToLocal.Game
{
    /// <summary>
    /// Lesson flow: lesson menu → learn card (diagram + Highway Code link) → scripted driving scenarios
    /// (ScenarioDirector) → quiz → stars. Also the final mock test: about 35 minutes of sat-nav driving in
    /// Wolverhampton, marked like the practical test.
    /// </summary>
    public sealed partial class DriveGame
    {
        private ScenarioDirector _director;
        private ScenarioResult _lastResult;
        private QuizDef _quiz;
        private int _quizIndex, _quizCorrect, _quizChoice = -1, _lessonStars;
        private readonly List<string> _quizWrongRules = new List<string>();   // the rules behind the quiz questions you missed, so Get help opens the right rule
        private Mode _debriefReturn = Mode.Driving;
        private Vector2 _menuScroll;

        private SatNav _nav;
        private MockTestPlan _plan;
        private double _mockStart;
        private bool _mockDebrief;

        private IScenarioWorld World => _course as IScenarioWorld;
        private bool BrokenDown => _director != null && _director.BrokenDown;

        /// <summary>Before the first reset: put the car at the scenario's anchor.</summary>
        private void PrepareLessonStart()
        {
            var r = LessonSession.CurrentRef;
            if (LessonSession.ScenarioPending && r != null && _course is TownCourse town) town.startAnchor = r.Anchor;
            if (LessonSession.ScenarioPending && r != null && _course is WolverhamptonCourse city) city.startAnchor = r.Anchor;
        }

        /// <summary>After every reset: (re)start the scenario or mock test this scene is running.</summary>
        private void StartLessonPart()
        {
            _director = null;
            _nav = null;
            bool here = LessonSession.CurrentRef != null && SceneManager.GetActiveScene().name == LessonSession.SceneFor(LessonSession.CurrentRef.Course);
            if (LessonSession.Lesson != null && here && World != null)
            {
                var def = LessonSession.LoadScenario(LessonSession.CurrentRef.Id);
                if (def != null)
                {
                    _director = new ScenarioDirector(def);
                    _director.Start(World, _curr);
                    ApplyConditions(_director.TimeOfDay, _director.Weather, _director.VisibilityM);
                    // Independent driving (the mock test): sat-nav unless the player must follow the signs.
                    if (_director.IsIndependentDriving && _director.IndependentMode != "signs" && _course is WolverhamptonCourse w)
                    {
                        _nav = new SatNav(w.Graph);
                        _plan = new MockTestPlan(w.Graph, (ulong)System.DateTime.Now.Ticks);
                        _nav.SetDestination(_plan.NextDestination(new Vec2(_curr.X, _curr.Z)), _curr);
                        // A scenario can name a fixed route of this map (event "route"): then the examiner gives the directions as in the Wolverhampton mock test.
                        string routeId = null;
                        foreach (var ev in def.Events) if (ev.Type == "route") routeId = ev.Str("routeId");
                        if (routeId != null)
                        {
                            _routeGuide = StartMockRoute(w, routeId);
                            if (_routeGuide != null) { _routeEstopWanted = new System.Random((int)(System.DateTime.Now.Ticks & 0x7fffffff)).NextDouble() < 0.34; _mockStart = _clock.SimTime; _mockSay.Clear(); _mockSay.Add((0.5, "examiner.welcome")); _mockSay.Add((9, "examiner.brief.route")); }
                        }
                    }
                }
                LessonSession.ScenarioPending = false;
            }
            else if (LessonSession.MockTest && _course is WolverhamptonCourse wolv)
            {
                _nav = new SatNav(wolv.Graph);
                _plan = new MockTestPlan(wolv.Graph, (ulong)System.DateTime.Now.Ticks);
                _routeGuide = StartMockRoute(wolv);
                if (_routeGuide == null) _nav.SetDestination(_plan.NextDestination(new Vec2(_curr.X, _curr.Z)), _curr);   // no route for this map: the sat-nav picks places as before
                _mockStart = _clock.SimTime;
                _mockDebrief = false;   // a fresh test: its result is recorded when it ends
                // The examiner opens the test, and in about one test in three asks for an emergency stop part-way through (warned about first).
                _mockSay.Clear();
                _mockSay.Add((0.5, "examiner.welcome")); _mockSay.Add((9, "examiner.brief.route"));
                var rng = new System.Random((int)(System.DateTime.Now.Ticks & 0x7fffffff));
                _routeEstopWanted = rng.NextDouble() < 0.34;
                _mockEstopAt = _routeGuide == null && _routeEstopWanted ? 150 + rng.NextDouble() * 270 : -1;
                _mockEstopSignalled = false;
                if (_mockEstopAt > 0) { _mockSay.Add((_mockEstopAt - 25, "examiner.estop.brief")); }
                LessonSession.ScenarioPending = false;
            }
        }

        private bool _conditionsSaved;
        private Color _fogColour, _background, _ambient;
        private float _fogStart, _fogEnd, _sunIntensity;
        private Light _sun, _headlights;

        /// <summary>Night, dusk, rain and fog for Stage 7 lessons: darker light, headlight beams, and fog at the scenario's visibility.</summary>
        private void ApplyConditions(string timeOfDay, string weather, double visibilityM)
        {
            _raining = weather == "rain";
            if (!_conditionsSaved)
            {
                _conditionsSaved = true;
                foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) _sun = l;
                _fogColour = RenderSettings.fogColor;
                _fogStart = RenderSettings.fogStartDistance;
                _fogEnd = RenderSettings.fogEndDistance;
                _ambient = RenderSettings.ambientLight;
                _background = chaseCamera.backgroundColor;
                _sunIntensity = _sun != null ? _sun.intensity : 1f;
            }
            float light = timeOfDay == "night" ? 0.12f : timeOfDay == "dusk" ? 0.45f : 1f;
            Color fog = timeOfDay == "night" ? new Color(0.06f, 0.08f, 0.14f) : timeOfDay == "dusk" ? new Color(0.55f, 0.48f, 0.52f) : _fogColour;
            float start = _fogStart, end = _fogEnd;
            if (weather == "fog") { fog = Color.Lerp(fog, new Color(0.78f, 0.80f, 0.82f), light); start = 2f; end = Mathf.Max(20f, (float)visibilityM); }
            else if (weather == "rain") { fog = Color.Lerp(fog, new Color(0.55f, 0.58f, 0.62f), 0.7f * light + 0.1f); start = 10f; end = Mathf.Clamp((float)visibilityM, 80f, 350f); light *= 0.75f; }
            else if (timeOfDay == "night") { start = 20f; end = 260f; }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = fog;
            RenderSettings.fogStartDistance = start;
            RenderSettings.fogEndDistance = end;
            RenderSettings.ambientLight = _ambient * light;
            chaseCamera.backgroundColor = fog;
            if (_sun != null) _sun.intensity = _sunIntensity * light;

            bool lightsOn = timeOfDay != "day" || weather != "clear";
            if (lightsOn && _headlights == null)
            {
                var go = new GameObject("Headlights");
                go.transform.SetParent(car, false);
                go.transform.localPosition = new Vector3(0, 0.8f, 2.2f);
                go.transform.localRotation = Quaternion.Euler(8f, 0, 0);
                _headlights = go.AddComponent<Light>();
                _headlights.type = LightType.Spot;
                _headlights.spotAngle = 70f;
                _headlights.range = 45f;
                _headlights.intensity = 4f;
                _headlights.color = new Color(1f, 0.96f, 0.85f);
            }
            if (_headlights != null) _headlights.enabled = lightsOn;
        }

        private void LessonStep(double dt)
        {
            SignDriveStep();
            if (_director != null && !_director.Finished)
            {
                _director.Step(dt, World, _curr);
                for (string line = _director.TakeExaminerLine(); line != null; line = _director.TakeExaminerLine()) PlayVoiceKey(line);
                if (_director.TakeEmergencyStop())
                {
                    _emergencyStopRule.Signal(new DriverFrame(_clock.SimTime, _curr, _indicator));
                    _stopBannerUntil = Time.time + 1.8f;
                }
                if (_director.Finished) EndScenario(_director.Completed, _director.Note);
            }
            if (_nav != null)
            {
                _nav.Update(_curr, _clock.SimTime);
                if (_director == null) ShowMeStep();
                if (_nav.Arrived && _routeGuide == null) _nav.SetDestination(_plan.NextDestination(new Vec2(_curr.X, _curr.Z)), _curr);
                if (_director == null) MockExaminer();
                else if (_routeGuide != null) RouteExaminer();   // a lesson mock test with a fixed route
                if (_director == null && _clock.SimTime - _mockStart >= _plan.DurationS) EndMockTest();
            }
        }

        /// <summary>
        /// In a lesson drive, hitting something or making a serious or dangerous fault (one the lesson judges) ends the drive straight away:
        /// the result says "Not quite yet" with See faults and Try again. Minor faults keep going. Free drive, mock tests and hazard clips are unchanged.
        /// </summary>
        private bool CheckLessonFailNow(List<RuleEvent> events)
        {
            if (_director == null || _director.Finished || LessonSession.Lesson == null || events.Count == 0) return false;
            foreach (var e in LessonRules.JudgedEvents(events, LessonSession.Lesson, LessonSession.CurrentRef))
                if (e.Outcome == RuleOutcome.Violation && (e.Severity == Severity.Serious || e.Severity == Severity.Dangerous))
                {
                    EndScenario(false, Ui.Get("lessons.drive_stopped_fault", "The drive stopped because of a serious fault: ") + e.Message);
                    return true;
                }
            return false;
        }

        private void EndScenario(bool completed, string note)
        {
            bool independent = _director != null && _director.IsIndependentDriving;
            _nav = null;
            _lastResult = new ScenarioResult
            {
                ScenarioId = LessonSession.CurrentRef?.Id ?? "",
                Completed = completed,
                Note = completed || note.Length > 0 ? note : Ui.Get("lessons.you_ended_this_drive_early", "You ended this drive early."),
                Summary = DriveSummary.From(LessonRules.JudgedEvents(_driveEvents, LessonSession.Lesson, LessonSession.CurrentRef), Marking),
            };
            _director = null;
            if (independent && completed && _lastResult.Summary.Passed) LessonSession.AwardLicence();
            SetMode(Mode.ScenarioDone);
        }

        private ExaminerRouteGuide _routeGuide;
        private bool _routeEstopWanted, _routeEstopBriefed, _routeSatNavSet;

        /// <summary>Picks a test route for this map (one whose roads are all in the game), puts the car at its start and returns a guide; null if there is none.</summary>
        private string _centreStartsCache;
        private string _centreStarts => _centreStartsCache ??= (Resources.Load<TextAsset>("Content/test_centre_starts")?.text ?? "");

        private ExaminerRouteGuide StartMockRoute(WolverhamptonCourse wolv, string routeId = null)
        {
            var candidates = new List<VirtualRoute>();
            foreach (var a in Resources.LoadAll<TextAsset>("Content/routes"))
            {
                try
                {
                    var r = VirtualRoute.FromJson(a.text);
                    if (_centreStarts.Length > 0) r.AddStartLines(_centreStarts);
                    if ((routeId != null ? r.Id == routeId : r.PackId == "wolverhampton") && r.Steps.Count > 5 && r.Steps.TrueForAll(st => wolv.Built.LinkLanes.ContainsKey(st.LinkId))) candidates.Add(r);
                }
                catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Route {a.name}: {e.Message}"); }
            }
            if (candidates.Count == 0) return null;
            var route = candidates[new System.Random((int)(System.DateTime.Now.Ticks & 0x7fffffff)).Next(candidates.Count)];
            var guide = new ExaminerRouteGuide(route, wolv.Built);
            var start = guide.StartPose();
            if (start == null) return null;
            wolv.StartOverride = new CarState { X = start.Value.pos.X, Z = start.Value.pos.Z, Heading = start.Value.heading };
            _curr = wolv.StartOverride.Value;
            _routeEstopBriefed = _routeSatNavSet = false;
            return guide;
        }

        /// <summary>Follows the test route: the examiner's directions, the hand-over to the sat-nav for the independent section, the emergency stop, and the end of the route.</summary>
        private void RouteExaminer()
        {
            _routeGuide.Update(_curr, _clock.SimTime, _curr.SpeedMps);
            for (var line = _routeGuide.TakeSay(); line != null; line = _routeGuide.TakeSay()) PlayVoiceKey(line);
            if (_routeGuide.InSatNavSection && !_routeSatNavSet && _routeGuide.SatNavSection != null)
            {
                var end = _routeGuide.SectionEnd(_routeGuide.SatNavSection.To);
                if (end.HasValue) { _nav.SetDestination(end.Value, _curr); _routeSatNavSet = true; }
            }
            if (_routeEstopWanted && !_routeEstopBriefed && _routeGuide.StepIndex >= 0 && _routeGuide.StepIndex == System.Math.Max(0, _routeGuide.EstopStepIndex - 1)) { _routeEstopBriefed = true; PlayVoiceKey("examiner.estop.brief"); }
            if (_routeGuide.TakeEstop() && _routeEstopWanted && _routeEstopBriefed)
            {
                _emergencyStopRule.Signal(new DriverFrame(_clock.SimTime, _curr, _indicator));
                _stopBannerUntil = Time.time + 1.8f;
                PlayVoiceKey("examiner.estop.signal");
                _mockSay.Add((_clock.SimTime - _mockStart + 12, "examiner.estop.complete"));
            }
            if (_routeGuide.OffRoute)
            {
                // You have left the route: carry on with the sat-nav, as before, and the examiner goes quiet.
                _routeGuide = null;
                _nav.SetDestination(_plan.NextDestination(new Vec2(_curr.X, _curr.Z)), _curr);
            }
            else if (_routeGuide.Finished) { _routeGuide = null; if (_director != null) EndScenario(true, ""); else EndMockTest(); }
        }

        private readonly List<(double at, string key)> _mockSay = new List<(double, string)>();
        private double _mockEstopAt = -1;
        private bool _mockEstopSignalled;

        /// <summary>The examiner's part of the mock test: opening lines, the emergency stop warning, and the "Stop!" itself once the car is moving fast enough on the road.</summary>
        private void MockExaminer()
        {
            double elapsed = _clock.SimTime - _mockStart;
            if (_routeGuide != null) RouteExaminer();
            for (int i = 0; i < _mockSay.Count; i++)
                if (elapsed >= _mockSay[i].at) { PlayVoiceKey(_mockSay[i].key); _mockSay.RemoveAt(i); break; }
            if (_mockEstopAt > 0 && !_mockEstopSignalled && elapsed >= _mockEstopAt && _curr.SpeedMps >= 8)
            {
                _mockEstopSignalled = true;
                _emergencyStopRule.Signal(new DriverFrame(_clock.SimTime, _curr, _indicator));
                _stopBannerUntil = Time.time + 1.8f;
                PlayVoiceKey("examiner.estop.signal");
                _mockSay.Add((elapsed + 12, "examiner.estop.complete"));
            }
        }

        private const string MockHistoryKey = "mock_history";
        private MockTestHistory _mockHistory;
        private MockTestHistory MockHistory => _mockHistory ??= MockTestHistory.Parse(PlayerPrefs.GetString(MockHistoryKey, ""));

        private void RecordMockTest()
        {
            var sheet = ResultSheet.From(_summary, Marking);
            var e = new MockTestHistory.Entry { Date = System.DateTime.Now.ToString("d MMM"), Passed = _summary.Passed, Driving = _summary.Driving, Serious = _summary.Serious, Dangerous = _summary.Dangerous };
            foreach (var row in sheet.Rows) if (row.Any) e.Categories.Add(row.Label);
            MockHistory.Add(e);
            LogActivity("mockdrive", "Mock driving test", $"{e.Driving} driving, {e.Serious} serious, {e.Dangerous} dangerous", e.Passed ? 1 : 0);
            if (e.Passed) Counters.Bump("clean_mock_tests");
            CheckAchievements();
            PlayerPrefs.SetString(MockHistoryKey, MockHistory.Serialize());
            PlayerPrefs.Save();
        }

        private void EndMockTest()
        {
            _nav = null;
            bool firstEnd = !_mockDebrief;      // keep one history entry per test even if the end is reached twice
            _mockDebrief = true;
            OpenDebrief();
            if (firstEnd) RecordMockTest();
            if (_summary.Passed) LessonSession.AwardLicence();
            PlayVoiceKey(_summary.Passed ? "examiner.result.pass" : "examiner.result.fail");
        }

        /// <summary>"Finish" during a lesson ends the scenario (or the mock test) instead of the free drive.</summary>
        private bool FinishLessonPart()
        {
            if (_director != null) { EndScenario(false, ""); return true; }
            if (_nav != null) { EndMockTest(); return true; }
            return false;
        }

        private float _lessonStoppedS, _lessonDrivenM;

        /// <summary>Counts how long the car has been standing still after really driving, in a lesson drive that does not end by itself at a finish point.</summary>
        private void TrackLessonStop(float dt)
        {
            if (_director == null || _director.IsIndependentDriving || _director.HasFinishPoint) { _lessonStoppedS = 0; _lessonDrivenM = 0; return; }
            _lessonDrivenM += (float)_curr.SpeedMps * dt;
            _lessonStoppedS = _curr.SpeedMps < 0.3 && _lessonDrivenM > 25f ? _lessonStoppedS + dt : 0f;
        }

        /// <summary>After you have pulled up and stood still for three seconds, a lesson offers "Done" so you do not have to wait for the clock.</summary>
        private void DrawLessonDoneButton(float W, float H)
        {
            if (_director == null || _director.IsIndependentDriving || _director.BrokenDown || _lessonStoppedS < 3f || _menuOpen || _dashOpen) return;
            var r = new Rect(W * 0.5f - W * 0.15f, H * 0.62f, W * 0.30f, H * 0.11f);
            var old = GUI.color; GUI.color = new Color(0.5f, 1f, 0.6f);
            if (GUI.Button(r, "Done: see my result", _buttonStyle)) { _lessonStoppedS = 0; EndScenario(true, ""); }
            GUI.color = old;
        }

        // ---------------- HUD during lessons ----------------

        /// <summary>The drive-box timer: time left for a drive that ends by the clock; time driven (and the distance to the finish, when known) for one that ends at a place.</summary>
        private string DriveTimerText(int secsLeft)
        {
            if (!_director.EndsAtPlace && !_director.HasFinishPoint) return $"{secsLeft / 60}:{secsLeft % 60:00} left";
            int el = Mathf.Max(0, (int)_director.Elapsed);
            string t = $"{el / 60}:{el % 60:00}";
            double? d = World != null ? _director.DistanceToFinishM(World, _curr) : null;
            if (d.HasValue) t += $"   Finish: {Mathf.RoundToInt((float)d.Value / 10f) * 10} m";
            return t;
        }

        private void DrawLessonHud(float W, float H)
        {
            string head = null, body = "", status = "";
            if (_director != null && LessonSession.CurrentRef != null)
            {
                var r = LessonSession.CurrentRef;
                int secs = Mathf.Max(0, (int)_director.TimeLeft);
                if (_director.IsIndependentDriving)
                {
                    head = "Independent driving"; status = $"{secs / 60}:{secs % 60:00} left";
                    if (_nav != null) { var (what, dist) = _nav.Next(_curr); body = SatNav.Describe(what, dist); NavVoice(what, dist); }
                    else body = _director.IndependentInstruction;
                }
                else
                {
                    head = $"Drive {LessonSession.ScenarioIndex + 1} of {LessonSession.Lesson.Scenarios.Count}";
                    status = DriveTimerText(secs);
                    body = r.Goal;
                    if (_director.RequiredExit > 0) body += $" Take exit {_director.RequiredExit}.";
                    if (_director.BrokenDown) body = "Your car has lost power. Signal left, steer onto the hard shoulder or into an emergency area, and stop.";
                }
            }
            else if (_nav != null)
            {
                var (what, dist) = _nav.Next(_curr);
                NavVoice(what, dist);
                double left = System.Math.Max(0, _plan.DurationS - (_clock.SimTime - _mockStart));
                head = "Mock test"; status = $"{(int)left / 60}:{(int)left % 60:00} left";
                body = SatNav.Describe(what, dist);
            }
            if (head == null) return;
            if (Time.time < _stopBannerUntil || _menuOpen || _dashOpen) return;   // one message at a time (and not over an open panel): an emergency stop outranks the lesson line
            HudStyles(H);
            // A glass card at the top between the middle and right mirrors (the same place as the sign-drive card).
            float rearW = W * HudLayout.RearW, left0 = (W + rearW) / 2f + W * 0.01f, right = W * (1f - HudLayout.SideMargin - HudLayout.SideW) - W * 0.01f;
            float cardW = right - left0;
            float pad = H * 0.165f * 0.08f;
            float inner = cardW - pad * 3f;
            var headStyle = new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.024f), clipping = TextClipping.Clip, normal = { textColor = TqGold } };
            var statusStyle = new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.024f), alignment = TextAnchor.MiddleRight, clipping = TextClipping.Clip, normal = { textColor = new Color(1f, 1f, 1f, 0.85f) } };
            var bodyStyle = new GUIStyle(_hudPill) { fontSize = Mathf.RoundToInt(H * 0.027f), fontStyle = FontStyle.Normal, wordWrap = true, alignment = TextAnchor.UpperLeft, normal = { textColor = Color.white } };
            // The title and the timer share the top line when both fit; when they do not (a narrow card), the timer goes on its own line under the title.
            float headW = headStyle.CalcSize(new GUIContent(head)).x, statusW = status.Length > 0 ? statusStyle.CalcSize(new GUIContent(status)).x + pad : 0f;
            bool oneLine = headW + statusW + pad <= inner;
            float topH = oneLine ? H * 0.045f : H * 0.08f;
            float bodyH = FitText(bodyStyle, body, inner, H * 0.34f - topH - pad * 1.5f);
            float cardH = Mathf.Clamp(topH + bodyH + pad * 1.5f, H * 0.165f, H * 0.34f);
            var rect = new Rect(left0, H * HudLayout.MirrorTop, cardW, cardH);
            HudGlassPic(rect, 0.12f);
            if (oneLine)
            {
                GUI.Label(new Rect(rect.x + pad * 1.5f, rect.y + pad * 0.6f, inner - statusW, H * 0.04f), head, headStyle);
                GUI.Label(new Rect(rect.xMax - pad * 1.5f - statusW, rect.y + pad * 0.6f, statusW, H * 0.04f), status, statusStyle);
            }
            else
            {
                GUI.Label(new Rect(rect.x + pad * 1.5f, rect.y + pad * 0.6f, inner, H * 0.04f), head, headStyle);
                statusStyle.alignment = TextAnchor.MiddleLeft;
                GUI.Label(new Rect(rect.x + pad * 1.5f, rect.y + pad * 0.6f + H * 0.036f, inner, H * 0.04f), status, statusStyle);
            }
            GUI.Label(new Rect(rect.x + pad * 1.5f, rect.y + topH, inner, cardH - topH), body, bodyStyle);
            TouchControls.HudRects.Add(rect);
        }

        // ---------------- screens ----------------

        /// <summary>An "Exit lesson" button for the top right of every lesson screen: ends the lesson and goes back to free driving.</summary>
        private void DrawExitLesson(float W, float H)
        {
            if (GUI.Button(new Rect(W * 0.79f, H * 0.02f, W * 0.19f, H * 0.075f), Ui.Get("nav.exit", "Exit"), _buttonStyle))
            {
                LessonSession.End();
                _director = null;
                _nav = null;
                _quiz = null;
                SetMode(Mode.Driving);
            }
        }

        private void OpenLessonMenu()
        {
            _menuScroll = Vector2.zero;
            SetMode(Mode.LessonMenu);
        }

        private void DrawLessonMenu(float W, float H)
        {
            KitBackground(W, H);
            var lessons = LessonsByStage();
            int stages = 0, last = -1;
            foreach (var l0 in lessons) if (l0.Stage != last) { stages++; last = l0.Stage; }
            if (KitHeader(W, H, Ui.Get("menu.lessons", "Lessons"), $"{lessons.Count} lessons in {stages} stages", false, new Color(0.1f, 0.3f, 0.6f))) OpenCategory("drive");
            float x = W * 0.04f, w = W * 0.92f, y = H * 0.215f;

            var due = LessonSession.DueReviews();
            if (due.Count > 0)
            {
                var (ruleId, practice) = due[0];
                string title = Rules.For(ruleId)?.Title;
                var r = new Rect(x, y, w, H * 0.085f);
                KitCard(r, H, true);
                GUI.Label(new Rect(r.x + 20, r.y, r.width - 40, r.height), $"Review drive ready ({due.Count} today): {(string.IsNullOrEmpty(title) ? ReadableRuleId(ruleId) : title)}", KitText(H, 0.032f, new Color(1f, 0.85f, 0.4f), true));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { SetMode(Mode.Driving); LessonSession.BeginReview(ruleId, practice); }
                y += H * 0.1f;
            }

            float rowH = H * 0.085f, headH = H * 0.07f, bottom = H * 0.115f;
            float content = lessons.Count * (rowH + 6) + stages * (headH + 8) + 20;
            var view = new Rect(x, y, w, H - bottom - y);
            _touchScrollRect = view;
            _menuScroll = GUI.BeginScrollView(view, _menuScroll, new Rect(0, 0, w - 24, content));
            float cy = 0; last = -1; int number = 0; float cw = w - 24;
            foreach (var l in lessons)
            {
                bool stageLocked = false;
                if (l.Stage != last)
                {
                    last = l.Stage;
                    var ps = LessonSession.Progression?.StageOf(l.Stage);
                    string head = l.Stage == 8 ? $"Final test: {ps?.Title ?? "Mock driving test"}" : ps != null ? $"Stage {l.Stage}: {ps.Title}" : StageName(l.Stage);
                    string note = "";
                    if (ps != null && ps.UnlockAfterStage >= 0 && !LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable))
                    { stageLocked = true; note = $"Unlocks with {ps.MinStars} stars in Stage {ps.UnlockAfterStage}"; }
                    var hr = new Rect(0, cy, cw, headH);
                    Pic(hr, UiArt.Tile((int)hr.width, (int)hr.height, stageLocked ? new Color(0.16f, 0.21f, 0.36f) : new Color(0.1f, 0.5f, 0.5f), stageLocked ? new Color(0.12f, 0.17f, 0.3f) : new Color(0.07f, 0.4f, 0.42f), H * 0.015f));
                    if (stageLocked) KitIcon(new Rect(hr.x + 14, hr.y + headH * 0.2f, headH * 0.6f, headH * 0.6f), "lock", new Color(1f, 1f, 1f, 0.7f));
                    GUI.Label(new Rect(hr.x + (stageLocked ? headH : 18), hr.y, cw * 0.6f, headH), head, KitText(H, 0.034f, Color.white, true));
                    if (note.Length > 0) GUI.Label(new Rect(hr.x + cw * 0.55f, hr.y, cw * 0.43f, headH), note, KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleRight));
                    cy += headH + 8;
                }
                bool playable = LessonSession.Playable(l);
                // One by one: a lesson opens when its stage is open AND the lesson before it has at least one star. The tester 'Open' switch only skips the paywall, never the stars.
                bool open = playable && (LessonRules.UnlockedInOrder(LessonSession.Progress, l, lessons, LessonSession.Progression, LessonSession.Playable, LessonSession.StagePlayable));
                bool waitsForPrevious = playable && !open && !stageLocked && LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable);
                bool paid = playable && !Ent.CanPlayLesson(l.FreeTier);      // needs the Full Licence
                int stars = LessonSession.Progress.StarsFor(l.Id);
                var r = new Rect(0, cy, cw, rowH);
                KitCard(r, H);
                float a = (open || paid) ? 1f : 0.45f;
                GUI.Label(new Rect(r.x + 18, r.y, cw * 0.42f, waitsForPrevious ? rowH * 0.62f : rowH), $"{number++}. {l.Title}{(l.FreeTier ? " (free)" : "")}", KitText(H, 0.03f, new Color(1f, 1f, 1f, a), true));
                if (waitsForPrevious) GUI.Label(new Rect(r.x + 18, r.y + rowH * 0.58f, cw * 0.42f, rowH * 0.36f), "Earn a star in the lesson before to open this", KitText(H, 0.021f, new Color(1f, 1f, 1f, 0.7f)));
                float sx = r.x + cw * 0.45f, ss = rowH * 0.34f;
                for (int i = 0; i < 3; i++) KitIcon(new Rect(sx + i * ss * 1.15f, r.y + (rowH - ss) / 2f, ss, ss), "star", i < stars ? new Color(1f, 0.8f, 0.2f, a) : new Color(1f, 1f, 1f, 0.25f * a));
                var chip = new Rect(r.x + cw * 0.58f, r.y + rowH * 0.22f, cw * 0.1f, rowH * 0.56f);
                Pic(chip, UiArt.Tile((int)chip.width, (int)chip.height, new Color(0.17f, 0.23f, 0.4f), new Color(0.13f, 0.18f, 0.33f), chip.height * 0.45f));
                GUI.Label(chip, LessonSession.DifficultyWord(LessonSession.Difficulty(l)), KitText(H, 0.024f, new Color(1f, 1f, 1f, a), false, TextAnchor.MiddleCenter));
                if (LessonSession.EstimatedMinutes(l) > 0)
                {
                    KitIcon(new Rect(r.x + cw * 0.72f, r.y + rowH * 0.3f, rowH * 0.4f, rowH * 0.4f), "clock", new Color(1f, 1f, 1f, 0.7f * a));
                    GUI.Label(new Rect(r.x + cw * 0.72f + rowH * 0.5f, r.y, cw * 0.1f, rowH), $"{LessonSession.EstimatedMinutes(l)} min", KitText(H, 0.026f, new Color(1f, 1f, 1f, a)));
                }
                var pr = new Rect(r.xMax - rowH * 0.85f, r.y + rowH * 0.15f, rowH * 0.7f, rowH * 0.7f);
                if (paid) { var fl = new Rect(r.xMax - cw * 0.13f, r.y + rowH * 0.2f, cw * 0.115f, rowH * 0.6f); Pic(fl, UiArt.Tile((int)fl.width, (int)fl.height, new Color(0.5f, 0.42f, 0.9f), new Color(0.38f, 0.32f, 0.75f), fl.height * 0.45f)); GUI.Label(fl, "Full Licence", KitText(H, 0.022f, Color.white, true, TextAnchor.MiddleCenter)); }
                else if (open) KitPlay(pr, new Color(0.1f, 0.78f, 0.7f));
                else KitIcon(new Rect(pr.x + pr.width * 0.15f, pr.y + pr.height * 0.15f, pr.width * 0.7f, pr.height * 0.7f), "lock", new Color(1f, 1f, 1f, 0.72f));
                if ((open || paid) && GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock)
                {
                    if (paid) OpenPaywall();
                    else { LessonSession.Begin(l); SetMode(Mode.LearnCard); }
                }
                cy += rowH + 6;
            }
            GUI.EndScrollView();

            float bh = H * 0.085f, by = H - bh - H * 0.025f, bw = W * 0.2f;
            var home = new Rect(x, by, bw, bh);
            KitCard(home, H);
            KitIcon(new Rect(home.x + bw * 0.12f, home.y + bh * 0.22f, bh * 0.56f, bh * 0.56f), "back", Color.white);
            GUI.Label(new Rect(home.x + bw * 0.12f + bh * 0.7f, home.y, bw * 0.8f, bh), "Learn to Drive", KitText(H, 0.03f, Color.white, true));
            if (GUI.Button(home, GUIContent.none, GUIStyle.none)) OpenCategory("drive");
            var fd = new Rect(W - x - W * 0.3f, by, W * 0.3f, bh);
            Pic(fd, UiArt.Tile((int)fd.width, (int)fd.height, new Color(0.12f, 0.85f, 0.7f), new Color(0.08f, 0.68f, 0.58f), bh * 0.3f));
            KitIcon(new Rect(fd.x + fd.width * 0.28f, fd.y + bh * 0.22f, bh * 0.56f, bh * 0.56f), "play", Navy);
            GUI.Label(new Rect(fd.x + fd.width * 0.28f + bh * 0.7f, fd.y, fd.width * 0.5f, bh), Ui.Get("menu.free_drive", "Free drive"), KitText(H, 0.034f, Navy, true));
            if (GUI.Button(fd, GUIContent.none, GUIStyle.none)) StartFreeDrive();
        }

        private System.Collections.Generic.List<LessonDef> _byStage;
        private int _byStageCount = -1;

        /// <summary>All lessons grouped by stage (each stage once, in order), and by lesson order within a stage. The lesson files are numbered in the order they were written, so the raw order jumps between stages.</summary>
        private System.Collections.Generic.List<LessonDef> LessonsByStage()
        {
            var all = LessonSession.Lessons;
            if (_byStage == null || _byStageCount != all.Count)
            {
                _byStage = new System.Collections.Generic.List<LessonDef>(all);
                _byStage.Sort((a, b) => a.Stage != b.Stage ? a.Stage.CompareTo(b.Stage) : a.Order.CompareTo(b.Order));
                _byStageCount = all.Count;
            }
            return _byStage;
        }

        private static string StageName(int stage) => stage switch
        {
            0 => "Stage 0: Getting started",
            1 => "Stage 1: Quiet roads",
            2 => "Stage 2: Lights and crossings",
            3 => "Stage 3: Roundabouts",
            4 => "Stage 4: Busy town",
            5 => "Stage 5: Faster roads",
            _ => $"Stage {stage}",
        };

        private void DrawLearnCard(float W, float H)
        {
            var l = LessonSession.Lesson;
            if (l == null) { SetMode(Mode.LessonMenu); return; }
            KitBackground(W, H);
            if (_learnScrollFor != l.Id) { _learnScrollFor = l.Id; _learnScroll = Vector2.zero; }
            int index = LessonsByStage().IndexOf(l);
            if (KitTopBar(W, H, $"Lesson {Mathf.Max(0, index)}. {l.Title}", "wheel", out float tx0)) { LessonSession.End(); SetMode(Mode.LessonMenu); }
            float barH = H * 0.118f;
            if (l.FreeTier)
            {
                var fr = new Rect(tx0, barH * 0.26f, W * 0.07f, barH * 0.48f);
                Pic(fr, UiArt.Tile((int)fr.width, (int)fr.height, new Color(0.1f, 0.5f, 0.45f), new Color(0.08f, 0.4f, 0.38f), fr.height * 0.45f));
                GUI.Label(fr, "Free", KitText(H, 0.027f, new Color(0.5f, 1f, 0.85f), true, TextAnchor.MiddleCenter));
            }
            int stars = LessonSession.Progress.StarsFor(l.Id);
            float st = barH * 0.36f, sx = W * 0.985f - 3 * st * 1.2f;
            for (int i = 0; i < 3; i++) KitIcon(new Rect(sx + i * st * 1.2f, (barH - st) / 2f, st, st), "star", i < stars ? new Color(1f, 0.8f, 0.2f) : new Color(1f, 1f, 1f, 0.3f));
            if (LessonSession.EstimatedMinutes(l) > 0)
            {
                var cr = new Rect(sx - W * 0.015f - W * 0.14f, barH * 0.2f, W * 0.14f, barH * 0.6f);
                KitChip(cr, $"≈ {LessonSession.EstimatedMinutes(l)} min", false, H, "clock");
            }

            float top = barH + H * 0.03f, leftW = W * 0.47f, x = W * 0.02f;
            // Left: the lesson picture and the facts under it.
            var pic = new Rect(x, top, leftW, H * 0.5f);
            KitTint(pic, new Color(0.1f, 0.16f, 0.3f), new Color(0.08f, 0.13f, 0.25f), H);
            var tex = LessonSession.Diagram(l.Id);
            if (tex != null) GUI.DrawTexture(new Rect(pic.x + pic.width * 0.2f, pic.y + 8, pic.width * 0.6f, pic.height - 16), tex, ScaleMode.ScaleToFit);

            var facts = new Rect(x, pic.yMax + H * 0.025f, leftW, H * 0.15f);
            KitCard(facts, H);
            float colW = facts.width / 3f;
            string diff = LessonSession.DifficultyWord(LessonSession.Difficulty(l));
            Color dc = diff == "Easy" ? new Color(0.15f, 0.7f, 0.35f) : diff == "Medium" ? new Color(0.9f, 0.65f, 0.15f) : new Color(0.85f, 0.25f, 0.25f);
            KitIcon(new Rect(facts.x + colW * 0.08f, facts.y + facts.height * 0.3f, facts.height * 0.38f, facts.height * 0.38f), "bars", Color.white);
            GUI.Label(new Rect(facts.x + colW * 0.08f + facts.height * 0.45f, facts.y + facts.height * 0.1f, colW * 0.6f, facts.height * 0.3f), "Difficulty", KitText(H, 0.026f, Color.white, true));
            // The level reads like the other two facts (same spot, same size), in its colour, so the three columns line up.
            GUI.Label(new Rect(facts.x + colW * 0.08f + facts.height * 0.45f, facts.y + facts.height * 0.45f, colW * 0.6f, facts.height * 0.4f), diff, KitText(H, 0.027f, dc, true));
            KitIcon(new Rect(facts.x + colW + colW * 0.08f, facts.y + facts.height * 0.3f, facts.height * 0.38f, facts.height * 0.38f), "clock", Color.white);
            GUI.Label(new Rect(facts.x + colW + colW * 0.08f + facts.height * 0.45f, facts.y + facts.height * 0.1f, colW * 0.6f, facts.height * 0.3f), "Duration", KitText(H, 0.026f, Color.white, true));
            GUI.Label(new Rect(facts.x + colW + colW * 0.08f + facts.height * 0.45f, facts.y + facts.height * 0.45f, colW * 0.6f, facts.height * 0.4f), LessonSession.EstimatedMinutes(l) > 0 ? $"≈ {LessonSession.EstimatedMinutes(l)} min" : "A few minutes", KitText(H, 0.027f, new Color(1f, 1f, 1f, 0.85f)));
            KitIcon(new Rect(facts.x + 2 * colW + colW * 0.08f, facts.y + facts.height * 0.3f, facts.height * 0.38f, facts.height * 0.38f), "triangle", Color.white);
            GUI.Label(new Rect(facts.x + 2 * colW + colW * 0.08f + facts.height * 0.45f, facts.y + facts.height * 0.1f, colW * 0.6f, facts.height * 0.3f), "Format", KitText(H, 0.026f, Color.white, true));
            GUI.Label(new Rect(facts.x + 2 * colW + colW * 0.08f + facts.height * 0.45f, facts.y + facts.height * 0.45f, colW * 0.62f, facts.height * 0.45f), $"{l.Scenarios.Count} drive{(l.Scenarios.Count == 1 ? "" : "s")} + quiz", KitText(H, 0.027f, new Color(1f, 1f, 1f, 0.85f), false, TextAnchor.UpperLeft, true));

            // Right: about this lesson.
            float rx = x + leftW + W * 0.02f, rw = W - rx - W * 0.02f, rh = pic.height + H * 0.025f + facts.height;
            var panel = new Rect(rx, top, rw, rh);
            KitCard(panel, H);
            Fill(new Rect(panel.x + 18, panel.y + 18, 6, H * 0.05f), Teal);
            GUI.Label(new Rect(panel.x + 36, panel.y + 12, rw - 50, H * 0.06f), "About this lesson", KitText(H, 0.04f, Color.white, true));
            float py = panel.y + H * 0.085f;
            if (!string.IsNullOrEmpty(l.Summary))
            {
                var ss = KitText(H, 0.029f, new Color(1f, 1f, 1f, 0.85f), false, TextAnchor.UpperLeft, true);
                float shh = ss.CalcHeight(new GUIContent(l.Summary), rw - 50);
                GUI.Label(new Rect(panel.x + 24, py, rw - 48, shh), l.Summary, ss);
                py += shh + H * 0.015f;
            }
            var icons = new[] { "wheel", "triangle", "check", "book" };
            var cols = new[] { new Color(0.15f, 0.5f, 0.95f), new Color(0.5f, 0.42f, 0.88f), new Color(0.15f, 0.68f, 0.35f), new Color(0.85f, 0.45f, 0.15f) };
            var view = new Rect(panel.x + 14, py, rw - 28, panel.yMax - py - H * 0.015f);
            _touchScrollRect = view;
            float total = 0;
            var bs = KitText(H, 0.029f, Color.white, true, TextAnchor.MiddleLeft, true);
            foreach (var blk in l.LearnBlocks) total += Mathf.Max(H * 0.1f, bs.CalcHeight(new GUIContent(blk), view.width - H * 0.2f) + H * 0.03f) + 8;
            total += H * 0.05f;
            _learnScroll = GUI.BeginScrollView(view, _learnScroll, new Rect(0, 0, view.width - 18, total));
            float by2 = 0; int bi = 0;
            foreach (var blk in l.LearnBlocks)
            {
                float bh2 = Mathf.Max(H * 0.1f, bs.CalcHeight(new GUIContent(blk), view.width - H * 0.2f) + H * 0.03f);
                var br = new Rect(0, by2, view.width - 18, bh2);
                KitTint(br, new Color(0.14f, 0.2f, 0.36f), new Color(0.1f, 0.15f, 0.29f), H);
                float ts2 = H * 0.07f;
                KitIconTile(new Rect(br.x + 10, br.y + (bh2 - ts2) / 2f, ts2, ts2), cols[bi % 4], icons[bi % 4], H);
                GUI.Label(new Rect(br.x + ts2 + 24, br.y, br.width - ts2 - 34, bh2), blk, bs);
                by2 += bh2 + 8; bi++;
            }
            GUI.EndScrollView();

            // Bottom buttons.
            float bh = H * 0.095f, bty = H - bh - H * 0.025f;
            if (KitButton(new Rect(x, bty, W * 0.22f, bh), "Back", H, false, "back")) { LessonSession.End(); SetMode(Mode.LessonMenu); }
            if ((l.RuleIds.Count > 0 || !string.IsNullOrEmpty(l.GovUkUrl)) && KitButton(new Rect(W * 0.5f - W * 0.13f, bty, W * 0.26f, bh), Ui.Get("lessons.highway_code", "Highway Code"), H, false, "book")) OpenHighwayCodeFor(l.RuleIds, l.GovUkUrl, Mode.LearnCard);
            if (KitButton(new Rect(W - x - W * 0.32f, bty, W * 0.32f, bh), "Start lesson", H, true, "play")) { SetMode(Mode.Driving); LessonSession.StartScenario(); }
        }

        private Vector2 _learnScroll;
        private string _learnScrollFor = "";
        private static GUIContent KitContent(string s) => new GUIContent(s);

        private void DrawScenarioDone(float W, float H)
        {
            var r = _lastResult;
            var sref = LessonSession.CurrentRef;
            bool passed = sref != null && LessonRules.CanContinue(r, sref);
            KitBackground(W, H);
            if (KitTopBar(W, H, passed ? Ui.Get("lessons.well_driven", "Well driven") : "Not quite yet", passed ? "check" : "triangle", out _)) { LessonSession.End(); OpenLessonMenu(); }
            float x = W * 0.04f, w = W * 0.92f, y = H * 0.16f;
            var s = r.Summary;
            if (sref != null)
            {
                var gs = KitText(H, 0.034f, Color.white, false, TextAnchor.UpperLeft, true);
                float gh = gs.CalcHeight(new GUIContent(sref.Goal), w - 40) + H * 0.04f;
                var gc = new Rect(x, y, w, gh); KitCard(gc, H); GUI.Label(new Rect(gc.x + 20, gc.y + H * 0.02f, w - 40, gh), sref.Goal, gs);
                y += gh + H * 0.03f;
            }
            var stats = new (string label, int n, Color c)[] { ("Minor", s.Driving, new Color(0.95f, 0.75f, 0.2f)), ("Serious", s.Serious, new Color(0.95f, 0.5f, 0.2f)), ("Dangerous", s.Dangerous, new Color(0.9f, 0.25f, 0.25f)), ("Good points", s.Good, new Color(0.2f, 0.8f, 0.45f)) };
            float sw = (w - 3 * W * 0.015f) / 4f, sh2 = H * 0.2f;
            for (int i = 0; i < 4; i++)
            {
                var sr = new Rect(x + i * (sw + W * 0.015f), y, sw, sh2);
                KitCard(sr, H);
                Fill(new Rect(sr.x + 14, sr.y + sh2 * 0.14f, 6, sh2 * 0.72f), stats[i].c);
                GUI.Label(new Rect(sr.x + 34, sr.y + sh2 * 0.08f, sw - 40, sh2 * 0.6f), stats[i].n.ToString(), KitText(H, 0.09f, stats[i].c, true));
                GUI.Label(new Rect(sr.x + 34, sr.y + sh2 * 0.66f, sw - 40, sh2 * 0.3f), stats[i].label, KitText(H, 0.03f, Color.white, true));
            }
            y += sh2 + H * 0.03f;
            if (sref != null) GUI.Label(new Rect(x, y, w, H * 0.07f), $"To pass this drive: no more than {sref.MaxMinor} minor and {sref.MaxSerious} serious faults, and no dangerous faults.", KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
            y += H * 0.075f;
            if (!string.IsNullOrEmpty(r.Note)) GUI.Label(new Rect(x, y, w, H * 0.07f), r.Note, KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));

            float bh = H * 0.095f, by = H - bh - H * 0.025f, bw = W * 0.22f;
            if (s.Groups.Count > 0 && KitButton(new Rect(x, by, bw, bh), Ui.Get("lessons.see_faults", "See faults"), H, false, "clipboard"))
            {
                OpenDebrief(true);
                _debriefReturn = Mode.ScenarioDone;
            }
            if (KitButton(new Rect(W * 0.5f - bw / 2f, by, bw, bh), Ui.Get("lesson.retry", "Try again"), H, false))
            {
                SetMode(Mode.Driving);
                LessonSession.StartScenario();
            }
            // A drive that was not passed offers only "Try again" (a review drive still needs its way out).
            if ((passed || LessonSession.IsReview) && KitButton(new Rect(W - x - W * 0.26f, by, W * 0.26f, bh), Ui.Get("nav.next", "Next"), H, true, "play"))
            {
                if (LessonSession.IsReview)
                {
                    LessonSession.FinishReview(r);
                    OpenLessonMenu();
                    return;
                }
                LessonSession.RecordResult(r);
                if (LessonSession.MoreScenarios) { SetMode(Mode.Driving); LessonSession.StartScenario(); }
                else StartQuiz();
            }
        }

        private void StartQuiz()
        {
            _quiz = LessonSession.LoadQuiz(LessonSession.Lesson.Id);
            _quizIndex = 0;
            _quizCorrect = 0;
            _quizChoice = -1;
            _quizWrongRules.Clear();
            if (_quiz == null || _quiz.Questions.Count == 0) { FinishLesson(true); return; }
            SetMode(Mode.Quiz);
        }

        private void DrawQuiz(float W, float H)
        {
            var q = _quiz.Questions[_quizIndex];
            KitBackground(W, H);
            if (KitTopBar(W, H, "Quick quiz", "clipboard", out _)) { LessonSession.End(); OpenLessonMenu(); }
            GUI.Label(new Rect(W * 0.5f, 0, W * 0.48f, H * 0.118f), $"Question {_quizIndex + 1} of {_quiz.Questions.Count}", KitText(H, 0.032f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.MiddleRight));
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.16f;
            var qs = KitText(H, 0.038f, Color.white, true, TextAnchor.UpperLeft, true);
            float qh = qs.CalcHeight(new GUIContent(q.Text), w - 44) + H * 0.04f;
            var qc = new Rect(x, y, w, qh); KitCard(qc, H); GUI.Label(new Rect(qc.x + 22, qc.y + H * 0.02f, w - 44, qh), q.Text, qs);
            y += qh + H * 0.03f;
            bool answered = _quizChoice >= 0;
            for (int i = 0; i < q.Options.Count; i++)
            {
                var r = new Rect(x, y, w, H * 0.092f);
                bool isRight = i == q.AnswerIndex, isPick = i == _quizChoice;
                if (answered && isRight) KitTint(r, new Color(0.15f, 0.55f, 0.3f), new Color(0.1f, 0.42f, 0.24f), H);
                else if (answered && isPick) KitTint(r, new Color(0.65f, 0.25f, 0.2f), new Color(0.5f, 0.18f, 0.15f), H);
                else KitCard(r, H);
                float badge = r.height * 0.6f; var br = new Rect(r.x + 16, r.y + (r.height - badge) / 2f, badge, badge);
                Pic(br, UiArt.Disc((int)badge, new Color(1f, 1f, 1f, 0.16f)));
                GUI.Label(br, ((char)('A' + i)).ToString(), KitText(H, 0.032f, Color.white, true, TextAnchor.MiddleCenter));
                string cueWord = answered && (isRight || isPick) ? (isRight ? Ui.Get("a11y.cue.quiz_correct", "[Correct]") : Ui.Get("a11y.cue.quiz_wrong", "[Wrong]")) : "";
                var cueStyle = KitText(H, 0.026f, isRight ? new Color(0.6f, 1f, 0.7f) : new Color(1f, 0.7f, 0.65f), true, TextAnchor.MiddleRight);
                float cueW = cueWord.Length > 0 ? Mathf.Max(160f, cueStyle.CalcSize(new GUIContent(cueWord)).x + 24f) : 0f;   // wide enough for the words on any screen
                GUI.Label(new Rect(br.xMax + 20, r.y, r.width - badge - 60 - cueW, r.height), q.Options[i], KitText(H, 0.032f, Color.white, false, TextAnchor.MiddleLeft, true));
                if (cueWord.Length > 0) GUI.Label(new Rect(r.xMax - cueW - 12f, r.y, cueW, r.height), cueWord, cueStyle);
                if (!answered && GUI.Button(r, GUIContent.none, GUIStyle.none)) { _quizChoice = i; if (isRight) _quizCorrect++; else if (q.RuleId.Length > 0 && !_quizWrongRules.Contains(q.RuleId)) _quizWrongRules.Add(q.RuleId); }
                y += H * 0.105f;
            }
            if (!answered) return;
            bool right = _quizChoice == q.AnswerIndex;
            GUI.Label(new Rect(x, y, w * 0.75f, H * 0.14f), (right ? "Correct. " : "Not quite. ") + q.Explanation, KitText(H, 0.03f, Color.white, false, TextAnchor.UpperLeft, true));
            if (KitButton(new Rect(W - x - W * 0.22f, H - H * 0.095f - H * 0.025f, W * 0.22f, H * 0.095f), Ui.Get("nav.next", "Next"), H, true, "play"))
            {
                _quizChoice = -1;
                if (++_quizIndex >= _quiz.Questions.Count) FinishLesson(_quizCorrect == _quiz.Questions.Count);
            }
        }

        private void FinishLesson(bool quizAllCorrect)
        {
            _lessonStars = LessonSession.Finish(quizAllCorrect);
            LogActivity("lesson", LessonSession.Lesson?.Title ?? "Lesson", $"{_lessonStars} of 3 stars", _lessonStars > 0 ? 1 : 0);
            CheckAchievements();
            SetMode(Mode.LessonDone);
        }

        private void DrawLessonDone(float W, float H)
        {
            var l = LessonSession.Lesson;
            KitBackground(W, H);
            if (KitTopBar(W, H, l != null ? l.Title : Ui.Get("lesson.complete", "Lesson complete"), "check", out _)) { LessonSession.End(); OpenLessonMenu(); }
            float x = W * 0.04f, w = W * 0.92f, y = H * 0.16f;
            var sc = new Rect(x, y, w * 0.58f, H * 0.24f);   // "What to do next" takes the right-hand side
            int lpct = _lessonStars >= 3 ? 100 : _lessonStars == 2 ? 80 : _lessonStars == 1 ? 50 : 0;
            DrawResultCard(sc, H, _lessonStars, 3, _lessonStars, ResultHeadline(lpct), Time.unscaledTime - _resultOpenedAt, 3);
            string msg = _lessonStars switch
            {
                3 => "Perfect: no faults and every quiz answer right.",
                2 => Ui.Get("lessons.passed_for_3_stars_drive_with_no", "Passed. For 3 stars, drive with no faults and get every quiz answer right."),
                1 => Ui.Get("lessons.finished_pass_each_drive_within_", "Finished. Pass each drive within its fault limits for 2 stars."),
                _ => Ui.Get("lessons.not_finished_yet", "Not finished yet."),
            };
            GUI.Label(new Rect(x, sc.yMax + H * 0.004f, sc.width, H * 0.075f), msg, KitText(H, 0.028f, Color.white, false, TextAnchor.UpperLeft, true));
            bool lessonPass = _lessonStars > 0;
            var lessonAgain = (Ui.Get("result.btn.try_again", "Try again"), (System.Action)(() => { if (l != null) { LessonSession.Begin(l); SetMode(Mode.LearnCard); } }));
            var lessonNext = (Ui.Get("result.btn.next_lesson", "Next lesson"), (System.Action)(() => { LessonSession.End(); OpenLessonMenu(); }));
            DrawResultNext(new Rect(sc.xMax + w * 0.02f, y, w - sc.width - w * 0.02f, sc.height + H * 0.075f), H, ResultNextText("lesson", lessonPass), ResultHelpText(),
                lessonPass ? new (string label, System.Action action)[] { lessonNext, lessonAgain } : new (string label, System.Action action)[] { lessonAgain }, ResultHelpButtons(_quizWrongRules.Count > 0 ? _quizWrongRules : (IReadOnlyList<string>)(l != null ? l.RuleIds : null), Mode.LessonDone));
            y += sc.height + H * 0.085f;
            if (l != null && l.Recap.Count > 0)
            {
                GUI.Label(new Rect(x, y, w, H * 0.06f), "What to remember", KitText(H, 0.034f, Teal, true));
                y += H * 0.07f;
                foreach (var line in l.Recap)
                {
                    var rs = KitText(H, 0.03f, Color.white, false, TextAnchor.MiddleLeft, true);
                    float rh = Mathf.Max(H * 0.075f, rs.CalcHeight(new GUIContent(line), w - 90) + H * 0.03f);
                    if (y + rh > H * 0.86f) break;
                    var rc = new Rect(x, y, w, rh); KitCard(rc, H);
                    KitIcon(new Rect(rc.x + 18, rc.y + (rh - H * 0.04f) / 2f, H * 0.04f, H * 0.04f), "check", new Color(0.2f, 0.8f, 0.45f));
                    GUI.Label(new Rect(rc.x + 18 + H * 0.06f, rc.y, w - 90, rh), line, rs);
                    y += rh + 8;
                }
            }
            float bh = H * 0.095f, by = H - bh - H * 0.025f;
            if (KitButton(new Rect(W - x - W * 0.32f, by, W * 0.32f, bh), Ui.Get("nav.back_to_lessons", "Back to lessons"), H, true, "back")) { LessonSession.End(); OpenLessonMenu(); }
        }
    }
}
