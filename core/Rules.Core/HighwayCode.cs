#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>One numbered rule of the Highway Code (content/countries/gb/hc_rules.json): a short title, a plain-English summary, how strong it is, and what in the app teaches it.</summary>
    public sealed class HcRule
    {
        public int Number;
        public string Section = "", Title = "", Force = "", Summary = "", Topic = "", Url = "", Status = "";
        /// <summary>File name (no folder, no extension) of the rule's picture in content/diagrams/rules, or empty.</summary>
        public string Diagram = "";
        public List<string> AppRuleIds = new List<string>(), SignIds = new List<string>();

        /// <summary>"MUST", "MUST NOT", "SHOULD", "SHOULD NOT" or "Advice", as the Highway Code uses them.</summary>
        public string ForceLabel => Force switch { "must" => "MUST", "must_not" => "MUST NOT", "should" => "SHOULD", "should_not" => "SHOULD NOT", _ => "Advice" };
    }

    public sealed class HighwayCodeCatalogue
    {
        public static readonly HighwayCodeCatalogue Empty = new HighwayCodeCatalogue();
        public List<HcRule> Rules { get; } = new List<HcRule>();

        public IEnumerable<string> Sections => Rules.Select(r => r.Section).Distinct();
        public List<HcRule> InSection(string section) => Rules.Where(r => r.Section == section).OrderBy(r => r.Number).ToList();
        public HcRule? Find(int number) => Rules.Find(r => r.Number == number);

        /// <summary>A rule number ("103"), or words from a title or summary.</summary>
        public List<HcRule> Search(string text)
        {
            text = text.Trim();
            if (text.Length == 0) return new List<HcRule>();
            string digits = text.StartsWith("rule", StringComparison.OrdinalIgnoreCase) ? text.Substring(4).Trim() : text;
            if (int.TryParse(digits, out int n)) { var one = Find(n); return one == null ? new List<HcRule>() : new List<HcRule> { one }; }
            return Rules.Where(r => r.Title.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || r.Summary.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0).OrderBy(r => r.Number).ToList();
        }

        public static HighwayCodeCatalogue FromJson(string json)
        {
            var c = new HighwayCodeCatalogue();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("rules") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    string S(string k) => d.Get(k) as string ?? "";
                    var r = new HcRule { Number = d.Get("number") is double n ? (int)n : 0, Section = S("section"), Title = S("title"), Force = S("force"), Summary = S("summary"), Topic = S("topic"), Url = S("url"), Status = S("status"), Diagram = System.IO.Path.GetFileNameWithoutExtension(S("diagram")) };
                    if (d.Get("appRuleIds") is List<object?> a) foreach (var x in a) if (x is string s) r.AppRuleIds.Add(s);
                    if (d.Get("signIds") is List<object?> g) foreach (var x in g) if (x is string s) r.SignIds.Add(s);
                    if (r.Number > 0) c.Rules.Add(r);
                }
            return c;
        }
    }

    /// <summary>A knowledge card (strings/en/knowledge_cards.json): a rule the game cannot judge by driving, taught as a short card.</summary>
    public sealed class KnowledgeCard
    {
        public string Id = "", Topic = "", Rule = "", Why = "", Mistake = "", Tip = "", HighwayCode = "";
        /// <summary>The rule numbers named in <see cref="HighwayCode"/> ("Rule 97" or "Rules 97, 98 and 100").</summary>
        public List<int> Numbers()
        {
            var list = new List<int>();
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(HighwayCode, @"\d+")) if (int.TryParse(m.Value, out int n)) list.Add(n);
            return list;
        }

        public static List<KnowledgeCard> ListFromJson(string json)
        {
            var list = new List<KnowledgeCard>();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("cards") is List<object?> cards)
                foreach (var o in cards)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    string S(string k) => d.Get(k) as string ?? "";
                    var c = new KnowledgeCard { Id = S("id"), Topic = S("topic"), Rule = S("rule"), Why = S("why"), Mistake = S("mistake"), Tip = S("tip"), HighwayCode = S("hcRule") };
                    if (c.Id.Length > 0) list.Add(c);
                }
            return list;
        }
    }
}
