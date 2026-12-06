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

        private void EndScenario(bool completed, string note)
        {
            bool independent = _director != null && _director.IsIndependentDriving;
            _nav = null;
            _lastResult = new ScenarioResult
            {
                ScenarioId = LessonSession.CurrentRef?.Id ?? "",
                Completed = completed,
                Note = completed ? note : Ui.Get("lessons.you_ended_this_drive_early", "You ended this drive early."),
                Summary = DriveSummary.From(_driveEvents, Marking),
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

        // ---------------- HUD during lessons ----------------

        private void DrawLessonHud(float W, float H)
        {
            string line = null;
            if (_director != null && LessonSession.CurrentRef != null)
            {
                var r = LessonSession.CurrentRef;
                line = $"Drive {LessonSession.ScenarioIndex + 1} of {LessonSession.Lesson.Scenarios.Count}: {r.Goal}";
                if (_director.IsIndependentDriving)
                {
                    line = $"Independent driving · {(int)_director.TimeLeft / 60}:{(int)_director.TimeLeft % 60:00} left\n";
                    if (_nav != null) { var (what, dist) = _nav.Next(_curr); line += SatNav.Describe(what, dist); NavVoice(what, dist); }
                    else line += _director.IndependentInstruction;
                }
                else
                {
                if (_director.RequiredExit > 0) line += $"  Take exit {_director.RequiredExit}.";
                if (_director.BrokenDown) line = "Your car has lost power. Signal left, steer onto the hard shoulder or into an emergency area, and stop.";
                line += $"   ({(int)_director.TimeLeft / 60}:{(int)_director.TimeLeft % 60:00} left)";
                }
            }
            else if (_nav != null)
            {
                var (what, dist) = _nav.Next(_curr);
                NavVoice(what, dist);
                double left = System.Math.Max(0, _plan.DurationS - (_clock.SimTime - _mockStart));
                line = $"Mock test · independent driving · {(int)left / 60}:{(int)left % 60:00} left\n{SatNav.Describe(what, dist)}";
            }
            if (line == null) return;
            if (Time.time < _stopBannerUntil) return;   // one message at a time: an emergency stop outranks the lesson line
            Styles(H);
            bool big = _nav != null || (_director != null && _director.IsIndependentDriving);
            float w = W * 0.62f, h = H * (big ? 0.13f : 0.09f);
            var rect = new Rect(W * 0.5f - w / 2, H * 0.69f, w, h);
            Fill(rect, new Color(0.05f, 0.06f, 0.08f, 0.75f));
            var style = new GUIStyle(_textStyle) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(H * (big ? 0.038f : 0.03f)) };
            GUI.Label(rect, line, style);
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
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.95f));
            DrawExitLesson(W, H);
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            GUI.Label(new Rect(x, y, w * 0.6f, H * 0.08f), Ui.Get("menu.lessons", "Lessons"), _bigStyle);
            if (LessonSession.HasLicence)
            {
                GUI.color = new Color(0.5f, 1f, 0.6f);
                GUI.Label(new Rect(x + w * 0.55f, y, w * 0.45f, H * 0.08f), "Full Licence (practice) earned", _textStyle);
                GUI.color = Color.white;
            }
            y += H * 0.1f;

            GUI.color = new Color(0.5f, 0.85f, 1f);
            if (GUI.Button(new Rect(x, y, w * 0.64f, H * 0.085f), "Today: a short plan for 5, 15 or 30 minutes", _rowStyle)) OpenToday();
            if (GUI.Button(new Rect(x + w * 0.66f, y, w * 0.34f, H * 0.085f), "How I am doing", _rowStyle)) OpenMyProgress();
            GUI.color = Color.white;
            y += H * 0.1f;

            var due = LessonSession.DueReviews();
            if (due.Count > 0)
            {
                var (ruleId, practice) = due[0];
                string title = Rules.For(ruleId)?.Title;
                GUI.color = new Color(1f, 0.85f, 0.4f);
                if (GUI.Button(new Rect(x, y, w, H * 0.085f), $"Review drive ready ({due.Count} today): {(string.IsNullOrEmpty(title) ? ruleId : title)}", _rowStyle))
                {
                    SetMode(Mode.Driving);
                    LessonSession.BeginReview(ruleId, practice);
                }
                GUI.color = Color.white;
                y += H * 0.1f;
            }

            var lessons = LessonsByStage();
            float rowH = H * 0.085f, headH = H * 0.06f;
            int stages = 0, last = -1;
            foreach (var l in lessons) if (l.Stage != last) { stages++; last = l.Stage; }
            float content = lessons.Count * (rowH + 6) + stages * headH + rowH * 2;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _menuScroll = GUI.BeginScrollView(view, _menuScroll, new Rect(0, 0, w - 30, content));
            float cy = 0;
            last = -1;
            int number = 0;
            foreach (var l in lessons)
            {
                if (l.Stage != last)
                {
                    last = l.Stage;
                    var ps = LessonSession.Progression?.StageOf(l.Stage);
                    // Stages 6-7 (motorways, conditions) aren't built yet, so the mock test shows as the final stage.
                    string head = l.Stage == 8 ? $"Final test: {ps?.Title ?? "Mock driving test"}" : ps != null ? $"Stage {l.Stage}: {ps.Title}" : StageName(l.Stage);
                    if (!LessonSession.UnlockAll && ps != null && ps.UnlockAfterStage >= 0 && !LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable))
                        head += $"   (unlocks with {ps.MinStars} stars in Stage {ps.UnlockAfterStage})";
                    GUI.Label(new Rect(0, cy, w - 30, headH), head, _textStyle);
                    cy += headH;
                }
                bool playable = LessonSession.Playable(l);
                bool open = playable && (LessonSession.UnlockAll || LessonSession.Progress.Unlocked(l, lessons, LessonSession.Progression, LessonSession.StagePlayable));
                int stars = LessonSession.Progress.StarsFor(l.Id);
                string label = $"{number++}. {l.Title}{(l.FreeTier ? "  (free)" : "")}   {new string('★', stars)}{new string('☆', 3 - stars)}   {LessonSession.DifficultyWord(LessonSession.Difficulty(l))}{(l.EstimatedMinutes > 0 ? $" · {l.EstimatedMinutes} min" : "")}{(!playable ? "   Coming soon" : open ? "" : "   Locked")}";
                bool paid = playable && !Ent.CanPlayLesson(l.FreeTier);      // needs the Full Licence
                if (paid) label = label.Replace("   Locked", "") + "   Full Licence";
                GUI.enabled = open || paid;
                if (GUI.Button(new Rect(0, cy, w - 30, rowH), label, _rowStyle) && !_scrollBlock)
                {
                    if (paid) OpenPaywall();
                    else { LessonSession.Begin(l); SetMode(Mode.LearnCard); }
                }
                GUI.enabled = true;
                cy += rowH + 6;
            }
            GUI.EndScrollView();

            // Six buttons across the bottom: Theory test, Hazard practice, Signs, Rules, Mock test, Free drive.
            float bw = W * 0.145f, bh = H * 0.09f, bgap = W * 0.0135f, bx0 = W * 0.03f, byy = H - bh - H * 0.03f;
            if (GUI.Button(new Rect(bx0, byy, bw, bh), Ui.Get("menu.theory_test", "Theory test"), _buttonStyle)) OpenTheoryMenu();
            if (GUI.Button(new Rect(bx0 + (bw + bgap), byy, bw, bh), "Hazard practice", _buttonStyle)) OpenHazardMenu();
            if (GUI.Button(new Rect(bx0 + 2 * (bw + bgap), byy, bw, bh), "Signs", _buttonStyle)) OpenSigns();
            if (GUI.Button(new Rect(bx0 + 3 * (bw + bgap), byy, bw, bh), Ui.Get("menu.rules", "Rules"), _buttonStyle)) OpenRulesList();
            if (GUI.Button(new Rect(bx0 + 4 * (bw + bgap), byy, bw, bh), "Mock driving test", _buttonStyle)) { if (Ent.CanTakeMockDrivingTest) LessonSession.BeginMockTest(); else OpenPaywall(); }
            if (GUI.Button(new Rect(bx0 + 5 * (bw + bgap), byy, bw, bh), Ui.Get("menu.free_drive", "Free drive"), _buttonStyle))
            {
                LessonSession.End();
                _director = null;
                _nav = null;
                SetMode(Mode.Driving);
            }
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
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.95f));
            DrawExitLesson(W, H);
            GUI.Label(new Rect(W * 0.05f, H * 0.03f, W * 0.9f, H * 0.08f), l.Title, _bigStyle);
            if (!string.IsNullOrEmpty(l.Summary)) GUI.Label(new Rect(W * 0.05f, H * 0.105f, W * 0.9f, H * 0.05f), l.Summary + (l.EstimatedMinutes > 0 ? $"  About {l.EstimatedMinutes} min." : ""), _smallStyle);

            float size = H * 0.66f;
            var tex = LessonSession.Diagram(l.Id);
            if (tex != null) GUI.DrawTexture(new Rect(W * 0.05f, H * 0.13f, size, size), tex, ScaleMode.ScaleToFit);

            float tx = W * 0.05f + size + W * 0.03f, tw = W * 0.92f - tx, ty = H * 0.14f;
            foreach (var b in l.LearnBlocks)
            {
                float bh = _textStyle.CalcHeight(new GUIContent("• " + b), tw);
                GUI.Label(new Rect(tx, ty, tw, bh), "• " + b, _textStyle);
                ty += bh + H * 0.02f;
            }
            ty += H * 0.02f;
            GUI.Label(new Rect(tx, ty, tw, H * 0.06f), $"{l.Scenarios.Count} short drives, then a quick quiz.", _smallStyle);

            float bw = W * 0.2f, bh2 = H * 0.09f, by = H - bh2 - H * 0.03f;
            if (GUI.Button(new Rect(W * 0.05f, by, bw, bh2), Ui.Get("nav.back", "Back"), _buttonStyle)) { LessonSession.End(); SetMode(Mode.LessonMenu); }
            if (!string.IsNullOrEmpty(l.GovUkUrl) && GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bh2), Ui.Get("lessons.highway_code", "Highway Code"), _buttonStyle))
                Application.OpenURL(l.GovUkUrl);
            if (GUI.Button(new Rect(W * 0.95f - bw, by, bw, bh2), Ui.Get("lesson.start_driving", "Start driving"), _buttonStyle))
            {
                SetMode(Mode.Driving);
                LessonSession.StartScenario();
            }
        }

        private void DrawScenarioDone(float W, float H)
        {
            var r = _lastResult;
            var sref = LessonSession.CurrentRef;
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.9f));
            DrawExitLesson(W, H);
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.06f;
            bool passed = sref != null && r.Passed(sref);
            GUI.color = passed ? new Color(0.5f, 1f, 0.6f) : new Color(1f, 0.75f, 0.45f);
            GUI.Label(new Rect(x, y, w, H * 0.08f), passed ? Ui.Get("lessons.well_driven", "Well driven") : "Not quite yet", _bigStyle);
            GUI.color = Color.white;
            y += H * 0.1f;
            if (sref != null) { GUI.Label(new Rect(x, y, w, H * 0.08f), sref.Goal, _textStyle); y += H * 0.09f; }
            var s = r.Summary;
            GUI.Label(new Rect(x, y, w, H * 0.06f), $"Minor {s.Driving}   ·   Serious {s.Serious}   ·   Dangerous {s.Dangerous}   ·   Good {s.Good}", _textStyle);
            y += H * 0.07f;
            if (sref != null) GUI.Label(new Rect(x, y, w, H * 0.06f), $"To pass this drive: no more than {sref.MaxMinor} minor and {sref.MaxSerious} serious faults, and no dangerous faults.", _smallStyle);
            y += H * 0.07f;
            if (!string.IsNullOrEmpty(r.Note)) GUI.Label(new Rect(x, y, w, H * 0.06f), r.Note, _smallStyle);

            float bw = W * 0.2f, bh = H * 0.09f, by = H - bh - H * 0.04f;
            if (s.Groups.Count > 0 && GUI.Button(new Rect(W * 0.5f - bw * 1.6f, by, bw, bh), Ui.Get("lessons.see_faults", "See faults"), _buttonStyle))
            {
                OpenDebrief();
                _debriefReturn = Mode.ScenarioDone;
            }
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bh), Ui.Get("lesson.retry", "Try again"), _buttonStyle))
            {
                SetMode(Mode.Driving);
                LessonSession.StartScenario();
            }
            if (GUI.Button(new Rect(W * 0.5f + bw * 0.6f, by, bw, bh), Ui.Get("nav.next", "Next"), _buttonStyle))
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
            if (_quiz == null || _quiz.Questions.Count == 0) { FinishLesson(true); return; }
            SetMode(Mode.Quiz);
        }

        private void DrawQuiz(float W, float H)
        {
            var q = _quiz.Questions[_quizIndex];
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.95f));
            DrawExitLesson(W, H);
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.05f;
            GUI.Label(new Rect(x, y, w, H * 0.06f), $"Quick quiz: question {_quizIndex + 1} of {_quiz.Questions.Count}", _smallStyle);
            y += H * 0.07f;
            float qh = _textStyle.CalcHeight(new GUIContent(q.Text), w);
            GUI.Label(new Rect(x, y, w, qh), q.Text, _textStyle);
            y += qh + H * 0.04f;
            for (int i = 0; i < q.Options.Count; i++)
            {
                if (_quizChoice >= 0) GUI.color = i == q.AnswerIndex ? new Color(0.5f, 1f, 0.6f) : i == _quizChoice ? new Color(1f, 0.5f, 0.45f) : Color.white;
                GUI.enabled = _quizChoice < 0;
                if (GUI.Button(new Rect(x, y, w, H * 0.09f), q.Options[i], _rowStyle))
                {
                    _quizChoice = i;
                    if (i == q.AnswerIndex) _quizCorrect++;
                }
                GUI.enabled = true;
                GUI.color = Color.white;
                y += H * 0.105f;
            }
            if (_quizChoice < 0) return;
            bool right = _quizChoice == q.AnswerIndex;
            GUI.Label(new Rect(x, y, w, H * 0.12f), (right ? "Correct. " : "Not quite. ") + q.Explanation, _textStyle);
            float bw = W * 0.2f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.9f - bw, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.next", "Next"), _buttonStyle))
            {
                _quizChoice = -1;
                if (++_quizIndex >= _quiz.Questions.Count) FinishLesson(_quizCorrect == _quiz.Questions.Count);
            }
        }

        private void FinishLesson(bool quizAllCorrect)
        {
            _lessonStars = LessonSession.Finish(quizAllCorrect);
            CheckAchievements();
            SetMode(Mode.LessonDone);
        }

        private void DrawLessonDone(float W, float H)
        {
            var l = LessonSession.Lesson;
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.95f));
            DrawExitLesson(W, H);
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.06f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), l != null ? l.Title : Ui.Get("lesson.complete", "Lesson complete"), _bigStyle);
            y += H * 0.1f;
            var stars = new GUIStyle(_bigStyle) { fontSize = Mathf.RoundToInt(H * 0.12f) };
            GUI.color = new Color(1f, 0.85f, 0.3f);
            GUI.Label(new Rect(x, y, w, H * 0.15f), new string('★', _lessonStars) + new string('☆', 3 - _lessonStars), stars);
            GUI.color = Color.white;
            y += H * 0.17f;
            GUI.Label(new Rect(x, y, w, H * 0.06f), _lessonStars switch
            {
                3 => "Perfect: no faults and every quiz answer right.",
                2 => Ui.Get("lessons.passed_for_3_stars_drive_with_no", "Passed. For 3 stars, drive with no faults and get every quiz answer right."),
                1 => Ui.Get("lessons.finished_pass_each_drive_within_", "Finished. Pass each drive within its fault limits for 2 stars."),
                _ => Ui.Get("lessons.not_finished_yet", "Not finished yet."),
            }, _smallStyle);
            y += H * 0.08f;
            if (l != null)
                foreach (var line in l.Recap)
                {
                    GUI.Label(new Rect(x, y, w, H * 0.06f), "• " + line, _textStyle);
                    y += H * 0.07f;
                }

            float bw = W * 0.22f, bh = H * 0.09f, by = H - bh - H * 0.04f;
            if (GUI.Button(new Rect(W * 0.5f - bw - W * 0.01f, by, bw, bh), Ui.Get("lesson.retry", "Try again"), _buttonStyle) && l != null)
            {
                LessonSession.Begin(l);
                SetMode(Mode.LearnCard);
            }
            if (GUI.Button(new Rect(W * 0.5f + W * 0.01f, by, bw, bh), Ui.Get("nav.back_to_lessons", "Back to lessons"), _buttonStyle))
            {
                LessonSession.End();
                OpenLessonMenu();
            }
        }
    }
}
