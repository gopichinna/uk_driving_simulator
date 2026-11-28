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
            var trunks = new MeshBuilder();
            var leaves = new MeshBuilder();
            var leavesHigh = new MeshBuilder();
            int lamps = 0, trees = 0;
            string source = "inferred";

            // ---- street lamps ----
            var lampFile = CityFile("street_lights.json");
            if (File.Exists(lampFile) && MiniJson.Parse(File.ReadAllText(lampFile)) is Dictionary<string, object> lroot
                && (lroot.TryGetValue("streetLights", out var ll) || lroot.TryGetValue("lights", out ll)))
            {
                source = "street_lights.json";
                foreach (var o in MiniJson.Arr(ll))
                {
                    if (lamps >= MaxLamps) break;
                    var d = MiniJson.Obj(o);
                    var at = new Vec2(MiniJson.Num(d["x"]), MiniJson.Num(d["z"]));
                    double heading = d.TryGetValue("heading", out var hv) && hv is double hd ? hd * System.Math.PI / 180 : 0;
                    if (!InBuilding(at)) { Lamp(poles, heads, at, heading); lamps++; }
                }
            }
            else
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
                        if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 0.6)) continue;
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
                    Tree(trunks, leaves, leavesHigh, at, size == "small" ? 0.75f : size == "large" ? 1.3f : 1f, trees);
                    trees++;
                }
            }
            else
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
                        if (InBuilding(at) || TooCloseToOtherRoad(built.Graph, at, 3.0)) continue;
                        Tree(trunks, leaves, leavesHigh, at, 0.8f + (hash >> 16 & 7) * 0.08f, i);
                        if (++trees >= MaxTrees) break;
                    }
                }
            }

            var furniture = new GameObject("StreetFurniture").transform;
            furniture.SetParent(world, false);
            poles.Save($"{MeshPrefix}_LampPoles", furniture, m.Pole);
            heads.Save($"{MeshPrefix}_LampHeads", furniture, Mat("LampHead", new Color(0.92f, 0.88f, 0.62f)));
            trunks.Save($"{MeshPrefix}_TreeTrunks", furniture, m.Trunk);
            leaves.Save($"{MeshPrefix}_TreeLeaves", furniture, m.Leaves);
            leavesHigh.Save($"{MeshPrefix}_TreeTops", furniture, Mat("LeavesLight", new Color(0.30f, 0.62f, 0.28f)));
            Debug.Log($"[LToLocal] {s_city}: {lamps} street lamps ({source}) and {trees} trees drawn.");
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

        private static void Tree(MeshBuilder trunks, MeshBuilder leaves, MeshBuilder leavesHigh, Vec2 at, float scale, int variant)
        {
            trunks.Box(at, 0, 0.14 * scale, 0.14 * scale, 0f, 2.4f * scale);
            leaves.Frustum(at, 1.9f * scale, 1.3f * scale, 2.0f * scale, 4.4f * scale, 7);
            leavesHigh.Frustum(at, 1.2f * scale, 0.1f * scale, 4.4f * scale, 6.0f * scale, 7);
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
