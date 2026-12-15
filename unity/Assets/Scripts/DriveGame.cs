using System.Collections.Generic;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LToLocal.Game
{
    /// <summary>
    /// The player's drive: car model at a fixed 50 Hz, indicators, chase / driver's-seat cameras,
    /// optional shoulder-check view, the speed rule and HUD. The road, traffic and course-specific
    /// rules come from the <see cref="ICourse"/> component on the same GameObject.
    /// Unity only displays what the engine-free core decides (docs/04 principle 1).
    /// </summary>
    [RequireComponent(typeof(TouchControls))]
    public sealed partial class DriveGame : MonoBehaviour
    {
        public Transform car;
        public Camera chaseCamera;
        public MirrorRig mirrors;
        public FeedbackView feedback;
        public GameObject[] playerIndicatorLeft = new GameObject[0];
        public GameObject[] playerIndicatorRight = new GameObject[0];

        [Header("Chase camera")]
        public float camDistance = 7.5f;
        public float camHeight = 3.2f;
        public float camLookAhead = 6f;

        [Header("Driver's seat camera (UK: driver sits on the RIGHT)")]
        public Vector3 cockpitOffset = new Vector3(0.37f, 1.2f, -0.15f);
        public float cockpitPitch = 0.5f;
        public float cockpitFov = 46f;

        [Header("Optional look over the shoulder (not marked)")]
        public float shoulderYaw = 125f;
        public float shoulderPitch = 2f;
        public float shoulderFov = 55f;
        public Vector3 lookOffsetRight = new Vector3(1.02f, 1.15f, -0.25f);
        public Vector3 lookOffsetLeft = new Vector3(-1.02f, 1.15f, -0.25f);
        public float shoulderTurnSpeed = 6f;

        private enum View { Chase, Cockpit }
        private static View s_view = View.Chase; // remembered across course changes

        private readonly FixedStepClock _clock = new FixedStepClock();
        private readonly CarParams _params = new CarParams();
        private readonly SpeedRule _speedRule = new SpeedRule();
        private readonly SpeedZoneChangeRule _zoneChangeRule = new SpeedZoneChangeRule();
        private readonly SignalCancelRule _signalCancelRule = new SignalCancelRule();
        private readonly CyclistPassingRule _cyclistRule = new CyclistPassingRule();
        private readonly HorsePassingRule _horseRule = new HorsePassingRule();
        private readonly FollowingDistanceRule _gapRule = new FollowingDistanceRule();
        private readonly FollowingDistanceRule _wetGapRule = FollowingDistanceRule.Wet();   // used instead of the two-second rule while it rains
        private readonly List<RoadUser> _roadUsers = new List<RoadUser>();
        private readonly List<RuleEvent> _events = new List<RuleEvent>();
        private ICourse _course;
        private TouchControls _controls;
        private CarState _prev, _curr;

        private int _indicator;
        private float _indicatorStartX, _indicatorStartHeading, _indicatorTime;
        private float _lookBlend;
        private Vector3 _chasePos;
        private GameObject[] _mirrorHousings = new GameObject[0];
        private GameObject _interior;
        private GUIStyle _hudStyle, _signStyle, _buttonStyle, _titleStyle;
        private float _titleUntil, _nextRoadMessage, _crashUntil, _offRoadTime;
        private double _driveStartSim;   // sim time when this drive began: contacts in the first 1.5 s are not crashes (CrashCheck.StartGraceS)
        private string _crashWhat = "";
        private bool _reverse, _bodyHidden;
        private float _groundY;
        private Renderer[] _carRenderers;
        private bool _menuOpen;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            if (!PlayerPrefs.HasKey("save_version")) { PlayerPrefs.SetInt("save_version", 1); PlayerPrefs.Save(); }   // lets a later update recognise old saved progress and carry it over
            Debug.developerConsoleVisible = false;   // development builds otherwise print red error text over the steering wheel; errors still go to the log
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            _controls = GetComponent<TouchControls>();
            _course = GetComponent<ICourse>();

            var housings = new List<GameObject>();
            foreach (Transform c in car) if (c.name.StartsWith("Mirror")) housings.Add(c.gameObject);
            _mirrorHousings = housings.ToArray();
            var interior = car.Find("Interior");
            if (interior != null) _interior = interior.gameObject;
            SetUpAudio();
        }

        /// <summary>Android can close the app without warning once it is in the background: write saved progress to the phone the moment the app is left.</summary>
        private void OnApplicationPause(bool paused) { if (paused) { if (_freeDrive != null) SaveFreeDrive(); SaveLearningTime(); PlayerPrefs.Save(); } }

        private void Start()
        {
            LessonSession.MarkSceneStarted();
            if (chaseCamera != null) GraphicsBoost.Setup(chaseCamera);
            gameObject.AddComponent<CockpitOverlay>().Game = this;
            CarPaint.Apply(car);
            UpdateStreak();
            CheckAchievements();
            PrepareLessonStart();
            ResetDrive();
            if (LessonSession.MockTest && _nav != null && !HazardPlayPending()) OpenPreTest();
            else if (SignDriveSession.Pending != null) { var sd = SignDriveSession.Pending; SignDriveSession.Pending = null; BeginSignDrive(sd); }
            else if (HazardSession.Pending != null) { var clip = HazardSession.Pending; HazardSession.Pending = null; BeginHazardClip(clip); }
            else if (LessonSession.OpenMenuOnLoad) { LessonSession.OpenMenuOnLoad = false; OpenLessonMenu(); }
            else if (NeedsFirstRun && !LessonSession.Active) StartFirstRun();
            else if (!s_homeShown && !LessonSession.Active) OpenHome();   // the app opens on the home screen (once per run; changing map from the driving screen stays on the road)
            OpenDevScreen();   // test builds only: a screenshot shortcut (see DriveGame.DevScreens.cs)
        }

        private readonly SteeringAssistor _assistor = new SteeringAssistor();

        private void ResetDrive()
        {
            _assistor.Reset();
            _curr = _course.StartState;
            _prev = _curr;
            _indicator = 0;
            _speedRule.Reset();
            _zoneChangeRule.Reset();
            _signalCancelRule.Reset();
            _cyclistRule.Reset();
            _horseRule.Reset();
            _gapRule.Reset();
            _wetGapRule.Reset();
            _emergencyStopRule.Reset();
            _course.ResetCourse();
            _reverse = false; _crashUntil = 0;
            _driveStartSim = _clock.SimTime;
            if (feedback != null) feedback.ResetTally();
            _chasePos = Vector3.zero;
            _titleUntil = Time.time + 2.2f;
            ResetRecording();
            StartLessonPart();
        }

        private void Update()
        {
            Diagnostics.Frame(Time.unscaledDeltaTime);
            TrackLearningTime(Time.unscaledDeltaTime);
            if (_mode != Mode.Driving) { UpdatePaused(); return; }
            TrackLessonStop(Time.deltaTime);
            TrackFreeDrive(Time.deltaTime);
            int tap = _controls.ConsumeIndicatorTap();
            if (tap != 0) ToggleIndicator(tap);
            CarControls input = _controls.Read();
            input = new CarControls(input.Steer, input.Throttle, input.Brake, _reverse);
            if (BrokenDown) input = new CarControls(input.Steer, 0, input.Brake, _reverse); // breakdown scenario: no power
            if (Time.time < _crashUntil) input = new CarControls(0, 0, 1, _reverse);          // after a crash the car stays stopped while the message shows
            else if (_crashUntil > 0) { _crashUntil = 0; ResetDrive(); return; }                // then the drive starts again from the beginning
            int steps = _clock.Advance(Time.deltaTime);
            for (int i = 0; i < steps; i++)
            {
                _prev = _curr;
                _course.CapturePrevious();
                // Aim assist: when your turn is roughly right for a line ahead (your lane, a turn, an exit), the game nudges the wheel onto it.
                var driven = _assistor.Apply(_curr, input, _course.SteeringGuide, _params, AssistSetting, _clock.StepSeconds);
                _controls.AssistAmount = Mathf.Abs((float)_assistor.Correction);
                _curr = CarModel.Step(_curr, driven, _params, _clock.StepSeconds);
                double ground = _course.GroundHeight(_curr);
                if (ground > 0.02 && _curr.SpeedMps > 7.0) _curr.SpeedMps = System.Math.Max(7.0, _curr.SpeedMps - 5.0 * _clock.StepSeconds);   // a hump takes the speed off if you cross it fast
                if (!FunMode && _course.KeepOnRoad(ref _curr))   // the grass is out of bounds: the car is held at the road edge and slows
                {
                    _curr.SpeedMps *= 0.75;
                    _offRoadTime += (float)_clock.StepSeconds;
                    if (_offRoadTime > 0.7f && _course.ReturnToRoad(ref _curr))   // stuck at the edge: put the car back on the road, facing the right way
                    {
                        _prev = _curr; _reverse = false; _offRoadTime = 0;
                        _subText = "Back on the road."; _subUntil = Time.time + 2f; _nextRoadMessage = Time.time + 3f;
                    }
                    else if (Time.time > _nextRoadMessage) { _nextRoadMessage = Time.time + 3f; _subText = "Stay on the road."; _subUntil = Time.time + 2f; Haptic.Tick(); }
                }
                else _offRoadTime = Mathf.Max(0f, _offRoadTime - (float)_clock.StepSeconds);

                _events.Clear();
                _course.Step(_clock.StepSeconds, _curr, _clock.SimTime, _indicator, _events);
                CrossingLights.Tick(_clock.SimTime);
                var frame = new DriverFrame(_clock.SimTime, _curr, _indicator);
                _speedRule.OnFrame(frame, _course.SpeedLimitMph(_curr), _events);
                _zoneChangeRule.OnFrame(frame, _course.SpeedLimitMph(_curr), _events);
                _signalCancelRule.OnFrame(frame, _events);
                _course.GetRoadUsers(_roadUsers);
                if (Time.time >= _crashUntil && _clock.SimTime - _driveStartSim >= CrashCheck.StartGraceS && HitSomething(out string hit))
                {
                    _curr = _prev; _curr.SpeedMps = 0;                  // nothing passes through: the car stops where it was
                    if (!FunMode)
                    {
                        _crashUntil = Time.time + 2.6f; _crashWhat = hit; Haptic.Tick();
                        _events.Add(new RuleEvent("GB.CRASH.COLLISION", RuleOutcome.Violation, Severity.Dangerous, _clock.SimTime, $"You hit a {hit}.", "Highway Code rule 126"));
                    }
                }
                _cyclistRule.OnFrame(frame, _roadUsers, _events);
                _horseRule.OnFrame(frame, _roadUsers, _events);
                (_raining ? _wetGapRule : _gapRule).OnFrame(frame, _roadUsers, _events);
                _emergencyStopRule.OnFrame(frame, _events);
                if (FunMode) _events.Clear();   // fun drive: no rules, no faults
                if (_director != null && LessonSession.Lesson != null && _events.Count > 0)
                {
                    // In a lesson drive only the faults the lesson judges count and are announced (stage 0 judges speed only), so the live tally agrees with the result.
                    var judged = LessonRules.JudgedEvents(_events, LessonSession.Lesson, LessonSession.CurrentRef);
                    _events.Clear();
                    _events.AddRange(judged);
                }
                if (_course is WolverhamptonCourse wsc) { var sid = wsc.TakeSpottedSign(); if (sid != null) ShowSignToast(sid); }
                if (_course is WolverhamptonCourse wc) { var cp = wc.TakeFreshCoachPrompt(); if (cp != null && cp.VoiceKey != "voice.coach.junction" && cp.Id != "coach.junction" && PlayerPrefs.GetInt("coach_level", 2) == 2) PlayVoiceKey(cp.VoiceKey); }   // no voice for "junction ahead": it repeated at every junction
                if (feedback != null) foreach (var e in _events) feedback.Push(e);
                foreach (var e in _events) { RuleAudio(e); ShowFaultSubtitle(e); }
                _driveEvents.AddRange(_events);
                if (CheckLessonFailNow(_events)) break;   // a crash or a serious or dangerous fault ends a lesson drive at once
                foreach (var e in _events) if (e.RuleId == EmergencyStopRule.RuleId && e.Outcome == RuleOutcome.GoodPractice) { Counters.Bump("emergency_stops_clean"); CheckAchievements(); }
                RecordStep();
                LessonStep(_clock.StepSeconds);
                if (_mode != Mode.Driving) break;
            }

            if (_course.OutOfBounds(_curr)) ResetDrive();

            float a = (float)_clock.Alpha;
            var pos = new Vector3(Mathf.Lerp((float)_prev.X, (float)_curr.X, a), 0f, Mathf.Lerp((float)_prev.Z, (float)_curr.Z, a));
            float yaw = Mathf.LerpAngle((float)(_prev.Heading * Mathf.Rad2Deg), (float)(_curr.Heading * Mathf.Rad2Deg), a);
            _groundY = Mathf.Lerp(_groundY, (float)_course.GroundHeight(_curr), 1f - Mathf.Exp(-30f * Time.deltaTime));   // over a hump the car rises and falls with it
            pos.y = _groundY;
            car.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));

            UpdateIndicator();
            bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
            IndicatorAudio(blink);
            EngineAudio((float)_curr.SpeedMph, (float)input.Throttle);
            bool hazards = _dash.IsOn(DashControl.HazardLights);   // hazard lights flash both sides
            foreach (var l in playerIndicatorLeft) l.SetActive((_indicator < 0 || hazards) && blink);
            foreach (var l in playerIndicatorRight) l.SetActive((_indicator > 0 || hazards) && blink);
            _course.Render(a, blink);
        }

        /// <summary>
        /// Self-cancel like a real car: after the steering returns from a turn (heading changed by more than 30°
        /// and is now steady), after a lane change (≥ 2.5 m sideways and straight again), or after 20 s.
        /// </summary>
        private void UpdateIndicator()
        {
            if (_indicator == 0) return;
            _indicatorTime += Time.deltaTime;
            float turned = Mathf.Abs(Mathf.DeltaAngle(_indicatorStartHeading, (float)(_curr.Heading * Mathf.Rad2Deg)));
            bool steady = Mathf.Abs((float)_curr.SteerAngleRad) < 0.04f;
            bool movedOver = Mathf.Abs((float)_curr.X - _indicatorStartX) > 2.5f && Mathf.Abs((float)_curr.Heading) < 0.05f && turned < 10f;
            if ((turned > 30f && steady) || movedOver || _indicatorTime > 20f) _indicator = 0;
        }

        private void ToggleIndicator(int side)
        {
            _indicator = _indicator == side ? 0 : side;
            _indicatorStartX = (float)_curr.X;
            _indicatorStartHeading = (float)(_curr.Heading * Mathf.Rad2Deg);
            _indicatorTime = 0f;
        }

        // ---------------- cameras ----------------

        /// <summary>The inside of the car (dashboard, pillars, wheel) in the driver's-seat view, drawn over the road and under the buttons.</summary>
        public bool ShowCockpit => (_mode == Mode.Driving && s_view == View.Cockpit && Mathf.Abs(_lookBlend) < 0.05f)
            || (_mode == Mode.HazardPlay && !_hazChaseView);   // a hazard clip's seat view looks the same as driving from the seat

        /// <summary>
        /// Shows or hides the car's body (everything under the car except the interior). Every camera mode calls this,
        /// not only normal driving: the hazard clip and replay cameras return early from LateUpdate, and without it they
        /// kept whatever the last driving view left (the body showing in the seat view, or hidden in the chase view).
        /// </summary>
        private void SetBodyHidden(bool hide)
        {
            if (hide == _bodyHidden) return;
            _carRenderers ??= car.GetComponentsInChildren<Renderer>(true);
            foreach (var rend in _carRenderers)
                if (rend != null && (_interior == null || !rend.transform.IsChildOf(_interior.transform))) rend.enabled = !hide;
            _bodyHidden = hide;
        }

        private void LateUpdate()
        {
            if (chaseCamera == null) return;
            if (_mode == Mode.Replay) { ReplayCamera(); return; }
            if (_mode == Mode.HazardPlay) { HazardCamera(); return; }

            bool inside = s_view == View.Cockpit && Mathf.Abs(_lookBlend) < 0.05f;
            foreach (var h in _mirrorHousings) if (h.activeSelf == (s_view == View.Cockpit)) h.SetActive(s_view != View.Cockpit);
            if (_interior != null && _interior.activeSelf != inside) _interior.SetActive(inside);
            // From the driver's seat you cannot see your own bonnet poking through the dashboard: hide the car's body (the interior stays).
            SetBodyHidden(s_view == View.Cockpit);

            Vector3 pos;
            Quaternion rot;
            if (s_view == View.Cockpit)
            {
                chaseCamera.nearClipPlane = 0.05f;
                chaseCamera.fieldOfView = Mathf.Min(cockpitFov, 40f);   // about 78 degrees across a wide phone screen, close to what a driver sees through the windscreen
                pos = car.TransformPoint(cockpitOffset);
                rot = car.rotation * Quaternion.Euler(cockpitPitch - _controls.LookPitchDeg * 0.6f, _controls.LookYawDeg, 0f);   // free look: turn your head
            }
            else
            {
                chaseCamera.nearClipPlane = Mathf.Abs(_lookBlend) > 0.05f ? 0.05f : 0.5f;
                chaseCamera.fieldOfView = 60f;
                Vector3 fwd = car.forward;
                Vector3 target = car.position - fwd * camDistance + Vector3.up * camHeight;
                _chasePos = _chasePos == Vector3.zero ? target : Vector3.Lerp(_chasePos, target, 1f - Mathf.Exp(-8f * Time.deltaTime));
                pos = _chasePos;
                rot = Quaternion.LookRotation(car.position + fwd * camLookAhead + Vector3.up * 1.0f - pos);
                if (Mathf.Abs(_controls.LookYawDeg) > 0.1f || Mathf.Abs(_controls.LookPitchDeg) > 0.1f)
                {
                    // Free look: swing the camera round the car (yaw) and raise or lower it (pitch), still looking at the car.
                    Vector3 pivot = car.position + Vector3.up * 1.0f;
                    Vector3 off = Quaternion.AngleAxis(_controls.LookYawDeg, Vector3.up) * (pos - pivot);
                    pos = pivot + off + Vector3.up * (_controls.LookPitchDeg * 0.12f);
                    rot = Quaternion.LookRotation(pivot + fwd * camLookAhead * 0.15f - pos);
                }
            }

            _lookBlend = Mathf.MoveTowards(_lookBlend, _controls.Look, shoulderTurnSpeed * Time.deltaTime);
            if (Mathf.Abs(_lookBlend) > 0.001f)
            {
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Abs(_lookBlend));
                bool right = _lookBlend > 0;
                Vector3 headPos = car.TransformPoint(right ? lookOffsetRight : lookOffsetLeft);
                Quaternion headRot = car.rotation * Quaternion.Euler(shoulderPitch, right ? shoulderYaw : -shoulderYaw, 0f);
                pos = Vector3.Lerp(pos, headPos, t);
                rot = Quaternion.Slerp(rot, headRot, t);
                chaseCamera.fieldOfView = Mathf.Lerp(chaseCamera.fieldOfView, shoulderFov, t);
            }

            chaseCamera.transform.SetPositionAndRotation(pos, rot);
        }

        // ---------------- HUD ----------------

        /// <summary>How many times OnGUI has run: the play-mode smoke test checks it moves, so it cannot pass without the UI really being drawn.</summary>
        public static int GuiCalls;

        private void OnGUI()
        {
            GuiCalls++;
            float W = Screen.width, H = Screen.height;
            _hudStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            _signStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            _buttonStyle ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = true };
            _titleStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            _hudStyle.fontSize = UiScale.Font(H, 0.06f);
            _signStyle.fontSize = UiScale.Font(H, 0.05f);
            _buttonStyle.fontSize = UiScale.Font(H, 0.03f);
            _titleStyle.fontSize = UiScale.Font(H, 0.045f);
            if (LessonSession.ShowLoadCover)
            {
                // A lesson drive is loading its own map: show nothing of the map we are leaving (it flashed up for a second before).
                Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.07f, 0.1f, 1f));
                var loadStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = UiScale.Font(H, 0.045f) };
                loadStyle.normal.textColor = Color.white;
                GUI.Label(new Rect(0, 0, W, H), "Loading your drive...", loadStyle);
                return;
            }
            if (_mode != Mode.Driving) { DrawOverlay(W, H); DrawAchievementToast(W, H); return; }
            Styles(H);   // the shared text styles are otherwise made only by the menu screens: the Controls panel needs them while driving

            if (Time.time < _stopBannerUntil)
            {
                var oldc = GUI.color; GUI.color = new Color(1f, 0.25f, 0.2f, 0.95f);
                GUI.Box(new Rect(W * 0.3f, H * 0.3f, W * 0.4f, H * 0.2f), "STOP!", _hudStyle);
                GUI.color = oldc;
            }

            TouchControls.HudRects.Clear();
            DrawSignToast(W, H);
            DrawAchievementToast(W, H);
            DrawSignDriveHud(W, H);

            // The area hint (a school zone, for example) sits above the speed panel.
            if (_course is IAreaHint ah && ah.AreaHint is string hint)
            {
                var old = GUI.color;
                GUI.color = new Color(1f, 0.78f, 0.2f, 0.95f);
                // Sized from the measured text (the coach's longer lines wrap onto two or three lines): it grows upward from its base and never cuts a line off.
                var hintStyle = new GUIStyle(_buttonStyle) { wordWrap = true, clipping = TextClipping.Clip };
                float hintW = W * 0.44f;
                float hintTextH = FitText(hintStyle, hint, hintW - hintStyle.padding.horizontal - H * 0.02f, H * 0.2f);
                float hintH = Mathf.Max(H * 0.06f, hintTextH + hintStyle.padding.vertical + H * 0.02f);
                GUI.Box(new Rect(W * 0.5f - hintW / 2f, H * 0.70f - hintH, hintW, hintH), hint, hintStyle);
                GUI.color = old;
            }
            if (ShowCockpit) DrawCluster(W, H); else DrawSpeedPanel(W, H);
            DrawIndicatorButtons();
            DrawReverseSwitch(W, H);
            TouchControls.HudRowRect = default;
            DrawDrivingTopBar(W, H);
            DrawDashPanel(W, H);
            if (_dashOpen) _dashOpen = false;
            DrawLessonHud(W, H);
            DrawLessonDoneButton(W, H);
            DrawSubtitle(W, H);
            DrawFreeDriveClock(W, H);
            DrawFaultCards(W, H);
            DrawCrashCard(W, H);
            if (_mapPickerOpen) DrawMapPicker(W, H, _pickerAnchor);

            if (Mathf.Abs(_lookBlend) > 0.6f) DrawWindowFrame(W, H, Mathf.Abs(_lookBlend));
        }

        private static void NextCourse()
        {
            int count = SceneManager.sceneCountInBuildSettings;
            int next = (SceneManager.GetActiveScene().buildIndex + 1) % Mathf.Max(1, count);
            SceneManager.LoadScene(next);
        }

        /// <summary>Dark border so the shoulder view reads as "looking out of the side window".</summary>
        private static void DrawWindowFrame(float W, float H, float strength)
        {
            var c = new Color(0.08f, 0.09f, 0.11f, 0.85f * Mathf.Clamp01((strength - 0.6f) / 0.4f));
            float top = H * 0.30f, bottom = H * 0.22f, side = W * 0.04f;
            Fill(new Rect(0, 0, W, top), c);
            Fill(new Rect(0, H - bottom, W, bottom), c);
            Fill(new Rect(0, top, side, H - top - bottom), c);
            Fill(new Rect(W - side, top, side, H - top - bottom), c);
        }

        private static void Fill(Rect r, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
