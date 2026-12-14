#nullable enable
using System.Collections.Generic;
using System.IO;
using LToLocal.Game;
using LToLocal.Sim;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace LToLocal.EditorTools
{
    /// <summary>
    /// "Wolverhampton (beta)": real streets from the OSM-derived road pack and building footprints (ODbL).
    /// Thousands of road pieces are merged into a few meshes so the phone draws them cheaply.
    /// </summary>
    public static partial class ProjectSetup
    {
        public const string WolverhamptonScene = "Assets/Scenes/Wolverhampton.unity";
        public const string TestAreaScene = "Assets/Scenes/WolverhamptonTestArea.unity";
        public const string MotorwayScene = "Assets/Scenes/Motorway.unity";
        public const string SuburbScene = "Assets/Scenes/SuburbPractice.unity";
        public const string RuralScene = "Assets/Scenes/RuralPractice.unity";
        public const string RingRoadScene = "Assets/Scenes/RingRoadPractice.unity";
        public const string CoventryScene = "Assets/Scenes/Coventry.unity";
        public const string QueslettScene = "Assets/Scenes/Queslett.unity";
        /// <summary>The content/cities folder being built (a city builder is shared by every real-streets course).</summary>
        private static string s_city = "wolverhampton";
        private static string CityFile(string name) => $"../content/cities/{s_city}/{name}";
        private static string PackPath => CityFile("roadpack.json");
        /// <summary>Each city's merged meshes get their own asset names, so building one city never overwrites another's.</summary>
        private static string MeshPrefix => s_city == "wolverhampton" ? "Wolv" : "City_" + s_city.Replace('-', '_');
        private static string BuildingsPath => CityFile("buildings.json");
        private static readonly List<List<Vec2>> s_footprints = new List<List<Vec2>>();

        /// <summary>Collects quads and polygons into one mesh (32-bit indices).</summary>
        private sealed class MeshBuilder
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<int> T = new List<int>();
            /// <summary>When set, vertices carry their own UVs (the leaf clumps pick a green by where they sit in the picture).</summary>
            public List<Vector2>? UV;

            public void Strip(IReadOnlyList<Vec2> pts, float width, float y)
            {
                int n = pts.Count, start = V.Count;
                if (n < 2) return;
                for (int i = 0; i < n; i++)
                {
                    Vec2 prev = pts[Mathf.Max(0, i - 1)], next = pts[Mathf.Min(n - 1, i + 1)], dir = next - prev;
                    double len = dir.Length;
                    Vec2 left = len > 1e-6 ? new Vec2(-dir.Z / len, dir.X / len) : new Vec2(-1, 0);
                    V.Add(P(pts[i] + left * (width / 2), y));
                    V.Add(P(pts[i] - left * (width / 2), y));
                }
                for (int i = 0; i < n - 1; i++)
                {
                    int a = start + i * 2, b = a + 2;
                    T.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                }
            }

            public void Quad(Vec2 a, Vec2 b, float width, float y) => Strip(new[] { a, b }, width, y);

            /// <summary>Flat convex polygon (triangle fan), facing up.</summary>
            public void Polygon(List<Vec2> hull, float y)
            {
                if (hull.Count < 3) return;
                int s = V.Count;
                foreach (var p in hull) V.Add(P(p, y));
                for (int i = 1; i + 1 < hull.Count; i++) T.AddRange(new[] { s, s + i + 1, s + i });
            }

            public void Disc(Vec2 c, float r, float y, int sides = 16)
            {
                int centre = V.Count;
                V.Add(P(c, y));
                for (int i = 0; i < sides; i++)
                {
                    double t = 2 * System.Math.PI * i / sides;
                    V.Add(P(c + new Vec2(System.Math.Sin(t), System.Math.Cos(t)) * r, y));
                }
                for (int i = 0; i < sides; i++) T.AddRange(new[] { centre, centre + 1 + i, centre + 1 + (i + 1) % sides });
            }

            /// <summary>A building: walls plus a flat roof (ear-clipped).</summary>
            public void Prism(List<Vec2> footprint, float height, MeshBuilder? shop = null)
            {
                var poly = new List<Vec2>(footprint);
                if (poly.Count > 3 && (poly[0] - poly[poly.Count - 1]).Length < 0.01) poly.RemoveAt(poly.Count - 1);
                if (poly.Count < 3) return;
                if (SignedArea(poly) < 0) poly.Reverse(); // anticlockwise (seen from above)
                for (int i = 0; i < poly.Count; i++)
                {
                    Vec2 a = poly[i], b = poly[(i + 1) % poly.Count];
                    float split = shop != null && height >= 6f ? 3.3f : 0f;   // a shopfront on the ground floor of the taller buildings
                    if (split > 0f) shop!.Wall(a, b, 0f, split);
                    Wall(a, b, split, height);
                }
                int roof = V.Count;
                foreach (var p in poly) V.Add(P(p, height));
                foreach (var tri in EarClip(poly)) T.AddRange(new[] { roof + tri.a, roof + tri.c, roof + tri.b });
            }

            /// <summary>One flat wall between two heights, facing outward for a footprint wound anticlockwise.</summary>
            public void Wall(Vec2 a, Vec2 b, float y0, float y1)
            {
                int s = V.Count;
                V.Add(P(a, y0)); V.Add(P(b, y0)); V.Add(P(b, y1)); V.Add(P(a, y1));
                T.AddRange(new[] { s, s + 2, s + 1, s, s + 3, s + 2 });
            }

            /// <summary>A rectangular block (pole, arm, trunk) between two heights, turned to a heading.</summary>
            public void Box(Vec2 centre, double heading, double halfWidth, double halfLength, float y0, float y1)
            {
                Vec2 f = Vec2.FromHeading(heading), l = f.LeftNormal;
                var poly = new List<Vec2>
                {
                    centre + f * halfLength + l * halfWidth, centre - f * halfLength + l * halfWidth,
                    centre - f * halfLength - l * halfWidth, centre + f * halfLength - l * halfWidth,
                };
                Column(poly, y0, y1, null);
            }

            /// <summary>A lumpy ball (a clump of leaves): a low-poly ellipsoid with the points nudged in and out so no two look alike.</summary>
            public void Blob(Vec2 centre, float cy, float rx, float ry, float rz, int seed, int tone = 1, int rings = 4, int segs = 7)
            {
                var rnd = new System.Random(seed);
                int s0 = V.Count; Vector3 c = new Vector3((float)centre.X, cy, (float)centre.Z);
                V.Add(c + new Vector3(0, ry * (0.95f + (float)rnd.NextDouble() * 0.15f), 0));
                for (int r = 1; r < rings; r++)
                {
                    float phi = Mathf.PI * r / rings;
                    for (int g = 0; g < segs; g++)
                    {
                        float th = 2 * Mathf.PI * (g + 0.5f * (r % 2)) / segs, j = 0.82f + (float)rnd.NextDouble() * 0.32f;
                        V.Add(c + new Vector3(rx * Mathf.Sin(phi) * Mathf.Sin(th) * j, ry * Mathf.Cos(phi) * (0.9f + (float)rnd.NextDouble() * 0.2f), rz * Mathf.Sin(phi) * Mathf.Cos(th) * j));
                    }
                }
                int bottom = V.Count; V.Add(c + new Vector3(0, -ry * 0.9f, 0));
                var tris = new List<int>();
                for (int g = 0; g < segs; g++) tris.AddRange(new[] { s0, s0 + 1 + g, s0 + 1 + (g + 1) % segs });
                for (int r = 0; r < rings - 2; r++)
                    for (int g = 0; g < segs; g++)
                    {
                        int a = s0 + 1 + r * segs + g, b = s0 + 1 + r * segs + (g + 1) % segs, d = a + segs, e = b + segs;
                        tris.AddRange(new[] { a, d, b, b, d, e });
                    }
                int last = s0 + 1 + (rings - 2) * segs;
                for (int g = 0; g < segs; g++) tris.AddRange(new[] { bottom, last + (g + 1) % segs, last + g });
                // wind every triangle so it faces outward
                for (int i = 0; i < tris.Count; i += 3)
                {
                    Vector3 p0 = V[tris[i]], p1 = V[tris[i + 1]], p2 = V[tris[i + 2]];
                    Vector3 nrm = Vector3.Cross(p1 - p0, p2 - p0), mid = (p0 + p1 + p2) / 3f - c;
                    if (Vector3.Dot(nrm, mid) > 0) { int tmp = tris[i + 1]; tris[i + 1] = tris[i + 2]; tris[i + 2] = tmp; }   // Unity draws clockwise faces
                    T.Add(tris[i]); T.Add(tris[i + 1]); T.Add(tris[i + 2]);
                }
                if (UV != null)
                    for (int i = s0; i < V.Count; i++)   // the leaf picture has three greens side by side: dark, mid, light
                        UV.Add(new Vector2(tone / 3f + 0.03f + Mathf.Repeat((V[i].x + V[i].z * 0.7f) * 0.35f, 1f) * 0.27f, Mathf.Repeat(V[i].y * 0.35f, 1f)));
            }

            /// <summary>A round column that narrows (a tree's canopy): radius r0 at y0 to r1 at y1, with a flat top.</summary>
            public void Frustum(Vec2 centre, float r0, float r1, float y0, float y1, int sides = 7)
            {
                var low = new List<Vec2>();
                var high = new List<Vec2>();
                for (int i = 0; i < sides; i++)
                {
                    double a = 2 * System.Math.PI * i / sides;
                    low.Add(centre + new Vec2(System.Math.Sin(a), System.Math.Cos(a)) * r0);
                    high.Add(centre + new Vec2(System.Math.Sin(a), System.Math.Cos(a)) * r1);
                }
                Column(low, y0, y1, high);
            }

            private void Column(List<Vec2> bottom, float y0, float y1, List<Vec2>? top)
            {
                var b = new List<Vec2>(bottom);
                var t = top != null ? new List<Vec2>(top) : new List<Vec2>(bottom);
                if (SignedArea(b) < 0) { b.Reverse(); t.Reverse(); }
                for (int i = 0; i < b.Count; i++)
                {
                    int j = (i + 1) % b.Count, s = V.Count;
                    V.Add(P(b[i], y0)); V.Add(P(b[j], y0)); V.Add(P(t[j], y1)); V.Add(P(t[i], y1));
                    T.AddRange(new[] { s, s + 2, s + 1, s, s + 3, s + 2 });
                }
                int c = V.Count;
                Vec2 mid = new Vec2(0, 0);
                foreach (var p in t) mid += p;
                mid = mid * (1.0 / t.Count);
                V.Add(P(mid, y1));
                foreach (var p in t) V.Add(P(p, y1));
                for (int i = 0; i < t.Count; i++) T.AddRange(new[] { c, c + 1 + (i + 1) % t.Count, c + 1 + i });
            }

            public void Save(string name, Transform parent, Material mat)
            {
                if (V.Count == 0) return;
                var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
                mesh.SetVertices(V);
                mesh.SetTriangles(T, 0);
                if (UV != null && UV.Count == V.Count) mesh.SetUVs(0, UV);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                Directory.CreateDirectory(GeneratedDir);
                string path = $"{GeneratedDir}/{name}.asset";
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(mesh, path);
                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }

            /// <summary>Flat road layers (heights under 10 cm) are lifted three times higher, so footway, road and paint sit 1-4 cm apart. At 1 mm apart they fought for the same depth in the distance and flickered.</summary>
            private static Vector3 P(Vec2 p, float y) => new Vector3((float)p.X, y < 0.1f ? y * 3f : y, (float)p.Z);

            private static double SignedArea(List<Vec2> p)
            {
                double a = 0;
                for (int i = 0; i < p.Count; i++) { Vec2 u = p[i], v = p[(i + 1) % p.Count]; a += u.X * v.Z - v.X * u.Z; }
                return a / 2;
            }

            private static List<(int a, int b, int c)> EarClip(List<Vec2> poly)
            {
                var result = new List<(int, int, int)>();
                var idx = new List<int>();
                for (int i = 0; i < poly.Count; i++) idx.Add(i);
                int guard = 0;
                while (idx.Count > 3 && guard++ < 10000)
                {
                    bool clipped = false;
                    for (int i = 0; i < idx.Count; i++)
                    {
                        int a = idx[(i + idx.Count - 1) % idx.Count], b = idx[i], c = idx[(i + 1) % idx.Count];
                        Vec2 pa = poly[a], pb = poly[b], pc = poly[c];
                        double cross = (pb.X - pa.X) * (pc.Z - pa.Z) - (pb.Z - pa.Z) * (pc.X - pa.X);
                        if (cross <= 1e-9) continue; // reflex
                        bool inside = false;
                        foreach (int k in idx)
                        {
                            if (k == a || k == b || k == c) continue;
                            if (InTri(poly[k], pa, pb, pc)) { inside = true; break; }
                        }
                        if (inside) continue;
                        result.Add((a, b, c));
                        idx.RemoveAt(i);
                        clipped = true;
                        break;
                    }
                    if (!clipped) break; // degenerate: give up on the rest
                }
                if (idx.Count == 3) result.Add((idx[0], idx[1], idx[2]));
                return result;
            }

            private static bool InTri(Vec2 p, Vec2 a, Vec2 b, Vec2 c)
            {
                double d1 = (p.X - b.X) * (a.Z - b.Z) - (a.X - b.X) * (p.Z - b.Z);
                double d2 = (p.X - c.X) * (b.Z - c.Z) - (b.X - c.X) * (p.Z - c.Z);
                double d3 = (p.X - a.X) * (c.Z - a.Z) - (c.X - a.X) * (p.Z - a.Z);
                bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
                return !(neg && pos);
            }
        }

        private static List<Vec2> Mid(IReadOnlyList<Vec2> a, IReadOnlyList<Vec2> b)
        {
            var m = new List<Vec2>();
            int n = System.Math.Min(a.Count, b.Count);
            for (int i = 0; i < n; i++) m.Add((a[i] + b[i]) * 0.5);
            return m;
        }

        /// <summary>
        /// Lane drops and gains from the pack's lane_changes.json (entries marked taper) as UK-style tapered dashed lines: a dropping
        /// lane's divider slants across to the road edge before the lane ends, and a new lane's divider slants out from the edge.
        /// </summary>
        /// <summary>
        /// Roundabout signs from the pack's roundabout_furniture.json: the blue "keep left" disc on each approach (Diagram 610) and the
        /// chevron boards on the central island facing each approach (Diagram 515).
        /// </summary>
        private static void RoundaboutFurniture(Transform world, Palette m, Material black)
        {
            string file = CityFile("roundabout_furniture.json");
            if (!File.Exists(file)) return;
            var root = new GameObject("RoundaboutFurniture").transform;
            root.SetParent(world, false);
            int signs = 0, boards = 0;
            foreach (var ro in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(file)))["roundabouts"]))
            {
                var r = MiniJson.Obj(ro);
                if (r.Get("roundaboutSigns") != null)
                    foreach (var so in MiniJson.Arr(r["roundaboutSigns"]))
                    {
                        var s = MiniJson.Obj(so);
                        var t = new GameObject("KeepLeftSign").transform;
                        t.SetParent(root, false);
                        t.SetPositionAndRotation(new Vector3((float)MiniJson.Num(s["x"]), 0, (float)MiniJson.Num(s["z"])), Quaternion.Euler(0, (float)MiniJson.Num(s["heading"]), 0));
                        Prim(PrimitiveType.Cylinder, "Pole", t, new Vector3(0, 1.1f, 0.05f), new Vector3(0.08f, 1.1f, 0.08f), m.Pole);
                        Prim(PrimitiveType.Cylinder, "Disc", t, new Vector3(0, 2.3f, 0), new Vector3(0.8f, 0.02f, 0.8f), m.SignBlue, new Vector3(90, 0, 0));
                        // A white arrow pointing down and to the left.
                        Prim(PrimitiveType.Cube, "Arrow", t, new Vector3(0.04f, 2.3f, -0.03f), new Vector3(0.06f, 0.46f, 0.01f), m.White, new Vector3(0, 0, 45));
                        Prim(PrimitiveType.Cube, "Head1", t, new Vector3(-0.17f, 2.17f, -0.03f), new Vector3(0.06f, 0.22f, 0.01f), m.White, new Vector3(0, 0, -10));
                        Prim(PrimitiveType.Cube, "Head2", t, new Vector3(-0.07f, 2.07f, -0.03f), new Vector3(0.22f, 0.06f, 0.01f), m.White, new Vector3(0, 0, 10));
                        signs++;
                    }
                if (r.Get("chevronBoards") != null)
                    foreach (var co in MiniJson.Arr(r["chevronBoards"]))
                    {
                        var c = MiniJson.Obj(co);
                        var t = new GameObject("ChevronBoard").transform;
                        t.SetParent(root, false);
                        t.SetPositionAndRotation(new Vector3((float)MiniJson.Num(c["x"]), 0, (float)MiniJson.Num(c["z"])), Quaternion.Euler(0, (float)MiniJson.Num(c["heading"]), 0));
                        Prim(PrimitiveType.Cylinder, "Post", t, new Vector3(0, 0.7f, 0.05f), new Vector3(0.07f, 0.7f, 0.07f), m.Pole);
                        Prim(PrimitiveType.Cube, "Board", t, new Vector3(0, 1.6f, 0), new Vector3(1.3f, 0.85f, 0.04f), black);
                        // Two white chevrons pointing right (the island is on the driver's right as they go round).
                        foreach (float dx in new[] { -0.28f, 0.2f })
                        {
                            Prim(PrimitiveType.Cube, "ChevronUp", t, new Vector3(dx, 1.74f, -0.03f), new Vector3(0.38f, 0.07f, 0.01f), m.White, new Vector3(0, 0, -35));
                            Prim(PrimitiveType.Cube, "ChevronDown", t, new Vector3(dx, 1.46f, -0.03f), new Vector3(0.38f, 0.07f, 0.01f), m.White, new Vector3(0, 0, 35));
                        }
                        boards++;
                    }
            }
            Debug.Log($"[LToLocal] {s_city}: {signs} roundabout signs and {boards} chevron boards drawn.");
        }

        /// <summary>
        /// Slip-road joins and splits (slip_joins.json) as a broken white edge line along the main carriageway where the two run side by side:
        /// from the split forward for a diverge, and up to the join for a merge.
        /// </summary>
        private static void DrawSlipJoins(MeshBuilder lines, RoadPack pack, RoadPackGraph built, float laneWidth)
        {
            string file = CityFile("slip_joins.json");
            if (!File.Exists(file)) return;
            var g = built.Graph;
            int drawn = 0;
            foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(file)))["joins"]))
            {
                var j = MiniJson.Obj(o);
                string mainId = j["mainLinkId"] as string ?? "";
                if (!built.LinkLanes.TryGetValue(mainId, out var ml) || ml.forward.Count == 0) continue;
                bool nearside = (j.Get("mainSideAtJoin") as string ?? "nearside") == "nearside";
                bool merge = (j["kind"] as string) == "merge";
                int lane = nearside ? ml.forward[0] : ml.forward[ml.forward.Count - 1];
                var seg = g.Segments[lane];
                double joinS = System.Math.Min(j.Get("joinS") is double js ? js : 0, seg.Length);
                double len = System.Math.Max(20, System.Math.Min(60, j.Get("parallelLengthM") is double pl ? pl : 40));
                double from = merge ? System.Math.Max(0, joinS - len) : joinS, to = merge ? joinS : System.Math.Min(seg.Length, joinS + len);
                if (to - from < 10) continue;
                double side = nearside ? laneWidth / 2 : -laneWidth / 2;
                var poly = new List<Vec2>();
                for (double s = from; s <= to + 0.01; s += 4)
                {
                    var (p, h) = seg.Path.Sample(System.Math.Min(s, seg.Length));
                    poly.Add(p + Vec2.FromHeading(h).LeftNormal * side);
                }
                Dashes(lines, poly, 0.9, 3.0);
                drawn++;
            }
            Debug.Log($"[LToLocal] {s_city}: {drawn} slip road joins drawn.");
        }

        /// <summary>
        /// Bus lanes (a red nearside lane with a solid edge line) and cycle lanes (a green strip beside the nearside lane, between it and the kerb: a solid line for a
        /// mandatory lane, a broken one for an advisory lane), from bus_lanes.json and cycle_lanes.json. "left" is the left of the link's own
        /// direction, which is the nearside lane going forward; "right" is the nearside lane of the other direction.
        /// </summary>
        private static void DrawLaneRestrictions(MeshBuilder lines, MeshBuilder bus, MeshBuilder cycle, RoadPack pack, RoadPackGraph built, float laneWidth)
        {
            var g = built.Graph;
            int nBus = 0, nCycle = 0;
            IEnumerable<int> Lanes(string linkId, string side, int minLanes)
            {
                if (!built.LinkLanes.TryGetValue(linkId, out var ll)) yield break;
                if ((side == "left" || side == "both") && ll.forward.Count >= minLanes) yield return ll.forward[0];
                if ((side == "right" || side == "both") && ll.backward.Count >= minLanes) yield return ll.backward[0];
            }
            string busFile = CityFile("bus_lanes.json"), cycleFile = CityFile("cycle_lanes.json");
            if (File.Exists(busFile))
                foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(busFile)))["lanes"]))
                {
                    var e = MiniJson.Obj(o);
                    foreach (int lane in Lanes(e["linkId"] as string ?? "", e["side"] as string ?? "left", 2)) // a lane that is the only one on its road is not a lane you can avoid
                    {
                        var pts = g.Segments[lane].Path.Points;
                        bus.Strip(pts, laneWidth, 0.0122f);
                        lines.Strip(Geo2.Offset(pts, laneWidth / 2 - 0.07), 0.14f, 0.0135f);
                        nBus++;
                    }
                }
            if (File.Exists(cycleFile))
                foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(cycleFile)))["lanes"]))
                {
                    var e = MiniJson.Obj(o);
                    string kind = e["kind"] as string ?? "";
                    if (kind == "cycle_track") continue; // a separate track, not part of the carriageway
                    float cw = (float)System.Math.Max(1.2, System.Math.Min(2.0, e.Get("widthM") is double wm ? wm : 1.5));
                    foreach (int lane in Lanes(e["linkId"] as string ?? "", e["side"] as string ?? "left", 1))
                    {
                        var pts = g.Segments[lane].Path.Points;
                        cycle.Strip(Geo2.Offset(pts, laneWidth / 2 + cw / 2), cw, 0.0122f); // beside the driving lane, on the kerb side of its edge
                        var inner = Geo2.Offset(pts, laneWidth / 2);
                        if (kind == "mandatory_solid") lines.Strip(inner, 0.14f, 0.0135f);
                        else Dashes(lines, new List<Vec2>(inner), 0.5, 1.5);
                        nCycle++;
                    }
                }
            Debug.Log($"[LToLocal] {s_city}: {nBus} bus lanes and {nCycle} cycle lanes drawn.");
        }

        /// <summary>
        /// The white zig-zag lines either side of a zebra crossing (zebra_crossings.json: how far they run before and after it), along the kerb edge of the
        /// nearside lane of each direction. Where you must not park or overtake.
        /// </summary>
        private static void DrawZigZags(MeshBuilder lines, RoadPack pack, RoadPackGraph built, float laneWidth)
        {
            string file = CityFile("zebra_crossings.json");
            if (!File.Exists(file) || !(MiniJson.Parse(File.ReadAllText(file)) is Dictionary<string, object> root) || !root.TryGetValue("crossings", out var list)) return;
            var at = new Dictionary<string, Vec2>();
            foreach (var c in pack.Crossings) at[c.Id] = c.Pos;
            var g = built.Graph;
            int drawn = 0;
            foreach (var o in MiniJson.Arr(list))
            {
                var e = MiniJson.Obj(o);
                if (!at.TryGetValue(e["crossingId"] as string ?? "", out var pos) || !built.LinkLanes.TryGetValue(e["linkId"] as string ?? "", out var ll)) continue;
                double before = e.Get("zigZagBeforeM") is double b ? b : 0, after = e.Get("zigZagAfterM") is double a ? a : 0;
                foreach (var lane in new[] { ll.forward.Count > 0 ? ll.forward[0] : -1, ll.backward.Count > 0 ? ll.backward[0] : -1 })
                {
                    if (lane < 0) continue;
                    var path = g.Segments[lane].Path;
                    var (s0, _, d) = path.Project(pos);
                    if (d > 12) continue;
                    var pts = new List<Vec2>();
                    double from = System.Math.Max(0, s0 - before), to = System.Math.Min(path.Length, s0 + after);
                    int k = 0;
                    for (double s = from; s <= to; s += 0.9, k++)
                    {
                        var (p, h) = path.Sample(s);
                        pts.Add(p + Vec2.FromHeading(h).LeftNormal * (laneWidth / 2 - (k % 2 == 0 ? 0.15 : 0.55)));   // zig, then zag, at the kerb side of the lane
                    }
                    if (pts.Count > 2) { lines.Strip(pts, 0.12f, 0.0135f); drawn++; }
                }
            }
            Debug.Log($"[LToLocal] {s_city}: {drawn} zig-zag runs drawn.");
        }

        private static Vec2 LerpV(Vec2 a, Vec2 b, double t) => a + (b - a) * t;

        private static void DrawLaneTapers(MeshBuilder lines, RoadPack pack, RoadPackGraph built, float laneWidth)
        {
            string file = CityFile("lane_changes.json");
            if (!File.Exists(file)) return;
            var g = built.Graph;
            int drawn = 0;
            Vec2 At(int lane, double s) => g.Segments[lane].Path.Sample(System.Math.Min(s, g.Segments[lane].Length)).pos;
            foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(file)))["changes"]))
            {
                var e = MiniJson.Obj(o);
                if (!(e.Get("taper") is bool tp && tp)) continue;
                string kind = e["kind"] as string ?? "";
                if (kind != "lane_drop" && kind != "lane_gain") continue;
                bool nearside = (e.Get("side") as string ?? "nearside") == "nearside";
                string node = e["nodeId"] as string ?? "";
                var fromLink = pack.Links.Find(l => l.Id == (e["fromLinkId"] as string));
                var toLink = pack.Links.Find(l => l.Id == (e["toLinkId"] as string));
                if (fromLink == null || toLink == null || !built.LinkLanes.TryGetValue(fromLink.Id, out var fl) || !built.LinkLanes.TryGetValue(toLink.Id, out var tl)) continue;
                var fromLanes = fromLink.To == node ? fl.forward : fl.backward;   // lanes in the direction of travel, nearside lane first
                var toLanes = toLink.From == node ? tl.forward : tl.backward;
                int before = (int)MiniJson.Num(e["lanesBefore"]), after = (int)MiniJson.Num(e["lanesAfter"]);
                var lanes = kind == "lane_drop" ? fromLanes : toLanes;
                int n = kind == "lane_drop" ? before : after, k = System.Math.Abs(before - after);
                if (lanes.Count != n || k <= 0 || k >= n) continue;
                double length = System.Math.Max(20, System.Math.Min(35, e.Get("lengthM") is double lm ? lm : 25));

                // The divider that stays (between the lane that goes on and the one that ends or begins), and the road edge.
                int a = nearside ? k - 1 : n - k - 1, b = a + 1;
                int edgeLane = nearside ? 0 : n - 1;
                double edgeSide = nearside ? laneWidth / 2 : -laneWidth / 2;
                Vec2 Edge(double s) { var (p, h) = g.Segments[lanes[edgeLane]].Path.Sample(System.Math.Min(s, g.Segments[lanes[edgeLane]].Length)); return p + Vec2.FromHeading(h).LeftNormal * edgeSide; }
                Vec2 Divider(double s) => (At(lanes[a], s) + At(lanes[b], s)) * 0.5;

                var poly = new List<Vec2>();
                double len = g.Segments[lanes[edgeLane]].Length;
                if (kind == "lane_drop")
                {
                    double from = System.Math.Max(0, len - length), span = len - from;
                    for (int i = 0; i <= 8; i++) { double s = from + span * i / 8; poly.Add(LerpV(Divider(s), Edge(s), (double)i / 8)); }
                }
                else
                {
                    double span = System.Math.Min(length, len);
                    for (int i = 0; i <= 8; i++) { double s = span * i / 8; poly.Add(LerpV(Edge(s), Divider(s), (double)i / 8)); }
                }
                Dashes(lines, poly, 0.55, 1.5);
                drawn++;
                if (drawn <= 3) Debug.Log($"[LToLocal] TAPER {s_city} {kind} x={poly[0].X:0.0} z={poly[0].Z:0.0} toX={poly[poly.Count - 1].X:0.0} toZ={poly[poly.Count - 1].Z:0.0}");
            }
            Debug.Log($"[LToLocal] {s_city}: {drawn} lane tapers drawn.");
        }

        /// <summary>A solid line along a lane's edge (offset left of the lane centre by <paramref name="offset"/>; negative = right), without the last and first 12 m where side roads join.</summary>
        private static void EdgeLine(MeshBuilder into, PathPolyline lane, float offset, float width)
        {
            if (lane.Length < 40) return;
            var pts = new List<Vec2>();
            for (double d = 12; d <= lane.Length - 12; d += 2.5)
            {
                var (p, h) = lane.Sample(d);
                pts.Add(p + Vec2.FromHeading(h).LeftNormal * offset);
            }
            if (pts.Count >= 2) into.Strip(pts, width, 0.024f);
        }

        private static void PaintTriangle(MeshBuilder into, Vec2 a, Vec2 b, Vec2 c)
        {
            double cross = (b.X - a.X) * (c.Z - a.Z) - (b.Z - a.Z) * (c.X - a.X);
            into.Polygon(cross > 0 ? new List<Vec2> { a, b, c } : new List<Vec2> { a, c, b }, 0.026f);
        }

        /// <summary>One road arrow at <paramref name="p"/> pointing along <paramref name="f"/>: a shaft with a head ahead, and/or a branch bending left (near) or right (far).</summary>
        private static void LaneArrowMarking(MeshBuilder into, Vec2 p, Vec2 f, bool ahead, bool near, bool far)
        {
            Vec2 l = f.LeftNormal;
            into.Quad(p - f * 1.6, p + f * 0.35, 0.16f, 0.026f);                                  // the shaft
            if (ahead) PaintTriangle(into, p + f * 1.35, p + f * 0.35 + l * 0.32, p + f * 0.35 - l * 0.32);
            foreach (var (on, side) in new[] { (near, 1.0), (far, -1.0) })
            {
                if (!on) continue;
                Vec2 from = p + f * 0.2, to = p + f * 0.85 + l * (side * 0.65);
                into.Quad(from, to, 0.16f, 0.026f);
                Vec2 dir = (to - from) * (1.0 / (to - from).Length), side2 = new Vec2(-dir.Z, dir.X);
                PaintTriangle(into, to + dir * 0.55, to + side2 * 0.3 - dir * 0.05, to - side2 * 0.3 - dir * 0.05);
            }
        }

        /// <summary>A yellow box: the outline of the junction (pulled in a little) and diagonal lines across it. Returns false if the junction is too small or too large to be a box.</summary>
        private static bool YellowBox(MeshBuilder into, List<Vec2> hull)
        {
            if (hull.Count < 3) return false;
            double area = 0; Vec2 c = new Vec2(0, 0);
            for (int i = 0; i < hull.Count; i++) { var a = hull[i]; var b = hull[(i + 1) % hull.Count]; area += a.X * b.Z - b.X * a.Z; c = c + a; }
            area = System.Math.Abs(area) / 2; c = c * (1.0 / hull.Count);
            if (area < 60 || area > 500) return false;
            var poly = new List<Vec2>();
            foreach (var v in hull) poly.Add(c + (v - c) * 0.82);
            var outline = new List<Vec2>(poly) { poly[0] };
            into.Strip(outline, 0.14f, 0.025f);
            Vec2 dir = new Vec2(0.7071, 0.7071), nrm = new Vec2(-0.7071, 0.7071);
            double lo = double.MaxValue, hi = double.MinValue;
            foreach (var v in poly) { double t = v.X * nrm.X + v.Z * nrm.Z; lo = System.Math.Min(lo, t); hi = System.Math.Max(hi, t); }
            for (double t = lo + 1.0; t < hi - 0.5; t += 1.3)
            {
                double tmin = double.MaxValue, tmax = double.MinValue;
                for (int i = 0; i < poly.Count; i++)
                {
                    Vec2 a = poly[i], b = poly[(i + 1) % poly.Count];
                    double da = a.X * nrm.X + a.Z * nrm.Z - t, db = b.X * nrm.X + b.Z * nrm.Z - t;
                    if (da * db > 0 || da == db) continue;
                    var q = a + (b - a) * (da / (da - db));
                    double u = q.X * dir.X + q.Z * dir.Z;
                    tmin = System.Math.Min(tmin, u); tmax = System.Math.Max(tmax, u);
                }
                if (tmax - tmin < 0.8) continue;
                into.Quad(dir * tmin + nrm * t, dir * tmax + nrm * t, 0.12f, 0.025f);
            }
            return true;
        }

        private static readonly Dictionary<MeshBuilder, Dictionary<(int, int), List<(Vec2 p, double h)>>> s_dashes = new Dictionary<MeshBuilder, Dictionary<(int, int), List<(Vec2 p, double h)>>>();

        private static void Dashes(MeshBuilder into, List<Vec2> line, double half, double every)
        {
            if (line.Count < 2) return;
            var path = new PathPolyline(line);
            if (!s_dashes.TryGetValue(into, out var grid)) s_dashes[into] = grid = new Dictionary<(int, int), List<(Vec2 p, double h)>>();
            for (double s = half + 1; s < path.Length - half - 1; s += every)
            {
                var (p, h) = path.Sample(s);
                // Two lines that cross (a dash laid over another at a different angle) is the criss-cross seen at junctions and joins between streets: keep the first.
                bool crosses = false;
                int cx = (int)System.Math.Floor(p.X / 6), cz = (int)System.Math.Floor(p.Z / 6);
                for (int dx = -1; dx <= 1 && !crosses; dx++)
                    for (int dz = -1; dz <= 1 && !crosses; dz++)
                        if (grid.TryGetValue((cx + dx, cz + dz), out var cell))
                            foreach (var (q, qh) in cell)
                            {
                                if ((q - p).Length > half * 2) continue;
                                if (System.Math.Abs(System.Math.IEEERemainder(h - qh, System.Math.PI)) > 0.26) { crosses = true; break; }
                            }
                if (crosses) continue;
                if (!grid.TryGetValue((cx, cz), out var mine)) grid[(cx, cz)] = mine = new List<(Vec2 p, double h)>();
                mine.Add((p, h));
                into.Quad(p - Vec2.FromHeading(h) * half, p + Vec2.FromHeading(h) * half, 0.12f, 0.025f);
            }
        }

        /// <summary>Anticlockwise convex hull (monotone chain).</summary>
        private static List<Vec2> ConvexHull(List<Vec2> pts)
        {
            var p = new List<Vec2>(pts);
            p.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Z.CompareTo(b.Z));
            if (p.Count < 3) return p;
            double Cross(Vec2 o, Vec2 a, Vec2 b) => (a.X - o.X) * (b.Z - o.Z) - (a.Z - o.Z) * (b.X - o.X);
            var hull = new List<Vec2>();
            foreach (var v in p) { while (hull.Count >= 2 && Cross(hull[hull.Count - 2], hull[hull.Count - 1], v) <= 0) hull.RemoveAt(hull.Count - 1); hull.Add(v); }
            int lower = hull.Count + 1;
            for (int i = p.Count - 2; i >= 0; i--) { var v = p[i]; while (hull.Count >= lower && Cross(hull[hull.Count - 2], hull[hull.Count - 1], v) <= 0) hull.RemoveAt(hull.Count - 1); hull.Add(v); }
            hull.RemoveAt(hull.Count - 1);
            return hull;
        }

        /// <summary>
        /// Moves a point off the drawn road onto the footway: away from every lane or turning path closer than
        /// half a lane plus <paramref name="clearance"/>. Returns false if no clear spot was found (the sign is skipped).
        /// </summary>
        private static bool PushOffRoad(LaneGraph g, double laneWidth, double clearance, ref Vec2 p)
        {
            var near = new List<Segment>();
            double need = laneWidth / 2 + clearance;
            for (int iter = 0; iter < 12; iter++)
            {
                bool moved = false;
                g.Near(p, need + 4, near);
                foreach (var s in near)
                {
                    var (ss, _, d) = s.Path.Project(p);
                    if (d >= need) continue;
                    var (q, h) = s.Path.Sample(ss);
                    Vec2 away = d > 0.05 ? (p - q) * (1.0 / d) : Vec2.FromHeading(h).LeftNormal;
                    p = q + away * (need + 0.05);
                    moved = true;
                }
                if (!moved) return true;
            }
            return false;
        }

        private static void PlacedSigns(Transform world, Palette m, Material black, LaneGraph g, double laneWidth)
        {
            int skipped = 0;
            var root = new GameObject("PlacedSigns").transform;
            root.SetParent(world, false);
            string signsPath = CityFile("direction_signs.json"), platesPath = CityFile("street_names.json");
            if (File.Exists(signsPath))
            {
                var doc = MiniJson.Obj(MiniJson.Parse(File.ReadAllText(signsPath)));
                foreach (var so in MiniJson.Arr(doc["signs"]))
                {
                    var s = MiniJson.Obj(so);
                    var rows = new List<(string, int)>();
                    foreach (var ro in MiniJson.Arr(s["rows"]))
                    {
                        var r = MiniJson.Obj(ro);
                        string text = r["text"] as string ?? "";
                        if (r.TryGetValue("ref", out var rf) && rf is string refText && refText.Length > 0) text += $" ({refText})";
                        int dir = (r["direction"] as string) switch { "left" => -1, "right" => 1, "ahead_left" => -2, "ahead_right" => 2, _ => 0 };
                        rows.Add((text, dir));
                    }
                    double heading = MiniJson.Num(s["heading"]) * System.Math.PI / 180;
                    var at = new Vec2(MiniJson.Num(s["x"]), MiniJson.Num(s["z"]));
                    int longest = 0;
                    foreach (var (t, _) in rows) longest = System.Math.Max(longest, t.Length);
                    double halfPanel = System.Math.Max(2.7, 0.75 + longest * 0.15) / 2;
                    var original = at;
                    // Keep the whole board (not just the post) clear of the road.
                    if (!PushOffRoad(g, laneWidth, 1.8 + halfPanel, ref at) || (at - original).Length > 10) { skipped++; continue; }
                    DirectionSign(root, at, heading, rows.ToArray(), m, black, (s["style"] as string) == "primary");
                }
            }
            if (File.Exists(platesPath))
            {
                var doc = MiniJson.Obj(MiniJson.Parse(File.ReadAllText(platesPath)));
                foreach (var po in MiniJson.Arr(doc["plates"]))
                {
                    var p = MiniJson.Obj(po);
                    string name = p["name"] as string ?? "";
                    if (name.Length == 0) continue;
                    var plate = new GameObject($"StreetName {name}").transform;
                    plate.SetParent(root, false);
                    var at = new Vec2(MiniJson.Num(p["x"]), MiniJson.Num(p["z"]));
                    var original = at;
                    float pw = 0.6f + name.Length * 0.13f;
                    // Moved far (e.g. onto a roundabout island) means there's no sensible spot: leave it out.
                    if (!PushOffRoad(g, laneWidth, 1.4 + pw / 2, ref at) || (at - original).Length > 8) { skipped++; Object.DestroyImmediate(plate.gameObject); continue; }
                    plate.SetPositionAndRotation(V(at, 0), Quaternion.Euler(0, (float)MiniJson.Num(p["heading"]), 0));
                    float w = 0.6f + name.Length * 0.13f;
                    foreach (float x in new[] { -w / 2 + 0.1f, w / 2 - 0.1f }) Prim(PrimitiveType.Cube, "Leg", plate, new Vector3(x, 0.45f, 0.03f), new Vector3(0.06f, 0.9f, 0.06f), black);
                    Prim(PrimitiveType.Cube, "Border", plate, new Vector3(0, 1.05f, 0), new Vector3(w, 0.42f, 0.04f), black);
                    Prim(PrimitiveType.Cube, "Back", plate, new Vector3(0, 1.05f, 0.035f), new Vector3(w, 0.42f, 0.02f), Mat("SignBack", new Color(0.62f, 0.64f, 0.66f)));
                    Prim(PrimitiveType.Cube, "Plate", plate, new Vector3(0, 1.05f, -0.01f), new Vector3(w - 0.06f, 0.36f, 0.04f), m.White);
                    Text(plate, name, new Vector3(0, 1.05f, -0.04f), 0.024f, Color.black, TextAnchor.MiddleCenter);
                }
            }
            // Speed-limit roundels, bus stop flags and school warning signs (round 9 street furniture).
            string cityDir = $"../content/cities/{s_city}/";
            Vec2 Pos(Dictionary<string, object> o) => new Vec2(MiniJson.Num(o["x"]), MiniJson.Num(o["z"]));
            double Rad(Dictionary<string, object> o) => MiniJson.Num(o["heading"]) * System.Math.PI / 180;
            if (File.Exists(cityDir + "speed_signs.json"))
                foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(cityDir + "speed_signs.json")))["speedSigns"]))
                {
                    var so = MiniJson.Obj(o);
                    var at = Pos(so);
                    if (!PushOffRoad(g, laneWidth, 1.3, ref at)) { skipped++; continue; }
                    SpeedSign(root, at, Rad(so), (int)MiniJson.Num(so["mph"]), m);
                }
            if (File.Exists(cityDir + "warning_signs.json"))
                foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(cityDir + "warning_signs.json")))["warningSigns"]))
                {
                    var wo = MiniJson.Obj(o);
                    if ((wo["kind"] as string) != "school") continue;
                    var at = Pos(wo);
                    if (!PushOffRoad(g, laneWidth, 1.3, ref at)) { skipped++; continue; }
                    SchoolSign(root, at, Rad(wo), m, black);
                }
            DrawWarningSignPictures(root, cityDir, g, laneWidth, m, ref skipped);
            if (File.Exists(cityDir + "bus_stops.json"))
                foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(cityDir + "bus_stops.json")))["busStops"]))
                {
                    var bo = MiniJson.Obj(o);
                    var at = Pos(bo);
                    if (!PushOffRoad(g, laneWidth, 1.3, ref at)) { skipped++; continue; }
                    var stop = new GameObject($"BusStop {bo["name"]}").transform;
                    stop.SetParent(root, false);
                    stop.SetPositionAndRotation(V(at, 0), Quaternion.Euler(0, (float)MiniJson.Num(bo["heading"]), 0));
                    Prim(PrimitiveType.Cylinder, "Pole", stop, new Vector3(0, 1.4f, 0), new Vector3(0.08f, 1.4f, 0.08f), m.Pole);
                    Prim(PrimitiveType.Cylinder, "Flag", stop, new Vector3(0, 2.7f, 0), new Vector3(0.55f, 0.02f, 0.55f), m.SignRed, new Vector3(90, 0, 0));
                    Prim(PrimitiveType.Cylinder, "FlagInner", stop, new Vector3(0, 2.7f, -0.02f), new Vector3(0.38f, 0.02f, 0.38f), m.White, new Vector3(90, 0, 0));
                    Text(stop, "BUS", new Vector3(0, 2.7f, -0.05f), 0.02f, Color.black, TextAnchor.MiddleCenter);
                }
            Debug.Log($"[LToLocal] Placed signs: {skipped} skipped (no clear spot off the road).");
        }

        private static readonly Dictionary<string, string> WarningPictures = new Dictionary<string, string>
        {
            ["roundabout_ahead"] = "roundabout_ahead", ["give_way"] = "give_way", ["road_narrows"] = "road_narrows_both", ["pedestrians_in_road"] = "pedestrians_in_road",
            ["traffic_signals_ahead"] = "traffic_signals_ahead", ["dual_carriageway_ends"] = "dual_carriageway_ends", ["queues_likely"] = "queues_likely", ["one_way"] = "one_way",
        };

        /// <summary>
        /// The other warning and information signs from warning_signs.json (roundabout ahead, traffic signals ahead, give way, road narrows, pedestrians in road, one way and so on),
        /// drawn with the real sign pictures from the catalogue: a pole and a picture quad facing the oncoming driver, merged into one mesh per kind. Bend signs are left out
        /// until the data says which way the bend goes; one-way signs are thinned to one every 70 m.
        /// </summary>
        /// <summary>True when a driver travelling the proper way along some lane, within 60 m, would see the face of a sign: the sign points roughly at them and is ahead of them.
        /// A no-entry sign standing at the end of a one-way street faces wrong-way drivers; on a square or a pair of parallel one-way streets it can also face drivers who are going the right way.</summary>
        private static bool VisibleToLegalDriver(LaneGraph g, Vec2 sign, double signHeading)
        {
            foreach (var seg in g.Segments)
            {
                if (seg.Kind == SegmentKind.Connector) continue;
                var pts = seg.Path.Points;
                for (int i = 0; i + 1 < pts.Count; i++)
                {
                    var q = pts[i]; double d = (sign - q).Length;
                    if (d < 3 || d > 60) continue;
                    double travel = (pts[i + 1] - q).Heading;                     // which way this driver is going
                    if (System.Math.Abs(System.Math.IEEERemainder(travel - signHeading, 2 * System.Math.PI)) > 0.6) continue;   // the sign faces within 35 degrees of their direction
                    if (System.Math.Abs(System.Math.IEEERemainder((sign - q).Heading - travel, 2 * System.Math.PI)) > 0.45) continue;   // and is ahead of them, within 25 degrees
                    return true;
                }
            }
            return false;
        }

        private static void DrawWarningSignPictures(Transform root, string cityDir, LaneGraph g, double laneWidth, Palette m, ref int skipped)
        {
            string file = cityDir + "warning_signs.json";
            if (!File.Exists(file)) return;
            // The catalogue: which picture belongs to which sign id.
            var imageOf = new Dictionary<string, string>();
            string catalogue = "../content/countries/gb/signs.json";
            if (File.Exists(catalogue))
                foreach (var so in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(catalogue)))["signs"]))
                {
                    var sd = MiniJson.Obj(so);
                    if (sd.TryGetValue("id", out var sidv) && sd.TryGetValue("image", out var imgv)) imageOf[(string)sidv] = System.IO.Path.GetFileNameWithoutExtension((string)imgv);
                }
            // How close two signs of the same kind may be: many kinds are placed at every junction, which would be a forest of signs.
            double Spacing(string kind) => kind == "one_way" ? 70 : kind == "no_entry" ? 20 : kind == "ahead_only" ? 35 : kind == "stop" || kind == "give_way" ? 12 : 25;
            var byKind = new Dictionary<string, List<(Vec2 at, double heading)>>();
            var kept = new Dictionary<string, List<Vec2>>();
            foreach (var o in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(file)))["warningSigns"]))
            {
                var wo = MiniJson.Obj(o);
                string kind = wo["kind"] as string ?? "";
                if (kind == "school") continue;                                   // drawn by the school sign code above
                string signId = wo.TryGetValue("signId", out var sv) ? sv as string ?? "" : "";
                if (signId.Length == 0 || !imageOf.ContainsKey(signId)) continue;
                var at = new Vec2(MiniJson.Num(wo["x"]), MiniJson.Num(wo["z"]));
                if (!PushOffRoad(g, laneWidth, 1.3, ref at)) { skipped++; continue; }
                if (kind == "no_entry" && VisibleToLegalDriver(g, at, MiniJson.Num(wo["heading"]) * System.Math.PI / 180)) { skipped++; continue; }   // a no-entry sign that a driver on the right road can see face-on would tell them they are wrong
                if (!kept.TryGetValue(signId, out var keptList)) kept[signId] = keptList = new List<Vec2>();
                bool near = false;
                foreach (var k in keptList) if ((k - at).Length < Spacing(kind)) { near = true; break; }
                if (near) continue;
                keptList.Add(at);
                if (!byKind.TryGetValue(signId, out var list)) byKind[signId] = list = new List<(Vec2, double)>();
                list.Add((at, MiniJson.Num(wo["heading"]) * System.Math.PI / 180));
            }
            var poles = new MeshBuilder();
            int drawn = 0;
            foreach (var kv in byKind)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Resources/Content/signs/{imageOf[kv.Key]}.png");
                if (tex == null) continue;
                float h = 0.9f, w = h * tex.width / Mathf.Max(1f, tex.height);
                var verts = new List<Vector3>(); var uvs = new List<Vector2>(); var norms = new List<Vector3>(); var tris = new List<int>();
                foreach (var (at, heading) in kv.Value)
                {
                    var f = Vec2.FromHeading(heading);
                    var right = new Vec2(f.Z, -f.X);                      // the driver's right as they look along the heading
                    float y0 = 1.6f, y1 = y0 + h;
                    Vector3 P(Vec2 p, float y) => new Vector3((float)p.X, y, (float)p.Z);
                    var c = at - f * 0.05;                              // a hair in front of the pole, facing the driver
                    int i = verts.Count;
                    verts.Add(P(c - right * (w / 2), y0)); verts.Add(P(c + right * (w / 2), y0)); verts.Add(P(c + right * (w / 2), y1)); verts.Add(P(c - right * (w / 2), y1));
                    uvs.Add(new Vector2(0, 0)); uvs.Add(new Vector2(1, 0)); uvs.Add(new Vector2(1, 1)); uvs.Add(new Vector2(0, 1));
                    for (int k = 0; k < 4; k++) norms.Add(new Vector3((float)-f.X, 0, (float)-f.Z));
                    tris.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });   // clockwise seen from the driver, which is how Unity treats the front
                    poles.Box(at, 0, 0.04, 0.04, 0f, y1);
                    drawn++;
                }
                var mesh = new Mesh { name = $"{MeshPrefix}_Signs_{kv.Key.Replace("GB.SIGN.", "")}" };
                mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetNormals(norms); mesh.SetTriangles(tris, 0);
                mesh.RecalculateBounds();
                Directory.CreateDirectory(GeneratedDir);
                string path = $"{GeneratedDir}/{mesh.name}.asset";
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(mesh, path);
                var mat = Mat($"SignPicture_{kv.Key.Replace("GB.SIGN.", "")}", Color.white);
                mat.mainTexture = tex;
                // Cut out the transparent corners so the sign is the shape of the sign, not a square.
                mat.SetFloat("_AlphaClip", 1f); mat.SetFloat("_Cutoff", 0.5f);
                mat.EnableKeyword("_ALPHATEST_ON"); mat.renderQueue = 2450;
                if (mat.HasProperty("_AlphaToMask")) mat.SetFloat("_AlphaToMask", 1f);   // smooth sign edges with multisampling
                EditorUtility.SetDirty(mat);
                var go = new GameObject(mesh.name);
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }
            poles.Save($"{MeshPrefix}_SignPoles", root, m.Pole);
            Debug.Log($"[LToLocal] {s_city}: {drawn} picture signs drawn.");
        }

        /// <summary>Gantries with a panel over each lane (red X / limit shown by scenarios) and the motorway signs.</summary>
        private static Transform MotorwayFurniture(Transform world, Palette m, RoadPack pack, RoadPackGraph built)
        {
            var root = new GameObject("Gantries").transform;
            root.SetParent(world, false);
            var dark = Mat("ZebraBlack", new Color(0.07f, 0.07f, 0.08f));
            var steel = Mat("Gantry", new Color(0.55f, 0.57f, 0.60f));
            var blue = Mat("SignBlueMotorway", new Color(0.0f, 0.25f, 0.62f));
            for (int g = 0; g < pack.Gantries.Count; g++)
            {
                var (pos, heading, lanes) = pack.Gantries[g];
                var gt = new GameObject($"Gantry{g}").transform;
                gt.SetParent(root, false);
                gt.SetPositionAndRotation(V(pos, 0), Quaternion.Euler(0, (float)(heading * Mathf.Rad2Deg) + 180f, 0)); // +Z faces drivers
                float span = lanes * 3.25f + 6f;
                foreach (float x in new[] { -span / 2, span / 2 }) Prim(PrimitiveType.Cube, "Post", gt, new Vector3(x, 3.5f, 0), new Vector3(0.4f, 7f, 0.4f), steel);
                Prim(PrimitiveType.Cube, "Beam", gt, new Vector3(0, 6.8f, 0), new Vector3(span, 0.6f, 0.6f), steel);
                for (int i = 0; i < lanes; i++)
                {
                    // Lane 0 is the left lane for the drivers; facing them, their left is our +X.
                    float x = ((lanes - 1) / 2f - i) * 3.25f;
                    var panel = new GameObject($"Panel{i}").transform;
                    panel.SetParent(gt, false);
                    panel.localPosition = new Vector3(x, 5.8f, 0.35f);
                    Prim(PrimitiveType.Cube, "Face", panel, Vector3.zero, new Vector3(1.4f, 1.4f, 0.12f), dark);
                    var redX = new GameObject("RedX").transform;
                    redX.SetParent(panel, false);
                    redX.localPosition = new Vector3(0, 0, 0.08f);
                    foreach (float a in new[] { 45f, -45f }) Prim(PrimitiveType.Cube, "Bar", redX, Vector3.zero, new Vector3(1.5f, 0.16f, 0.02f), Glow("LampRed", new Color(1f, 0.12f, 0.10f)), new Vector3(0, 0, a));
                    redX.gameObject.SetActive(false);
                    var lim = new GameObject("Limit").transform;
                    lim.SetParent(panel, false);
                    lim.localPosition = new Vector3(0, 0, 0.08f);
                    Prim(PrimitiveType.Cylinder, "Ring", lim, Vector3.zero, new Vector3(1.2f, 0.02f, 1.2f), Glow("LampRed", new Color(1f, 0.12f, 0.10f)), new Vector3(90, 0, 0));
                    Prim(PrimitiveType.Cylinder, "Inner", lim, new Vector3(0, 0, 0.01f), new Vector3(0.9f, 0.02f, 0.9f), dark, new Vector3(90, 0, 0));
                    var t = new GameObject("Text").transform;
                    t.SetParent(lim, false);
                    t.localPosition = new Vector3(0, 0, 0.03f);
                    t.localRotation = Quaternion.Euler(0, 180, 0);
                    Text(t, "50", Vector3.zero, 0.05f, Color.white, TextAnchor.MiddleCenter);
                    lim.gameObject.SetActive(false);
                }
            }

            string path = CityFile("motorway_signs.json");
            if (!File.Exists(path)) return root;
            var signs = new GameObject("MotorwaySigns").transform;
            signs.SetParent(world, false);
            foreach (var so in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(path)))["motorwaySigns"]))
            {
                var s = MiniJson.Obj(so);
                var at = new Vec2(MiniJson.Num(s["x"]), MiniJson.Num(s["z"]));
                if (!PushOffRoad(built.Graph, built.LaneWidthM, 2.5, ref at)) continue;
                string kind = s["kind"] as string ?? "";
                var t = new GameObject($"MwySign {kind}").transform;
                t.SetParent(signs, false);
                t.SetPositionAndRotation(V(at, 0), Quaternion.Euler(0, (float)MiniJson.Num(s["heading"]), 0)); // drivers look along +Z
                if (kind.StartsWith("countdown_"))
                {
                    int bars = kind[kind.Length - 1] - '0';
                    Prim(PrimitiveType.Cube, "Board", t, new Vector3(0, 1.1f, 0), new Vector3(0.6f, 1.6f, 0.05f), blue);
                    for (int b = 0; b < bars; b++)
                        Prim(PrimitiveType.Cube, "Bar", t, new Vector3(0, 0.55f + b * 0.45f, -0.03f), new Vector3(0.62f, 0.12f, 0.01f), m.White, new Vector3(0, 0, 25));
                }
                else if (kind == "junction_number")
                {
                    Prim(PrimitiveType.Cube, "Post", t, new Vector3(0, 1.0f, 0.05f), new Vector3(0.08f, 2f, 0.08f), m.Pole);
                    Prim(PrimitiveType.Cube, "Plate", t, new Vector3(0, 2.1f, 0), new Vector3(0.9f, 0.5f, 0.05f), dark);
                    Text(t, (s.TryGetValue("junctionNumber", out var jn) ? $"J{jn}" : "J"), new Vector3(0, 2.1f, -0.04f), 0.03f, Color.white, TextAnchor.MiddleCenter);
                }
                else
                {
                    bool sos = kind == "emergency_area";
                    string text = sos ? "Emergency area\nSOS" : (s.TryGetValue("text", out var tx) ? tx as string ?? "" : "");
                    float w = sos ? 2.2f : Mathf.Max(3f, 0.8f + text.Length * 0.17f);
                    foreach (float x in new[] { -w / 2 + 0.3f, w / 2 - 0.3f }) Prim(PrimitiveType.Cube, "Post", t, new Vector3(x, 1.5f, 0.06f), new Vector3(0.1f, 3f, 0.1f), m.Pole);
                    Prim(PrimitiveType.Cube, "Panel", t, new Vector3(0, 3.1f, 0), new Vector3(w, 1.4f, 0.05f), blue);
                    Prim(PrimitiveType.Cube, "Back", t, new Vector3(0, 3.1f, 0.04f), new Vector3(w, 1.4f, 0.02f), Mat("SignBack", new Color(0.62f, 0.64f, 0.66f)));
                    Text(t, text, new Vector3(0, 3.1f, -0.04f), 0.034f, sos ? new Color(1f, 0.6f, 0.1f) : Color.white, TextAnchor.MiddleCenter);
                }
            }
            return root;
        }

        private static void BuildWolverhamptonScene() => BuildCityScene("wolverhampton", WolverhamptonScene);
        private static void BuildTestAreaScene() => BuildCityScene("wolverhampton-test-area", TestAreaScene);
        private static void BuildMotorwayScene() => BuildCityScene("m54-j2", MotorwayScene);
        private static void BuildSuburbScene() => BuildCityScene("suburb_practice", SuburbScene);
        private static void BuildRuralScene() => BuildCityScene("rural_practice", RuralScene);
        private static void BuildRingRoadScene() => BuildCityScene("ring_road_practice", RingRoadScene);
        private static void BuildCoventryScene() => BuildCityScene("coventry", CoventryScene);
        private static void BuildQueslettScene() => BuildCityScene("queslett_roundabout", QueslettScene);

        /// <summary>
        /// Builds only the city and practice-area scenes (Wolverhampton, test area, motorway, suburb, rural, ring road, Coventry, Queslett),
        /// so the older scenes are not regenerated:
        ///   Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.ProjectSetup.BuildPackScenes -quit
        /// </summary>
        [MenuItem("L to Local/Build city and practice-area scenes only")]
        public static void BuildPackScenes()
        {
            CopyContent();
            BuildWolverhamptonScene();
            BuildTestAreaScene();
            BuildMotorwayScene();
            BuildSuburbScene();
            BuildRuralScene();
            BuildRingRoadScene();
            BuildCoventryScene();
            BuildQueslettScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[LToLocal] Practice-area scenes built.");
        }

        private static void BuildCityScene(string city, string scenePath)
        {
            s_city = city;
            s_footprints.Clear();
            if (!File.Exists(PackPath)) { Debug.LogWarning("[LToLocal] Wolverhampton pack missing; scene skipped."); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var m = Palette.Create();
            var pavement = Mat("Pavement", new Color(0.72f, 0.72f, 0.70f));
            var housing = Mat("SignalHousing", new Color(0.10f, 0.10f, 0.11f));
            var lampOff = Mat("LampOff", new Color(0.13f, 0.13f, 0.14f));

            var pack = RoadPack.Parse(File.ReadAllText(PackPath));
            var minisFile = CityFile("mini_roundabouts.json");
            var built = new RoadPackGraph(pack, true, 3.25, File.Exists(minisFile) ? RoadPackGraph.ParseMiniRoundabouts(File.ReadAllText(minisFile)) : null); // roads curve round mini-roundabout discs
            var g = built.Graph;
            var world = new GameObject("World").transform;
            // The ground covers the whole pack (a long motorway corridor or an offset city would otherwise leave bare sky).
            float gx0 = float.MaxValue, gx1 = float.MinValue, gz0 = float.MaxValue, gz1 = float.MinValue;
            foreach (var kv in pack.Nodes) { gx0 = Mathf.Min(gx0, (float)kv.Value.Pos.X); gx1 = Mathf.Max(gx1, (float)kv.Value.Pos.X); gz0 = Mathf.Min(gz0, (float)kv.Value.Pos.Z); gz1 = Mathf.Max(gz1, (float)kv.Value.Pos.Z); }
            if (gx0 > gx1) { gx0 = gz0 = -500; gx1 = gz1 = 500; }
            float gSize = Mathf.Max(2200f, Mathf.Max(gx1 - gx0, gz1 - gz0) + 1500f);
            Prim(PrimitiveType.Plane, "Ground", world, new Vector3((gx0 + gx1) / 2, -0.01f, (gz0 + gz1) / 2), new Vector3(gSize / 10f, 1, gSize / 10f), m.Grass);

            // The road surface is drawn from the same lanes the traffic and rules use, so markings, kerbs and
            // driving lines always agree. Streets outside the network are scenery (car-park aisles are skipped).
            var roads = new MeshBuilder();
            var footways = new MeshBuilder();
            var lines = new MeshBuilder();
            float w = (float)built.LaneWidthM;
            foreach (var l in pack.Links)
            {
                if (l.InMainNetwork || l.Geometry.Count < 2 || l.RoadClass == "service") continue;
                float rw = (float)System.Math.Max(l.WidthM, (l.LanesForward + l.LanesBackward) * 3.0);
                roads.Strip(l.Geometry, rw, 0.010f);
                if (l.Sidewalk != "none") { footways.Strip(Geo2.Offset(l.Geometry, rw / 2 + 1.4), 2.8f, 0.006f); footways.Strip(Geo2.Offset(l.Geometry, -(rw / 2 + 1.4)), 2.8f, 0.006f); }
            }

            foreach (var kv in built.LinkLanes)
            {
                var (fwd, back) = kv.Value;
                var link = pack.Links.Find(x => x.Id == kv.Key)!;
                foreach (int id in fwd) roads.Strip(g.Segments[id].Path.Points, w + 0.3f, 0.012f);
                foreach (int id in back) roads.Strip(g.Segments[id].Path.Points, w + 0.3f, 0.012f);

                // One continuous surface over the whole carriageway, node to node, so curves and joins leave no
                // grass between lanes. Two-way: forward lanes on the left of the centreline, backward on the right.
                int nF = fwd.Count, nB = back.Count;
                double span = (nF + nB) * w + 0.4;
                double centre = link.OneWay ? 0 : (nF - nB) * w / 2.0;
                roads.Strip(centre == 0 ? link.Geometry : Geo2.Offset(link.Geometry, centre), (float)span, 0.0112f);
                // Small patch where pieces of the same street join, filling the wedge on the outside of the bend.
                foreach (var end in new[] { link.Geometry[0], link.Geometry[link.Geometry.Count - 1] })
                    roads.Disc(end, (float)(span / 2), 0.0111f, 20);
                for (int i = 1; i < link.Geometry.Count - 1; i++) roads.Disc(link.Geometry[i], (float)(span / 2), 0.0111f, 20);

                // Footways along the outer edges.
                if (link.Sidewalk != "none")
                {
                    footways.Strip(Geo2.Offset(g.Segments[fwd[0]].Path.Points, w / 2 + 1.5), 2.8f, 0.006f);
                    if (back.Count > 0) footways.Strip(Geo2.Offset(g.Segments[back[0]].Path.Points, w / 2 + 1.5), 2.8f, 0.006f);
                    else if (link.Sidewalk == "both" && link.RoadClass != "trunk" && link.RoadClass != "primary")
                        footways.Strip(Geo2.Offset(g.Segments[fwd[fwd.Count - 1]].Path.Points, -(w / 2 + 1.5)), 2.8f, 0.006f); // not down a central reservation
                }

                // Lane lines between lanes going the same way, and the centre line between directions.
                for (int k = 0; k + 1 < fwd.Count; k++) Dashes(lines, Mid(g.Segments[fwd[k]].Path.Points, g.Segments[fwd[k + 1]].Path.Points), 1.5, 9);
                for (int k = 0; k + 1 < back.Count; k++) Dashes(lines, Mid(g.Segments[back[k]].Path.Points, g.Segments[back[k + 1]].Path.Points), 1.5, 9);
                if (back.Count > 0)
                    Dashes(lines, Mid(g.Segments[fwd[fwd.Count - 1]].Path.Points, Geo2.Reverse(g.Segments[back[back.Count - 1]].Path.Points)), 1.0, 6);

                // Solid white edge lines along the faster roads (dual carriageways, A roads), stopping 12 m short of each junction.
                if (!link.Roundabout && (link.RoadClass == "trunk" || link.RoadClass == "primary" || link.RoadClass == "motorway" || link.RoadClass == "secondary"))
                {
                    float inset = w / 2 - 0.25f;
                    EdgeLine(lines, g.Segments[fwd[0]].Path, inset, 0.12f);                                   // nearside edge, going each way
                    if (back.Count > 0) EdgeLine(lines, g.Segments[back[0]].Path, inset, 0.12f);
                    if (link.OneWay && fwd.Count > 0) EdgeLine(lines, g.Segments[fwd[fwd.Count - 1]].Path, -inset, 0.12f);   // the offside edge of a one-way road or carriageway
                }
            }

            DrawLaneTapers(lines, pack, built, w);
            DrawSlipJoins(lines, pack, built, w);
            var busPaint = new MeshBuilder();
            var cyclePaint = new MeshBuilder();
            DrawLaneRestrictions(lines, busPaint, cyclePaint, pack, built, w);
            DrawZigZags(lines, pack, built, w);

            // Turning paths, and one surface per junction joining all its lane ends (convex hull).
            var atNode = new Dictionary<int, List<Vec2>>();
            foreach (var s in g.Segments)
            {
                if (s.Kind != SegmentKind.Connector) continue;
                roads.Strip(s.Path.Points, w + 0.2f, 0.013f);
                if (!atNode.TryGetValue(s.Node, out var pts)) atNode[s.Node] = pts = new List<Vec2>();
                var path = s.Path;
                for (double d = 0; d <= path.Length + 0.01; d += System.Math.Max(0.5, path.Length / 6))
                {
                    var (p, h) = path.Sample(d);
                    Vec2 left = Vec2.FromHeading(h).LeftNormal * (w / 2);
                    pts.Add(p + left);
                    pts.Add(p - left);
                }
            }
            // Junctions with traffic lights and an approach of two or more lanes get a yellow box (criss-cross lines): do not enter it unless your exit is clear (Highway Code rule 174).
            // The maps carry no data about where boxes are painted, so this is our assumption for busy signalled junctions.
            var boxNodes = new HashSet<int>();
            var lanesInGroup = new Dictionary<int, int>();
            foreach (var sg in g.Segments) if (sg.Kind == SegmentKind.Lane && sg.Group >= 0) lanesInGroup[sg.Group] = lanesInGroup.TryGetValue(sg.Group, out var lg) ? lg + 1 : 1;
            foreach (var sg in g.Segments)
                if (sg.Kind == SegmentKind.Lane && sg.EndControl == LineControl.Signals && sg.Group >= 0 && lanesInGroup.TryGetValue(sg.Group, out int ln) && ln >= 2)
                    foreach (int nx in sg.Next) if (g.Segments[nx].Kind == SegmentKind.Connector) boxNodes.Add(g.Segments[nx].Node);
            var boxYellow = new MeshBuilder();
            int boxes = 0;
            foreach (var kv in atNode)
            {
                int connectors = 0;
                foreach (var s in g.Segments) if (s.Kind == SegmentKind.Connector && s.Node == kv.Key) connectors++;
                if (connectors > 2) roads.Polygon(ConvexHull(kv.Value), 0.0115f);
                if (connectors > 2 && boxNodes.Contains(kv.Key) && YellowBox(boxYellow, ConvexHull(kv.Value))) boxes++;
            }
            Debug.Log($"[LToLocal] {s_city}: {boxes} yellow box junctions drawn.");

            foreach (var s in g.Segments)
            {
                if (s.Kind != SegmentKind.Lane) continue;
                var (end, h) = s.Path.Sample(s.Length);
                Vec2 f = Vec2.FromHeading(h), left = f.LeftNormal;
                if (s.EndControl == LineControl.Signals)
                    lines.Quad(end + left * 1.6, end - left * 1.6, 0.3f, 0.026f);
                else if (s.EndControl == LineControl.Stop)
                    lines.Quad(end + left * (w / 2 - 0.05), end - left * (w / 2 - 0.05), 0.45f, 0.026f);   // a stop line: one solid line across the lane
                else if (s.EndControl == LineControl.GiveWay)
                    for (double x = -(w / 2 - 0.05); x < w / 2 - 0.5; x += 0.9)   // the give-way line: a broken line across the lane, 0.6 m dashes and 0.3 m gaps
                    {
                        Vec2 c0 = end + left * x, c1 = end + left * (x + 0.6);
                        lines.Quad(c0, c1, 0.2f, 0.026f);
                    }
            }
            // Lane arrows before a junction, where the lanes side by side lead to different places: ahead, left or right (or a mix), as painted on UK roads.
            int arrowsDrawn = 0;
            var laneCount = new Dictionary<int, int>();
            foreach (var sg in g.Segments) if (sg.Kind == SegmentKind.Lane && sg.Group >= 0) laneCount[sg.Group] = laneCount.TryGetValue(sg.Group, out var gc) ? gc + 1 : 1;
            foreach (var sg in g.Segments)
            {
                if (sg.Kind != SegmentKind.Lane || sg.Group < 0 || !laneCount.TryGetValue(sg.Group, out int lanesSide) || lanesSide < 2 || sg.Length < 28) continue;
                bool ahead = false, near = false, far = false;
                foreach (int nx in sg.Next)
                {
                    var c = g.Segments[nx];
                    if (c.Kind != SegmentKind.Connector) continue;
                    // The turn is judged by how far the path really turns: a bend of up to about 55 degrees through a junction is still "ahead" (a gentle curve is not a turn),
                    // and a U-turn gets no arrow.
                    double turned = System.Math.Abs(LaneGraph.Angle(c.Path.Sample(c.Length).heading - c.Path.Sample(0).heading));
                    if (turned > 2.6) continue;
                    if (turned < 0.96 || c.Turn == TurnKind.Ahead) ahead = true; else if (c.Turn == TurnKind.Near) near = true; else far = true;
                }
                if (!ahead && !near && !far) continue;
                foreach (double back in new[] { 9.0, 22.0 })
                {
                    if (sg.Length < back + 6) continue;
                    var (ap, ah) = sg.Path.Sample(sg.Length - back);
                    LaneArrowMarking(lines, ap, Vec2.FromHeading(ah), ahead, near, far);
                    arrowsDrawn++;
                }
            }
            Debug.Log($"[LToLocal] {s_city}: {arrowsDrawn} lane arrows drawn.");
            // Mini-roundabouts: the painted white circle in the middle of the junction (the pack gives its centre and size).
            int minis = 0;
            if (File.Exists(minisFile))
                foreach (var mo in MiniJson.Arr(MiniJson.Obj(MiniJson.Parse(File.ReadAllText(minisFile)))["miniRoundabouts"]))
                {
                    var md = MiniJson.Obj(mo);
                    float r = md.ContainsKey("diameterM") ? (float)MiniJson.Num(md["diameterM"]) / 2f : 1.5f;
                    lines.Disc(new Vec2(MiniJson.Num(md["x"]), MiniJson.Num(md["z"])), Mathf.Max(0.9f, r), 0.027f, 28);
                    minis++;
                }
            Debug.Log($"[LToLocal] {s_city}: {minis} mini-roundabout circles drawn.");
            // Zebra crossings: stripes across the road.
            var zebraWhite = new MeshBuilder();
            foreach (var c in g.CrossingAreas)
            {
                var poly = c.Polygon;
                Vec2 a0 = poly[0], a1 = poly[1], a3 = poly[3]; // corners: along the road a0→a3, across a0→a1
                Vec2 across = a1 - a0, along = a3 - a0;
                if (across.Length > 1e-6) { double k = (along.X * across.X + along.Z * across.Z) / (across.X * across.X + across.Z * across.Z); along = along - across * k; }   // stripes square to the crossing even if its corners are skewed
                if (across.Length < 1e-6) continue;
                int n = Mathf.Max(3, (int)(across.Length / 0.5));
                for (int i = 0; i < n; i += 2)
                {
                    Vec2 p0 = a0 + across * ((i + 0.5) / n);
                    zebraWhite.Quad(p0, p0 + along, (float)(across.Length / n), 0.024f);
                }
            }
            roads.Save($"{MeshPrefix}_Roads", world, m.Road);
            footways.Save($"{MeshPrefix}_Footways", world, pavement);
            lines.Save($"{MeshPrefix}_Lines", world, m.White);
            zebraWhite.Save($"{MeshPrefix}_Zebras", world, m.White);
            busPaint.Save($"{MeshPrefix}_BusLanes", world, Mat("BusLane", new Color(0.72f, 0.25f, 0.25f)));
            boxYellow.Save($"{MeshPrefix}_YellowBoxes", world, Mat("BoxYellow", new Color(0.95f, 0.78f, 0.1f)));
            cyclePaint.Save($"{MeshPrefix}_CycleLanes", world, Mat("CycleLane", new Color(0.18f, 0.72f, 0.54f)));

            // Buildings (merged per colour).
            var signals = new GameObject("Signals").transform;
            signals.SetParent(world, false);
            if (File.Exists(BuildingsPath))
            {
                var root = MiniJson.Obj(MiniJson.Parse(File.ReadAllText(BuildingsPath)));
                var byColour = new MeshBuilder[m.Buildings.Length];
                var shopsByColour = new MeshBuilder[m.Buildings.Length];
                for (int i = 0; i < byColour.Length; i++) { byColour[i] = new MeshBuilder(); shopsByColour[i] = new MeshBuilder(); }
                int k = 0;
                foreach (var b in MiniJson.Arr(root["buildings"]))
                {
                    var o = MiniJson.Obj(b);
                    var fp = new List<Vec2>();
                    foreach (var p in MiniJson.Arr(o["footprint"])) { var xz = MiniJson.Arr(p); fp.Add(new Vec2(MiniJson.Num(xz[0]), MiniJson.Num(xz[1]))); }
                    float h = o.TryGetValue("heightM", out var hv) && hv is double hd ? (float)hd : 9f;
                    s_footprints.Add(fp);
                    int ci = k++ % byColour.Length;
                    byColour[ci].Prism(fp, Mathf.Clamp(h, 3f, 60f), k % 5 < 3 ? shopsByColour[ci] : null);   // about three in five get a shopfront
                }
                for (int i = 0; i < byColour.Length; i++)
                {
                    byColour[i].Save($"{MeshPrefix}_Buildings{i}", world, m.Buildings[i]);
                    shopsByColour[i].Save($"{MeshPrefix}_Shopfronts{i}", world, Mat($"Shop{i}", new Color(0.6f, 0.6f, 0.6f)));
                }
            }

            // Direction signs and street-name plates placed by the content pipeline (real destinations from OSM).
            PlacedSigns(world, m, Mat("ZebraBlack", new Color(0.07f, 0.07f, 0.08f)), g, built.LaneWidthM);
            RoundaboutFurniture(world, m, Mat("ChevronBlack", new Color(0.07f, 0.07f, 0.08f)));
            StreetFurniture(world, m, pack, built);

            // One signal head per signalised approach (nearside lane), facing the drivers.
            var heads = new HashSet<string>();
            foreach (var (lane, group) in built.SignalApproaches)
            {
                var s = g.Segments[lane];
                if (!heads.Add(s.SourceId + ":" + s.Name.Substring(s.Name.LastIndexOf(':') + 1, 1))) continue;
                var (end, h) = s.Path.Sample(s.Length);
                SignalHead(signals, group, end + Vec2.FromHeading(h).LeftNormal * 2.6, h, housing, m.Pole, lampOff,
                    Glow("LampRed", new Color(1f, 0.12f, 0.10f)), Glow("LampAmber", new Color(1f, 0.62f, 0.05f)), Glow("LampGreen", new Color(0.15f, 1f, 0.45f)));
            }

            // Free drive: on a motorway pack, start on the motorway; otherwise on a main road near the middle of the map,
            // preferring dual carriageways and ring roads (one-way carriageways count), and never at the edge or in a car park.
            string startLink = "";
            double bestScore = double.MaxValue, startOffset = 10;
            Vec2 mapCentre = new Vec2((gx0 + gx1) / 2, (gz0 + gz1) / 2);
            bool hasMotorway = pack.Links.Exists(l => l.RoadClass == "motorway");
            var anchorStart = hasMotorway ? built.Anchor("start") : null;
            if (anchorStart.HasValue && !string.IsNullOrEmpty(g.Segments[anchorStart.Value.lane].SourceId))
            {
                startLink = g.Segments[anchorStart.Value.lane].SourceId;
                startOffset = anchorStart.Value.s;
            }
            else
                foreach (var l in pack.Links)
                {
                    if (!l.InMainNetwork || l.RoadClass == "service" || !built.LinkLanes.ContainsKey(l.Id)) continue;
                    bool major = l.RoadClass == "trunk" || l.RoadClass == "primary" || l.RoadClass == "secondary" || l.RoadClass == "tertiary";
                    if (!major) continue;
                    double len = new PathPolyline(l.Geometry).Length;
                    if (len < 60) continue;
                    var mid = l.Geometry[l.Geometry.Count / 2];
                    double score = (mid - mapCentre).Length - len * 0.5 - (l.LanesForward >= 2 ? 600 : 0); // near the middle, long, and strongly prefer multi-lane (ring roads, dual carriageways)
                    if (score < bestScore) { bestScore = score; startLink = l.Id; }
                }
            if (startLink.Length == 0)
                foreach (var l in pack.Links)
                {
                    if (!l.InMainNetwork || l.OneWay || l.RoadClass == "service" || !built.LinkLanes.ContainsKey(l.Id)) continue;
                    double len = new PathPolyline(l.Geometry).Length;
                    var mid = l.Geometry[l.Geometry.Count / 2];
                    double score = (mid - mapCentre).Length - len * 0.5;
                    if (len >= 60 && score < bestScore) { bestScore = score; startLink = l.Id; }
                }
            int startLane = startLink.Length > 0 ? built.LinkLanes[startLink].forward[0] : built.Spawns[0].lane;
            var (startPos, startHeading) = g.Segments[startLane].Path.Sample(System.Math.Min(startOffset, g.Segments[startLane].Length - 1));

            var (game, trafficView) = BuildCommon(m, V(startPos, 0), (float)(startHeading * Mathf.Rad2Deg));
            RenderSettings.fogStartDistance = 200f;
            RenderSettings.fogEndDistance = 550f;
            var people = new GameObject("Pedestrians").transform;
            var shirts = new[] { Mat("ShirtRed", new Color(0.80f, 0.25f, 0.25f)), Mat("ShirtBlue", new Color(0.20f, 0.40f, 0.80f)), Mat("ShirtGreen", new Color(0.25f, 0.60f, 0.35f)),
                                 Mat("ShirtYellow", new Color(0.92f, 0.78f, 0.25f)), Mat("ShirtPurple", new Color(0.50f, 0.30f, 0.65f)), Mat("ShirtWhite", new Color(0.92f, 0.92f, 0.92f)) };
            var skin = Mat("Skin", new Color(0.80f, 0.62f, 0.48f));
            var trousers = Mat("Trousers", new Color(0.18f, 0.20f, 0.26f));
            for (int i = 0; i < 20; i++)
            {
                var p = new GameObject($"Ped{i}").transform;
                p.SetParent(people, false);
                Prim(PrimitiveType.Cube, "Legs", p, new Vector3(0, 0.42f, 0), new Vector3(0.34f, 0.84f, 0.22f), trousers);
                Prim(PrimitiveType.Capsule, "Body", p, new Vector3(0, 1.17f, 0), new Vector3(0.46f, 0.36f, 0.30f), shirts[i % shirts.Length]);
                Prim(PrimitiveType.Sphere, "Head", p, new Vector3(0, 1.66f, 0), new Vector3(0.24f, 0.27f, 0.24f), skin);
            }
            var gantries = MotorwayFurniture(world, m, pack, built);
            var course = game.AddComponent<WolverhamptonCourse>();
            course.gantryRoot = gantries;
            course.pedestrianRoot = people;
            course.trafficView = trafficView;
            course.signalsRoot = signals;
            course.startLink = g.Segments[startLane].SourceId;
            course.startOffset = (float)startOffset;
            course.resourcePrefix = city.Replace('-', '_');
            SaveScene(scene, scenePath);
        }
    }
}
