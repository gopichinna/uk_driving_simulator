using System.Collections.Generic;
using System.Linq;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// "Practise this next": after a drive or a mock test, for the rules you faulted most (worst first), the quickest ways to fix them: the rule card, flash-cards for that rule,
    /// theory questions on the topic and a short revision sheet. Uses the fault-to-study map (fault_to_study.json).
    /// </summary>
    public sealed partial class DriveGame
    {
        private FaultToStudy _study;
        private Vector2 _practiceScroll;
        private Mode _practiceReturn = Mode.Debrief;
        private readonly Dictionary<string, TheorySetDef> _topicByFile = new Dictionary<string, TheorySetDef>();

        private FaultToStudy Study => _study ??= Load("Content/fault_to_study", FaultToStudy.FromJson, FaultToStudy.Empty);

        private void OpenPracticeNext(Mode back)
        {
            _practiceReturn = back;
            _practiceScroll = Vector2.zero;
            SetMode(Mode.PracticeNext);
        }

        private void DrawPracticeNext(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w, H * 0.08f), "Practise this next", _bigStyle);
            y += H * 0.09f;
            // The faulted rules, worst first, that have a study entry.
            var rules = _summary.Groups.OrderByDescending(g => g.Worst).ThenByDescending(g => g.Faults.Count).Select(g => g.RuleId).Where(id => Study.For(id) != null).Distinct().Take(4).ToList();
            var view = new Rect(x, y, w, H * 0.86f - y);
            _touchScrollRect = view;
            float blockH = H * 0.3f;
            _practiceScroll = GUI.BeginScrollView(view, _practiceScroll, new Rect(0, 0, w - 30, System.Math.Max(1, rules.Count) * (blockH + 10)));
            if (rules.Count == 0) GUI.Label(new Rect(0, 0, w - 30, H * 0.1f), "Nothing to practise: no faults with study links on this drive. Well done.", _textStyle);
            for (int i = 0; i < rules.Count; i++)
            {
                var id = rules[i];
                var e = Study.For(id);
                float by = i * (blockH + 10);
                var text = Rules.For(id);
                GUI.Label(new Rect(0, by, w - 30, H * 0.06f), text != null && text.Title.Length > 0 ? text.Title : id, _textStyle);
                float bw = (w - 30 - W * 0.03f) / 4f, bh = H * 0.1f, bx = 0, byy = by + H * 0.08f;
                if (Explainers.For(id) != null && GUI.Button(new Rect(bx, byy, bw, bh), "Rule card", _buttonStyle) && !_scrollBlock) { _openRuleId = id; _ruleCardReturn = Mode.PracticeNext; SetMode(Mode.RuleCard); }
                bx += bw + W * 0.01f;
                var cards = Deck.Cards.Where(c => e.FlashcardIds.Contains(c.Id)).ToList();
                GUI.enabled = cards.Count > 0;
                if (GUI.Button(new Rect(bx, byy, bw, bh), $"Flash-cards ({cards.Count})", _buttonStyle) && !_scrollBlock) StartFlashCardsFrom(cards);
                GUI.enabled = true;
                bx += bw + W * 0.01f;
                var set = TopicSetFor(e);
                GUI.enabled = set != null;
                if (GUI.Button(new Rect(bx, byy, bw, bh), "Questions", _buttonStyle) && !_scrollBlock) StartTopic(set);
                GUI.enabled = true;
                bx += bw + W * 0.01f;
                string sheet = e.RevisionName.Length > 0 ? ResourceText("Content/revision/" + e.RevisionName) : "";
                GUI.enabled = sheet.Length > 0;
                if (GUI.Button(new Rect(bx, byy, bw, bh), "Revision", _buttonStyle) && !_scrollBlock) OpenTextPage("Revision", sheet, Mode.PracticeNext);
                GUI.enabled = true;
            }
            GUI.EndScrollView();
            float bw2 = W * 0.22f, bh2 = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw2 / 2, H - bh2 - H * 0.03f, bw2, bh2), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(_practiceReturn);
        }

        /// <summary>The theory topic test named in a study entry (the first one that exists in the app).</summary>
        private TheorySetDef TopicSetFor(StudyEntry e)
        {
            foreach (var name in e.TheorySetNames)
            {
                if (_topicByFile.TryGetValue(name, out var cached)) return cached;
                var a = Resources.Load<TextAsset>("Content/theory_topics/" + name);
                if (a == null) continue;
                var set = TheorySetDef.FromJson(a.text);
                if (set.Questions.Count > 0) { _topicByFile[name] = set; return set; }
            }
            return null;
        }

        private void StartFlashCardsFrom(List<FlashCard> cards)
        {
            _flashSession = cards.Take(10).ToList();
            _flashIndex = 0; _flashKnew = 0; _flashFlipped = false;
            SetMode(Mode.Flash);
        }
    }
}
