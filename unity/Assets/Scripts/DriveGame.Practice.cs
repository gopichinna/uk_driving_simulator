using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Theory "Practice" (revision with instant answers, by category and filter, sessions of 10) and the 20 generated "Mock tests".
    /// The rules live in Rules.Core (TheoryPractice.cs, TheoryPracticeMock.cs); this file keeps the state and draws the screens.
    /// Screens: PracticePick (categories), PracticeFilters (which questions), PracticeQ (a question), PracticeEnd (summary).
    /// </summary>
    public sealed partial class DriveGame
    {
        // ---------------- mock tests (the old "Practice test N") ----------------

        private const int MockCount = 20;
        private List<List<string>> _mockSeries;

        /// <summary>Question pool for practice and mocks: every question in the numbered sets and the topic sets, once each.</summary>
        private List<TheorySetDef.Question> _rvPool;
        /// <summary>The rules behind the questions you missed (no duplicates), for the Get help button.</summary>
        private List<string> WrongRuleIds(IEnumerable<string> ids)
        {
            var rules = new List<string>();
            foreach (var id in ids) if (QuestionPool.TryGetValue(id, out var wq) && wq.RuleId.Length > 0 && !rules.Contains(wq.RuleId)) rules.Add(wq.RuleId);
            return rules;
        }

        private List<TheorySetDef.Question> PracticePool => _rvPool ??= (PoolFileQuestions() is List<TheorySetDef.Question> pf && pf.Count > 0 ? pf : new List<TheorySetDef.Question>(QuestionPool.Values));

        private List<TheorySetDef.Question> _rvPoolFile;
        private bool _rvPoolFileTried;

        /// <summary>The questions in Resources/Content/theory_pool.json (content/quizzes/gb/pool.json), or null if the file is missing or unreadable.</summary>
        private List<TheorySetDef.Question> PoolFileQuestions()
        {
            if (_rvPoolFileTried) return _rvPoolFile;
            _rvPoolFileTried = true;
            var asset = Resources.Load<TextAsset>("Content/theory_pool");
            if (asset == null) return null;
            try
            {
                var set = TheorySetDef.FromJson(asset.text);   // the pool has "questions" plus extra top-level keys, which FromJson ignores
                var l = new List<TheorySetDef.Question>();
                foreach (var q in set.Questions) if (q.Id.Length > 0 && q.Options.Count > 1) l.Add(q);
                _rvPoolFile = l;
            }
            catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Question pool: {e.Message}"); _rvPoolFile = null; }
            return _rvPoolFile;
        }

        /// <summary>20 deterministic mock tests (lists of question ids) built from the pool by the category blueprint.</summary>
        private List<List<string>> MockSeries
        {
            get
            {
                if (_mockSeries != null) return _mockSeries;
                // TODO(Hydrogen R110): when content/quizzes/gb/mock_blueprint.json is copied to Resources/Content/mock/mock_blueprint.json it takes over from the generated blueprint.
                var bpAsset = Resources.Load<TextAsset>("Content/mock/mock_blueprint");
                var blueprint = MockBlueprint.LoadOrDefault(bpAsset != null ? bpAsset.text : null, PracticePool, 50);
                _mockSeries = MockBuilder.BuildSeries(PracticePool, blueprint, MockCount, 20260);
                return _mockSeries;
            }
        }

        /// <summary>
        /// Starts mock test n (1 to 20) in the normal timed test runner: 57 minutes, pass mark 43, no feedback until the end.
        /// TODO(Hydrogen R110): when the hand-built files Resources/Content/mock/mock-NN.json exist they are used instead of the generated test.
        /// </summary>
        private void StartMock(int n)
        {
            TheorySetDef set = null;
            var asset = Resources.Load<TextAsset>($"Content/mock/mock-{n:00}");
            if (asset != null)
            {
                try { set = TheorySetDef.FromJson(asset.text); }
                catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Mock test {n}: {e.Message}"); set = null; }
            }
            if (set == null || set.Questions.Count == 0)
            {
                var series = MockSeries;
                if (n < 1 || n > series.Count) return;
                var byId = new Dictionary<string, TheorySetDef.Question>();
                foreach (var pq in PracticePool) byId[pq.Id] = pq;
                var qs = new List<TheorySetDef.Question>();
                foreach (var id in series[n - 1]) if (byId.TryGetValue(id, out var mq)) qs.Add(mq);
                if (qs.Count == 0) { Debug.LogWarning($"[LToLocal] Mock test {n} has no questions."); return; }
                set = TheorySetDef.FromQuestions($"mock-{n:00}", 43, 57, qs);
            }
            set.SetNumber = n;
            if (set.PassMark <= 0) set.PassMark = 43;
            if (set.TimeLimitMinutes <= 0) set.TimeLimitMinutes = 57;
            _theorySetNumber = n;
            _theoryIsCustom = false;
            _theoryLeave = OpenTheoryMenu; _theoryLeaveLabel = "All tests"; _theoryAgain = () => StartMock(n);
            _theory = new TheoryTestSession(set, System.Environment.TickCount);   // a fresh answer order every attempt
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }

        // ---------------- practice: state ----------------

        private const string PracticeKey = "practice_progress", PracticeHelpHideKey = "practice_help_hide", PracticeNoticeKey = "practice_notice_ok";
        private const int PracticeSessionSize = 10;
        private static readonly PracticeFilter[] PracticeFilterList = { PracticeFilter.All, PracticeFilter.Smart, PracticeFilter.PreviouslyWrong, PracticeFilter.NotYetSeen, PracticeFilter.Flagged };

        private PracticeProgress _rvProgress;
        private PracticeProgress PProgress => _rvProgress ??= PracticeProgress.Parse(PlayerPrefs.GetString(PracticeKey, ""));

        private PracticeSession _rvSession;
        private PracticeSummary _rvSummary;
        private PracticeFilter _rvFilter = PracticeFilter.All;
        private bool[] _rvSel;                       // one flag per category in PracticeCategories.All
        private List<CategorySummary> _rvSums;
        private CategorySummary _rvAllSum;
        private readonly int[] _rvCounts = new int[5];   // questions available per filter
        private bool _rvHint;
        private int _rvPopup;                        // 0 none, 1 "Category selection", 2 "Revision questions"
        private bool _rvDontShow, _rvUnderstand;
        private System.Action _rvLeave;              // where the back arrow of the category screen goes

        private void SavePractice()
        {
            PlayerPrefs.SetString(PracticeKey, PProgress.Serialize());
            PlayerPrefs.Save();
        }

        private void RefreshPracticeSummary()
        {
            _rvSums = PProgress.Summary(PracticePool);
            _rvAllSum = PProgress.SummaryAll(PracticePool);
        }

        private List<string> PracticeSelected()
        {
            var l = new List<string>();
            if (_rvSel == null) return l;
            for (int i = 0; i < PracticeCategories.All.Length; i++) if (_rvSel[i]) l.Add(PracticeCategories.All[i]);
            return l;
        }

        private bool PracticeAnySelected()
        {
            if (_rvSel == null) return false;
            for (int i = 0; i < _rvSel.Length; i++) if (_rvSel[i]) return true;
            return false;
        }

        private static string PracticeCategoryName(string id) => Ui.Get("theory.category." + id, PracticeCategories.DisplayName(id));

        /// <summary>Entry point: the category screen, with the first-time pop-ups. <paramref name="leave"/> is where its back arrow goes.</summary>
        private void OpenPractice(System.Action leave)
        {
            _rvLeave = leave ?? OpenTheoryMenu;
            if (_rvSel == null || _rvSel.Length != PracticeCategories.All.Length)
            {
                _rvSel = new bool[PracticeCategories.All.Length];
                for (int i = 0; i < _rvSel.Length; i++) _rvSel[i] = true;
            }
            RefreshPracticeSummary();
            _rvDontShow = false; _rvUnderstand = false;
            _rvPopup = PlayerPrefs.GetInt(PracticeHelpHideKey, 0) == 0 ? 1 : PlayerPrefs.GetInt(PracticeNoticeKey, 0) == 0 ? 2 : 0;
            SetMode(Mode.PracticePick);
        }

        private void OpenPracticeFilters()
        {
            RefreshPracticeSummary();
            var cats = PracticeSelected();
            for (int i = 0; i < PracticeFilterList.Length; i++)
                _rvCounts[i] = PracticeSession.Build(PracticePool, PProgress, cats, PracticeFilterList[i], int.MaxValue, 0).Count;
            SetMode(Mode.PracticeFilters);
        }

        /// <summary>Starts a session of up to 10 questions. Returns false (and does nothing) if no question fits.</summary>
        private bool StartPracticeSession(PracticeFilter f)
        {
            _rvFilter = f;
            var ids = PracticeSession.Build(PracticePool, PProgress, PracticeSelected(), f, PracticeSessionSize, System.Environment.TickCount);
            if (ids.Count == 0) return false;
            _rvSession = new PracticeSession(PracticePool, ids, PProgress);
            if (_rvSession.IsEmpty) { _rvSession = null; return false; }
            _rvHint = false;
            SetMode(Mode.PracticeQ);
            return true;
        }

        private void FinishPracticeSession()
        {
            _rvSummary = _rvSession.Summary();
            SavePractice();
            SetMode(Mode.PracticeEnd);
        }

        // ---------------- practice: small pieces ----------------

        private void PracticeTickBox(Rect b, bool on)
        {
            Pic(b, UiArt.Tile((int)b.width, (int)b.height, on ? Teal : new Color(0.2f, 0.27f, 0.45f), on ? Teal * 0.85f : new Color(0.16f, 0.22f, 0.38f), b.height * 0.25f));
            if (on) KitIcon(new Rect(b.x + b.width * 0.15f, b.y + b.height * 0.15f, b.width * 0.7f, b.height * 0.7f), "check", Navy);
        }

        /// <summary>A tick box with a label. Returns the new value.</summary>
        private bool PracticeCheck(Rect row, string label, bool value, float H)
        {
            float s = row.height * 0.62f;
            PracticeTickBox(new Rect(row.x, row.y + (row.height - s) / 2f, s, s), value);
            GUI.Label(new Rect(row.x + s * 1.4f, row.y, row.width - s * 1.4f, row.height), label, KitText(H, 0.03f, Color.white));
            return GUI.Button(row, GUIContent.none, GUIStyle.none) ? !value : value;
        }

        /// <summary>The icon for a practice category (an id from PracticeCategories.All, or "all"), from the names UiArt.Icon knows.</summary>
        private static string PracticeCatIcon(string id)
        {
            switch (id)
            {
                case "all": return "layers";
                case "alertness": return "eye";
                case "attitude": return "people";
                case "documents": return "doc";
                case "hazard_awareness": return "triangle";
                case "road_and_traffic_signs": return "sign";
                case "incidents_and_emergencies": return "aid";
                case "other_types_of_vehicle": return "car";
                case "vehicle_handling": return "wheel";
                case "motorway_rules": return "sign";
                case "rules_of_the_road": return "book";
                case "safety_margins": return "clock";
                case "safety_and_your_vehicle": return "gear";
                case "vulnerable_road_users": return "user";
                case "vehicle_loading": return "clipboard";
                default: return "list";
            }
        }

        /// <summary>One category row: an icon, the name, "Answered / Correct / Total", and a tick box at the right end. A selected row has a teal outline. Returns true when tapped.</summary>
        private bool PracticeCatRow(Rect r, string name, CategorySummary s, bool on, float H, string icon)
        {
            if (on) KitOutlined(r, Teal, CardTop, CardBottom, H * 0.02f, 2f);
            else KitCard(r, H);
            float pad = r.height * 0.14f, box = r.height * 0.42f, ic = r.height * 0.52f;
            var tick = new Rect(r.xMax - pad * 1.4f - box, r.y + (r.height - box) / 2f, box, box);
            PracticeTickBox(tick, on);
            KitIcon(new Rect(r.x + pad * 1.2f, r.y + (r.height - ic) / 2f, ic, ic), icon, new Color(1f, 1f, 1f, 0.9f));
            float tx = r.x + pad * 1.2f + ic + pad * 1.1f, tw = tick.x - tx - pad;
            string stats = $"{Ui.Get("theory.practice.answered", "Answered")} {s.Answered} / {Ui.Get("theory.practice.correct", "Correct")} {s.Correct} / {Ui.Get("theory.practice.total", "Total")} {s.Total}";
            float ns = KitFitSize(H, 0.025f, name, tw, true), ss = KitFitSize(H, 0.02f, stats, tw, false);
            GUI.Label(new Rect(tx, r.y + r.height * 0.06f, tw, r.height * 0.48f), name, KitText(H, ns, Color.white, true, TextAnchor.LowerLeft));
            GUI.Label(new Rect(tx, r.y + r.height * 0.54f, tw, r.height * 0.4f), stats, KitText(H, ss, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.UpperLeft));
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        // ---------------- practice: categories ----------------

        private void DrawPracticePick(float W, float H)
        {
            KitBackground(W, H);
            GUI.enabled = _rvPopup == 0;
            if (KitTopBar(W, H, "Practice revision questions", "clipboard", out _)) (_rvLeave ?? OpenTheoryMenu)();
            float x = W * 0.05f, w = W * 0.9f;
            string desc = "Tick the categories you want to practise. Each row shows how many questions you answered, got right, and the total.";
            var descStyle = KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.85f), false, TextAnchor.UpperLeft, true);
            float descW = Mathf.Min(w, W * 0.7f), descH = Mathf.Min(Mathf.Ceil(descStyle.CalcHeight(new GUIContent(desc), descW)) + 2f, H * 0.07f);
            GUI.Label(new Rect(x, H * 0.133f, w, H * 0.05f), Ui.Get("theory.category.help_title", "Category selection"), KitText(H, 0.04f, Color.white, true));
            GUI.Label(new Rect(x, H * 0.185f, descW, descH), desc, descStyle);
            if (_rvSums == null) RefreshPracticeSummary();
            int n = PracticeCategories.All.Length;

            // "All categories" first, then the 14 categories: two columns, filled row by row.
            bool allOn = true;
            for (int i = 0; i < n; i++) if (!_rvSel[i]) { allOn = false; break; }
            float gap = H * 0.008f, colGap = W * 0.014f, colW = (w - colGap) / 2f;
            float top = H * 0.185f + descH + H * 0.012f, bh = H * 0.1f, by = H - bh - H * 0.02f;
            int items = n + 1, gridRows = (items + 1) / 2;
            float rowH = Mathf.Min(H * 0.1f, (by - H * 0.012f - top - gap * (gridRows - 1)) / gridRows);
            for (int k = 0; k < items; k++)
            {
                var r = new Rect(x + (k % 2) * (colW + colGap), top + (k / 2) * (rowH + gap), colW, rowH);
                if (k == 0)
                {
                    if (PracticeCatRow(r, Ui.Get("theory.category.all", "All categories"), _rvAllSum, allOn, H, PracticeCatIcon("all")))
                        for (int i = 0; i < n; i++) _rvSel[i] = !allOn;
                }
                else
                {
                    int ci = k - 1;
                    if (PracticeCatRow(r, PracticeCategoryName(PracticeCategories.All[ci]), _rvSums[ci], _rvSel[ci], H, PracticeCatIcon(PracticeCategories.All[ci]))) _rvSel[ci] = !_rvSel[ci];
                }
            }

            // The bottom bar: how many are selected, and Continue.
            int chosen = 0, cats = 0;
            for (int i = 0; i < n; i++) if (_rvSel[i]) { chosen += _rvSums[i].Total; cats++; }
            var bar = new Rect(x, by, w, bh);
            KitCard(bar, H);
            float bw = w * 0.36f;
            string line1 = cats == 1 ? "1 category selected" : $"{cats} categories selected", line2 = $"({chosen} questions)";
            float lw = w - bw - W * 0.04f;
            GUI.Label(new Rect(x + W * 0.02f, by + bh * 0.08f, lw, bh * 0.45f), line1, KitText(H, KitFitSize(H, 0.026f, line1, lw, true), Color.white, true, TextAnchor.LowerLeft));
            GUI.Label(new Rect(x + W * 0.02f, by + bh * 0.52f, lw, bh * 0.4f), line2, KitText(H, KitFitSize(H, 0.023f, line2, lw, false), new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft));
            GUI.enabled = _rvPopup == 0 && PracticeAnySelected();
            if (KitButton(new Rect(bar.xMax - bw - bh * 0.08f, by + bh * 0.08f, bw, bh * 0.84f), Ui.Get("theory.practice.continue", "Continue"), H, true, "play")) OpenPracticeFilters();
            GUI.enabled = true;
            DrawPracticePopup(W, H);
        }

        /// <summary>The two first-time pop-ups: "Category selection" (with Don't show again), then "Revision questions" (I understand).</summary>
        private void DrawPracticePopup(float W, float H)
        {
            if (_rvPopup == 0) return;
            GUI.enabled = true;
            Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.7f));
            var card = new Rect(W * 0.18f, H * 0.14f, W * 0.64f, H * 0.7f);
            KitCard(card, H, true);
            bool first = _rvPopup == 1;
            string title = first ? Ui.Get("theory.category.help_title", "Category selection") : Ui.Get("theory.practice.notice_title", "Revision questions");
            string body = first
                ? Ui.Get("theory.category.help_body", "Tick the categories you want to practise, or tick All categories. Each row shows how many questions you answered, got right, and the total. Then tap Continue.")
                : Ui.Get("theory.practice.notice_body", "Read each question carefully. Tap Hint if you are stuck. The DVSA does not share its real test questions, and ours are worded differently. Study the Highway Code too.");
            GUI.Label(new Rect(card.x + 30, card.y + H * 0.03f, card.width - 60, H * 0.1f), title, KitText(H, 0.048f, Color.white, true, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(card.x + card.width * 0.07f, card.y + H * 0.15f, card.width * 0.86f, H * 0.28f), body, KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.UpperLeft, true));
            var checkRow = new Rect(card.x + card.width * 0.07f, card.y + H * 0.45f, card.width * 0.6f, H * 0.07f);
            if (first) _rvDontShow = PracticeCheck(checkRow, Ui.Get("theory.practice.dont_show", "Don't show again"), _rvDontShow, H);
            else _rvUnderstand = PracticeCheck(checkRow, Ui.Get("theory.practice.understand", "I understand"), _rvUnderstand, H);
            float bw = card.width * 0.4f, bh = H * 0.09f;
            GUI.enabled = first || _rvUnderstand;
            if (KitButton(new Rect(card.center.x - bw / 2f, card.yMax - bh - H * 0.04f, bw, bh), Ui.Get("theory.practice.popup_continue", "Continue"), H, true, "play"))
            {
                if (first)
                {
                    if (_rvDontShow) { PlayerPrefs.SetInt(PracticeHelpHideKey, 1); PlayerPrefs.Save(); }
                    _rvPopup = PlayerPrefs.GetInt(PracticeNoticeKey, 0) == 0 ? 2 : 0;
                }
                else
                {
                    PlayerPrefs.SetInt(PracticeNoticeKey, 1); PlayerPrefs.Save();
                    _rvPopup = 0;
                }
            }
            GUI.enabled = true;
        }

        // ---------------- practice: filters ----------------

        private bool PracticeFilterRow(Rect r, string icon, Color col, string title, string sub, int count, float H)
        {
            bool ok = count > 0;
            KitCard(r, H);
            float s = r.height * 0.7f;
            KitIconTile(new Rect(r.x + r.height * 0.15f, r.y + (r.height - s) / 2f, s, s), ok ? col : new Color(0.35f, 0.4f, 0.55f), icon, H);
            float tx = r.x + r.height * 1.05f, rightW = r.width * 0.16f;
            GUI.Label(new Rect(tx, r.y + r.height * 0.08f, r.width - tx + r.x - rightW - r.height * 0.3f, r.height * 0.48f), title, KitText(H, 0.032f, ok ? Color.white : new Color(1f, 1f, 1f, 0.5f), true));
            GUI.Label(new Rect(tx, r.y + r.height * 0.5f, r.width - tx + r.x - rightW - r.height * 0.3f, r.height * 0.4f), sub, KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.7f)));
            GUI.Label(new Rect(r.xMax - rightW - r.height * 0.3f, r.y, rightW, r.height), count.ToString(), KitText(H, 0.04f, ok ? TqGold : new Color(1f, 1f, 1f, 0.4f), true, TextAnchor.MiddleRight));
            return GUI.Button(r, GUIContent.none, GUIStyle.none) && ok;
        }

        private void DrawPracticeFilters(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, Ui.Get("theory.practice.title", "Practice"), "book", out _)) { RefreshPracticeSummary(); SetMode(Mode.PracticePick); }
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.05f), Ui.Get("theory.practice.pick_filter", "Choose your questions. Each session has 10."), KitText(H, 0.028f, new Color(1f, 1f, 1f, 0.8f)));
            string[] titles =
            {
                Ui.Get("theory.practice.filter_all", "All questions"), Ui.Get("theory.practice.filter_smart", "Smart mode"), Ui.Get("theory.practice.filter_wrong", "Previously wrong"),
                Ui.Get("theory.practice.filter_new", "Not yet seen"), Ui.Get("theory.practice.filter_flagged", "Flagged"),
            };
            string[] subs =
            {
                Ui.Get("theory.practice.filter_all_sub", "Every question in your categories"), Ui.Get("theory.practice.filter_smart_sub", "Wrong and new questions first"), Ui.Get("theory.practice.filter_wrong_sub", "Questions you last got wrong"),
                Ui.Get("theory.practice.filter_new_sub", "Questions you have not answered yet"), Ui.Get("theory.practice.filter_flagged_sub", "Questions you flagged"),
            };
            string[] icons = { "book", "wheel", "clock", "search", "star" };
            Color[] cols = { new Color(0.25f, 0.5f, 0.95f), new Color(0.15f, 0.65f, 0.4f), new Color(0.9f, 0.35f, 0.35f), new Color(0.15f, 0.65f, 0.7f), new Color(0.85f, 0.65f, 0.15f) };
            float rowH = H * 0.1f, gap = H * 0.014f, y = H * 0.2f;
            for (int i = 0; i < PracticeFilterList.Length; i++)
            {
                if (PracticeFilterRow(new Rect(x, y, w, rowH), icons[i], cols[i], titles[i], subs[i], _rvCounts[i], H)) { if (!StartPracticeSession(PracticeFilterList[i])) OpenPracticeFilters(); return; }
                y += rowH + gap;
            }
        }

        // ---------------- practice: a question ----------------

        private void PracticeInfoCard(float W, float H, string text, float y, Color bar)
        {
            float h = Mathf.Min(H * 0.13f, H * 0.86f - y);
            if (h < H * 0.05f) return;
            var r = new Rect(W * 0.05f, y, W * 0.9f, h);
            TqCard(r, 0, H);
            Fill(new Rect(r.x + 14, r.y + 14, 5f, h - 28f), bar);
            GUI.Label(new Rect(r.x + 32, r.y + 4, r.width - 48, r.height - 8), text, KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.MiddleLeft, true));
        }

        private void DrawPracticeQ(float W, float H)
        {
            var p = _rvSession;
            var q = p != null ? p.Current : null;
            if (q == null) { OpenPracticeFilters(); return; }
            KitBackground(W, H);

            // Top bar: back, "Question i/n", progress line, flag.
            float bh0 = H * 0.105f;
            Fill(new Rect(0, 0, W, bh0), new Color(0.06f, 0.11f, 0.22f));
            Fill(new Rect(0, bh0 - 3f, W, 3f), new Color(1f, 1f, 1f, 0.08f));
            Fill(new Rect(0, bh0 - 3f, W * Mathf.Clamp01((p.Index + 1f) / p.Count), 3f), Teal);
            KitIcon(new Rect(W * 0.015f, bh0 * 0.2f, bh0 * 0.6f, bh0 * 0.6f), "back", Color.white);
            if (GUI.Button(new Rect(0, 0, W * 0.07f, bh0), GUIContent.none, GUIStyle.none)) { SavePractice(); OpenPracticeFilters(); return; }
            GUI.Label(new Rect(W * 0.075f, 0, W * 0.4f, bh0), $"{Ui.Get("theory.practice.question", "Question")} {p.Index + 1}/{p.Count}", KitText(H, 0.04f, Color.white, true));
            float fs = bh0 * 0.7f;
            if (TqTopButton(new Rect(W - W * 0.02f - fs, (bh0 - fs) / 2f, fs, fs), "star", p.IsFlagged, H)) { p.ToggleFlag(); SavePractice(); }

            // The question and its picture.
            float x = W * 0.05f, w = W * 0.9f, pad = H * 0.022f, y = H * 0.13f;
            var qTex = SignTexture(q.Image);
            float img = qTex != null ? H * 0.17f : 0f, tw = w - pad * 2f - (img > 0 ? img + pad : 0f);
            float qsize = 0.034f;
            while (qsize > 0.026f && KitText(H, qsize, Color.white, true, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(q.Text), tw) > H * 0.2f) qsize -= 0.002f;
            float th = KitText(H, qsize, Color.white, true, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(q.Text), tw);
            float ch = Mathf.Max(th, img) + pad * 2f;
            var card = new Rect(x, y, w, ch);
            KitCard(card, H);
            GUI.Label(new Rect(card.x + pad, card.y + pad, tw, th + 4f), q.Text, KitText(H, qsize, Color.white, true, TextAnchor.UpperLeft, true));
            if (qTex != null) GUI.DrawTexture(new Rect(card.xMax - pad - img, card.y + (ch - img) / 2f, img, img), qTex, ScaleMode.ScaleToFit);
            y += ch + H * 0.014f;

            // The answers: green with a tick for the right one, red for a wrong pick, straight after tapping.
            var fb = p.FeedbackAt(p.Index);
            bool answered = fb != null;
            int StateOf(int i) => !answered ? 0 : i == fb.CorrectIndex ? 2 : i == fb.ChosenIndex ? 3 : 0;
            int count = q.Options.Count;
            if (q.OptionImages.Count == count && count > 0)
            {
                float gap = W * 0.016f, cw = (w - gap) / 2f, cellH = H * 0.15f;
                for (int i = 0; i < count; i++)
                {
                    var cell = new Rect(x + (i % 2) * (cw + gap), y + (i / 2) * (cellH + gap * 0.6f), cw, cellH);
                    int st = StateOf(i);
                    TqCard(cell, st, H);
                    var tex = SignTexture(q.OptionImages[i]);
                    if (tex != null) GUI.DrawTexture(new Rect(cell.x + cell.width * 0.22f, cell.y + cell.height * 0.07f, cell.width * 0.56f, cell.height * 0.86f), tex, ScaleMode.ScaleToFit);
                    float d = H * 0.06f; var badge = new Rect(cell.x + H * 0.015f, cell.y + H * 0.015f, d, d);
                    Pic(badge, UiArt.Disc((int)d, st == 0 ? new Color(1f, 1f, 1f, 0.2f) : TqColour(st)));
                    GUI.Label(badge, ((char)('A' + i)).ToString(), KitText(H, 0.032f, st == 0 ? Color.white : Navy, true, TextAnchor.MiddleCenter));
                    if (st == 2) KitIcon(new Rect(cell.xMax - H * 0.07f, cell.y + H * 0.012f, H * 0.055f, H * 0.055f), "check", TqOk);
                    else if (st == 3) GUI.Label(new Rect(cell.xMax - cw * 0.4f - H * 0.015f, cell.y + H * 0.012f, cw * 0.4f, H * 0.05f), QuizCue(3), KitText(H, 0.022f, TqColour(st), true, TextAnchor.MiddleRight));
                    if (!answered && GUI.Button(cell, GUIContent.none, GUIStyle.none)) { p.Answer(i); SavePractice(); }
                }
                y += ((count + 1) / 2) * (cellH + gap * 0.6f);
            }
            else
            {
                float rowH = H * 0.082f, gap = H * 0.011f;
                for (int i = 0; i < count; i++)
                {
                    var row = new Rect(x, y, w, rowH);
                    int st = StateOf(i);
                    string tag = st == 2 ? " " : st == 3 ? QuizCue(3) : "";   // a blank tag keeps room for the tick
                    if (TqOptionRow(row, i, q.Options[i], st, tag, H) && !answered) { p.Answer(i); SavePractice(); }
                    if (st == 2) KitIcon(new Rect(row.xMax - rowH * 0.85f, row.y + rowH * 0.2f, rowH * 0.6f, rowH * 0.6f), "check", TqOk);
                    y += rowH + gap;
                }
            }

            // Under the answers: the explanation and Highway Code rule once answered, otherwise the hint if asked for.
            if (answered) TqExplanation(W, H, q, y + H * 0.004f, fb.Correct);
            else if (_rvHint) PracticeInfoCard(W, H, Ui.Get("theory.practice.hint", "Hint") + ": " + p.Hint, y + H * 0.004f, TqGold);

            // Bottom bar: Previous, Flag, Hint, Next (Finish on the last).
            float bw = W * 0.2f, bh = H * 0.085f, by = H - bh - H * 0.025f, bgap = (w - 4f * bw) / 3f;
            GUI.enabled = p.HasPrevious;
            if (KitButton(new Rect(x, by, bw, bh), Ui.Get("nav.previous", "Previous"), H, false, "back")) { p.Previous(); _rvHint = false; }
            GUI.enabled = true;
            if (KitButton(new Rect(x + (bw + bgap), by, bw, bh), p.IsFlagged ? Ui.Get("theory.practice.unflag", "Unflag") : Ui.Get("theory.practice.flag", "Flag"), H, p.IsFlagged, "star")) { p.ToggleFlag(); SavePractice(); }
            if (KitButton(new Rect(x + 2f * (bw + bgap), by, bw, bh), _rvHint ? Ui.Get("theory.practice.hide_hint", "Hide hint") : Ui.Get("theory.practice.hint", "Hint"), H, _rvHint, "book")) _rvHint = !_rvHint;
            if (p.HasNext) { if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("nav.next", "Next"), H, true, "play")) { p.Next(); _rvHint = false; } }
            else if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.finish", "Finish"), H, true, "check")) FinishPracticeSession();
        }

        // ---------------- practice: summary ----------------

        private void DrawPracticeEnd(float W, float H)
        {
            var s = _rvSummary;
            if (s == null) { OpenPracticeFilters(); return; }
            KitBackground(W, H);
            if (KitTopBar(W, H, Ui.Get("theory.practice.summary", "Practice summary"), "trophy", out _)) OpenPracticeFilters();
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.15f, ph = H * 0.66f;
            var left = new Rect(x, y, w * 0.4f, ph);
            float frac = s.Total > 0 ? (float)s.Score / s.Total : 0f;
            int pctP = Mathf.RoundToInt(frac * 100f);
            DrawResultCard(left, H, s.Score, s.Total, Mathf.RoundToInt(frac * 5f), ResultHeadline(pctP), Time.unscaledTime - _resultOpenedAt);
            if (s.Answered < s.Total)
                GUI.Label(new Rect(left.x, left.yMax + H * 0.004f, left.width, H * 0.05f), $"{s.Answered} {Ui.Get("theory.practice.of", "of")} {s.Total} {Ui.Get("theory.practice.answered_lower", "answered")}", KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleCenter));

            var right = new Rect(left.xMax + W * 0.016f, y, w - left.width - W * 0.016f, H * 0.34f);   // the wrong answers; "what to do next" sits under it
            KitCard(right, H);
            GUI.Label(new Rect(right.x + 28, right.y + 8, right.width - 56, H * 0.065f), Ui.Get("theory.practice.wrong_title", "Questions to look at again"), KitText(H, 0.04f, Color.white, true));
            float ty = right.y + H * 0.085f;
            int shown = 0;
            foreach (var id in s.WrongIds)
            {
                if (shown >= 3) break;
                string text = QuestionPool.TryGetValue(id, out var wq) ? wq.Text : id;
                if (text.Length > 90) text = text.Substring(0, 88).TrimEnd() + "…";
                Fill(new Rect(right.x + 28, ty + 6f, 5f, H * 0.045f), TqBad);
                GUI.Label(new Rect(right.x + 46, ty, right.width - 74, H * 0.065f), text, KitText(H, 0.022f, Color.white, false, TextAnchor.MiddleLeft, true));
                ty += H * 0.07f; shown++;
            }
            if (s.WrongIds.Count > shown) GUI.Label(new Rect(right.x + 28, ty, right.width - 56, H * 0.05f), $"+ {s.WrongIds.Count - shown} {Ui.Get("theory.practice.more", "more")}", KitText(H, 0.026f, TqGold, true));
            if (s.WrongIds.Count == 0) GUI.Label(new Rect(right.x + 28, ty, right.width - 56, H * 0.1f), Ui.Get("theory.nothing_every_answer_was_right", "Nothing. Every answer was right."), KitText(H, 0.03f, TqOk, true, TextAnchor.UpperLeft, true));

            bool practicePass = frac >= 0.8f;
            DrawResultNext(new Rect(right.x, right.yMax + H * 0.012f, right.width, ph - right.height - H * 0.012f), H, ResultNextText("practice", practicePass), ResultHelpText(),
                new (string label, System.Action action)[] { (Ui.Get("result.btn.try_again", "Try again"), () => { if (!StartPracticeSession(_rvFilter)) OpenPracticeFilters(); }) }, ResultHelpButtons(WrongRuleIds(s.WrongIds), Mode.PracticeEnd));

            float bw = W * 0.28f, bh = H * 0.095f, by = H - bh - H * 0.025f;
            if (KitButton(new Rect(x, by, bw, bh), Ui.Get("theory.practice.back", "Back"), H, false, "back")) OpenPracticeFilters();
            if (KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("theory.practice.again", "Practise again"), H, true, "play")) { if (!StartPracticeSession(_rvFilter)) OpenPracticeFilters(); }
        }
    }
}
