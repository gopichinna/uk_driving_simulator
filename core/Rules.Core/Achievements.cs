#nullable enable
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    /// <summary>One achievement (content/progress/achievements.json): unlocked when a named counter reaches a minimum.</summary>
    public sealed class AchievementDef
    {
        public string Id = "", Job = "", Name = "", Description = "", Icon = "", Counter = "";
        public int Min;
        public string IconName => System.IO.Path.GetFileNameWithoutExtension(Icon);
    }

    /// <summary>Named counters kept on the phone (for example "theory_tests_passed" = 3), and sets of things seen once ("signs_seen_driving").</summary>
    public sealed class CounterStore
    {
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();
        private readonly Dictionary<string, HashSet<string>> _sets = new Dictionary<string, HashSet<string>>();

        public int Get(string name) => _sets.TryGetValue(name, out var s) ? s.Count : _counters.TryGetValue(name, out int v) ? v : 0;
        public void Set(string name, int value) => _counters[name] = value;
        public void SetMax(string name, int value) { if (value > Get(name)) _counters[name] = value; }
        public void Bump(string name, int by = 1) => _counters[name] = Get(name) + by;

        /// <summary>Remember that one thing was seen; the counter is the number of different things. Returns true if it was new.</summary>
        public bool AddToSet(string name, string item)
        {
            if (!_sets.TryGetValue(name, out var s)) _sets[name] = s = new HashSet<string>();
            return s.Add(item);
        }

        // counter|name|value   and   set|name|a;b;c
        public string Serialize() => string.Join("\n", _counters.Select(kv => $"counter|{kv.Key}|{kv.Value}").Concat(_sets.Select(kv => $"set|{kv.Key}|{string.Join(";", kv.Value)}")));

        public static CounterStore Parse(string text)
        {
            var c = new CounterStore();
            foreach (var line in (text ?? "").Split('\n'))
            {
                var p = line.Split('|');
                if (p.Length < 3) continue;
                if (p[0] == "counter" && int.TryParse(p[2], out int v)) c._counters[p[1]] = v;
                else if (p[0] == "set") c._sets[p[1]] = new HashSet<string>(p[2].Split(';').Where(x => x.Length > 0));
            }
            return c;
        }
    }

    public sealed class AchievementSet
    {
        public List<AchievementDef> All = new List<AchievementDef>();
        private readonly HashSet<string> _unlocked = new HashSet<string>();

        public bool IsUnlocked(string id) => _unlocked.Contains(id);
        public int UnlockedCount => _unlocked.Count;

        public static AchievementSet FromJson(string json)
        {
            var set = new AchievementSet();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("achievements") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    string S(string k) => d.Get(k) as string ?? "";
                    var crit = d.Get("criteria") as Dictionary<string, object?>;
                    var a = new AchievementDef { Id = S("id"), Job = S("job"), Name = S("name"), Description = S("description"), Icon = S("icon"), Counter = crit?.Get("counter") as string ?? "", Min = crit?.Get("min") is double m ? (int)m : 0 };
                    if (a.Id.Length > 0 && a.Counter.Length > 0 && a.Min > 0) set.All.Add(a);
                }
            return set;
        }

        /// <summary>Unlocks every achievement whose counter has reached its minimum and returns the ones that are new.</summary>
        public List<AchievementDef> Check(CounterStore counters)
        {
            var fresh = new List<AchievementDef>();
            foreach (var a in All)
                if (!_unlocked.Contains(a.Id) && counters.Get(a.Counter) >= a.Min) { _unlocked.Add(a.Id); fresh.Add(a); }
            return fresh;
        }

        public string Serialize() => string.Join(";", _unlocked);
        public void Restore(string text) { _unlocked.Clear(); foreach (var id in (text ?? "").Split(';')) if (id.Length > 0) _unlocked.Add(id); }
    }
}
