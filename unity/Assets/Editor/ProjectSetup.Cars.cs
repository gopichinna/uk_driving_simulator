#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LToLocal.EditorTools
{
    /// <summary>
    /// The car model: a tub (the lower body) and a greenhouse (windows and roof), each lofted from cross-sections along the car's length,
    /// then wheels, arches, lights, plates, door lines, mirrors. Forward = +Z, about 4.2 m long, 1.8 m wide and 1.46 m tall.
    /// </summary>
    public static partial class ProjectSetup
    {
        
        private static void AddMeshPart(Transform parent, string name, Mesh mesh, Material[] mats)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = mats;
        }

        /// <summary>
        /// Lofts half-profiles (right side, from the bottom centre up to the top centre) along z, mirrored for the left.
        /// <paramref name="submeshOf"/> picks the material slot for each face from the segment index and the face's outward normal.
        /// </summary>
        private static Mesh Loft(string name, float[] zs, List<Vector2>[] halves, bool cap, int submeshes, Func<int, Vector3, int> submeshOf)
        {
            int k = halves[0].Count - 1, ring = 2 * k;
            var v = new List<Vector3>(); var tris = new List<int>[submeshes];
            for (int i = 0; i < submeshes; i++) tris[i] = new List<int>();
            var centres = new List<Vector3>();
            for (int s = 0; s < zs.Length; s++)
            {
                var h = halves[s];
                float cy = (h[0].y + h[k].y) / 2f;
                centres.Add(new Vector3(0, cy, zs[s]));
                for (int i = 0; i <= k; i++) v.Add(new Vector3(h[i].x, h[i].y, zs[s]));
                for (int i = k - 1; i >= 1; i--) v.Add(new Vector3(-h[i].x, h[i].y, zs[s]));
            }
            // Winding: Unity draws clockwise faces, so a face's cross product must point inward. Every quad of the loft is wound the same way,
            // so it is decided once from a side wall whose outward direction is known (+x on the right side), then applied to all of them.
            int sm = zs.Length / 2, jw = Mathf.Max(0, k / 2 - 1);
            bool swap = Vector3.Cross(v[(sm + 1) * ring + jw] - v[sm * ring + jw], v[sm * ring + jw + 1] - v[sm * ring + jw]).x > 0f;
            void Emit(int seg, int a, int b, int c)
            {
                Vector3 nrm = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
                if (nrm.sqrMagnitude < 1e-10f) return;
                int slot = Mathf.Clamp(submeshOf(seg, (-nrm).normalized), 0, submeshes - 1);   // the cross product points inward, so the outward normal is its opposite
                tris[slot].Add(a); tris[slot].Add(b); tris[slot].Add(c);
            }
            for (int s = 0; s < zs.Length - 1; s++)
                for (int j = 0; j < ring; j++)
                {
                    int a = s * ring + j, b = s * ring + (j + 1) % ring, c = (s + 1) * ring + j, d = (s + 1) * ring + (j + 1) % ring;
                    if (!swap) { Emit(s, a, c, b); Emit(s, b, c, d); }
                    else { Emit(s, a, b, c); Emit(s, b, d, c); }
                }
            if (cap)
                foreach (int s in new[] { 0, zs.Length - 1 })
                {
                    int ci = v.Count; v.Add(centres[s]);
                    float outZ = s == 0 ? Mathf.Sign(zs[0] - zs[1]) : Mathf.Sign(zs[zs.Length - 1] - zs[zs.Length - 2]);
                    bool flipCap = Vector3.Cross(v[s * ring] - v[ci], v[s * ring + 1] - v[ci]).z * outZ > 0f;   // want the cross to point inward (against outZ)
                    for (int j = 0; j < ring; j++)
                    {
                        int p = s * ring + j, q = s * ring + (j + 1) % ring;
                        if (flipCap) Emit(s == 0 ? 0 : zs.Length - 2, ci, q, p); else Emit(s == 0 ? 0 : zs.Length - 2, ci, p, q);
                    }
                }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(v);
            mesh.subMeshCount = submeshes;
            for (int i = 0; i < submeshes; i++) mesh.SetTriangles(tris[i], i);
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            Directory.CreateDirectory(GeneratedDir);
            string path = $"{GeneratedDir}/{name}.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>The shape numbers for one car style. Tub stations run nose to tail; greenhouse stations run tail to nose.</summary>
        private sealed class CarSpec
        {
            public string Name = "";
            public float[] TubZ = null!, TubY0 = null!, TubBelt = null!, TubHw = null!;
            public float[] GlassZ = null!, GlassRoof = null!, GlassHb = null!;
            public float Belt = 1.0f, WheelR = 0.34f, WheelX = 0.80f, WheelZ = 1.34f, TailZ = -2.2f, NoseZ = 2.2f, RoofY = 1.6f, GlassBase = 1.0f;
            public bool RoofRails;
        }

        private static string s_carStyle = "crossover";
        private static readonly Dictionary<string, Mesh> s_carMeshes = new Dictionary<string, Mesh>();

        private static CarSpec Spec(string style)
        {
            switch (style)
            {
                case "hatchback":   // a compact hatch: short, low, a long sloping tailgate
                    return new CarSpec
                    {
                        Name = style, Belt = 0.92f, RoofY = 1.45f, WheelR = 0.31f, WheelZ = 1.25f, TailZ = -2.0f, NoseZ = 2.0f, GlassBase = 0.92f,
                        TubZ = new[] { 2.00f, 1.93f, 1.76f, 1.48f, 1.1f, 0.6f, 0f, -0.8f, -1.35f, -1.75f, -1.94f, -2.00f },
                        TubY0 = new[] { 0.36f, 0.30f, 0.26f, 0.22f, 0.20f, 0.20f, 0.20f, 0.20f, 0.20f, 0.24f, 0.30f, 0.38f },
                        TubBelt = new[] { 0.60f, 0.70f, 0.80f, 0.88f, 0.92f, 0.92f, 0.92f, 0.92f, 0.92f, 0.90f, 0.86f, 0.78f },
                        TubHw = new[] { 0.56f, 0.76f, 0.84f, 0.87f, 0.88f, 0.88f, 0.88f, 0.88f, 0.88f, 0.86f, 0.80f, 0.66f },
                        GlassZ = new[] { -1.95f, -1.55f, -0.95f, -0.40f, -0.14f, -0.04f, 0.38f, 0.66f, 0.92f },
                        GlassRoof = new[] { 0.94f, 1.24f, 1.42f, 1.45f, 1.45f, 1.45f, 1.42f, 1.22f, 0.94f },
                        GlassHb = new[] { 0.72f, 0.78f, 0.80f, 0.80f, 0.80f, 0.80f, 0.80f, 0.80f, 0.78f },
                    };
                case "saloon":      // three boxes: bonnet, cabin, a separate boot
                    return new CarSpec
                    {
                        Name = style, Belt = 0.95f, RoofY = 1.42f, WheelR = 0.32f, WheelZ = 1.42f, TailZ = -2.35f, NoseZ = 2.3f, GlassBase = 0.95f,
                        TubZ = new[] { 2.30f, 2.22f, 2.04f, 1.74f, 1.3f, 0.7f, 0f, -0.7f, -1.4f, -1.95f, -2.25f, -2.35f },
                        TubY0 = new[] { 0.38f, 0.31f, 0.26f, 0.22f, 0.20f, 0.20f, 0.20f, 0.20f, 0.20f, 0.22f, 0.28f, 0.38f },
                        TubBelt = new[] { 0.64f, 0.74f, 0.84f, 0.91f, 0.94f, 0.95f, 0.95f, 0.96f, 0.98f, 1.0f, 0.99f, 0.92f },
                        TubHw = new[] { 0.60f, 0.80f, 0.88f, 0.90f, 0.91f, 0.91f, 0.91f, 0.91f, 0.91f, 0.90f, 0.84f, 0.70f },
                        GlassZ = new[] { -1.38f, -1.12f, -0.7f, -0.3f, -0.14f, -0.04f, 0.32f, 0.72f, 1.05f },
                        GlassRoof = new[] { 0.97f, 1.26f, 1.40f, 1.42f, 1.42f, 1.42f, 1.38f, 1.2f, 0.96f },
                        GlassHb = new[] { 0.76f, 0.78f, 0.78f, 0.78f, 0.78f, 0.78f, 0.78f, 0.78f, 0.78f },
                    };
                case "estate":      // long roof down to a steep tailgate
                    return new CarSpec
                    {
                        Name = style, Belt = 0.96f, RoofY = 1.5f, WheelR = 0.33f, WheelZ = 1.48f, TailZ = -2.4f, NoseZ = 2.3f, GlassBase = 0.96f, RoofRails = true,
                        TubZ = new[] { 2.30f, 2.22f, 2.04f, 1.74f, 1.3f, 0.7f, 0f, -0.9f, -1.7f, -2.15f, -2.34f, -2.40f },
                        TubY0 = new[] { 0.38f, 0.31f, 0.26f, 0.22f, 0.20f, 0.20f, 0.20f, 0.20f, 0.20f, 0.24f, 0.32f, 0.40f },
                        TubBelt = new[] { 0.64f, 0.74f, 0.84f, 0.91f, 0.95f, 0.96f, 0.96f, 0.96f, 0.96f, 0.96f, 0.95f, 0.90f },
                        TubHw = new[] { 0.60f, 0.80f, 0.88f, 0.90f, 0.91f, 0.91f, 0.91f, 0.91f, 0.91f, 0.90f, 0.85f, 0.72f },
                        GlassZ = new[] { -2.18f, -2.02f, -1.2f, -0.6f, -0.14f, -0.04f, 0.4f, 0.8f, 1.1f },
                        GlassRoof = new[] { 0.98f, 1.40f, 1.50f, 1.50f, 1.50f, 1.50f, 1.47f, 1.26f, 0.98f },
                        GlassHb = new[] { 0.80f, 0.82f, 0.82f, 0.82f, 0.82f, 0.82f, 0.82f, 0.82f, 0.80f },
                    };
                case "suv":         // tall and square, big wheels, high ride
                    return new CarSpec
                    {
                        Name = style, Belt = 1.12f, RoofY = 1.78f, WheelR = 0.40f, WheelX = 0.84f, WheelZ = 1.45f, TailZ = -2.32f, NoseZ = 2.3f, GlassBase = 1.12f, RoofRails = true,
                        TubZ = new[] { 2.30f, 2.22f, 2.05f, 1.75f, 1.3f, 0.7f, 0f, -0.9f, -1.7f, -2.1f, -2.26f, -2.32f },
                        TubY0 = new[] { 0.46f, 0.40f, 0.34f, 0.30f, 0.28f, 0.28f, 0.28f, 0.28f, 0.28f, 0.30f, 0.38f, 0.46f },
                        TubBelt = new[] { 0.80f, 0.92f, 1.02f, 1.08f, 1.11f, 1.12f, 1.12f, 1.12f, 1.12f, 1.12f, 1.11f, 1.04f },
                        TubHw = new[] { 0.70f, 0.86f, 0.92f, 0.95f, 0.96f, 0.96f, 0.96f, 0.96f, 0.96f, 0.95f, 0.90f, 0.78f },
                        GlassZ = new[] { -2.12f, -1.98f, -1.1f, -0.5f, -0.14f, -0.04f, 0.5f, 0.95f, 1.2f },
                        GlassRoof = new[] { 1.14f, 1.72f, 1.78f, 1.78f, 1.78f, 1.78f, 1.75f, 1.42f, 1.13f },
                        GlassHb = new[] { 0.88f, 0.90f, 0.90f, 0.90f, 0.90f, 0.90f, 0.90f, 0.90f, 0.88f },
                    };
                default:            // "crossover": the reference picture: tall nearly vertical hatch, big dark rear window, wide red tail lights
                    return new CarSpec
                    {
                        Name = "crossover", Belt = 1.0f, RoofY = 1.62f, WheelR = 0.36f, WheelZ = 1.35f, TailZ = -2.22f, NoseZ = 2.2f, GlassBase = 1.0f, RoofRails = true,
                        TubZ = new[] { 2.20f, 2.12f, 1.95f, 1.65f, 1.25f, 0.70f, 0.0f, -0.8f, -1.5f, -1.95f, -2.16f, -2.22f },
                        TubY0 = new[] { 0.40f, 0.33f, 0.28f, 0.24f, 0.22f, 0.22f, 0.22f, 0.22f, 0.22f, 0.26f, 0.34f, 0.40f },
                        TubBelt = new[] { 0.66f, 0.76f, 0.86f, 0.94f, 0.98f, 1.00f, 1.00f, 1.00f, 1.00f, 1.00f, 0.99f, 0.93f },
                        TubHw = new[] { 0.62f, 0.80f, 0.88f, 0.91f, 0.92f, 0.92f, 0.92f, 0.92f, 0.92f, 0.91f, 0.86f, 0.74f },
                        GlassZ = new[] { -2.12f, -1.90f, -1.20f, -0.55f, -0.14f, -0.04f, 0.50f, 0.95f, 1.30f },
                        GlassRoof = new[] { 1.02f, 1.44f, 1.60f, 1.62f, 1.62f, 1.62f, 1.59f, 1.30f, 1.00f },
                        GlassHb = new[] { 0.80f, 0.84f, 0.85f, 0.85f, 0.85f, 0.85f, 0.85f, 0.85f, 0.84f },
                    };
            }
        }

        private static Mesh CarTubMesh()
        {
            string key = "tub_" + s_carStyle;
            if (s_carMeshes.TryGetValue(key, out var cached) && cached != null) return cached;
            var sp = Spec(s_carStyle);
            var halves = new List<Vector2>[sp.TubZ.Length];
            for (int s = 0; s < sp.TubZ.Length; s++)
            {
                float w = sp.TubHw[s], b = sp.TubY0[s], t = sp.TubBelt[s];
                halves[s] = new List<Vector2>
                {
                    new Vector2(0, b), new Vector2(w * 0.80f, b), new Vector2(w * 0.96f, b + 0.07f), new Vector2(w, b + 0.20f),
                    new Vector2(w, t - 0.12f), new Vector2(w * 0.97f, t - 0.03f), new Vector2(w * 0.88f, t), new Vector2(0, t + 0.015f),
                };
            }
            return s_carMeshes[key] = Loft("CarTub_" + sp.Name, sp.TubZ, halves, true, 1, (seg, n) => 0);
        }

        private static Mesh CarGreenhouseMesh()
        {
            string key = "glass_" + s_carStyle;
            if (s_carMeshes.TryGetValue(key, out var cached) && cached != null) return cached;
            var sp = Spec(s_carStyle);
            var halves = new List<Vector2>[sp.GlassZ.Length];
            for (int s = 0; s < sp.GlassZ.Length; s++)
            {
                float b = sp.GlassBase, r = sp.GlassRoof[s], w = sp.GlassHb[s], span = Mathf.Max(0.02f, r - b);
                float wr = Mathf.Lerp(w, w * 0.80f, Mathf.Clamp01(span / 0.6f));   // the sides lean in towards the roof
                halves[s] = new List<Vector2>
                {
                    new Vector2(0, b), new Vector2(w, b), new Vector2(Mathf.Lerp(w, wr, 0.55f), b + span * 0.55f), new Vector2(wr, r - span * 0.10f),
                    new Vector2(wr * 0.80f, r), new Vector2(0, r + 0.012f),
                };
            }
            // glass (slot 0) for windows, windscreen and rear window; paint (slot 1) for the roof and the B and C pillars.
            return s_carMeshes[key] = Loft("CarGreenhouse_" + sp.Name, sp.GlassZ, halves, true, 2, (seg, n) =>
            {
                if (n.y > 0.72f) return 1;
                if (Mathf.Abs(n.x) > 0.5f && (seg == 0 || seg == 4)) return 1;
                return 0;
            });
        }

        private static bool s_kenneyPlayer;
        private static GameObject BuildCarModel(string name, Transform? parent, Material paint, CarParts m, bool withMirrors)
        {
            { bool player = parent == null; return BuildKenneyCar(name, parent, paint, m, withMirrors, player); }
#pragma warning disable CS0162
            var sp = Spec(s_carStyle);
            var root = new GameObject(name);
            if (parent != null) root.transform.SetParent(parent, false);
            var t = root.transform;
            var dark = m.MirrorHousing;
            float tail = sp.TailZ, nose = sp.NoseZ, hwMid = sp.TubHw[6], belt = sp.Belt;
            AddMeshPart(t, "Body", CarTubMesh(), new[] { paint });
            AddMeshPart(t, "Cabin", CarGreenhouseMesh(), new[] { m.Glass, paint });
            if (sp.RoofRails)
                foreach (float x in new[] { -(sp.GlassHb[5] * 0.66f), sp.GlassHb[5] * 0.66f })
                    Prim(PrimitiveType.Cube, "RoofRail", t, new Vector3(x, sp.RoofY - 0.015f, (sp.GlassZ[1] + sp.GlassZ[sp.GlassZ.Length - 2]) / 2f), new Vector3(0.04f, 0.03f, (sp.GlassZ[sp.GlassZ.Length - 1] - sp.GlassZ[1]) * 0.8f), dark);
            // Front: grille, headlights, lower apron, plate.
            Prim(PrimitiveType.Cube, "Grille", t, new Vector3(0, sp.TubBelt[0] - 0.08f, nose - 0.03f), new Vector3(0.8f, 0.15f, 0.03f), dark);
            Prim(PrimitiveType.Cube, "FrontApron", t, new Vector3(0, 0.36f, nose - 0.06f), new Vector3(hwMid * 1.5f, 0.16f, 0.12f), dark);
            Prim(PrimitiveType.Cube, "HeadLightL", t, new Vector3(-hwMid * 0.72f, sp.TubBelt[1] - 0.02f, nose - 0.12f), new Vector3(0.3f, 0.08f, 0.08f), m.HeadLight, new Vector3(0, -12, 0));
            Prim(PrimitiveType.Cube, "HeadLightR", t, new Vector3(hwMid * 0.72f, sp.TubBelt[1] - 0.02f, nose - 0.12f), new Vector3(0.3f, 0.08f, 0.08f), m.HeadLight, new Vector3(0, 12, 0));
            Prim(PrimitiveType.Cube, "FrontPlate", t, new Vector3(0, 0.36f, nose + 0.01f), new Vector3(0.5f, 0.11f, 0.02f), m.PlateWhite);
            // Rear: red tail lights across the corners, the yellow plate above a black bumper.
            float tz = tail + 0.07f, ty = sp.TubBelt[sp.TubBelt.Length - 2] - 0.14f;
            Prim(PrimitiveType.Cube, "TailLightL", t, new Vector3(-hwMid * 0.70f, ty, tz), new Vector3(0.46f, 0.14f, 0.07f), m.TailLight);
            Prim(PrimitiveType.Cube, "TailLightR", t, new Vector3(hwMid * 0.70f, ty, tz), new Vector3(0.46f, 0.14f, 0.07f), m.TailLight);
            Prim(PrimitiveType.Cube, "RearApron", t, new Vector3(0, 0.40f, tail + 0.07f), new Vector3(hwMid * 1.8f, 0.2f, 0.12f), dark);
            Prim(PrimitiveType.Cube, "RearPlate", t, new Vector3(0, 0.62f, tail + 0.02f), new Vector3(0.52f, 0.12f, 0.02f), m.PlateYellow);
            Prim(PrimitiveType.Cube, "HatchHandle", t, new Vector3(0, ty + 0.07f, tail + 0.02f), new Vector3(0.3f, 0.03f, 0.02f), dark);
            // Sides: door lines, handles, sills.
            foreach (float x in new[] { -(hwMid + 0.005f), hwMid + 0.005f })
            {
                foreach (float z in new[] { 0.66f, -0.12f, -1.0f })
                    Prim(PrimitiveType.Cube, "DoorLine", t, new Vector3(x, (belt + 0.3f) / 2f, z), new Vector3(0.012f, belt - 0.3f, 0.014f), dark);
                foreach (float z in new[] { 0.12f, -0.95f })
                    Prim(PrimitiveType.Cube, "Handle", t, new Vector3(x * 1.002f, belt - 0.14f, z), new Vector3(0.02f, 0.03f, 0.16f), dark);
                Prim(PrimitiveType.Cube, "Sill", t, new Vector3(x * 0.99f, sp.TubY0[6] + 0.06f, 0.0f), new Vector3(0.05f, 0.12f, (sp.TubZ[2] - sp.TubZ[sp.TubZ.Length - 3]) * 0.92f), dark);
            }
            foreach (var (side, x) in new[] { ("L", -1f), ("R", 1f) })
            {
                Prim(PrimitiveType.Cube, $"Ind{side}Rear", t, new Vector3(x * hwMid * 0.9f, ty - 0.12f, tail + 0.1f), new Vector3(0.14f, 0.1f, 0.05f), m.Indicator).SetActive(false);
                Prim(PrimitiveType.Cube, $"Ind{side}Front", t, new Vector3(x * hwMid * 0.86f, sp.TubBelt[1] - 0.14f, nose - 0.14f), new Vector3(0.14f, 0.09f, 0.06f), m.Indicator).SetActive(false);
                Prim(PrimitiveType.Cube, $"Ind{side}Side", t, new Vector3(x * (hwMid + 0.01f), belt - 0.2f, sp.TubZ[3]), new Vector3(0.03f, 0.07f, 0.2f), m.Indicator).SetActive(false);
                if (withMirrors)
                {
                    float mz = sp.GlassZ[sp.GlassZ.Length - 3] + 0.3f;
                    Prim(PrimitiveType.Cube, $"MirrorStalk{side}", t, new Vector3(x * (hwMid + 0.03f), belt + 0.04f, mz), new Vector3(0.1f, 0.05f, 0.08f), dark);
                    Prim(PrimitiveType.Cube, $"Mirror{side}", t, new Vector3(x * (hwMid + 0.12f), belt + 0.1f, mz), new Vector3(0.12f, 0.16f, 0.22f), paint);   // body-coloured housings
                }
            }
            var hub = Mat("Hub", new Color(0.72f, 0.74f, 0.78f));
            float r = sp.WheelR, wx = sp.WheelX;
            foreach (var (x, z) in new[] { (-wx, sp.WheelZ), (wx, sp.WheelZ), (-wx, -sp.WheelZ), (wx, -sp.WheelZ) })
            {
                Prim(PrimitiveType.Cylinder, "WheelArch", t, new Vector3(x * 1.13f, r + 0.03f, z), new Vector3(r * 2.12f, 0.01f, r * 2.12f), dark, new Vector3(0, 0, 90));
                Prim(PrimitiveType.Cylinder, "Wheel", t, new Vector3(x, r, z), new Vector3(r * 2f, 0.13f, r * 2f), m.Tyre, new Vector3(0, 0, 90));
                Prim(PrimitiveType.Cylinder, "Hub", t, new Vector3(x * 1.17f, r, z), new Vector3(r * 1.1f, 0.011f, r * 1.1f), hub, new Vector3(0, 0, 90));
            }
            return root;
        }

        /// <summary>Renders each car style alone, from the rear (like a chase camera), the rear three-quarter, the side and the front three-quarter:
        /// Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.ProjectSetup.RenderCarLab -quit (needs graphics)</summary>
        public static void RenderCarLab()
        {
            Directory.CreateDirectory("Builds/Previews");
            foreach (var style in new[] { "crossover", "hatchback", "saloon", "estate", "suv" })
            {
                s_carStyle = style; s_carMeshes.Clear();
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                var m = Palette.Create();
                var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.localScale = new Vector3(5, 1, 5);
                ground.GetComponent<MeshRenderer>().sharedMaterial = m.Road;
                var light = GameObject.Find("Directional Light"); light.transform.rotation = Quaternion.Euler(48, -35, 0);
                BuildCar("Car", null, m.PlayerBlue, m.Parts, true);
                var camGo = new GameObject("Cam"); var cam = camGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.78f, 0.89f, 0.98f); cam.fieldOfView = 32f;
                var views = new (string name, Vector3 at)[]
                {
                    ("rear", new Vector3(0, 2.6f, -9.5f)), ("rear34", new Vector3(5.2f, 2.0f, -6.8f)), ("side", new Vector3(-9f, 1.0f, 0f)), ("front34", new Vector3(-5.2f, 1.9f, 7.0f)),
                };
                for (int pass = 0; pass < 2; pass++)
                    foreach (var (name, at) in views)
                    {
                        cam.transform.position = at; cam.transform.rotation = Quaternion.LookRotation(new Vector3(0, 0.8f, 0) - at);
                        var rt = new RenderTexture(1000, 625, 24); cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
                        if (pass == 1) File.WriteAllBytes($"Builds/Previews/car_{style}_{name}.png", tex.EncodeToPNG());
                        cam.targetTexture = null; RenderTexture.active = null;
                    }
            }
            s_carStyle = "crossover"; s_carMeshes.Clear();
            Debug.Log("[LToLocal] Car lab written.");
        }
    }
}
