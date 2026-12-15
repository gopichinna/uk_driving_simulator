using System.Collections.Generic;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// End-of-drive debrief (faults grouped by rule, test-style result), bird's-eye replays of each fault
    /// (6 s before to 3 s after), and the Settings screen. Text comes from the content pack (strings.v0, test marking).
    /// </summary>
    public sealed partial class DriveGame
    {
        private enum Mode { Driving, Debrief, Replay, Settings, LessonMenu, LearnCard, ScenarioDone, Quiz, LessonDone, TheoryMenu, Theory, TheoryReview, TheoryResult, TheoryWrong, PracticePick, PracticeFilters, PracticeQ, PracticeEnd, RulesList, RuleCard, Help, TextPage, FirstRun, SignsHome, SignList, SignCard, TestSheet, HazardMenu, HazardPlay, HazardResult, PreTest, Flash, HcHome, HcLearn, HcList, HcRule, KnowledgeList, PracticeNext, SignDriveList, SignDriveResult, Stopping, Wgf, HazardTestResult, Today, HazardGuide, MyProgress, Achievements, Paywall, Glossary, FreeDriveEnded, History, Home, Category, HazardHelpVideos, HazardAdvice, HcIndex, HcStart, GetStarted }
        private Mode _mode = Mode.Driving;

        private readonly DriveRecorder _recorder = new DriveRecorder();
        private readonly List<RuleEvent> _driveEvents = new List<RuleEvent>();
        private readonly List<ActorPose> _actors = new List<ActorPose>();
        private readonly List<LightState> _recLights = new List<LightState>();
        private double _driveStart, _nextRecord;

        private DriveSummary _summary;
        private RuleEvent _replayEvent;
        private double _replayFrom, _replayTo, _replayTime;
        private Vector2 _scroll;
        private bool _confirmReset;
        private GUIStyle _panelStyle, _textStyle, _smallStyle, _bigStyle, _rowStyle;

        private static UiStrings s_ui;
        private static RuleStrings s_rules;
        private static RuleExplainers s_explainers;
        private static RuleTopics s_topics;
        private static HelpPages s_help, s_judging;
        private static TestMarking s_marking;

        private static UiStrings Ui => s_ui ??= Load("Content/ui", UiStrings.FromJson, UiStrings.Empty);
        private static RuleStrings Rules => s_rules ??= Load("Content/rules", RuleStrings.FromJson, RuleStrings.Empty);
        private static RuleExplainers Explainers => s_explainers ??= Load("Content/explainers", RuleExplainers.FromJson, RuleExplainers.Empty);
        private static RuleTopics Topics => s_topics ??= Load("Content/rule_topics", RuleTopics.FromJson, RuleTopics.Empty);
        private static HelpPages Help => s_help ??= Load("Content/help", HelpPages.FromJson, HelpPages.Empty);
        private static HelpPages Judging => s_judging ??= Load("Content/judging", HelpPages.FromJson, HelpPages.Empty);
        private static TestMarking Marking => s_marking ??= Load("Content/test_marking", TestMarking.FromYaml, new TestMarking());

        private static T Load<T>(string path, System.Func<string, T> parse, T fallback)
        {
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null) return fallback;
            try { return parse(asset.text); }
            catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Could not read {path}: {e.Message}"); return fallback; }
        }

        // ---------------- recording ----------------

        private void ResetRecording()
        {
            _recorder.Clear();
            _driveEvents.Clear();
            _driveStart = _clock.SimTime;
            _nextRecord = _clock.SimTime;
        }

        private void RecordStep()
        {
            if (_clock.SimTime < _nextRecord) return;
            _nextRecord = _clock.SimTime + _recorder.IntervalS;
            _course.Record(_actors, _recLights);
            _recorder.Record(_clock.SimTime, _curr, _indicator, _actors, _recLights);
        }

        // ---------------- modes ----------------

        private void SetMode(Mode m)
        {
            _mode = m;
            bool driving = m == Mode.Driving;
            _controls.enabled = driving;
            if (feedback != null) feedback.enabled = driving;
            if (mirrors != null) mirrors.enabled = driving;
            _confirmReset = false;
            if (m == Mode.PracticeEnd || m == Mode.TheoryResult || m == Mode.HazardResult || m == Mode.HazardTestResult || m == Mode.LessonDone) { _resultOpenedAt = Time.unscaledTime; _resultChimed = false; _resultTab = 0; }
        }

        private void OpenDebrief(bool lessonJudged = false)
        {
            // From a lesson result the list shows the same faults the result counted (stage 0 only judges the rules it lists).
            _summary = DriveSummary.From(lessonJudged ? LessonRules.JudgedEvents(_driveEvents, LessonSession.Lesson, LessonSession.CurrentRef) : _driveEvents, Marking);
            _scroll = Vector2.zero;
            _debriefReturn = Mode.Driving;
            SetMode(Mode.Debrief);
        }

        private void StartReplay(RuleEvent e)
        {
            _replayEvent = e;
            _replayFrom = System.Math.Max(_recorder.StartTime, e.Time - 6);
            _replayTo = System.Math.Min(_recorder.EndTime, e.Time + 3);
            _replayTime = _replayFrom;
            SetMode(Mode.Replay);
        }

        private void UpdatePaused()
        {
            UpdateTheoryClock();
            UpdateTouchScroll();
            if (_mode == Mode.HazardPlay) { UpdateHazardPlay(); return; }
            if (_mode != Mode.Replay) return;
            _replayTime += Time.deltaTime;
            if (_replayTime > _replayTo + 0.8) _replayTime = _replayFrom; // loop, with a short pause at the end
            var f = _recorder.SampleAt(System.Math.Min(_replayTime, _replayTo));
            if (f == null) return;
            car.SetPositionAndRotation(new Vector3((float)f.Player.X, 0f, (float)f.Player.Z), Quaternion.Euler(0f, (float)(f.Player.Heading * Mathf.Rad2Deg), 0f));
            bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
            foreach (var l in playerIndicatorLeft) l.SetActive(f.PlayerIndicator < 0 && blink);
            foreach (var l in playerIndicatorRight) l.SetActive(f.PlayerIndicator > 0 && blink);
            _course.ShowRecorded(f, blink);
        }

        private void ReplayCamera()
        {
            foreach (var h in _mirrorHousings) h.SetActive(true);
            if (_interior != null) _interior.SetActive(false);
            SetBodyHidden(false);   // seen from above: the car must show even if the drive was in the seat view
            chaseCamera.nearClipPlane = 0.3f;
            chaseCamera.fieldOfView = 55f;
            Vector3 fwd = car.forward;
            Vector3 pos = car.position - fwd * 12f + Vector3.up * 26f;
            chaseCamera.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(car.position + fwd * 6f - pos));
        }

        // ---------------- drawing ----------------

        private void Styles(float H)
        {
            _panelStyle ??= new GUIStyle(GUI.skin.box);
            _textStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true };
            _smallStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true, fontStyle = FontStyle.Italic };
            _bigStyle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            _rowStyle ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft, wordWrap = true };
            _textStyle.fontSize = UiScale.Font(H, 0.036f);
            _smallStyle.fontSize = UiScale.Font(H, 0.03f);
            _bigStyle.fontSize = UiScale.Font(H, 0.055f);
            _rowStyle.fontSize = UiScale.Font(H, 0.033f);
            _rowStyle.padding = new RectOffset(Mathf.RoundToInt(H * 0.02f), 8, 6, 6);
        }

        private void DrawOverlay(float W, float H)
        {
            Styles(H);
            switch (_mode)
            {
                case Mode.Debrief: DrawDebrief(W, H); break;
                case Mode.Replay: DrawReplay(W, H); break;
                case Mode.Settings: DrawSettings(W, H); break;
                case Mode.LessonMenu: DrawLessonMenu(W, H); break;
                case Mode.LearnCard: DrawLearnCard(W, H); break;
                case Mode.ScenarioDone: DrawScenarioDone(W, H); break;
                case Mode.Quiz: DrawQuiz(W, H); break;
                case Mode.LessonDone: DrawLessonDone(W, H); break;
                case Mode.TheoryMenu: DrawTheoryMenu(W, H); break;
                case Mode.Theory: DrawTheory(W, H); break;
                case Mode.TheoryReview: DrawTheoryReview(W, H); break;
                case Mode.TheoryResult: DrawTheoryResult(W, H); break;
                case Mode.TheoryWrong: DrawTheoryWrong(W, H); break;
                case Mode.PracticePick: DrawPracticePick(W, H); break;
                case Mode.PracticeFilters: DrawPracticeFilters(W, H); break;
                case Mode.PracticeQ: DrawPracticeQ(W, H); break;
                case Mode.PracticeEnd: DrawPracticeEnd(W, H); break;
                case Mode.RulesList: DrawRulesList(W, H); break;
                case Mode.RuleCard: DrawRuleCard(W, H); break;
                case Mode.Help: DrawHelp(W, H); break;
                case Mode.TextPage: DrawTextPage(W, H); break;
                case Mode.FirstRun: DrawFirstRun(W, H); break;
                case Mode.SignsHome: DrawSignsHome(W, H); break;
                case Mode.SignList: DrawSignList(W, H); break;
                case Mode.SignCard: DrawSignCard(W, H); break;
                case Mode.TestSheet: DrawTestSheet(W, H); break;
                case Mode.HazardMenu: DrawHazardMenu(W, H); break;
                case Mode.HazardHelpVideos: DrawHazardHelpVideos(W, H); break;
                case Mode.HazardAdvice: DrawHazardAdvice(W, H); break;
                case Mode.HazardPlay: DrawHazardPlay(W, H); break;
                case Mode.HazardResult: DrawHazardResult(W, H); break;
                case Mode.HazardTestResult: DrawHazardTestResult(W, H); break;
                case Mode.Today: DrawToday(W, H); break;
                case Mode.MyProgress: DrawMyProgress(W, H); break;
                case Mode.Achievements: DrawAchievements(W, H); break;
                case Mode.Paywall: DrawPaywall(W, H); break;
                case Mode.HazardGuide: DrawHazardGuide(W, H); break;
                case Mode.PreTest: DrawPreTest(W, H); break;
                case Mode.Flash: DrawFlash(W, H); break;
                case Mode.HcHome: DrawHcHome(W, H); break;
                case Mode.HcLearn: DrawHcLearn(W, H); break;
                case Mode.HcIndex: DrawHcIndex(W, H); break;
                case Mode.HcStart: DrawHcStart(W, H); break;
                case Mode.GetStarted: DrawGetStarted(W, H); break;
                case Mode.HcList: DrawHcList(W, H); break;
                case Mode.HcRule: DrawHcRule(W, H); break;
                case Mode.KnowledgeList: DrawKnowledgeList(W, H); break;
                case Mode.PracticeNext: DrawPracticeNext(W, H); break;
                case Mode.Stopping: DrawStopping(W, H); break;
                case Mode.Glossary: DrawGlossary(W, H); break;
                case Mode.FreeDriveEnded: DrawFreeDriveEnded(W, H); break;
                case Mode.History: DrawHistory(W, H); break;
                case Mode.Home: DrawHome(W, H); break;
                case Mode.Category: DrawCategory(W, H); break;
                case Mode.Wgf: DrawWgf(W, H); break;
                case Mode.SignDriveList: DrawSignDriveList(W, H); break;
                case Mode.SignDriveResult: DrawSignDriveResult(W, H); break;
            }
        }

        private static string SeverityWord(Severity s) => s switch
        {
            Severity.Driving => Ui.Get("debrief.minor", "Minor"),
            Severity.Serious => Ui.Get("debrief.serious", "Serious"),
            Severity.Dangerous => Ui.Get("debrief.dangerous", "Dangerous"),
            _ => "",
        };

        private static Color SeverityColour(Severity s) => s switch
        {
            Severity.Driving => new Color(1f, 0.85f, 0.4f),
            Severity.Serious => new Color(1f, 0.65f, 0.30f),       // amber-orange, apart from the magenta-red below even for red-green colour blindness
            Severity.Dangerous => new Color(1f, 0.35f, 0.5f),
            _ => Color.white,
        };

        private string Clock(double t)
        {
            int s = Mathf.Max(0, (int)(t - _driveStart));
            return $"{s / 60}:{s % 60:00}";
        }

        private void DrawDebrief(float W, float H)
        {
            KitBackground(W, H);
            float x = W * 0.05f, w = W * 0.9f;
            var s = _summary;

            // Title band with the result on the right.
            Fill(new Rect(0, 0, W, H * 0.13f), new Color(0.06f, 0.11f, 0.22f));
            Fill(new Rect(0, H * 0.13f - 3f, W, 3f), Teal);
            GUI.Label(new Rect(x, 0, w * 0.6f, H * 0.13f), _mockDebrief ? "Mock test result" : Ui.Get("debrief.title", "Drive debrief"), KitText(H, 0.06f, Color.white, true));
            var res = new Rect(W - x - W * 0.24f, H * 0.025f, W * 0.24f, H * 0.08f);
            Color rc = s.Passed ? new Color(0.15f, 0.7f, 0.4f) : new Color(0.8f, 0.25f, 0.3f);
            KitTint(res, rc, rc * 0.75f, H);
            GUI.Label(res, s.Passed ? Ui.Get("debrief.result.pass", "Practice pass") : Ui.Get("debrief.result.fail", "Practice fail"), KitText(H, 0.034f, Color.white, true, TextAnchor.MiddleCenter));

            // Four count tiles.
            string[] tl = { "Driving faults", "Serious faults", "Dangerous faults", "Good points" };
            int[] tn = { s.Driving, s.Serious, s.Dangerous, s.Good };
            Color[] tc = { new Color(0.85f, 0.6f, 0.1f), new Color(0.85f, 0.4f, 0.1f), new Color(0.8f, 0.2f, 0.3f), new Color(0.15f, 0.65f, 0.4f) };
            float tw = (w - 3 * w * 0.014f) / 4f;
            for (int i = 0; i < 4; i++)
            {
                var tr = new Rect(x + i * (tw + w * 0.014f), H * 0.16f, tw, H * 0.1f);
                KitTint(tr, tc[i], tc[i] * 0.7f, H);
                GUI.Label(new Rect(tr.x + tr.height * 0.3f, tr.y, tr.height, tr.height), tn[i].ToString(), KitText(H, 0.06f, Color.white, true, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(tr.x + tr.height * 1.2f, tr.y, tr.width - tr.height * 1.2f, tr.height), tl[i], KitText(H, 0.028f, Color.white, false, TextAnchor.MiddleLeft, true));
            }
            GUI.Label(new Rect(x, H * 0.275f, w, H * 0.05f), (s.Passed ? Marking.PassSummary : Marking.FailSummary) + " " + Ui.Get("debrief.result.note", "Practice feedback only."), KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleLeft, true));

            float y = H * 0.34f, listH = H * 0.44f;
            var view = new Rect(x, y, w, listH);
            if (s.Groups.Count == 0)
            {
                KitCard(view, H);
                GUI.Label(view, Ui.Get("debrief.no_faults", "No faults recorded on this drive."), KitText(H, 0.038f, Color.white, true, TextAnchor.MiddleCenter));
            }
            else
            {
                float rowH = H * 0.085f, headH = H * 0.06f;
                float content = 0;
                foreach (var g in s.Groups) content += headH + (Explainers.For(g.RuleId) != null ? H * 0.16f : 0) + g.Faults.Count * (rowH + 4) + 8;
                _scroll = GUI.BeginScrollView(view, _scroll, new Rect(0, 0, w - 30, content));
                float cy = 0;
                foreach (var g in s.Groups)
                {
                    string title = Rules.For(g.RuleId)?.Title;
                    GUI.Label(new Rect(0, cy, w - 30, headH), $"{(string.IsNullOrEmpty(title) ? ReadableRuleId(g.RuleId) : title)}  ({SeverityWord(g.Worst)})", KitText(H, 0.036f, SeverityColour(g.Worst), true, TextAnchor.MiddleLeft));
                    cy += headH;
                    var card = Explainers.For(g.RuleId);
                    if (card != null)
                    {
                        // The short "why it matters" card for this rule, so every fault comes with a reason.
                        string note = g.Worst >= Severity.Serious ? card.SeriousNote : card.MinorNote;
                        string text = $"{card.Rule} Why: {card.Why} Common mistake: {card.Mistake}"
                            + (note.Length > 0 ? $" Why this one counted as {SeverityWord(g.Worst).ToLower()}: {note}" : "")
                            + (card.Tip.Length > 0 ? $" Next time: {card.Tip}" : "");
                        GUI.Label(new Rect(H * 0.03f, cy, w - 30 - H * 0.03f, H * 0.16f), text, KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
                        cy += H * 0.16f;
                    }
                    foreach (var e in g.Faults)
                    {
                        var rr = new Rect(H * 0.03f, cy, w - 30 - H * 0.03f, rowH);
                        KitCard(rr, H);
                        GUI.Label(new Rect(rr.x + 16, rr.y, rr.width - 90, rr.height), $"{Clock(e.Time)}   {SeverityWord(e.Severity)}: {e.Message}", KitText(H, 0.026f, Color.white, false, TextAnchor.MiddleLeft, true));
                        KitIcon(new Rect(rr.xMax - H * 0.06f, rr.y + rr.height * 0.25f, rr.height * 0.5f, rr.height * 0.5f), "play", Teal);
                        if (GUI.Button(rr, GUIContent.none, GUIStyle.none)) StartReplay(e);
                        cy += rowH + 4;
                    }
                    cy += 8;
                }
                GUI.EndScrollView();
                GUI.Label(new Rect(x, y + listH, w, H * 0.045f), Ui.Get("debrief.tap_to_replay", "Tap any fault to watch a replay."), KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.MiddleLeft));
            }

            float bw = W * 0.2f, bh = H * 0.09f, by = H - bh - H * 0.025f;
            if (_mockDebrief && s.Passed)
                GUI.Label(new Rect(x, by - H * 0.06f, w, H * 0.05f), "You earned the Full Licence (practice) badge. Book your real test when your instructor agrees.", KitText(H, 0.026f, new Color(0.5f, 1f, 0.6f), true, TextAnchor.MiddleLeft));
            if (_debriefReturn != Mode.Driving)
            {
                if (KitButton(new Rect(W * 0.5f - bw / 2, by, bw, bh), Ui.Get("nav.back", "Back"), H, true, "back")) SetMode(_debriefReturn);
                return;
            }
            if (_mockDebrief)
            {
                if (KitButton(new Rect(W * 0.5f - bw * 1.6f, by, bw, bh), "Result sheet", H, false)) OpenTestSheet();
                if (KitButton(new Rect(W * 0.5f - bw / 2, by, bw, bh), Ui.Get("nav.back_to_lessons", "Back to lessons"), H, true, "back")) { _mockDebrief = false; LessonSession.End(); SetMode(Mode.Driving); ResetDrive(); OpenLessonMenu(); }
                if (KitButton(new Rect(W * 0.5f + bw * 0.6f, by, bw, bh), "Learn to Drive", H, false)) { _mockDebrief = false; LessonSession.End(); SetMode(Mode.Driving); ResetDrive(); OpenCategory("drive"); }
                return;
            }
            if (_summary.Groups.Count > 0 && KitButton(new Rect(W * 0.5f - bw * 2.1f, by, bw, bh), "Practise next", H, false)) OpenPracticeNext(Mode.Debrief);
            GUI.Label(new Rect(W * 0.1f, by - H * 0.06f, W * 0.8f, H * 0.05f), "Start again puts the car back at the start with fresh results. Keep driving carries on from where you are.", KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.MiddleCenter));
            if (KitButton(new Rect(W * 0.5f - bw - W * 0.01f, by, bw, bh), "Start again", H, true, "play")) { SetMode(Mode.Driving); ResetDrive(); }
            if (KitButton(new Rect(W * 0.5f + W * 0.01f, by, bw, bh), Ui.Get("debrief.keep_driving", "Keep driving"), H, false)) SetMode(Mode.Driving);
            if (KitButton(new Rect(W * 0.5f + bw + W * 0.03f, by, bw, bh), "Learn to Drive", H, false)) { LessonSession.End(); _director = null; _nav = null; SetMode(Mode.Driving); ResetDrive(); OpenCategory("drive"); }
        }

        private void DrawReplay(float W, float H)
        {
            var e = _replayEvent;
            var text = Rules.For(e.RuleId);
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.03f, h = H * 0.3f;
            Fill(new Rect(x - 10, y - 6, w + 20, h), new Color(0.05f, 0.06f, 0.08f, 0.82f));
            GUI.color = SeverityColour(e.Severity);
            GUI.Label(new Rect(x, y, w, H * 0.06f), $"{SeverityWord(e.Severity)}: {(text != null && text.Title.Length > 0 ? text.Title : ReadableRuleId(e.RuleId))}", _textStyle);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, y + H * 0.06f, w, H * 0.09f), e.Message, _textStyle);
            if (text != null)
                GUI.Label(new Rect(x, y + H * 0.15f, w, H * 0.1f), $"{text.Why} {text.Tip}", _smallStyle);
            GUI.Label(new Rect(x, y + H * 0.245f, w, H * 0.05f), e.Source, _smallStyle);

            double rel = _replayTime - e.Time;
            string when = rel < -0.2 ? $"{-rel:0.0} s before" : rel < 0.6 ? Ui.Get("debrief.this_moment", "This moment") : $"{rel:0.0} s after";
            GUI.Box(new Rect(W * 0.5f - H * 0.25f, H * 0.36f, H * 0.5f, H * 0.07f), when, _hudStyle);

            float bw = W * 0.2f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("debrief.replay_close", "Close replay"), _buttonStyle))
                SetMode(Mode.Debrief);
        }

        public const string AssistKey = "settings_assist";
        /// <summary>Steering help: Full (default, the car follows your lane, turn or exit), Light (half), or Off (you steer alone).</summary>
        public static AssistLevel AssistSetting
        {
            get => (AssistLevel)PlayerPrefs.GetInt(AssistKey, (int)AssistLevel.Full);
            set { PlayerPrefs.SetInt(AssistKey, (int)value); PlayerPrefs.Save(); }
        }

        /// <summary>Clears saved progress (everything except settings). Lessons will store progress under "progress_" keys.</summary>
        private static void ResetProgress()
        {
            PlayerPrefs.DeleteKey("coach_fade"); PlayerPrefs.DeleteKey("theory_review"); PlayerPrefs.DeleteKey("flash_review"); PlayerPrefs.DeleteKey("flash_known");
            float sens = TouchControls.SteeringSensitivity;
            bool sound = SoundOn, voice = VoiceOn;
            var assist = AssistSetting;
            // What must survive a reset: the purchase (a paying learner must never lose the Full Licence) and every setting.
            string[] keepInts = { LocalPurchaseProvider.Key, "text_size", "left_handed", "steer_buttons", "mirrors_on", "haptics", "setting_unlock_all", "subtitles", "experience", "daily_budget_min", "save_version", "coach_level" };
            var kept = new System.Collections.Generic.Dictionary<string, int>();
            foreach (var k in keepInts) if (PlayerPrefs.HasKey(k)) kept[k] = PlayerPrefs.GetInt(k);
            string learningTimeKept = PlayerPrefs.GetString("learning_time", "");
            string freeDriveUsed = PlayerPrefs.GetString("free_drive", "");   // a reset must not give back today's free drive minutes
            PlayerPrefs.DeleteAll();
            foreach (var kv in kept) PlayerPrefs.SetInt(kv.Key, kv.Value);
            if (freeDriveUsed.Length > 0) PlayerPrefs.SetString("free_drive", freeDriveUsed);
            if (learningTimeKept.Length > 0) PlayerPrefs.SetString("learning_time", learningTimeKept);   // time spent is not progress: a reset keeps it
            AssistSetting = assist;
            TouchControls.SteeringSensitivity = sens;
            SoundOn = sound;
            VoiceOn = voice;
            LessonSession.ResetAll();
        }
    }
}
