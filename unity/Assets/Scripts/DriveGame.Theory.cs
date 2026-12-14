using System.Linq;
using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Mock theory test: pick one of the ready-made 50-question sets, answer against the clock (57 minutes, pass mark 43),
    /// flag and review, then see the score, the weakest topics and every wrong answer explained.
    /// Questions and marking live in Rules.Core (TheoryTestSession); this file only draws them.
    /// </summary>
    public sealed partial class DriveGame
    {
        private const int TheorySetCount = 10;
        private TheoryTestSession _theory;
        private int _theorySetNumber, _theoryWrongIndex;
        private bool _theoryConfirmFinish, _theoryConfirmExit;
        private System.Action _theoryLeave, _theoryAgain;   // where "leave" and the result's last button go, and what "try again" does: they depend on where the test was started from
        private string _theoryLeaveLabel = "All tests";
        private Vector2 _theoryScroll;

        private static string BestKey(int set) => $"theory_best_{set}";
        private static int TheoryBest(int set) => PlayerPrefs.GetInt(BestKey(set), -1);

        private void OpenTheoryMenu()
        {
            _theory = null;
            _theoryScroll = Vector2.zero;
            SetMode(Mode.TheoryMenu);
        }

        private void StartTheory(int setNumber)
        {
            var asset = Resources.Load<TextAsset>($"Content/theory/set-{setNumber:00}");
            if (asset == null) { Debug.LogWarning($"[LToLocal] Theory set {setNumber} not found."); return; }
            _theorySetNumber = setNumber;
            _theoryIsCustom = false;
            _theoryLeave = OpenTheoryMenu; _theoryLeaveLabel = "All tests"; _theoryAgain = () => StartTheory(setNumber);
            _theory = new TheoryTestSession(TheorySetDef.FromJson(asset.text), System.Environment.TickCount); // a fresh answer order every attempt
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }

        /// <summary>The Exit button for the top right of the question and review screens.</summary>
        private readonly Dictionary<string, Texture2D> _signTextures = new Dictionary<string, Texture2D>();

        /// <summary>A sign picture from the signs folder (Resources/Content/signs/&lt;name&gt;), or null if there is none.</summary>
        private Texture2D SignTexture(string file)
        {
            if (string.IsNullOrEmpty(file)) return null;
            if (_signTextures.TryGetValue(file, out var t)) return t;
            t = Resources.Load<Texture2D>("Content/signs/" + System.IO.Path.GetFileNameWithoutExtension(file));
            _signTextures[file] = t;
            return t;
        }

        private const string ReviewKey = "theory_review";
        private QuestionReview _qReview;
        private Dictionary<string, TheorySetDef.Question> _questionPool;

        private QuestionReview QReview => _qReview ??= QuestionReview.Parse(PlayerPrefs.GetString(ReviewKey, ""));

        /// <summary>Every question in the numbered tests and the topic tests, by id, so a question that is due for review can be found again.</summary>
        private Dictionary<string, TheorySetDef.Question> QuestionPool
        {
            get
            {
                if (_questionPool != null) return _questionPool;
                _questionPool = new Dictionary<string, TheorySetDef.Question>();
                for (int n = 1; n <= TheorySetCount; n++)
                {
                    var a = Resources.Load<TextAsset>($"Content/theory/set-{n:00}");
                    if (a != null) foreach (var q in TheorySetDef.FromJson(a.text).Questions) _questionPool[q.Id] = q;
                }
                foreach (var set in TopicSets) foreach (var q in set.Questions) _questionPool[q.Id] = q;
                var poolFile = PoolFileQuestions();   // the practice pool and mock tests (Practice.cs), so review can find their questions
                if (poolFile != null) foreach (var q in poolFile) _questionPool[q.Id] = q;
                return _questionPool;
            }
        }

        private int ReviewDueCount()
        {
            int n = 0;
            foreach (var id in QReview.Due(LessonSession.Today, 1000)) if (QuestionPool.ContainsKey(id)) n++;
            return n;
        }

        /// <summary>A session of the questions that are due: the ones you got wrong, coming back at growing gaps (tomorrow, 3, 7, 14, 30 days).</summary>
        private void StartReviewDue()
        {
            _theoryLeave = () => OpenCategory("theory"); _theoryLeaveLabel = "Theory Test"; _theoryAgain = StartReviewDue;
            var questions = new List<TheorySetDef.Question>();
            foreach (var id in QReview.Due(LessonSession.Today, 20)) if (QuestionPool.TryGetValue(id, out var q)) questions.Add(q);
            if (questions.Count == 0) return;
            _theorySetNumber = 0;
            _theoryIsCustom = true;
            _theory = new TheoryTestSession(TheorySetDef.FromQuestions("review-due", (int)System.Math.Ceiling(questions.Count * 0.9), System.Math.Max(5, questions.Count), questions), System.Environment.TickCount);
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }

        private void RecordTheoryForReview()
        {
            for (int i = 0; i < _theory.Count; i++)
                if (_theory.Answers[i] != TheoryTestSession.NoAnswer)
                {
                    QReview.Record(_theory.Set.Questions[i].Id, _theory.IsCorrect(i), LessonSession.Today);
                    string signId = SignMastery.SignOfQuestion(_theory.Set.Questions[i].Id);   // a sign question also trains that sign's mastery
                    if (signId != null) Mastery.Answer(signId, _theory.IsCorrect(i), LessonSession.Today);
                    if (signId != null && _theory.IsCorrect(i) && (Signs.Find(signId)?.ConfusedWith.Count ?? 0) > 0) Counters.AddToSet("lookalikes_cleared", signId);   // picked the right sign when look-alikes were among the answers
                }
            SaveMastery();
            int answered = 0, signQs = 0;
            for (int i = 0; i < _theory.Count; i++) if (_theory.Answers[i] != TheoryTestSession.NoAnswer) { answered++; if (SignMastery.SignOfQuestion(_theory.Set.Questions[i].Id) != null) signQs++; }
            {
                string setTitle = _theoryIsCustom ? (_theory.Set.Id.StartsWith("signs-quiz") ? "Signs: " + (_signQuizGroup.Length > 0 ? _signQuizGroup : "mixed") : _theory.Set.Id == "review-due" ? "Questions due for review" : _theory.Set.Id.StartsWith("quick") ? "Quick 10" : (_theory.Set.Title.Length > 0 ? _theory.Set.Title : "Practice questions")) : $"Mock test {_theorySetNumber}";
                LogActivity(_theoryIsCustom ? "quiz" : "theory", setTitle, $"{_theory.Score}/{_theory.Count}", _theory.Passed ? 1 : 0);
            }
            if (_theory.Set.Id == "review-due") Counters.Bump("theory_questions_reviewed", answered);
            if (_signQuizGroup.Length > 0 && signQs == _theory.Count && _theory.Count >= 4 && _theory.Score * 10 >= _theory.Count * 8) Counters.AddToSet("sign_quizzes_passed", _signQuizGroup);   // 80% or more on a themed sign quiz
            _signQuizGroup = "";
            PlayerPrefs.SetString(ReviewKey, QReview.Serialize());
            PlayerPrefs.Save();
        }

        private const int QuickCount = 10;
        private List<TheorySetDef> _topicSets;

        /// <summary>The topic sets (signalled crossings, bus and cycle lanes, and so on): one short test per topic.</summary>
        private List<TheorySetDef> TopicSets
        {
            get
            {
                if (_topicSets != null) return _topicSets;
                _topicSets = new List<TheorySetDef>();
                foreach (var a in Resources.LoadAll<TextAsset>("Content/theory_topics"))
                {
                    try { var s = TheorySetDef.FromJson(a.text); if (s.Questions.Count > 0) _topicSets.Add(s); }
                    catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Theory topic {a.name}: {e.Message}"); }
                }
                _topicSets.Sort((x, y) => string.CompareOrdinal(x.Title, y.Title));
                return _topicSets;
            }
        }

        private void StartTopic(TheorySetDef set)
        {
            _theoryLeave = OpenTheoryMenu; _theoryLeaveLabel = "All tests"; _theoryAgain = () => StartTopic(set);
            _theorySetNumber = 0;
            _theoryIsCustom = true;
            _theory = new TheoryTestSession(TheorySetDef.FromQuestions(set.Id, (int)System.Math.Ceiling(set.Questions.Count * 0.9), System.Math.Max(5, set.Questions.Count), set.Questions), System.Environment.TickCount);
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }
        private bool _theoryIsCustom;   // quick test or practising wrong answers (no saved best score)

        private TheorySetDef LoadAllSets()
        {
            var sets = new List<TheorySetDef>();
            for (int n = 1; n <= TheorySetCount; n++)
            {
                var a = Resources.Load<TextAsset>($"Content/theory/set-{n:00}");
                if (a != null) sets.Add(TheorySetDef.FromJson(a.text));
            }
            return TheorySetDef.Quick(sets, QuickCount, System.Environment.TickCount);
        }

        /// <summary>A quick test of 10 random questions from all the tests.</summary>
        private void StartQuick()
        {
            var set = LoadAllSets();
            if (set.Questions.Count == 0) return;
            _theoryLeave = () => OpenCategory("theory"); _theoryLeaveLabel = "Theory Test"; _theoryAgain = StartQuick;
            _theorySetNumber = 0;
            _theoryIsCustom = true;
            _theory = new TheoryTestSession(set, System.Environment.TickCount);
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }

        private void StartWrongAnswers()
        {
            var set = _theory.WrongAnswersSet();
            if (set.Questions.Count == 0) return;
            _theoryIsCustom = true;
            _theory = new TheoryTestSession(set, System.Environment.TickCount);
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }

        /// <summary>Called every frame outside driving: runs the test clock.</summary>
        private void UpdateTheoryClock()
        {
            if (_theory == null || _theory.Finished) return;
            if (_mode != Mode.Theory && _mode != Mode.TheoryReview) return;
            _theory.Tick(Time.unscaledDeltaTime);
            if (_theory.Finished) FinishTheory();
        }

        private void FinishTheory()
        {
            _theory.Finish();
            RecordTheoryForReview();
            if (!_theoryIsCustom && _theory.Score > TheoryBest(_theorySetNumber))
            {
                PlayerPrefs.SetInt(BestKey(_theorySetNumber), _theory.Score);
                PlayerPrefs.Save();
            }
            _theoryWrongIndex = 0;
            CheckAchievements();
            SetMode(Mode.TheoryResult);
        }

        private static string TheoryClock(double s)
        {
            int t = Mathf.Max(0, Mathf.CeilToInt((float)s));
            return $"{t / 60}:{t % 60:00}";
        }

        private bool _theoryReviewAll;

    }
}
