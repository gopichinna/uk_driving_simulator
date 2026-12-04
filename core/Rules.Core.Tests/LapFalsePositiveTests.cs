using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LToLocal.Rules;
using LToLocal.Sim;
using NUnit.Framework;

namespace LToLocal.Rules.Tests
{
    /// <summary>
    /// A careful automatic driver drives each zero-fault lap (content/cities/&lt;pack&gt;/lap.json) through the real rules: under the limit, in
    /// the nearside lane, signalling before every turn and cancelling afterwards, no other traffic, every light green. It should collect no
    /// faults, so any fault it does collect is a false positive (like the "passed someone in the road" bug). Roundabout signalling and STOP
    /// lines are not judged here (the driver does not model them). Known false positives are listed in <see cref="Baseline"/> so the test
    /// fails if a pack gets worse, and the table printed by the test says what to fix next.
    /// </summary>
    public class LapFalsePositiveTests
    {
        /// <summary>Faults per pack the careful driver currently gets (should only ever go down). Filled in by the first run.</summary>
        private static readonly Dictionary<string, int> Baseline = new Dictionary<string, int>
        {
            // Two turns within 8 m of each other: the simple driver cannot signal properly for both ("signalled too late"). Not a rule bug.
            ["wolverhampton-test-area"] = 1,
        };

        private static readonly HashSet<string> NotJudged = new HashSet<string>
        {
            "GB.RBT.SIGNAL_APPROACH", "GB.RBT.SIGNAL_EXIT", "GB.RBT.APPROACH_LANE", "GB.JCT.STOP_SIGN",
        };

        private static string Cities()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content", "cities");
        }

        public static IEnumerable<string> Packs() =>
            Directory.GetDirectories(Cities()).Where(d => File.Exists(Path.Combine(d, "lap.json"))).Select(Path.GetFileName)!;

        [TestCaseSource(nameof(Packs))]
        public void ACarefulDriverGetsNoFaultsOnTheZeroFaultLap(string pack)
        {
            string dir = Path.Combine(Cities(), pack);
            var minis = File.Exists(Path.Combine(dir, "mini_roundabouts.json")) ? RoadPackGraph.ParseMiniRoundabouts(File.ReadAllText(Path.Combine(dir, "mini_roundabouts.json"))) : new List<(Vec2, double)>();
            var rp = RoadPack.Parse(File.ReadAllText(Path.Combine(dir, "roadpack.json")));
            var b = new RoadPackGraph(rp, true, 3.25, minis);
            var g = b.Graph;
            var ring = rp.Links.Where(l => l.Roundabout).Select(l => l.Id).ToList();
            var paved = new HashSet<string>(rp.Links.Where(l => l.Sidewalk != "none").Select(l => l.Id));
            var root = MiniJson.Obj(MiniJson.Parse(File.ReadAllText(Path.Combine(dir, "lap.json"))));
            var lapObj = MiniJson.Obj(MiniJson.Arr(root["routes"])[0]);
            var linkEntries = MiniJson.Arr(lapObj["links"]).Select(MiniJson.Obj).ToList();

            // Chain: lane, connector, lane, ... along the lap. The driver prefers the nearside lane but takes whichever lane lets it make
            // the next turn (a right turn is only possible from the offside lane), searching ahead so it never paints itself into a corner.
            var chain = new List<int>();
            int covered = 0;
            string lapBreak = "";
            int deepest = -1;
            void Fail(int i, string msg) { if (i > deepest) { deepest = i; lapBreak = msg; } } // remember the furthest the lap got
            List<int>? Search(int i, int prevLane)
            {
                if (i >= linkEntries.Count) return new List<int>();
                var e = linkEntries[i];
                string id = (string)e["linkId"]!;
                if (!b.LinkLanes.TryGetValue(id, out var ll)) { Fail(i, $"link {i + 1}: {id} is not in the main network graph"); return null; }
                var set = (string)e["direction"]! == "forward" ? ll.forward : ll.backward;
                if (set.Count == 0) { Fail(i, $"link {i + 1}: {id} has no {e["direction"]} lanes"); return null; }
                foreach (int lane in set)
                {
                    int conn = -1;
                    if (prevLane >= 0)
                    {
                        conn = g.Segments[prevLane].Next.FirstOrDefault(c => g.Segments[c].ToLane == lane, -1);
                        if (conn < 0)
                        {
                            // A lane change along the link: take the turn from a lane next to ours (shown as a small sideways hop in the path).
                            int grp = g.Segments[prevLane].Group;
                            if (grp >= 0)
                                foreach (var sib in g.Segments.Where(x => x.Kind == SegmentKind.Lane && x.Group == grp && x.Id != prevLane))
                                {
                                    conn = sib.Next.FirstOrDefault(c => g.Segments[c].ToLane == lane, -1);
                                    if (conn >= 0) break;
                                }
                        }
                        if (conn < 0) continue;
                    }
                    var rest = Search(i + 1, lane);
                    if (rest == null) { if (i + 1 < linkEntries.Count && covered <= i) covered = i + 1; continue; }
                    var mine = new List<int>();
                    if (conn >= 0) mine.Add(conn);
                    mine.Add(lane);
                    mine.AddRange(rest);
                    return mine;
                }
                if (prevLane >= 0) Fail(i, $"link {i + 1}: no turn from '{g.Segments[prevLane].Name}' onto {id} ({e["direction"]}); the lane graph allows: {string.Join(", ", g.Segments[prevLane].Next.Select(c => g.Segments[g.Segments[c].ToLane].SourceId))}");
                return null;
            }
            var found = Search(0, -1);
            if (found != null) { chain = found; covered = linkEntries.Count; }
            else
            {
                // The whole lap cannot be followed: drive as much as joins up (greedy, nearside first) and say where it breaks.
                int prev = -1;
                foreach (var e in linkEntries)
                {
                    if (!b.LinkLanes.TryGetValue((string)e["linkId"]!, out var ll)) break;
                    var set = (string)e["direction"]! == "forward" ? ll.forward : ll.backward;
                    int lane = prev < 0 ? (set.Count > 0 ? set[0] : -1) : set.FirstOrDefault(l2 => g.Segments[prev].Next.Any(c => g.Segments[c].ToLane == l2), -1);
                    if (lane < 0) break;
                    if (prev >= 0) chain.Add(g.Segments[prev].Next.First(c => g.Segments[c].ToLane == lane));
                    chain.Add(lane);
                    prev = lane;
                    covered++;
                }
                TestContext.WriteLine($"   lap breaks at {lapBreak}");
            }
            Assert.That(covered, Is.GreaterThan(2), "the lap could not be followed through the lane graph");

            var rules = new TownRules(g, DrivingSide.Left, ring, null, null, id => paved.Contains(id), minis);
            var speed = new SpeedRule();
            var keepLeft = new KeepLeftRule(g);
            var cancel = new SignalCancelRule();
            var follow = new FollowingDistanceRule();
            var lights = Enumerable.Repeat(LightState.Green, Math.Max(1, b.Signals.GroupCount)).ToList();
            var events = new List<RuleEvent>();
            var users = new List<RoadUser>();
            var where = new List<(double t, string name, int ind, double s, double len)>();
            var people = new List<Pedestrian>();

            // Where each turn starts and ends along the lap (metres from the start): the driver signals from 40 m before to 8 m after.
            var turns = new List<(double from, double to, int dir)>();
            double cum = 0;
            foreach (int id in chain)
            {
                var sg = g.Segments[id];
                if (sg.Kind == SegmentKind.Connector && sg.Turn != TurnKind.Ahead)
                {
                    double h0 = sg.Path.Sample(0).heading, h1 = sg.Path.Sample(sg.Length).heading;
                    if (Math.Abs(LaneGraph.Angle(h1 - h0)) > 0.5) turns.Add((cum, cum + sg.Length, sg.Turn == TurnKind.Near ? -1 : 1));
                }
                cum += sg.Length;
            }

            double t = 0, dt = 0.05, dist = 0;
            for (int ci = 0; ci < chain.Count; ci++)
            {
                var seg = g.Segments[chain[ci]];
                double v = Math.Min(seg.SpeedLimitMph * 0.44704 * 0.92, 12.5);
                double s0 = ci == 0 ? Math.Min(5, seg.Length) : 0;
                double segStart = dist;
                for (double s = s0; s < seg.Length; s += v * dt, t += dt)
                {
                    dist = segStart + s;
                    int indicator = 0;
                    foreach (var tr in turns)
                        if (dist >= tr.from - 40 && dist <= tr.to + 8) { indicator = tr.dir; break; }
                    var (p, h) = seg.Path.Sample(Math.Min(s, seg.Length));
                    where.Add((t, seg.Name + (seg.Kind == SegmentKind.Connector ? " [" + seg.Turn + "]" : ""), indicator, s, seg.Length));
                    var frame = new DriverFrame(t, new CarState { X = p.X, Z = p.Z, Heading = h, SpeedMps = v }, indicator);
                    rules.OnFrame(frame, lights, people, users, events);
                    speed.OnFrame(frame, seg.SpeedLimitMph, events);
                    keepLeft.OnFrame(frame, users, events);
                    cancel.OnFrame(frame, events);
                    follow.OnFrame(frame, users, events);
                }
                dist = segStart + seg.Length;
            }

            var faults = events.Where(e => e.Outcome == RuleOutcome.Violation && !NotJudged.Contains(e.RuleId)).ToList();
            var tally = faults.GroupBy(e => e.RuleId + " " + e.Severity).OrderByDescending(x => x.Count()).Select(x => $"{x.Count()} x {x.Key}");
            TestContext.WriteLine($"LAP {pack}: followed {covered} of {linkEntries.Count} links, {t:0} s, {faults.Count} false faults: {string.Join("; ", tally)}");
            foreach (var f in faults.Take(6))
            {
                var w = where.OrderBy(x => Math.Abs(x.t - f.Time)).First();
                TestContext.WriteLine($"   {f.Time:0.0}s {f.RuleId} on '{w.name}' at {w.s:0}/{w.len:0} m, indicator {w.ind}: {f.Message}");
            }

            int allowed = Baseline.TryGetValue(pack, out var n) ? n : 0; // a pack with no entry must be spotless
            Assert.That(faults.Count, Is.LessThanOrEqualTo(allowed), $"{pack}: the careful driver got more false faults than before");
        }
    }
}
