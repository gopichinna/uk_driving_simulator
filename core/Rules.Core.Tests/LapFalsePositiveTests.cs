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
            ["wolverhampton-test-area/0"] = 1,
        };

        private static readonly HashSet<string> NotJudged = new HashSet<string>
        {
            "GB.RBT.SIGNAL_APPROACH", "GB.RBT.SIGNAL_EXIT", "GB.RBT.APPROACH_LANE", "GB.JCT.STOP_SIGN",
            // The careful driver does not stop for people at crossings or side roads (it only models speed, signals and lane), so these are not judged.
            "GB.XNG.ZEBRA", "GB.JCT.H2_PEDESTRIANS", "GB.JCT.GIVE_WAY",
        };

        private static string Cities()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "content"))) dir = dir.Parent;
            return Path.Combine(dir!.FullName, "content", "cities");
        }

        /// <summary>Every lap of every pack (a pack's lap.json may hold several routes): "pack/index".</summary>
        public static IEnumerable<string> Laps()
        {
            foreach (var d in Directory.GetDirectories(Cities()).OrderBy(x => x))
            {
                string file = Path.Combine(d, "lap.json");
                if (!File.Exists(file)) continue;
                int n = MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(file)))["routes"]).Count;
                for (int i = 0; i < n; i++) yield return $"{Path.GetFileName(d)}/{i}";
            }
        }

        [TestCaseSource(nameof(Laps))]
        public void ACarefulDriverGetsNoFaultsOnTheZeroFaultLap(string lap)
        {
            string pack = lap.Split('/')[0];
            int lapIndex = int.Parse(lap.Split('/')[1]);
            string dir = Path.Combine(Cities(), pack);
            var minis = File.Exists(Path.Combine(dir, "mini_roundabouts.json")) ? RoadPackGraph.ParseMiniRoundabouts(File.ReadAllText(Path.Combine(dir, "mini_roundabouts.json"))) : new List<(Vec2, double)>();
            var rp = RoadPack.Parse(File.ReadAllText(Path.Combine(dir, "roadpack.json")));
            var b = new RoadPackGraph(rp, true, 3.25, minis);
            var g = b.Graph;
            var ring = rp.Links.Where(l => l.Roundabout).Select(l => l.Id).ToList();
            var paved = new HashSet<string>(rp.Links.Where(l => l.Sidewalk != "none").Select(l => l.Id));
            var root = MiniJson.Obj(MiniJson.Parse(File.ReadAllText(Path.Combine(dir, "lap.json"))));
            var lapObj = MiniJson.Obj(MiniJson.Arr(root["routes"])[lapIndex]);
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
            string busFile = Path.Combine(dir, "bus_lanes.json");
            if (File.Exists(busFile)) // the same lanes the game judges: the nearside lane where there is another lane beside it
            {
                var busIds = new List<int>();
                foreach (var lane in LaneRestriction.ListFromJson(File.ReadAllText(busFile), true))
                    if (b.LinkLanes.TryGetValue(lane.LinkId, out var ll))
                    {
                        if ((lane.Side == "left" || lane.Side == "both") && ll.forward.Count > 1) busIds.Add(ll.forward[0]);
                        if ((lane.Side == "right" || lane.Side == "both") && ll.backward.Count > 1) busIds.Add(ll.backward[0]);
                    }
                rules.SetBusLanes(busIds);
            }
            string cycleFile = Path.Combine(dir, "cycle_lanes.json");
            if (File.Exists(cycleFile))
            {
                var cyc = new List<(int, double, bool)>();
                foreach (var lane in LaneRestriction.ListFromJson(File.ReadAllText(cycleFile), false))
                    if (lane.Kind != "cycle_track" && b.LinkLanes.TryGetValue(lane.LinkId, out var ll))
                    {
                        double cw = Math.Max(1.2, Math.Min(2.0, lane.WidthM > 0 ? lane.WidthM : 1.5));
                        if ((lane.Side == "left" || lane.Side == "both") && ll.forward.Count > 0) cyc.Add((ll.forward[0], cw, lane.Kind == "mandatory_solid"));
                        if ((lane.Side == "right" || lane.Side == "both") && ll.backward.Count > 0) cyc.Add((ll.backward[0], cw, lane.Kind == "mandatory_solid"));
                    }
                rules.SetCycleLanes(cyc, 3.25);
            }
            var speed = new SpeedRule();
            var zoneChange = new SpeedZoneChangeRule();
            var keepLeft = new KeepLeftRule(g);
            var cancel = new SignalCancelRule();
            var follow = new FollowingDistanceRule();
            var lights = Enumerable.Repeat(LightState.Green, Math.Max(1, b.Signals.GroupCount)).ToList();
            var events = new List<RuleEvent>();
            var users = new List<RoadUser>();
            var where = new List<(double t, string name, int ind, double s, double len)>();
            var nearPeople = new List<(double t, string text)>();
            // The map's own pedestrians walk about while the careful driver passes (no cars).
            TownPedestrians? peds = null;
            TownTraffic? traffic = null;
            foreach (var pf in new[] { "pedestrian_routes.json", "pedestrians.json" })
                if (peds == null && File.Exists(Path.Combine(dir, pf)))
                {
                    traffic = new TownTraffic(g, b.Signals, new TownTrafficParams { TargetCars = 0 }, 11);
                    peds = new TownPedestrians(g, b.LoadPedestrianRoutes(File.ReadAllText(Path.Combine(dir, pf))), 16, 5);
                }
            var noPeople = new List<Pedestrian>();

            // School zones, as the game runs them (sign positions, headings and zone extents from warning_signs.json); the careful driver slows to 20 mph inside one.
            SchoolSlowRule? school = null;
            string signsFile = Path.Combine(dir, "warning_signs.json");
            if (File.Exists(signsFile))
            {
                var centres = new List<Vec2>(); var heads = new List<double>(); var ext = new List<(double, double)>();
                foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(signsFile)))["warningSigns"]))
                {
                    var sg = MiniJson.Obj(o);
                    if ((string?)sg.Get("kind") != "school" || (sg.Get("advanceWarningOnly") is bool aw && aw)) continue;
                    centres.Add(new Vec2(MiniJson.Num(sg["x"]), MiniJson.Num(sg["z"])));
                    heads.Add(MiniJson.Num(sg["heading"]) * Math.PI / 180);
                    ext.Add((sg.Get("zoneStartM") is double zs ? zs : 90, sg.Get("zoneEndM") is double ze ? ze : 30));
                }
                if (centres.Count > 0) school = new SchoolSlowRule(centres, heads, ext);
            }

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
                bool inSchool = school != null && school.InZone;
                if (inSchool) v = Math.Min(v, 8.5);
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
                    if (school != null)
                    {
                        school.OnFrame(frame, peds != null ? peds.People : noPeople, events);
                        v = school.InZone ? Math.Min(Math.Min(seg.SpeedLimitMph * 0.44704 * 0.92, 12.5), 8.5) : Math.Min(seg.SpeedLimitMph * 0.44704 * 0.92, 12.5);
                    }
                    var driverState = new CarState { X = p.X, Z = p.Z, Heading = h, SpeedMps = v };
                    if (peds != null) { peds.Step(dt, traffic!, driverState); }
                    rules.OnFrame(frame, lights, peds != null ? peds.People : noPeople, users, events);
                    if (peds != null)
                        foreach (var pp in peds.People)
                            if ((pp.Position - new Vec2(p.X, p.Z)).Length < 25)
                            {
                                var ns = g.Nearest(pp.Position, out _, out double nd, lanesOnly: true);
                                nearPeople.Add((t, $"person {pp.Id} {pp.State} heading {pp.Heading * 180 / Math.PI:0}° {nd:0.0} m from lane of {ns?.SourceId} ({ns?.Name}, sidewalk {(ns != null ? rp.Links.Find(l => l.Id == ns.SourceId)?.Sidewalk : "?")})"));
                            }
                    speed.OnFrame(frame, seg.SpeedLimitMph, events);
                    zoneChange.OnFrame(frame, seg.SpeedLimitMph, events);
                    keepLeft.OnFrame(frame, users, events);
                    cancel.OnFrame(frame, events);
                    follow.OnFrame(frame, users, events);
                }
                dist = segStart + seg.Length;
            }

            var faults = events.Where(e => e.Outcome == RuleOutcome.Violation && !NotJudged.Contains(e.RuleId)).ToList();
            var tally = faults.GroupBy(e => e.RuleId + " " + e.Severity).OrderByDescending(x => x.Count()).Select(x => $"{x.Count()} x {x.Key}");
            TestContext.WriteLine($"LAP {lap}: followed {covered} of {linkEntries.Count} links, {t:0} s, {faults.Count} false faults: {string.Join("; ", tally)}");
            foreach (var f in faults.Take(6))
            {
                var w = where.OrderBy(x => Math.Abs(x.t - f.Time)).First();
                if (f.RuleId == PedestrianPassingRule.RuleId)
                    foreach (var np in nearPeople.Where(x => Math.Abs(x.t - f.Time) < 4).Select(x => x.text).Distinct().Take(4)) TestContext.WriteLine("      near: " + np);
                TestContext.WriteLine($"   {f.Time:0.0}s {f.RuleId} on '{w.name}' at {w.s:0}/{w.len:0} m, indicator {w.ind}: {f.Message}");
            }

            int allowed = Baseline.TryGetValue(lap, out var n) ? n : 0; // a pack with no entry must be spotless
            Assert.That(faults.Count, Is.LessThanOrEqualTo(allowed), $"{pack}: the careful driver got more false faults than before");
        }
    }
}
