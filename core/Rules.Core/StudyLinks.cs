#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>What to study next for a rule you faulted (content/countries/gb/fault_to_study.json): lessons, theory topic files, flash-cards, the revision sheet and knowledge cards.</summary>
    public sealed class StudyEntry
    {
        public List<string> LessonIds = new List<string>(), ScenarioIds = new List<string>(), TheorySetFiles = new List<string>(), SignGroupIds = new List<string>(), FlashcardIds = new List<string>(), KnowledgeCardIds = new List<string>();
        public string TheoryTopic = "", RevisionSheet = "";
        /// <summary>The revision sheet's file name without folder or extension ("lane_position"), as the game stores it.</summary>
        public string RevisionName => System.IO.Path.GetFileNameWithoutExtension(RevisionSheet);
        public IEnumerable<string> TheorySetNames => TheorySetFiles.Select(f => System.IO.Path.GetFileNameWithoutExtension(f));
    }

    public sealed class FaultToStudy
    {
        public static readonly FaultToStudy Empty = new FaultToStudy();
        public Dictionary<string, StudyEntry> Rules { get; } = new Dictionary<string, StudyEntry>();
        public StudyEntry? For(string ruleId) => Rules.TryGetValue(ruleId, out var e) ? e : null;

        public static FaultToStudy FromJson(string json)
        {
            var r = new FaultToStudy();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("rules") is Dictionary<string, object?> rules)
                foreach (var kv in rules)
                {
                    if (!(kv.Value is Dictionary<string, object?> d)) continue;
                    List<string> L(string k) { var l = new List<string>(); if (d.Get(k) is List<object?> a) foreach (var x in a) if (x is string s) l.Add(s); return l; }
                    r.Rules[kv.Key] = new StudyEntry { LessonIds = L("lessonIds"), ScenarioIds = L("scenarioIds"), TheorySetFiles = L("theorySetFiles"), SignGroupIds = L("signGroupIds"), FlashcardIds = L("flashcardIds"), KnowledgeCardIds = L("knowledgeCardIds"),
                                               TheoryTopic = d.Get("theoryTopic") as string ?? "", RevisionSheet = d.Get("revisionSheet") as string ?? "" };
                }
            return r;
        }
    }

    /// <summary>The examiner's feedback lines per fault category (virtual_test/feedback_templates.json), for the result sheet.</summary>
    public sealed class ExaminerFeedback
    {
        public static readonly ExaminerFeedback Empty = new ExaminerFeedback();
        private readonly Dictionary<string, (List<string> driving, List<string> serious)> _lines = new Dictionary<string, (List<string>, List<string>)>();

        /// <summary>A feedback sentence for the category and severity (driving, or serious/dangerous), chosen by the seed; empty if there is none.</summary>
        public string For(string category, Severity severity, int seed)
        {
            if (!_lines.TryGetValue(category, out var l)) return "";
            var pool = severity >= Severity.Serious ? l.serious : l.driving;
            return pool.Count == 0 ? "" : pool[Math.Abs(seed) % pool.Count];
        }

        public static ExaminerFeedback FromJson(string json)
        {
            var f = new ExaminerFeedback();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("categories") is Dictionary<string, object?> cats)
                foreach (var kv in cats)
                {
                    if (!(kv.Value is Dictionary<string, object?> d)) continue;
                    List<string> L(string k) { var l = new List<string>(); if (d.Get(k) is List<object?> a) foreach (var x in a) if (x is string s) l.Add(s); return l; }
                    f._lines[kv.Key] = (L("driving"), L("serious"));
                }
            return f;
        }
    }
}
