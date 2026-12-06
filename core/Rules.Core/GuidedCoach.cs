#nullable enable
using System;
using System.Collections.Generic;
using LToLocal.Sim;

namespace LToLocal.Rules
{
    public enum CoachLevel { Off = 0, Light = 1, Full = 2 }

    /// <summary>One piece of advice from the coach before something happens: what it says, which rules it is about, and a key for a voice line.</summary>
    public sealed class CoachPrompt
    {
        public CoachPrompt(string id, string text, params string[] ruleIds) { Id = id; Text = text; RuleIds = ruleIds; }
        public string Id { get; }
        public string Text { get; }
        public string[] RuleIds { get; }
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
        private readonly HashSet<string> _fired = new HashSet<string>();
        private double _shownAt = double.NaN;
        private string _placeKey = "";

        public CoachLevel Level = CoachLevel.Full;
        public double FullDistanceM = 90, LightDistanceM = 50, CrossingDistanceM = 45, MinSpeedMps = 2, ShowForS = 7;

        public GuidedCoach(LaneGraph graph, IEnumerable<string>? ringLinkIds = null)
        {
            _g = graph;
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

        public void Update(in CarState player, double time)
        {
            Fresh = false;
            if (Level == CoachLevel.Off) { Current = null; return; }
            if (Current != null && (time - _shownAt > ShowForS)) Current = null;

            var pos = new Vec2(player.X, player.Z);
            var seg = _g.Nearest(pos, out double s, out double d, lanesOnly: true);
            if (seg == null || d > 3.5 || player.SpeedMps < MinSpeedMps) { if (seg == null || d > 6) Current = null; return; }

            double remaining = seg.Length - s;
            double reach = Level == CoachLevel.Full ? FullDistanceM : LightDistanceM;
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
                    if (ahead > 6 && ahead <= CrossingDistanceM && side < 8 && !_fired.Contains(k))
                    {
                        key = k;
                        prompt = new CoachPrompt("coach.zebra", "Zebra crossing ahead: look for people waiting and be ready to stop.", "GB.XNG.ZEBRA");
                        break;
                    }
                }
            }

            if (prompt != null)
            {
                _fired.Add(key);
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
                    return new CoachPrompt("coach.roundabout", "Roundabout ahead: slow down, signal left unless going right, and give way to traffic from the right.", "GB.RBT.GIVE_WAY", "GB.SIG.TIMELY");
            }
            switch (seg.EndControl)
            {
                case LineControl.Signals:
                    return new CoachPrompt("coach.lights", "Traffic lights ahead: slow down and be ready to stop.", "GB.TL.RED");
                case LineControl.Stop:
                    return new CoachPrompt("coach.stop", "Stop sign ahead: stop at the line, then look all ways.", "GB.JCT.STOP_SIGN");
                case LineControl.GiveWay:
                    return new CoachPrompt("coach.giveway", "Give way ahead: slow down and look both ways.", "GB.JCT.GIVE_WAY");
                default:
                    return Level == CoachLevel.Full
                        ? new CoachPrompt("coach.junction", "Junction ahead: check your mirror, signal if you are turning, and slow down.", "GB.OBS.MSM", "GB.SIG.TIMELY")
                        : null;
            }
        }
    }
}
