using UnityEngine;
using LToLocal.Rules;

namespace LToLocal.Game
{
    /// <summary>The result sheet of a mock driving test, laid out like the real one: fault categories down the side, driving, serious and dangerous marks across.</summary>
    public sealed partial class DriveGame
    {
        private Vector2 _sheetScroll;
        private ExaminerFeedback _feedback;
        private ExaminerFeedback Feedback => _feedback ??= Load("Content/feedback_templates", ExaminerFeedback.FromJson, ExaminerFeedback.Empty);
        private Mode _ruleCardReturn = Mode.RulesList;

        private void OpenTestSheet()
        {
            _sheetScroll = Vector2.zero;
            SetMode(Mode.TestSheet);
        }

        private void DrawTestSheet(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.97f));
            var sheet = ResultSheet.From(_summary, Marking);
            float x = W * 0.08f, w = W * 0.84f, y = H * 0.03f;
            GUI.Label(new Rect(x, y, w * 0.6f, H * 0.08f), "Test result sheet", _bigStyle);
            GUI.color = sheet.Passed ? new Color(0.4f, 1f, 0.7f) : new Color(1f, 0.55f, 0.45f);
            GUI.Label(new Rect(x + w * 0.6f, y, w * 0.4f, H * 0.08f), sheet.Passed ? "Practice pass" : "Practice fail", _bigStyle);
            GUI.color = Color.white;
            y += H * 0.085f;
            GUI.Label(new Rect(x, y, w, H * 0.06f), sheet.Verdict, _smallStyle);
            y += H * 0.07f;

            // Column headings.
            float cD = w * 0.15f, cS = w * 0.15f, cX = w * 0.15f, cName = w - cD - cS - cX;
            GUI.color = new Color(1f, 0.85f, 0.4f);
            GUI.Label(new Rect(x, y, cName, H * 0.05f), "Category", _smallStyle);
            GUI.Label(new Rect(x + cName, y, cD, H * 0.05f), "Driving", _smallStyle);
            GUI.Label(new Rect(x + cName + cD, y, cS, H * 0.05f), "Serious", _smallStyle);
            GUI.Label(new Rect(x + cName + cD + cS, y, cX, H * 0.05f), "Dangerous", _smallStyle);
            GUI.color = Color.white;
            y += H * 0.055f;

            float rowH = H * 0.13f;
            var view = new Rect(x, y, w, H * 0.8f - y);
            _touchScrollRect = view;
            if (sheet.Rows.Count == 0)
            {
                GUI.Label(new Rect(x, y, w, H * 0.1f), "No faults. A clean drive.", _textStyle);
            }
            else
            {
                _sheetScroll = GUI.BeginScrollView(view, _sheetScroll, new Rect(0, 0, w - 30, sheet.Rows.Count * (rowH + 4)));
                for (int i = 0; i < sheet.Rows.Count; i++)
                {
                    var r = sheet.Rows[i];
                    var rect = new Rect(0, i * (rowH + 4), w - 30, rowH);
                    // Tap a row for the rule card of its first fault.
                    if (GUI.Button(rect, GUIContent.none, _rowStyle) && !_scrollBlock && r.RuleIds.Count > 0 && Explainers.For(r.RuleIds[0]) != null)
                    {
                        _openRuleId = r.RuleIds[0];
                        _ruleCardReturn = Mode.TestSheet;
                        SetMode(Mode.RuleCard);
                    }
                    float cn = cName - 30;
                    GUI.Label(new Rect(rect.x + 8, rect.y, cn, rowH * 0.5f), r.Label, _textStyle);
                    // The examiner's comment on this category, picked for the worst mark in it.
                    string comment = Feedback.For(r.CategoryId, r.Serious + r.Dangerous > 0 ? Severity.Serious : Severity.Driving, _summary.Groups.Count + i);
                    if (comment.Length > 0) GUI.Label(new Rect(rect.x + 8, rect.y + rowH * 0.45f, cn, rowH * 0.55f), comment, _smallStyle);
                    GUI.Label(new Rect(rect.x + cn, rect.y, cD, rowH * 0.5f), r.Driving > 0 ? r.Driving.ToString() : "-", _textStyle);
                    GUI.color = r.Serious > 0 ? new Color(1f, 0.65f, 0.3f) : Color.white;
                    GUI.Label(new Rect(rect.x + cn + cD, rect.y, cS, rowH * 0.5f), r.Serious > 0 ? r.Serious.ToString() : "-", _textStyle);
                    GUI.color = r.Dangerous > 0 ? new Color(1f, 0.35f, 0.5f) : Color.white;
                    GUI.Label(new Rect(rect.x + cn + cD + cS, rect.y, cX, rowH * 0.5f), r.Dangerous > 0 ? r.Dangerous.ToString() : "-", _textStyle);
                    GUI.color = Color.white;
                }
                GUI.EndScrollView();
            }

            GUI.Label(new Rect(x, H * 0.81f, w, H * 0.06f), $"Total: {sheet.Driving} driving, {sheet.Serious} serious, {sheet.Dangerous} dangerous   ·   tap a row to learn the rule", _smallStyle);
            float bw = W * 0.22f, bh = H * 0.09f;
            if (GUI.Button(new Rect(W * 0.5f - bw * 1.6f, H - bh - H * 0.03f, bw, bh), Ui.Get("nav.back", "Back"), _buttonStyle)) SetMode(Mode.Debrief);
            if (GUI.Button(new Rect(W * 0.5f - bw * 0.4f, H - bh - H * 0.03f, bw * 1.8f, bh), "Practise this next", _buttonStyle)) OpenPracticeNext(Mode.TestSheet);
        }
    }
}
