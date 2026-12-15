using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LToLocal.Game
{
    /// <summary>
    /// The lesson in progress, kept across course scenes (each scenario may use a different course).
    /// Lessons, scenarios, quizzes and diagrams come from the content pack, copied into Resources/Content.
    /// </summary>
    public static class LessonSession
    {
        public const string ProgressKey = "progress_lessons";
        public const string LicenceKey = "progress_licence";
        public const string MockTestId = "gb-s8-mock-test";

        private static List<LessonDef> s_lessons;
        private static LessonProgress s_progress;

        public static LessonDef Lesson { get; private set; }
        public static int ScenarioIndex { get; private set; }
        public static readonly List<ScenarioResult> Results = new List<ScenarioResult>();
        public static bool MockTest { get; private set; }
        /// <summary>Set when a scenario scene should start its scenario; cleared once it has.</summary>
        public static bool ScenarioPending { get; set; }
        private static float s_loadStarted = -100f;
        /// <summary>True from the moment a lesson scene load is requested until the new scene has started: the old scene (whatever map the menu was on) must not be drawn in that gap, so the game covers the screen instead.</summary>
        public static bool LoadingScene { get; private set; }
        public static bool ShowLoadCover => LoadingScene && Time.realtimeSinceStartup - s_loadStarted < 20f;   // the time limit stops a failed load covering the screen forever
        public static void MarkSceneStarted() { LoadingScene = false; }
        /// <summary>Show the lesson menu when the next scene starts.</summary>
        public static bool OpenMenuOnLoad { get; set; }

        public static bool Active => Lesson != null || MockTest;
        public static LessonDef.ScenarioRef CurrentRef => Lesson != null && ScenarioIndex < Lesson.Scenarios.Count ? Lesson.Scenarios[ScenarioIndex] : null;

        public static IReadOnlyList<LessonDef> Lessons
        {
            get
            {
                if (s_lessons != null) return s_lessons;
                s_lessons = new List<LessonDef>();
                foreach (var a in Resources.LoadAll<TextAsset>("Content/lessons"))
                {
                    try { s_lessons.Add(LessonDef.FromJson(a.text)); }
                    catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Lesson {a.name}: {e.Message}"); }
                }
                s_lessons.Sort((x, y) => x.Order.CompareTo(y.Order));
                return s_lessons;
            }
        }

        private static Progression s_progression;
        private static bool s_progressionLoaded;

        /// <summary>Unlock rules from the content pack (null if missing: then each previous stage needs a star on every lesson).</summary>
        public static Progression Progression
        {
            get
            {
                if (s_progressionLoaded) return s_progression;
                s_progressionLoaded = true;
                var a = Resources.Load<TextAsset>("Content/progression");
                if (a != null) s_progression = Progression.FromJson(a.text);
                return s_progression;
            }
        }

        public static LessonProgress Progress => s_progress ??= LessonProgress.Parse(PlayerPrefs.GetString(ProgressKey, ""));

        /// <summary>
        /// Testing switch: every lesson is open, whatever your stars. On by default while the game is in beta; switch it off in Settings
        /// to try the real unlock rules (a stage opens when the one before has the stars it asks for).
        /// </summary>
        public static bool UnlockAll
        {
            get => PlayerPrefs.GetInt("setting_unlock_all", 1) == 1;
            set { PlayerPrefs.SetInt("setting_unlock_all", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        private static readonly System.Collections.Generic.Dictionary<string, int> s_difficulty = new System.Collections.Generic.Dictionary<string, int>();

        /// <summary>1 (easy) to 3 (hard): the hardest of the lesson's scenarios, from the difficulty rating in each scenario file.</summary>
        public static int Difficulty(LessonDef lesson)
        {
            if (lesson.Difficulty >= 1) return System.Math.Min(3, lesson.Difficulty); // rated in the lesson file
            if (s_difficulty.TryGetValue(lesson.Id, out var cached)) return cached;
            int worst = 1;
            foreach (var s in lesson.Scenarios)
            {
                var a = Resources.Load<TextAsset>($"Content/scenarios/{s.Id}");
                if (a == null) continue;
                try
                {
                    if (LToLocal.Sim.MiniJson.Parse(a.text) is System.Collections.Generic.Dictionary<string, object> o && o.TryGetValue("difficulty", out var d) && d is double dd)
                        worst = System.Math.Max(worst, (int)dd);
                }
                catch (System.Exception) { }
            }
            return s_difficulty[lesson.Id] = System.Math.Max(1, System.Math.Min(3, worst));
        }

        private static readonly System.Collections.Generic.Dictionary<string, int> s_minutes = new System.Collections.Generic.Dictionary<string, int>();

        /// <summary>How long the lesson really takes, to the nearest minute: the drives (as long as they actually run, not their safety time limit) plus a minute for the lesson card and the quiz.</summary>
        public static int EstimatedMinutes(LessonDef lesson)
        {
            if (s_minutes.TryGetValue(lesson.Id, out int cached)) return cached;
            double secs = 0; int found = 0;
            foreach (var s in lesson.Scenarios)
            {
                var def = LoadScenario(s.Id);
                if (def == null) continue;
                secs += def.ExpectedSeconds; found++;
            }
            int minutes = found == 0 ? lesson.EstimatedMinutes : System.Math.Max(1, (int)System.Math.Round((secs + 60) / 60.0));
            return s_minutes[lesson.Id] = minutes;
        }

        public static string DifficultyWord(int d) => d <= 1 ? "Easy" : d == 2 ? "Medium" : "Hard";

        public static bool HasLicence => PlayerPrefs.GetInt(LicenceKey, 0) == 1;

        public static ScenarioDef LoadScenario(string id)
        {
            var a = Resources.Load<TextAsset>($"Content/scenarios/{id}");
            return a != null ? ScenarioDef.FromJson(a.text) : null;
        }

        public static QuizDef LoadQuiz(string lessonId)
        {
            var a = Resources.Load<TextAsset>($"Content/quiz/{lessonId}");
            return a != null ? QuizDef.FromJson(a.text) : null;
        }

        public static Texture2D Diagram(string lessonId) => Resources.Load<Texture2D>($"Content/diagrams/{lessonId}");

        public static void Begin(LessonDef lesson)
        {
            Lesson = lesson;
            MockTest = false;
            ScenarioIndex = 0;
            Results.Clear();
        }

        public static void BeginMockTest()
        {
            Lesson = null;
            MockTest = true;
            Results.Clear();
            ScenarioPending = true;
            LoadingScene = true; s_loadStarted = Time.realtimeSinceStartup;
            SceneManager.LoadScene("Wolverhampton");
        }

        /// <summary>Loads the course for the current scenario; the scene picks it up via <see cref="ScenarioPending"/>.</summary>
        public static void StartScenario()
        {
            var r = CurrentRef;
            if (r == null) return;
            ScenarioPending = true;
            LoadingScene = true; s_loadStarted = Time.realtimeSinceStartup;
            SceneManager.LoadScene(SceneFor(r.Course));
        }

        public static void RecordResult(ScenarioResult r)
        {
            Results.Add(r);
            ScenarioIndex++;
            if (IsReview) return;
            var faulted = new List<string>();
            foreach (var g in r.Summary.Groups) faulted.Add(g.RuleId);
            if (faulted.Count > 0) { Reviews.RecordFaults(faulted, Today); SaveReviews(); }
        }

        // ---------------- review drives (spaced repetition of rules you got wrong) ----------------

        public const string ReviewsKey = "progress_reviews", ReviewsDoneKey = "progress_reviews_done";
        private static ReviewSchedule s_reviews;
        private static RuleIndex s_ruleIndex;

        public static bool IsReview { get; private set; }
        public static string ReviewRule { get; private set; } = "";
        public static int Today => (int)(System.DateTime.UtcNow - new System.DateTime(2026, 1, 1)).TotalDays;

        public static ReviewSchedule Reviews
        {
            get
            {
                if (s_reviews != null) return s_reviews;
                var prog = Resources.Load<TextAsset>("Content/progression");
                var (intervals, max) = prog != null ? ReviewSchedule.SettingsFromProgression(prog.text) : (new[] { 1, 3, 7, 14 }, 3);
                s_reviews = ReviewSchedule.Parse(PlayerPrefs.GetString(ReviewsKey, ""), intervals, max);
                return s_reviews;
            }
        }

        public static RuleIndex RuleIndex
        {
            get
            {
                if (s_ruleIndex != null) return s_ruleIndex;
                var a = Resources.Load<TextAsset>("Content/rule_index");
                s_ruleIndex = a != null ? RuleIndex.FromJson(a.text) : RuleIndex.FromJson("{}");
                return s_ruleIndex;
            }
        }

        public static int ReviewsDoneToday
        {
            get
            {
                var parts = PlayerPrefs.GetString(ReviewsDoneKey, "").Split(':');
                return parts.Length == 2 && parts[0] == Today.ToString() && int.TryParse(parts[1], out int n) ? n : 0;
            }
        }

        /// <summary>Rules due for review today that have a playable practice drive.</summary>
        public static List<(string ruleId, RuleIndex.Entry practice)> DueReviews()
        {
            var list = new List<(string, RuleIndex.Entry)>();
            foreach (var id in Reviews.Due(Today, ReviewsDoneToday))
            {
                var e = RuleIndex.PracticeFor(id, x => FindScenario(x.LessonId, x.ScenarioId, out var l, out _) && Playable(l));
                if (e != null) list.Add((id, e));
            }
            return list;
        }

        private static bool FindScenario(string lessonId, string scenarioId, out LessonDef lesson, out LessonDef.ScenarioRef sref)
        {
            lesson = null; sref = null;
            foreach (var l in Lessons)
                if (l.Id == lessonId)
                    foreach (var s in l.Scenarios)
                        if (s.Id == scenarioId) { lesson = l; sref = s; return true; }
            return false;
        }

        /// <summary>Plays one short drive that practises a rule you got wrong.</summary>
        public static void BeginReview(string ruleId, RuleIndex.Entry practice)
        {
            if (!FindScenario(practice.LessonId, practice.ScenarioId, out var lesson, out var sref)) return;
            var single = new LessonDef { Id = lesson.Id, Title = $"Review: {practice.Title}", Stage = lesson.Stage, Order = lesson.Order };
            single.Scenarios.Add(sref);
            Lesson = single;
            MockTest = false;
            ScenarioIndex = 0;
            Results.Clear();
            IsReview = true;
            ReviewRule = ruleId;
            StartScenario();
        }

        /// <summary>Clean on the reviewed rule moves it to the next interval; a fault starts it again.</summary>
        public static bool FinishReview(ScenarioResult r)
        {
            bool clean = r.Completed;
            foreach (var g in r.Summary.Groups) if (g.RuleId == ReviewRule) clean = false;
            Reviews.RecordReview(ReviewRule, clean, Today);
            PlayerPrefs.SetString(ReviewsDoneKey, $"{Today}:{ReviewsDoneToday + 1}");
            SaveReviews();
            End();
            return clean;
        }

        private static void SaveReviews()
        {
            PlayerPrefs.SetString(ReviewsKey, Reviews.Serialize());
            PlayerPrefs.Save();
        }

        public static bool MoreScenarios => Lesson != null && ScenarioIndex < Lesson.Scenarios.Count;

        public static int Finish(bool quizAllCorrect)
        {
            int stars = Stars.For(Lesson, Results, quizAllCorrect);
            if (Progress.Record(Lesson.Id, stars)) Save();
            return stars;
        }

        public static void AwardLicence()
        {
            PlayerPrefs.SetInt(LicenceKey, 1);
            PlayerPrefs.Save();
        }

        public static void End()
        {
            IsReview = false;
            ReviewRule = "";
            Lesson = null;
            MockTest = false;
            ScenarioPending = false;
            Results.Clear();
        }

        public static void ResetAll()
        {
            s_progress = new LessonProgress();
            s_reviews = null;
            End();
        }

        private static void Save()
        {
            PlayerPrefs.SetString(ProgressKey, Progress.Serialize());
            PlayerPrefs.Save();
        }

        /// <summary>Is the course for this lesson's drives in the app yet? (Motorways arrive later.)</summary>
        public static bool Playable(LessonDef lesson)
        {
            foreach (var s in lesson.Scenarios)
                if (!Application.CanStreamedLevelBeLoaded(SceneFor(s.Course))) return false;
            return true;
        }

        /// <summary>Does the stage have at least one lesson whose courses are all in the app?</summary>
        public static bool StagePlayable(int stage)
        {
            foreach (var l in Lessons) if (l.Stage == stage && Playable(l)) return true;
            return false;
        }

        public static string SceneFor(string course) => course switch
        {
            "town" => "Town",
            "two_lane_roundabout" => "TwoLaneRoundabout",
            "roundabout" => "Roundabout",
            "dual_carriageway" => "DualCarriageway",
            "wolverhampton" => "Wolverhampton",
            "wolverhampton-test-area" => "WolverhamptonTestArea",
            "motorway" => "Motorway",
            "m54-j2" => "Motorway",
            "suburb_practice" => "SuburbPractice",
            "rural_practice" => "RuralPractice",
            "ring_road_practice" => "RingRoadPractice",
            "coventry" => "Coventry",
            "birmingham-centre" => "Birmingham",
            "leeds-centre" => "Leeds",
            "queslett_roundabout" => "Queslett",
            _ => "Town",
        };
    }
}
