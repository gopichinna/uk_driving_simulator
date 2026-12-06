#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LToLocal.Rules
{
    /// <summary>
    /// The coach does less as you show you can do it (docs/specs/guided-coach.md section 3). For each kind of prompt: an approach is <i>clean</i> if no fault is raised on the prompt's rules
    /// from when it is given until you are through (10 s later). Three clean approaches in a row step that prompt down from full to light (and the prompts that have no light
    /// version go quiet). A serious or dangerous fault on its rules, or two driving faults within three approaches, resets the streak and steps it back up one level
    /// (a serious or dangerous fault straight back to full). Saved as text so it survives between drives.
    /// </summary>
    public sealed class CoachFade
    {
        private sealed class State { public int Streak; public CoachLevel Level = CoachLevel.Full; public readonly List<int> RecentMinor = new List<int>(); public int Approaches; }
        private sealed class Window { public string Id = ""; public double Opened; public string[] Rules = new string[0]; public int Minor; public bool Major; }

        private readonly Dictionary<string, State> _states = new Dictionary<string, State>();
        private readonly List<Window> _open = new List<Window>();
        public int CleanApproachesToStepDown = 3;
        public double WindowS = 10;

        public CoachLevel LevelOf(string promptId) => _states.TryGetValue(promptId, out var s) ? s.Level : CoachLevel.Full;
        public int StreakOf(string promptId) => _states.TryGetValue(promptId, out var s) ? s.Streak : 0;

        private State Get(string id) { if (!_states.TryGetValue(id, out var s)) _states[id] = s = new State(); return s; }

        /// <summary>A prompt has just been given; the approach it belongs to is open until the window ends.</summary>
        public void OnPrompt(string promptId, string[] ruleIds, double time) => _open.Add(new Window { Id = promptId, Opened = time, Rules = ruleIds });

        public void OnEvent(RuleEvent e)
        {
            if (e.Outcome != RuleOutcome.Violation) return;
            foreach (var w in _open)
                if (w.Rules.Contains(e.RuleId)) { if (e.Severity >= Severity.Serious) w.Major = true; else w.Minor++; }
        }

        /// <summary>Close approaches whose window is over and apply the step-down and step-up rules.</summary>
        public void Update(double time)
        {
            for (int i = _open.Count - 1; i >= 0; i--)
            {
                var w = _open[i];
                if (time - w.Opened < WindowS) continue;
                _open.RemoveAt(i);
                var s = Get(w.Id);
                s.Approaches++;
                s.RecentMinor.Add(w.Minor);
                if (s.RecentMinor.Count > 3) s.RecentMinor.RemoveAt(0);
                if (w.Major) { s.Streak = 0; s.Level = CoachLevel.Full; s.RecentMinor.Clear(); }
                else if (s.RecentMinor.Sum() >= 2) { s.Streak = 0; s.Level = s.Level == CoachLevel.Off ? CoachLevel.Light : CoachLevel.Full; s.RecentMinor.Clear(); }
                else if (w.Minor == 0)
                {
                    s.Streak++;
                    if (s.Streak >= CleanApproachesToStepDown && s.Level == CoachLevel.Full) { s.Level = CoachLevel.Light; s.Streak = 0; }
                }
                else s.Streak = 0;
            }
        }

        public string Serialize()
        {
            var sb = new StringBuilder();
            foreach (var kv in _states) sb.Append(kv.Key).Append('|').Append(kv.Value.Streak).Append('|').Append((int)kv.Value.Level).Append(';');
            return sb.ToString();
        }

        public static CoachFade Parse(string s)
        {
            var f = new CoachFade();
            foreach (var part in (s ?? "").Split(';'))
            {
                var p = part.Split('|');
                if (p.Length == 3 && p[0].Length > 0 && int.TryParse(p[1], out int streak) && int.TryParse(p[2], out int level) && level >= 0 && level <= 2)
                    f._states[p[0]] = new State { Streak = streak, Level = (CoachLevel)level };
            }
            return f;
        }
    }
}
