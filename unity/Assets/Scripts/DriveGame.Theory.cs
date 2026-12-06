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
            _theory = new TheoryTestSession(TheorySetDef.FromJson(asset.text), System.Environment.TickCount); // a fresh answer order every attempt
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }

        /// <summary>The Exit button for the top right of the question and review screens.</summary>
        private void DrawTheoryExitButton(float x, float w, float y, float H)
        {
            if (GUI.Button(new Rect(x + w * 0.80f, y, w * 0.20f, H * 0.07f), Ui.Get("nav.exit", "Exit"), _buttonStyle)) _theoryConfirmExit = true;
        }

        /// <summary>The "leave this test?" dialog, drawn last so it sits on top (the screen under it is disabled while it is open).</summary>
        private void DrawTheoryExitDialog(float W, float H)
        {
            GUI.enabled = true;
            if (!_theoryConfirmExit) return;
            Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.72f));
            float bw = W * 0.28f, bh = H * 0.12f, cx = W * 0.5f, cy = H * 0.5f;
            GUI.Label(new Rect(W * 0.15f, cy - H * 0.22f, W * 0.7f, H * 0.16f), "Leave this test? Your answers will not be saved.", _textStyle);
            if (GUI.Button(new Rect(cx - bw - W * 0.02f, cy, bw, bh), Ui.Get("theory.keep_going", "Keep going"), _buttonStyle)) _theoryConfirmExit = false;
            GUI.color = new Color(1f, 0.6f, 0.55f);
            if (GUI.Button(new Rect(cx + W * 0.02f, cy, bw, bh), Ui.Get("theory.leave_test", "Leave test"), _buttonStyle)) { _theoryConfirmExit = false; OpenTheoryMenu(); }
            GUI.color = Color.white;
        }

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
                }
            SaveMastery();
            int answered = 0, signQs = 0;
            for (int i = 0; i < _theory.Count; i++) if (_theory.Answers[i] != TheoryTestSession.NoAnswer) { answered++; if (SignMastery.SignOfQuestion(_theory.Set.Questions[i].Id) != null) signQs++; }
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

        private void DrawTheoryMenu(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.95f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), Ui.Get("theory.title", "Theory test practice"), _bigStyle);
            y += H * 0.09f;
            GUI.Label(new Rect(x, y, w, H * 0.1f), "50 questions, 57 minutes. You need 43 right to pass, like the real test. You can change answers and flag questions before you finish.", _smallStyle);
            y += H * 0.11f;

            float rowH = H * 0.08f;
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            _theoryScroll = GUI.BeginScrollView(view, _theoryScroll, new Rect(0, 0, w - 30, (TheorySetCount + TopicSets.Count + 2) * (rowH + 6)));
            for (int n = 1; n <= TheorySetCount; n++)
            {
                int best = TheoryBest(n);
                string result = best < 0 ? Ui.Get("theory.not_tried", "Not tried") : best >= 43 ? $"Best {best}/50  Passed" : $"Best {best}/50";
                if (best >= 43) GUI.color = new Color(0.5f, 1f, 0.6f);
                bool locked = !Ent.CanTakeTheorySet(n);
                if (GUI.Button(new Rect(0, (n - 1) * (rowH + 6), w - 30, rowH), $"Practice test {n}     {(locked ? "Full Licence" : result)}", _rowStyle) && !_scrollBlock) { if (locked) OpenPaywall(); else StartTheory(n); }
                GUI.color = Color.white;
            }
            float ty = TheorySetCount * (rowH + 6);
            if (TopicSets.Count > 0) { GUI.color = new Color(1f, 0.85f, 0.4f); GUI.Label(new Rect(0, ty, w - 30, rowH), Ui.Get("theory.short_tests_by_topic", "Short tests by topic"), _textStyle); GUI.color = Color.white; ty += rowH + 6; }
            if (HazardClips.Count > 0)
            {
                if (GUI.Button(new Rect(0, ty, w - 30, rowH), $"Hazard awareness practice     {HazardClips.Count} clips", _rowStyle) && !_scrollBlock) OpenHazardMenu();
                ty += rowH + 6;
            }
            foreach (var topic in TopicSets)
            {
                if (GUI.Button(new Rect(0, ty, w - 30, rowH), $"{topic.Title}     {topic.Questions.Count} questions", _rowStyle) && !_scrollBlock) StartTopic(topic);
                ty += rowH + 6;
            }
            GUI.EndScrollView();

            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) OpenLessonMenu();
            if (GUI.Button(new Rect(W * 0.9f - bw * 1.4f, H - bh - H * 0.03f, bw * 1.4f, bh), Ui.Get("theory.quick_10", "Quick 10"), _buttonStyle)) StartQuick();
            int due = ReviewDueCount();
            GUI.enabled = due > 0;
            if (GUI.Button(new Rect(W * 0.1f, H - bh - H * 0.03f, bw * 1.2f, bh), due > 0 ? $"Review due ({due})" : "Review: none due", _buttonStyle)) StartReviewDue();
            GUI.enabled = true;
        }

        private void DrawTheory(float W, float H)
        {
            var t = _theory;
            var q = t.Current;
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            GUI.enabled = !_theoryConfirmExit;
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;

            bool low = t.TimeLeftS < 300;
            GUI.Label(new Rect(x, y, w * 0.4f, H * 0.06f), $"Question {t.Index + 1} of {t.Count}{(t.Flags[t.Index] ? "  (flagged)" : "")}", _smallStyle);
            if (low) GUI.color = new Color(1f, 0.5f, 0.45f);
            GUI.Label(new Rect(x + w * 0.42f, y, w * 0.36f, H * 0.06f), $"Time left {TheoryClock(t.TimeLeftS)}", _smallStyle);
            GUI.color = Color.white;
            DrawTheoryExitButton(x, w, y - H * 0.01f, H);
            y += H * 0.07f;

            float qh = _textStyle.CalcHeight(new GUIContent(q.Text), w);
            GUI.Label(new Rect(x, y, w, qh), q.Text, _textStyle);
            y += qh + H * 0.03f;

            // A picture with the question (a sign), when it has one.
            var qTex = SignTexture(q.Image);
            if (qTex != null)
            {
                float ih = H * 0.2f;
                GUI.DrawTexture(new Rect(x + w / 2 - ih / 2, y, ih, ih), qTex, ScaleMode.ScaleToFit);
                y += ih + H * 0.015f;
            }

            var shown = t.ShownOptions(t.Index);
            var shownImages = t.ShownOptionImages(t.Index);
            if (shownImages.Count == shown.Count && shown.Count > 0)
            {
                // The answers are pictures: a grid, two across.
                float cw = (w - W * 0.02f) / 2f, chh = H * 0.2f;
                for (int i = 0; i < shown.Count; i++)
                {
                    var cell = new Rect(x + (i % 2) * (cw + W * 0.02f), y + (i / 2) * (chh + H * 0.015f), cw, chh);
                    bool chosen = t.Answers[t.Index] == i;
                    GUI.color = chosen ? new Color(0.55f, 0.8f, 1f) : Color.white;
                    if (GUI.Button(cell, GUIContent.none, _rowStyle)) t.Choose(i);
                    var tex = SignTexture(shownImages[i]);
                    GUI.color = Color.white;
                    if (tex != null) GUI.DrawTexture(new Rect(cell.x + cell.width * 0.2f, cell.y + cell.height * 0.05f, cell.width * 0.6f, cell.height * 0.9f), tex, ScaleMode.ScaleToFit);
                    GUI.Label(new Rect(cell.x + 6, cell.y + 2, 60, 40), ((char)('A' + i)).ToString(), _textStyle);
                }
            }
            else
            for (int i = 0; i < shown.Count; i++)
            {
                bool chosen = t.Answers[t.Index] == i;
                if (chosen) GUI.color = new Color(0.55f, 0.8f, 1f);
                if (GUI.Button(new Rect(x, y, w, H * 0.09f), $"{(char)('A' + i)}.  {shown[i]}", _rowStyle)) t.Choose(i);
                GUI.color = Color.white;
                y += H * 0.105f;
            }

            float bw = W * 0.18f, bh = H * 0.09f, by = H - bh - H * 0.03f, gap = W * 0.015f;
            float bx = x;
            GUI.enabled = t.Index > 0;
            if (GUI.Button(new Rect(bx, by, bw, bh), Ui.Get("nav.previous", "Previous"), _buttonStyle)) t.Previous();
            GUI.enabled = !_theoryConfirmExit;
            bx += bw + gap;
            if (GUI.Button(new Rect(bx, by, bw, bh), t.Flags[t.Index] ? Ui.Get("theory.unflag", "Unflag") : "Flag", _buttonStyle)) t.ToggleFlag();
            bx += bw + gap;
            if (GUI.Button(new Rect(bx, by, bw, bh), Ui.Get("theory.review", "Review"), _buttonStyle)) { _theoryConfirmFinish = false; SetMode(Mode.TheoryReview); }
            bx += bw + gap;
            if (t.Index < t.Count - 1)
            {
                if (GUI.Button(new Rect(bx, by, bw, bh), Ui.Get("nav.next", "Next"), _buttonStyle)) t.Next();
            }
            else if (GUI.Button(new Rect(bx, by, bw, bh), Ui.Get("theory.finish", "Finish"), _buttonStyle)) { _theoryConfirmFinish = false; SetMode(Mode.TheoryReview); }
            DrawTheoryExitDialog(W, H);
        }

        private void DrawTheoryReview(float W, float H)
        {
            var t = _theory;
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            GUI.enabled = !_theoryConfirmExit;
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w * 0.45f, H * 0.08f), Ui.Get("theory.review_your_answers", "Review your answers"), _bigStyle);
            GUI.Label(new Rect(x + w * 0.46f, y, w * 0.32f, H * 0.06f), $"Time left {TheoryClock(t.TimeLeftS)}", _smallStyle);
            DrawTheoryExitButton(x, w, y, H);
            y += H * 0.09f;
            GUI.Label(new Rect(x, y, w, H * 0.06f), $"{t.AnsweredCount} answered, {t.UnansweredCount} not answered, {t.FlaggedCount} flagged. Tap a number to go back to that question.", _smallStyle);
            y += H * 0.08f;

            int cols = 10;
            float cell = w / cols, ch = H * 0.065f;
            for (int i = 0; i < t.Count; i++)
            {
                int col = i % cols, row = i / cols;
                GUI.color = t.Flags[i] ? new Color(1f, 0.85f, 0.4f) : t.Answers[i] == TheoryTestSession.NoAnswer ? new Color(1f, 0.5f, 0.45f) : new Color(0.55f, 0.8f, 1f);
                if (GUI.Button(new Rect(x + col * cell, y + row * (ch + 4), cell - 4, ch), (i + 1).ToString(), _buttonStyle))
                {
                    t.GoTo(i);
                    SetMode(Mode.Theory);
                }
                GUI.color = Color.white;
            }
            GUI.Label(new Rect(x, y + 5 * (ch + 4) + H * 0.01f, w, H * 0.05f), "Blue: answered     Yellow: flagged     Red: not answered", _smallStyle);

            float bw = W * 0.26f, bh = H * 0.09f, by = H - bh - H * 0.03f;
            if (GUI.Button(new Rect(x, by, bw, bh), Ui.Get("theory.back_to_questions", "Back to questions"), _buttonStyle)) SetMode(Mode.Theory);
            if (!_theoryConfirmFinish)
            {
                if (GUI.Button(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.finish_test", "Finish test"), _buttonStyle)) _theoryConfirmFinish = true;
            }
            else
            {
                GUI.Label(new Rect(x + w * 0.3f, by - H * 0.07f, w * 0.7f, H * 0.06f),
                    t.UnansweredCount > 0 ? $"{t.UnansweredCount} unanswered will count as wrong. Finish now?" : "Finish and see your result?", _smallStyle);
                GUI.color = new Color(0.5f, 1f, 0.6f);
                if (GUI.Button(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.yes_finish", "Yes, finish"), _buttonStyle)) FinishTheory();
                GUI.color = Color.white;
            }
            DrawTheoryExitDialog(W, H);
        }

        private void DrawTheoryResult(float W, float H)
        {
            var t = _theory;
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            GUI.color = t.Passed ? new Color(0.5f, 1f, 0.6f) : new Color(1f, 0.5f, 0.45f);
            GUI.Label(new Rect(x, y, w, H * 0.09f), t.Passed ? $"Passed: {t.Score} out of {t.Count}" : $"Not passed: {t.Score} out of {t.Count}", _bigStyle);
            GUI.color = Color.white;
            y += H * 0.1f;
            string why = t.TimedOut ? "Time ran out. " : "";
            string best = _theoryIsCustom ? "" : $" Best on this test: {TheoryBest(_theorySetNumber)}/{t.Count}.";
            GUI.Label(new Rect(x, y, w, H * 0.06f), $"{why}You needed {t.Set.PassMark}.{best}", _textStyle);
            y += H * 0.08f;

            var topics = t.Topics();
            GUI.Label(new Rect(x, y, w, H * 0.06f), Ui.Get("theory.topics_to_work_on", "Topics to work on"), _textStyle);
            y += H * 0.065f;
            int shown = 0;
            foreach (var tr in topics)
            {
                if (tr.Wrong == 0 || shown >= 5) break;
                string title = Rules.For(tr.RuleId)?.Title;
                GUI.Label(new Rect(x, y, w, H * 0.05f), $"•  {(string.IsNullOrEmpty(title) ? tr.RuleId : title)}: {tr.Correct} of {tr.Total} right", _smallStyle);
                y += H * 0.05f;
                shown++;
            }
            if (shown == 0) GUI.Label(new Rect(x, y, w, H * 0.05f), Ui.Get("theory.nothing_every_answer_was_right", "Nothing. Every answer was right."), _smallStyle);

            float bw = W * 0.24f, bh = H * 0.09f, by = H - bh - H * 0.03f, gap = W * 0.02f;
            GUI.enabled = t.WrongQuestions().Count > 0;
            if (GUI.Button(new Rect(x, by, bw, bh), Ui.Get("theory.see_wrong_answers", "See wrong answers"), _buttonStyle)) { _theoryWrongIndex = 0; SetMode(Mode.TheoryWrong); }
            GUI.enabled = true;
            if (GUI.Button(new Rect(x + bw + gap, by, bw, bh), t.WrongQuestions().Count > 0 ? Ui.Get("theory.practise_wrong", "Practise wrong ones") : (_theoryIsCustom ? "Another 10" : "Try again"), _buttonStyle))
            {
                if (t.WrongQuestions().Count > 0) StartWrongAnswers();
                else if (_theoryIsCustom) StartQuick();
                else StartTheory(_theorySetNumber);
            }
            if (GUI.Button(new Rect(x + 2 * (bw + gap), by, bw, bh), Ui.Get("theory.all_tests", "All tests"), _buttonStyle)) OpenTheoryMenu();
        }

        private void DrawTheoryWrong(float W, float H)
        {
            var t = _theory;
            var wrong = t.WrongQuestions();
            if (wrong.Count == 0) { SetMode(Mode.TheoryResult); return; }
            _theoryWrongIndex = Mathf.Clamp(_theoryWrongIndex, 0, wrong.Count - 1);
            int qi = wrong[_theoryWrongIndex];
            var q = t.Set.Questions[qi];
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.06f), $"Wrong answer {_theoryWrongIndex + 1} of {wrong.Count} (question {qi + 1})", _smallStyle);
            y += H * 0.07f;
            float qh = _textStyle.CalcHeight(new GUIContent(q.Text), w);
            GUI.Label(new Rect(x, y, w, qh), q.Text, _textStyle);
            y += qh + H * 0.03f;
            var shownWrong = t.ShownOptions(qi);
            int right = t.CorrectShownIndex(qi);
            for (int i = 0; i < shownWrong.Count; i++)
            {
                GUI.color = i == right ? new Color(0.5f, 1f, 0.6f) : i == t.Answers[qi] ? new Color(1f, 0.5f, 0.45f) : Color.white;
                string tag = i == right ? "   (right answer)" : i == t.Answers[qi] ? "   (your answer)" : "";
                GUI.Button(new Rect(x, y, w, H * 0.08f), $"{(char)('A' + i)}.  {shownWrong[i]}{tag}", _rowStyle);
                GUI.color = Color.white;
                y += H * 0.092f;
            }
            if (t.Answers[qi] == TheoryTestSession.NoAnswer) { GUI.Label(new Rect(x, y, w, H * 0.05f), Ui.Get("theory.you_did_not_answer_this_one", "You did not answer this one."), _smallStyle); y += H * 0.05f; }
            GUI.Label(new Rect(x, y, w, H * 0.14f), q.Explanation + (q.HighwayCodeRule.Length > 0 ? $"  (Highway Code rule {q.HighwayCodeRule})" : ""), _textStyle);

            float bw = W * 0.2f, bh = H * 0.09f, by = H - bh - H * 0.03f;
            GUI.enabled = _theoryWrongIndex > 0;
            if (GUI.Button(new Rect(x, by, bw, bh), Ui.Get("nav.previous", "Previous"), _buttonStyle)) _theoryWrongIndex--;
            GUI.enabled = true;
            if (GUI.Button(new Rect(W * 0.5f - bw / 2, by, bw, bh), Ui.Get("theory.result", "Result"), _buttonStyle)) SetMode(Mode.TheoryResult);
            GUI.enabled = _theoryWrongIndex < wrong.Count - 1;
            if (GUI.Button(new Rect(x + w - bw, by, bw, bh), Ui.Get("nav.next", "Next"), _buttonStyle)) _theoryWrongIndex++;
            GUI.enabled = true;
        }
    }
}
