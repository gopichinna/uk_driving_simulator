#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    public enum CoachLevel { Off = 0, Light = 1, Full = 2 }

    /// <summary>One piece of advice from the coach before something happens: what it says, which rules it is about, and a key for a voice line.</summary>
    public sealed class CoachPrompt
    {
        public CoachPrompt(string id, string text, params string[] ruleIds) { Id = id; Text = text; RuleIds = ruleIds; VoiceKey = "voice." + id; }
        public string Id { get; }
        public string Text { get; }
        public string[] RuleIds { get; }
        /// <summary>The voice line to play (a file in the voice folder, without the extension).</summary>
        public string VoiceKey { get; set; }
    }

    /// <summary>The coach script (content/coach/prompts.json): for each situation the distance ahead, the words, the rules and the levels it is used at.</summary>
    public sealed class CoachScript
    {
        public sealed class Entry
        {
            public string Id = "", Situation = "", Text = "";
            public double DistanceM = 60, TimeS = 4.5;
            public string[] RuleIds = new string[0];
            public HashSet<string> Levels = new HashSet<string>();
        }

        public static readonly CoachScript Empty = new CoachScript();
        public Dictionary<string, Entry> Prompts { get; } = new Dictionary<string, Entry>();

        public Entry? Get(string id) => Prompts.TryGetValue(id, out var e) ? e : null;

        public static CoachScript FromJson(string json)
        {
            var s = new CoachScript();
            if (MiniJson.Obj(MiniJson.Parse(json)).Get("prompts") is List<object?> list)
                foreach (var o in list)
                {
                    if (!(o is Dictionary<string, object?> d)) continue;
                    var e = new Entry { Id = d.Get("id") as string ?? "", Situation = d.Get("situation") as string ?? "", Text = d.Get("text") as string ?? "",
                                        DistanceM = d.Get("distanceM") is double dm ? dm : 60, TimeS = d.Get("timeS") is double ts ? ts : 4.5 };
                    if (d.Get("ruleIds") is List<object?> rl) e.RuleIds = rl.OfType<string>().ToArray();
                    if (d.Get("levels") is List<object?> ll) foreach (var x in ll) if (x is string lv) e.Levels.Add(lv);
                    if (e.Id.Length > 0) s.Prompts[e.Id] = e;
                }
            return s;
        }
    }

    /// <summary>
    /// The guided coach: advice <i>before</i> a junction, roundabout or crossing, like an instructor in the passenger seat ("traffic lights ahead: slow down and be
    /// ready to stop"). Full gives every prompt early; Light gives only the important ones, later; Off says nothing (test mode). Each prompt is given once per
    /// approach and stays up until you reach the place (or a few seconds pass). The words are placeholders for the coach script (docs/specs/guided-coach.md).
    /// </summary>
    public sealed class GuidedCoach
    {
        private readonly LaneGraph _g;
        private readonly HashSet<string> _ringLinks;
        private readonly CoachScript _script;
        private readonly HashSet<string> _fired = new HashSet<string>();
        private double _shownAt = double.NaN;
        private string _placeKey = "";

        public CoachLevel Level = CoachLevel.Full;
        /// <summary>When set, Full means "adaptive": each kind of prompt fades by itself as you show you can do it (see <see cref="CoachFade"/>).</summary>
        public CoachFade? Fade { get; set; }

        /// <summary>The level at which this kind of prompt is given now: the player's setting, or for Full the prompt's own faded level.</summary>
        private CoachLevel LevelFor(string id) => Level == CoachLevel.Full && Fade != null ? Fade.LevelOf(id) : Level;

        private bool Allowed(string id)
        {
            var lv = LevelFor(id);
            if (lv == CoachLevel.Off) return false;
            if (lv == CoachLevel.Light) { var e = _script.Get(id); if (e != null && !e.Levels.Contains("light")) return false; }
            return true;
        }

        /// <summary>Forward a rule event so the fade can see faults.</summary>
        public void OnEvent(RuleEvent e) => Fade?.OnEvent(e);
        public double FullDistanceM = 90, LightDistanceM = 50, CrossingDistanceM = 45, MinSpeedMps = 2, ShowForS = 7;

        public GuidedCoach(LaneGraph graph, IEnumerable<string>? ringLinkIds = null, CoachScript? script = null)
        {
            _g = graph;
            _script = script ?? CoachScript.Empty;
            _ringLinks = new HashSet<string>(ringLinkIds ?? new string[0]);
        }

        /// <summary>The prompt to show now, or null.</summary>
        public CoachPrompt? Current { get; private set; }
        /// <summary>True for the single update in which <see cref="Current"/> appeared (so a voice line is played once).</summary>
        public bool Fresh { get; private set; }

        public void Reset()
        {
            _fired.Clear(); Current = null; Fresh = false; _shownAt = double.NaN; _placeKey = "";
        }

        public void Update(in CarState player, double time, IReadOnlyList<RoadUser>? users = null)
        {
            Fresh = false;
            Fade?.Update(time);
            if (Level == CoachLevel.Off) { Current = null; return; }
            if (Current != null && (time - _shownAt > ShowForS)) Current = null;

            var pos = new Vec2(player.X, player.Z);
            var seg = _g.Nearest(pos, out double s, out double d, lanesOnly: true);
            if (seg == null || d > 3.5 || player.SpeedMps < MinSpeedMps) { if (seg == null || d > 6) Current = null; return; }

            double remaining = seg.Length - s;
            var junctionScript = _script.Get("coach.junction");
            double reach = junctionScript != null ? (Level == CoachLevel.Full ? junctionScript.DistanceM : Math.Min(junctionScript.DistanceM, LightDistanceM)) : (Level == CoachLevel.Full ? FullDistanceM : LightDistanceM);
            // Slower you go, the less distance you need: scale a little with speed (about 4 s of warning at the top).
            reach = Math.Min(reach, Math.Max(35, player.SpeedMps * 4.5));

            CoachPrompt? prompt = null;
            string key = "";
            if (seg.EndNode >= 0 || seg.EndControl != LineControl.None)
            {
                if (remaining <= reach && remaining > 3)
                {
                    key = "end:" + seg.Id;
                    if (!_fired.Contains(key)) prompt = ForJunction(seg);
                }
            }
            if (prompt == null) // a zebra crossing ahead in the direction you are going
            {
                var fwd = Vec2.FromHeading(player.Heading);
                foreach (var area in _g.CrossingAreas)
                {
                    if (area.Kind != CrossingKind.Zebra || area.Polygon.Length == 0) continue;
                    Vec2 c = new Vec2(0, 0);
                    foreach (var v in area.Polygon) c = c + v;
                    c = c * (1.0 / area.Polygon.Length);
                    var rel = c - pos;
                    double ahead = rel.Dot(fwd), side = Math.Abs(rel.Dot(fwd.LeftNormal));
                    string k = "zebra:" + area.Id;
                    var cs = _script.Get("coach.crossing");
                    double within = cs != null ? (Level == CoachLevel.Full ? cs.DistanceM : Math.Min(cs.DistanceM, CrossingDistanceM)) : CrossingDistanceM;
                    if (ahead > 6 && ahead <= within && side < 8 && !_fired.Contains(k))
                    {
                        key = k;
                        prompt = new CoachPrompt("coach.crossing", cs?.Text ?? "Zebra crossing ahead: look for people waiting and be ready to stop.", cs?.RuleIds.Length > 0 ? cs.RuleIds : new[] { "GB.XNG.ZEBRA" });
                        break;
                    }
                }
            }

            if (prompt == null && users != null) // a cyclist ahead in your way
            {
                var cs = _script.Get("coach.cyclist_ahead");
                double within = cs?.DistanceM ?? 60;
                var fwd = Vec2.FromHeading(player.Heading);
                foreach (var u in users)
                {
                    if (!u.IsCyclist) continue;
                    var rel = u.Position - pos;
                    double ahead = rel.Dot(fwd), side = Math.Abs(rel.Dot(fwd.LeftNormal));
                    string k = "cyclist:" + u.Id;
                    if (ahead > 8 && ahead <= within && side < 3 && Math.Cos(u.Heading - player.Heading) > 0.5 && !_fired.Contains(k))
                    {
                        key = k;
                        prompt = new CoachPrompt("coach.cyclist_ahead", cs?.Text ?? "Cyclist ahead. Hold back or leave at least 1.5 metres.", cs?.RuleIds.Length > 0 ? cs.RuleIds : new[] { "GB.VRU.PASS_CYCLIST" });
                        break;
                    }
                }
            }

            if (prompt != null && !Allowed(prompt.Id == "coach.lights" || prompt.Id == "coach.stop" || prompt.Id == "coach.giveway" ? "coach.junction" : prompt.Id)) { _fired.Add(key); prompt = null; }   // faded out: stay quiet for this one

            if (prompt != null)
            {
                _fired.Add(key);
                Fade?.OnPrompt(prompt.Id == "coach.lights" || prompt.Id == "coach.stop" || prompt.Id == "coach.giveway" ? "coach.junction" : prompt.Id, prompt.RuleIds, time);
                Current = prompt; Fresh = true; _shownAt = time; _placeKey = key;
            }
            else if (Current != null && _placeKey.StartsWith("end:") && !(seg.Id.ToString() == _placeKey.Substring(4)) ) Current = null; // you have passed it
        }

        private CoachPrompt? ForJunction(Segment seg)
        {
            // A roundabout: the lane leads on to a ring link.
            foreach (int c in seg.Next)
            {
                var conn = _g.Segments[c];
                var to = _g.Segments[conn.ToLane];
                if (_ringLinks.Contains(to.SourceId) && !_ringLinks.Contains(seg.SourceId))
                {
                    var rs = _script.Get("coach.roundabout");
                    return new CoachPrompt("coach.roundabout", rs?.Text ?? "Roundabout ahead: slow down, signal left unless going right, and give way to traffic from the right.", rs?.RuleIds.Length > 0 ? rs.RuleIds : new[] { "GB.RBT.GIVE_WAY_RIGHT", "GB.SIG.TIMELY" });
                }
            }
            switch (seg.EndControl)
            {
                case LineControl.Signals:
                    return new CoachPrompt("coach.lights", "Traffic lights ahead: slow down and be ready to stop.", "GB.TL.RED") { VoiceKey = "voice.coach.junction" };
                case LineControl.Stop:
                    return new CoachPrompt("coach.stop", "Stop sign ahead: stop at the line, then look all ways.", "GB.JCT.STOP_SIGN") { VoiceKey = "voice.coach.junction" };
                case LineControl.GiveWay:
                    return new CoachPrompt("coach.giveway", "Give way ahead: slow down and look both ways.", "GB.JCT.GIVE_WAY") { VoiceKey = "voice.coach.junction" };
                default:
                    return Level == CoachLevel.Full
                        ? new CoachPrompt("coach.junction", _script.Get("coach.junction")?.Text ?? "Junction ahead: check your mirror, signal if you are turning, and slow down.", "GB.OBS.MSM", "GB.SIG.TIMELY")
                        : null;
            }
        }
    }
}
