#nullable enable
using System.Collections.Generic;
using System.IO;
using LToLocal.Sim;
using UnityEditor;
using UnityEngine;

namespace LToLocal.EditorTools
{
    /// <summary>
    /// Street lights and trees for the city scenes. Each map uses the content pipeline's street_lights.json and trees.json when
    /// they exist (real positions from OSM); otherwise lamps and trees are placed along the road network by rule, so every
    /// map has them. Lamps and trees are merged into a few meshes per scene, so thousands of them cost almost nothing.
    /// </summary>
    public static partial class ProjectSetup
    {
        private const int MaxLamps = 3500, MaxTrees = 4500;

        private static void StreetFurniture(Transform world, Palette m, RoadPack pack, RoadPackGraph built)
        {
            var poles = new MeshBuilder();
            var heads = new MeshBuilder();
            var treeCells = new Dictionary<(int, int), TreeSet>();
            int lamps = 0, trees = 0;
            string source = "inferred";
            var realLamps = new List<Vec2>();
            var realTrees = new List<Vec2>();

            // ---- street lamps ----
            var lampFile = CityFile("street_lights.json");
            if (File.Exists(lampFile) && MiniJson.Parse(File.ReadAllText(lampFile)) is Dictionary<string, object> lroot
                && (lroot.TryGetValue("lamps", out var ll) || lroot.TryGetValue("streetLights", out ll)))
            {
                source = "street_lights.json";
                foreach (var o in MiniJson.Arr(ll))
                {
                    if (lamps >= MaxLamps) break;
                    var d = MiniJson.Obj(o);
                    var at = new Vec2(MiniJson.Num(d["x"]), MiniJson.Num(d["z"]));
                    double heading = d.TryGetValue("heading", out var hv) && hv is double hd ? hd * System.Math.PI / 180 : 0;
                    if (!InBuilding(at)) { Lamp(poles, heads, at, heading); lamps++; realLamps.Add(at); }
                }
            }
            // Roads the data does not cover get lamps by rule (every ~38 m), but never within 20 m of a real lamp.
            {
                foreach (var l in pack.Links)
                {
                    if (lamps >= MaxLamps) break;
                    if (!l.InMainNetwork || l.Geometry.Count < 2 || !LitClass(l.RoadClass) || l.SpeedLimitMph > 40) continue;
                    var path = new PathPolyline(l.Geometry);
                    double rw = System.Math.Max(l.WidthM, (l.LanesForward + l.LanesBackward) * 3.0);
                    int i = 0;
                    for (double s = 14; s < path.Length - 14; s += 38, i++)
                    {
                        var (p, h) = path.Sample(s);
                        int side = (i + (l.Id.GetHashCode() & 1)) % 2 == 0 ? 1 : -1; // alternate sides of the road
                        var at = p + Vec2.FromHeading(h).LeftNormal * (side * (rw / 2 + 1.0));
                        if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 0.6) || NearAny(realLamps, at, 20)) continue;
                        // The arm reaches over the road: the head points from the kerb towards the carriageway.
                        Lamp(poles, heads, at, h + (side > 0 ? System.Math.PI / 2 : -System.Math.PI / 2));
                        if (++lamps >= MaxLamps) break;
                    }
                }
            }

            // ---- trees ----
            var treeFile = CityFile("trees.json");
            if (File.Exists(treeFile) && MiniJson.Parse(File.ReadAllText(treeFile)) is Dictionary<string, object> troot && troot.TryGetValue("trees", out var tl))
            {
                foreach (var o in MiniJson.Arr(tl))
                {
                    if (trees >= MaxTrees) break;
                    var d = MiniJson.Obj(o);
                    var at = new Vec2(MiniJson.Num(d["x"]), MiniJson.Num(d["z"]));
                    string size = d.TryGetValue("size", out var sv) ? sv as string ?? "medium" : "medium";
                    if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 3.0)) continue;
                    Tree(TreeCell(treeCells, at), at, size == "small" ? 0.75f : size == "large" ? 1.3f : 1f, trees);
                    trees++;
                    realTrees.Add(at);
                }
            }
            // Verges the data does not cover get trees by rule, never within 7 m of a real one.
            {
                foreach (var l in pack.Links)
                {
                    if (trees >= MaxTrees) break;
                    if (l.Geometry.Count < 2 || l.RoadClass == "service" || l.RoadClass == "motorway") continue;
                    var path = new PathPolyline(l.Geometry);
                    double rw = System.Math.Max(l.WidthM, (l.LanesForward + l.LanesBackward) * 3.0);
                    double spacing = l.RoadClass == "residential" || l.RoadClass == "unclassified" ? 15 : 24;
                    int i = 0;
                    for (double s = 18; s < path.Length - 18; s += spacing, i++)
                    {
                        uint hash = Hash(l.Id, i);
                        if (hash % 100 >= 62) continue; // not every spot gets a tree
                        var (p, h) = path.Sample(s);
                        int side = (hash >> 8 & 1) == 0 ? 1 : -1;
                        double off = rw / 2 + 3.2 + (hash >> 12 & 7) * 0.35;
                        var at = p + Vec2.FromHeading(h).LeftNormal * (side * off);
                        if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 3.0) || NearAny(realTrees, at, 7)) continue;
                        Tree(TreeCell(treeCells, at), at, 0.8f + (hash >> 16 & 7) * 0.08f, i);
                        if (++trees >= MaxTrees) break;
                    }
                }
            }

            var furniture = new GameObject("StreetFurniture").transform;
            furniture.SetParent(world, false);
            poles.Save($"{MeshPrefix}_LampPoles", furniture, m.Pole);
            heads.Save($"{MeshPrefix}_LampHeads", furniture, Mat("LampHead", new Color(0.92f, 0.88f, 0.62f)));
            // Trees are grouped into 300 m squares so the phone only draws the ones in view: two meshes per square (trunks, leaves).
            var matAtlas = Mat("LeavesAtlas", new Color(0.30f, 0.55f, 0.22f));
            foreach (var kv in treeCells)
            {
                string cell = $"{kv.Key.Item1}_{kv.Key.Item2}".Replace("-", "m");
                kv.Value.Trunks.Save($"{MeshPrefix}_TreeTrunks_{cell}", furniture, m.Trunk);
                kv.Value.Leaves.Save($"{MeshPrefix}_TreeLeaves_{cell}", furniture, matAtlas);
            }
            HedgesAndRoadDetails(furniture, pack, built);
            Debug.Log($"[LToLocal] {s_city}: {lamps} street lamps ({source}) and {trees} trees drawn.");
            CrossingAndSmallFurniture(furniture, m, built);
        }

        /// <summary>Belisha beacons, crossing signal poles and button boxes (crossing_furniture.json) and bollards, benches, shelters, post boxes and bins (small_furniture.json).</summary>
        private static void CrossingAndSmallFurniture(Transform furniture, Palette m, RoadPackGraph built)
        {
            var poles = new MeshBuilder(); var orange = new MeshBuilder(); var black = new MeshBuilder(); var red = new MeshBuilder();
            var wood = new MeshBuilder(); var glass = new MeshBuilder(); var green = new MeshBuilder(); var white = new MeshBuilder();
            int crossings = 0, small = 0;
            var cf = CityFile("crossing_furniture.json");
            if (File.Exists(cf) && MiniJson.Parse(File.ReadAllText(cf)) is Dictionary<string, object> croot && croot.TryGetValue("crossings", out var cl))
                foreach (var co in MiniJson.Arr(cl))
                {
                    var c = MiniJson.Obj(co);
                    string kind = c.TryGetValue("kind", out var kv) ? kv as string ?? "" : "";
                    foreach (var io in MiniJson.Arr(c["items"]))
                    {
                        var d = MiniJson.Obj(io);
                        var at = new Vec2(MiniJson.Num(d["x"]), MiniJson.Num(d["z"]));
                        double h = d.TryGetValue("heading", out var hv) && hv is double hd ? hd * System.Math.PI / 180 : 0;
                        if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 0.2)) continue;
                        string type = d.TryGetValue("type", out var tv) ? tv as string ?? "" : "";
                        if (type == "belisha")
                        {
                            poles.Box(at, 0, 0.04, 0.04, 0f, 2.4f);
                            orange.Frustum(at + new Vec2(0, 0), 0.22f, 0.22f, 2.4f, 2.8f, 8);   // the amber globe on top
                        }
                        else if (type == "signal_pole")
                        {
                            poles.Box(at, 0, 0.05, 0.05, 0f, 2.6f);
                            black.Box(at + Vec2.FromHeading(h) * 0.1, h, 0.13, 0.08, 1.7f, 2.6f); // the signal head
                        }
                        else if (type == "button_box")
                        {
                            black.Box(at + Vec2.FromHeading(h) * 0.12, h, 0.08, 0.06, 1.0f, 1.3f);
                        }
                        crossings++;
                    }
                }
            var sf = CityFile("small_furniture.json");
            if (File.Exists(sf) && MiniJson.Parse(File.ReadAllText(sf)) is Dictionary<string, object> sroot && sroot.TryGetValue("items", out var sl))
                foreach (var so in MiniJson.Arr(sl))
                {
                    var d = MiniJson.Obj(so);
                    var at = new Vec2(MiniJson.Num(d["x"]), MiniJson.Num(d["z"]));
                    double h = d.TryGetValue("heading", out var hv) && hv is double hd ? hd * System.Math.PI / 180 : 0;
                    if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 0.2)) continue;
                    switch (d.TryGetValue("kind", out var kv) ? kv as string ?? "" : "")
                    {
                        case "bollard": white.Box(at, 0, 0.07, 0.07, 0f, 0.9f); break;
                        case "bench": wood.Box(at, h, 0.28, 0.8, 0.35f, 0.5f); wood.Box(at - Vec2.FromHeading(h + System.Math.PI / 2) * 0.28, h, 0.04, 0.8, 0.5f, 1.0f); break;
                        case "shelter": glass.Box(at, h, 1.0, 1.8, 0f, 2.5f); break;
                        case "post_box": red.Box(at, h, 0.22, 0.22, 0f, 1.2f); break;
                        case "waste_basket": green.Box(at, 0, 0.16, 0.16, 0f, 0.9f); break;
                        default: continue;
                    }
                    small++;
                }
            poles.Save($"{MeshPrefix}_CrossPoles", furniture, m.Pole);
            orange.Save($"{MeshPrefix}_Beacons", furniture, Mat("Beacon", new Color(1f, 0.62f, 0.08f)));
            black.Save($"{MeshPrefix}_CrossBoxes", furniture, Mat("SignalBox", new Color(0.08f, 0.08f, 0.09f)));
            red.Save($"{MeshPrefix}_PostBoxes", furniture, Mat("PostBox", new Color(0.78f, 0.1f, 0.1f)));
            wood.Save($"{MeshPrefix}_Benches", furniture, Mat("Bench", new Color(0.50f, 0.34f, 0.20f)));
            glass.Save($"{MeshPrefix}_Shelters", furniture, Mat("Shelter", new Color(0.55f, 0.72f, 0.80f)));
            green.Save($"{MeshPrefix}_Bins", furniture, Mat("Bin", new Color(0.18f, 0.35f, 0.22f)));
            white.Save($"{MeshPrefix}_Bollards", furniture, Mat("Bollard", new Color(0.92f, 0.92f, 0.92f)));
            Debug.Log($"[LToLocal] {s_city}: {crossings} crossing items and {small} small furniture items drawn.");
        }

        private static bool NearAny(List<Vec2> pts, Vec2 p, double within)
        {
            foreach (var q in pts) if ((q - p).Length < within) return true;
            return false;
        }

        private static bool LitClass(string roadClass) =>
            roadClass == "residential" || roadClass == "tertiary" || roadClass == "secondary" || roadClass == "primary" || roadClass == "trunk" || roadClass == "unclassified";

        private static uint Hash(string id, int i)
        {
            uint h = 2166136261;
            foreach (char c in id) h = (h ^ c) * 16777619;
            h = (h ^ (uint)i) * 16777619;
            h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
            return h;
        }

        /// <summary>A lamp column with an arm and head; the arm points along <paramref name="towards"/> (a heading) over the road.</summary>
        private static void Lamp(MeshBuilder poles, MeshBuilder heads, Vec2 at, double towards)
        {
            poles.Box(at, 0, 0.07, 0.07, 0f, 5.2f);
            Vec2 dir = Vec2.FromHeading(towards);
            poles.Box(at + dir * 0.55, towards, 0.04, 0.6, 5.1f, 5.2f);
            heads.Box(at + dir * 1.05, towards, 0.16, 0.28, 4.95f, 5.1f);
        }

        /// <summary>Garden hedges behind the pavements, and wear on the road: repair patches and manhole covers. Both are merged into a few meshes per 300 m square.</summary>
        private static void HedgesAndRoadDetails(Transform furniture, RoadPack pack, RoadPackGraph built)
        {
            var hedgeCells = new Dictionary<(int, int), MeshBuilder>();
            var patchCells = new Dictionary<(int, int), MeshBuilder>();
            var holeCells = new Dictionary<(int, int), MeshBuilder>();
            MeshBuilder Cell(Dictionary<(int, int), MeshBuilder> d, Vec2 at)
            {
                var key = ((int)System.Math.Floor(at.X / 300.0), (int)System.Math.Floor(at.Z / 300.0));
                if (!d.TryGetValue(key, out var mb)) d[key] = mb = new MeshBuilder();
                return mb;
            }
            int hedges = 0, patches = 0, holes = 0;
            foreach (var l in pack.Links)
            {
                if (l.Geometry.Count < 2 || l.RoadClass == "motorway" || l.RoadClass == "trunk") continue;
                var path = new PathPolyline(l.Geometry);
                double rw = System.Math.Max(l.WidthM, (l.LanesForward + l.LanesBackward) * 3.0);
                bool residential = l.RoadClass == "residential" || l.RoadClass == "unclassified" || l.RoadClass == "tertiary";
                int i = 0;
                // Hedges: short runs with gaps (driveways), both sides, residential streets only.
                if (residential && l.RoadClass != "service")
                    for (double s = 14; s < path.Length - 14; s += 7.5, i++)
                    {
                        uint hash = Hash(l.Id + 91, i);
                        if (hash % 100 >= 55) continue;
                        var (p, h) = path.Sample(s);
                        int side = (hash >> 8 & 1) == 0 ? 1 : -1;
                        var at = p + Vec2.FromHeading(h).LeftNormal * (side * (rw / 2 + 3.7));
                        if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 3.4)) continue;
                        float len = 2.4f + (hash >> 12 & 3) * 0.5f, ht = 0.9f + (hash >> 16 & 3) * 0.2f;
                        Cell(hedgeCells, at).Box(at, h, 0.32, len, 0f, ht);
                        hedges++;
                    }
                // Road wear: a repair patch or a manhole cover now and then.
                if (l.RoadClass == "service") continue;
                int j = 0;
                for (double s = 20; s < path.Length - 20; s += 38, j++)
                {
                    uint hash = Hash(l.Id + 7, j);
                    if (hash % 100 >= 45) continue;
                    var (p, h) = path.Sample(s);
                    double lateral = ((hash >> 8 & 15) / 15.0 - 0.5) * (rw * 0.55);
                    var at = p + Vec2.FromHeading(h).LeftNormal * lateral;
                    if (TooCloseToOtherRoad(built.Graph, at, 0.0) && false) continue;
                    if ((hash >> 4 & 3) == 0) { Cell(holeCells, at).Disc(at, 0.36f, 0.0128f, 10); holes++; }
                    else { Cell(patchCells, at).Box(at, h, 0.8 + (hash >> 12 & 3) * 0.12, 1.1 + (hash >> 14 & 3) * 0.3, 0.0120f, 0.0124f); patches++; }
                }
            }
            var hedgeMat = Mat("Hedge", new Color(0.20f, 0.42f, 0.16f));
            var patchMat = Mat("RoadPatch", new Color(0.22f, 0.22f, 0.24f));
            var holeMat = Mat("Manhole", new Color(0.19f, 0.19f, 0.21f));
            foreach (var kv in hedgeCells) kv.Value.Save($"{MeshPrefix}_Hedges_{kv.Key.Item1}_{kv.Key.Item2}".Replace("-", "m"), furniture, hedgeMat);
            foreach (var kv in patchCells) kv.Value.Save($"{MeshPrefix}_Patches_{kv.Key.Item1}_{kv.Key.Item2}".Replace("-", "m"), furniture, patchMat);
            foreach (var kv in holeCells) kv.Value.Save($"{MeshPrefix}_Manholes_{kv.Key.Item1}_{kv.Key.Item2}".Replace("-", "m"), furniture, holeMat);
            Debug.Log($"[LToLocal] {s_city}: {hedges} hedge runs, {patches} road patches, {holes} manholes.");
        }

        private sealed class TreeSet { public readonly MeshBuilder Trunks = new MeshBuilder(), Leaves = new MeshBuilder { UV = new List<Vector2>() }; }

        private static TreeSet TreeCell(Dictionary<(int, int), TreeSet> cells, Vec2 at)
        {
            var key = ((int)System.Math.Floor(at.X / 300.0), (int)System.Math.Floor(at.Z / 300.0));
            if (!cells.TryGetValue(key, out var set)) cells[key] = set = new TreeSet();
            return set;
        }

        /// <summary>A tree made of a tapering trunk and a canopy of three overlapping leaf clumps in different greens (dark low down, light on top), each tree a little different.</summary>
        private static void Tree(TreeSet set, Vec2 at, float scale, int variant)
        {
            var rnd = new System.Random(variant * 7919 + (int)(at.X * 13 + at.Z * 31));
            float s = scale * (0.9f + (float)rnd.NextDouble() * 0.25f);
            set.Trunks.Frustum(at, 0.20f * s, 0.10f * s, 0f, 2.8f * s, 6);
            float spread = 0.9f * s;
            double a0 = rnd.NextDouble() * System.Math.PI * 2;
            // two lower clumps either side, one on top
            for (int k = 0; k < 2; k++)
            {
                double a = a0 + k * 2.4 + rnd.NextDouble() * 0.5;
                var c = at + new Vec2(System.Math.Sin(a), System.Math.Cos(a)) * spread * (0.7 + rnd.NextDouble() * 0.5);
                float cy = (3.3f + (float)rnd.NextDouble() * 0.5f) * s, r = (1.35f + (float)rnd.NextDouble() * 0.3f) * s;
                set.Leaves.Blob(c, cy, r, r * 0.85f, r, variant * 31 + k, k == 0 ? 0 : 1);
            }
            float topR = (1.45f + (float)rnd.NextDouble() * 0.3f) * s;
            set.Leaves.Blob(at + new Vec2((rnd.NextDouble() - 0.5) * 0.4, (rnd.NextDouble() - 0.5) * 0.4) * s, 4.4f * s, topR, topR * 0.8f, topR, variant * 31 + 7, 2);
            set.Leaves.Blob(at, 3.7f * s, 1.5f * s, 1.1f * s, 1.5f * s, variant * 31 + 11, 1);
        }

        private static bool InBuilding(Vec2 p)
        {
            foreach (var fp in s_footprints)
            {
                double minX = double.MaxValue, maxX = double.MinValue, minZ = double.MaxValue, maxZ = double.MinValue;
                foreach (var q in fp) { if (q.X < minX) minX = q.X; if (q.X > maxX) maxX = q.X; if (q.Z < minZ) minZ = q.Z; if (q.Z > maxZ) maxZ = q.Z; }
                if (p.X < minX - 1.5 || p.X > maxX + 1.5 || p.Z < minZ - 1.5 || p.Z > maxZ + 1.5) continue;
                if (Geo2.PointInPolygon(p, fp)) return true;
                // Keep a little clear of walls as well.
                for (int i = 0; i < fp.Count; i++) if ((fp[i] - p).Length < 1.5) return true;
            }
            return false;
        }

        /// <summary>True when the point is nearer to any lane than <paramref name="clearance"/> (so lamps and trees never stand in a carriageway).</summary>
        private static bool TooCloseToOtherRoad(LaneGraph g, Vec2 p, double clearance)
        {
            g.Nearest(p, out _, out double d, lanesOnly: true);
            return d < clearance + 1.6;
        }
    }
}
