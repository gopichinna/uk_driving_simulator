using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    /// <summary>
    /// The result sheet of a mock driving test, in the style of the real one: one row per fault category with its driving, serious and dangerous marks, the totals,
    /// and the verdict. Built from a <see cref="DriveSummary"/> and the category of each rule in test_marking.yaml.
    /// </summary>
    public sealed class ResultSheet
    {
        public sealed class Row
        {
            public string CategoryId = "", Label = "";
            public int Driving, Serious, Dangerous;
            public List<string> RuleIds = new List<string>();
            public bool Any => Driving + Serious + Dangerous > 0;
        }

        public List<Row> Rows { get; } = new List<Row>();
        public int Driving, Serious, Dangerous;
        public bool Passed;
        public string Verdict = "";

        public static ResultSheet From(DriveSummary summary, TestMarking marking)
        {
            var sheet = new ResultSheet { Driving = summary.Driving, Serious = summary.Serious, Dangerous = summary.Dangerous };
            var rows = new Dictionary<string, Row>();
            foreach (var g in summary.Groups)
                foreach (var e in g.Faults)
                {
                    string cat = marking.CategoryOf(g.RuleId);
                    if (!rows.TryGetValue(cat, out var row)) rows[cat] = row = new Row { CategoryId = cat, Label = TestMarking.CategoryLabel(cat) };
                    if (e.Severity == Severity.Dangerous) row.Dangerous++;
                    else if (e.Severity == Severity.Serious) row.Serious++;
                    else if (e.Severity == Severity.Driving) row.Driving++;
                    if (!row.RuleIds.Contains(g.RuleId)) row.RuleIds.Add(g.RuleId);
                }
            // Worst first, then by name.
            sheet.Rows.AddRange(rows.Values.OrderByDescending(r => r.Dangerous * 10000 + r.Serious * 100 + r.Driving).ThenBy(r => r.Label));
            sheet.Passed = summary.Passed;
            sheet.Verdict = summary.Passed ? marking.PassSummary : marking.FailSummary;
            return sheet;
        }
    }
}
