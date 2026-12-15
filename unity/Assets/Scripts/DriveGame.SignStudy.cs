using System.Linq;
using System.Collections.Generic;
using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The sign "Study path": twelve ordered groups of about ten signs (Content/sign_study_path.json), each with a quiz of ten questions. Nothing is locked:
    /// open a group to see its signs, then "Quiz this group" runs its questions like any short theory test and ends in the shared result card.
    /// </summary>
    public sealed partial class DriveGame
    {
        private sealed class StudyGroupDef
        {
            public string Id = "", Title = "", Summary = "";
            public int Order;
            public List<string> SignIds = new List<string>();
            public List<TheorySetDef.Question> Quiz = new List<TheorySetDef.Question>();
        }

        private List<StudyGroupDef> _studyPath;
        private StudyGroupDef _studyGroup;      // the group whose sign list is open (null for every other list)
        private bool _signStudyView;            // the Signs home is showing the study path instead of the usual groups

        private static object JGet(object d, string k) { var m = d as System.Collections.IDictionary; return m != null && m.Contains(k) ? m[k] : null; }
        private static string JStr(object d, string k) => JGet(d, k) as string ?? "";
        private static int JInt(object d, string k) => JGet(d, k) is double n ? (int)n : 0;

        private List<StudyGroupDef> StudyPath
        {
            get
            {
                if (_studyPath != null) return _studyPath;
                var list = new List<StudyGroupDef>();
                try
                {
                    string text = ResourceText("Content/sign_study_path");
                    if (text.Length > 0)
                    {
                        var root = LToLocal.Sim.MiniJson.Parse(text);
                        if (JGet(root, "groups") is System.Collections.IList gl)
                            foreach (var go in gl)
                            {
                                var g = new StudyGroupDef { Id = JStr(go, "id"), Title = JStr(go, "title"), Summary = JStr(go, "summary"), Order = JInt(go, "order") };
                                if (JGet(go, "signIds") is System.Collections.IList sl) foreach (var s in sl) if (s is string ss) g.SignIds.Add(ss);
                                if (JGet(go, "quiz") is System.Collections.IList ql)
                                    foreach (var qo in ql)
                                    {
                                        var q = new TheorySetDef.Question
                                        {
                                            Id = JStr(qo, "id"), Text = JStr(qo, "question"), Explanation = JStr(qo, "explain"), RuleId = JStr(qo, "rule"),
                                            HighwayCodeRule = JStr(qo, "hcRule"), AnswerIndex = JInt(qo, "answer"), Difficulty = JInt(qo, "difficulty"),
                                            Topic = JStr(qo, "topic"), Category = JStr(qo, "category"), Hint = JStr(qo, "hint"), Image = JStr(qo, "image"),
                                        };
                                        if (JGet(qo, "options") is System.Collections.IList ol) foreach (var o in ol) if (o is string os) q.Options.Add(os);
                                        if (JGet(qo, "optionImages") is System.Collections.IList il) foreach (var o in il) if (o is string os) q.OptionImages.Add(os);
                                        if (q.Id.Length > 0 && q.Options.Count >= 2 && q.AnswerIndex >= 0 && q.AnswerIndex < q.Options.Count) g.Quiz.Add(q);
                                    }
                                if (g.Title.Length > 0 && g.SignIds.Count > 0) list.Add(g);
                            }
                    }
                }
                catch (System.Exception e) { Debug.LogWarning($"[LToLocal] Sign study path: {e.Message}"); }
                _studyPath = list.OrderBy(x => x.Order).ToList();
                return _studyPath;
            }
        }

        private List<SignInfo> StudySigns(StudyGroupDef g)
        {
            var list = new List<SignInfo>();
            foreach (var id in g.SignIds) { var s = Signs.Find(id); if (s != null) list.Add(s); }
            return list;
        }

        private void OpenStudyGroup(StudyGroupDef g)
        {
            var list = StudySigns(g);
            if (list.Count == 0) return;
            OpenSignList(g.Title, list, -1);
            _studyGroup = g;   // set after OpenSignList, which clears it for every other list
        }

        /// <summary>The group's own ten questions, run through the same theory-test session and result card as the other sign quizzes.</summary>
        private void StartStudyQuiz(StudyGroupDef g)
        {
            if (g.Quiz.Count == 0) return;
            _signQuizGroup = "";
            var set = TheorySetDef.FromQuestions("study-" + g.Id, (int)System.Math.Ceiling(g.Quiz.Count * 0.9), System.Math.Max(5, g.Quiz.Count), g.Quiz);
            set.Title = "Signs: " + g.Title;
            _theoryLeave = () => { if (_signList.Count > 0) SetMode(Mode.SignList); else OpenSigns(); }; _theoryLeaveLabel = "Signs"; _theoryAgain = () => StartStudyQuiz(g);
            _theorySetNumber = 0;
            _theoryIsCustom = true;
            _theory = new TheoryTestSession(set, System.Environment.TickCount);
            _theoryConfirmFinish = _theoryConfirmExit = false;
            SetMode(Mode.Theory);
        }

        private void DrawStudyPath(float W, float H)
        {
            if (KitTopBar(W, H, "Study path", "triangle", out _)) { _signStudyView = false; _signsScroll = Vector2.zero; OpenCategory("signs"); return; }
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.06f), "Work through the signs in order, one group at a time. Nothing is locked.", KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.MiddleLeft, true));
            var path = StudyPath;
            var view = new Rect(x, H * 0.21f, w, H * 0.77f);
            _touchScrollRect = view;
            float rowH = H * 0.115f, gap = H * 0.012f;
            _signsScroll = GUI.BeginScrollView(view, _signsScroll, new Rect(0, 0, w - 24, path.Count * (rowH + gap) + 6));
            for (int i = 0; i < path.Count; i++)
            {
                var g = path[i];
                var r = new Rect(0, i * (rowH + gap), w - 24, rowH);
                if (r.yMax < _signsScroll.y - 4 || r.y > _signsScroll.y + view.height + 4) continue;
                int seen = g.SignIds.Count(id => Mastery.State(id) != MasteryState.NotSeen || SignDoneSet.Contains(id));
                int known = g.SignIds.Count(id => SignIsDone(id));
                bool complete = known >= g.SignIds.Count;
                KitCard(r, H);
                float s = r.height * 0.62f; var tile = new Rect(r.x + r.height * 0.15f, r.y + (r.height - s) / 2f, s, s);
                var col = complete ? new Color(0.15f, 0.65f, 0.4f) : new Color(0.25f, 0.5f, 0.95f);
                KitTint(tile, col, col * 0.7f, H);
                if (complete) KitIcon(new Rect(tile.x + s * 0.2f, tile.y + s * 0.2f, s * 0.6f, s * 0.6f), "check", Color.white);
                else GUI.Label(tile, g.Order.ToString(), KitText(H, 0.04f, Color.white, true, TextAnchor.MiddleCenter));
                float tx = tile.xMax + r.height * 0.2f, tw = r.xMax - tx - r.height * 0.9f, progW = tw * 0.36f;
                GUI.Label(new Rect(tx, r.y + r.height * 0.06f, tw - progW, r.height * 0.4f), g.Title, KitText(H, 0.028f, Color.white, true, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(tx + tw - progW, r.y + r.height * 0.06f, progW, r.height * 0.4f), $"{seen} seen, {known} known of {g.SignIds.Count}", KitText(H, 0.022f, complete ? TqOk : new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.MiddleRight));
                string sum = g.Summary.Length > 110 ? g.Summary.Substring(0, 108).TrimEnd() + "…" : g.Summary;
                GUI.Label(new Rect(tx, r.y + r.height * 0.46f, tw, r.height * 0.5f), sum, KitText(H, 0.022f, new Color(1f, 1f, 1f, 0.7f), false, TextAnchor.UpperLeft, true));
                KitIcon(new Rect(r.xMax - r.height * 0.7f, r.y + r.height * 0.25f, r.height * 0.5f, r.height * 0.5f), "chevron", new Color(1f, 1f, 1f, 0.7f));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !_scrollBlock) OpenStudyGroup(g);
            }
            GUI.EndScrollView();
        }
    }
}
