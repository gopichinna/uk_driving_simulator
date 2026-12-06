#nullable enable
using System.Collections.Generic;
using System.Linq;

namespace LToLocal.Rules
{
    /// <summary>The last mock driving tests, kept on the phone: pass or fail, the fault counts and which categories were marked. Used by the progress summary.</summary>
    public sealed class MockTestHistory
    {
        public sealed class Entry
        {
            public string Date = "";
            public bool Passed;
            public int Driving, Serious, Dangerous;
            public List<string> Categories = new List<string>();
        }

        public const int Keep = 10;
        public List<Entry> Entries { get; } = new List<Entry>();      // oldest first

        public void Add(Entry e)
        {
            Entries.Add(e);
            while (Entries.Count > Keep) Entries.RemoveAt(0);
        }

        /// <summary>The most recent tests, newest first.</summary>
        public List<Entry> Latest(int n) => Enumerable.Reverse(Entries).Take(n).ToList();

        // One line per test: date|pass|driving|serious|dangerous|cat;cat
        public string Serialize() => string.Join("\n", Entries.Select(e => $"{e.Date}|{(e.Passed ? 1 : 0)}|{e.Driving}|{e.Serious}|{e.Dangerous}|{string.Join(";", e.Categories.Select(c => c.Replace('|', '/').Replace(';', ',')))}"));

        public static MockTestHistory Parse(string text)
        {
            var h = new MockTestHistory();
            foreach (var line in (text ?? "").Split('\n'))
            {
                var p = line.Split('|');
                if (p.Length < 6 || !int.TryParse(p[2], out int d) || !int.TryParse(p[3], out int s) || !int.TryParse(p[4], out int dg)) continue;
                var e = new Entry { Date = p[0], Passed = p[1] == "1", Driving = d, Serious = s, Dangerous = dg };
                if (p[5].Length > 0) e.Categories.AddRange(p[5].Split(';'));
                h.Entries.Add(e);
            }
            while (h.Entries.Count > Keep) h.Entries.RemoveAt(0);
            return h;
        }
    }
}
