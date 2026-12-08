#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>
    /// The plain-English glossary: driving words and what they mean ("carriageway", "give way", "hatched markings"). Content format (glossary v0.1):
    /// { "glossaryFormatVersion": "0.1", "entries": [ { "id", "term", "meaning", "example", "hcRules": [..], "signIds": [..] } ] }.
    /// </summary>
    public sealed class Glossary
    {
        public sealed class Entry
        {
            public string Id = "", Term = "", Meaning = "", Example = "";
            public List<string> HcRules = new List<string>(), SignIds = new List<string>();
        }

        public List<Entry> Entries { get; } = new List<Entry>();

        public static Glossary FromJson(string json)
        {
            var g = new Glossary();
            if (string.IsNullOrWhiteSpace(json)) return g;
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("entries") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    var e = new Entry { Id = S(d, "id"), Term = S(d, "term"), Meaning = S(d, "meaning"), Example = S(d, "example") };
                    if (e.Term.Length == 0 || e.Meaning.Length == 0) continue;
                    if (d.Get("hcRules") is List<object?> hr) foreach (var x in hr) if (x is string s) e.HcRules.Add(s);
                    if (d.Get("signIds") is List<object?> si) foreach (var x in si) if (x is string s) e.SignIds.Add(s);
                    g.Entries.Add(e);
                }
            g.Entries.Sort((a, b) => string.Compare(a.Term, b.Term, StringComparison.OrdinalIgnoreCase));
            return g;
        }

        private static string S(Dictionary<string, object?> d, string k) => d.Get(k) as string ?? "";

        /// <summary>Terms that start with the text first, then terms or meanings that contain it. An empty search returns everything (A to Z).</summary>
        public List<Entry> Search(string query)
        {
            string q = (query ?? "").Trim();
            if (q.Length == 0) return Entries.ToList();
            var starts = Entries.Where(e => e.Term.StartsWith(q, StringComparison.OrdinalIgnoreCase)).ToList();
            var contains = Entries.Where(e => !starts.Contains(e) && (e.Term.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || e.Meaning.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            return starts.Concat(contains).ToList();
        }
    }
}
