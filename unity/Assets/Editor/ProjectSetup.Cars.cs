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
        private static Mesh? s_tub, s_greenhouse;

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
            void Tri(int seg, int a, int b, int c, Vector3 centre)
            {
                Vector3 p0 = v[a], p1 = v[b], p2 = v[c], nrm = Vector3.Cross(p1 - p0, p2 - p0), mid = (p0 + p1 + p2) / 3f - centre;
                if (Vector3.Dot(nrm, mid) > 0) { int tmp = b; b = c; c = tmp; nrm = -nrm; }   // Unity draws clockwise faces
                if (nrm.sqrMagnitude < 1e-10f) return;
                int sm = Mathf.Clamp(submeshOf(seg, nrm.normalized), 0, submeshes - 1);
                tris[sm].Add(a); tris[sm].Add(b); tris[sm].Add(c);
            }
            for (int s = 0; s < zs.Length - 1; s++)
                for (int j = 0; j < ring; j++)
                {
                    int a = s * ring + j, b = s * ring + (j + 1) % ring, c = (s + 1) * ring + j, d = (s + 1) * ring + (j + 1) % ring;
                    Vector3 centre = (centres[s] + centres[s + 1]) / 2f;
                    Tri(s, a, c, b, centre); Tri(s, b, c, d, centre);
                }
            if (cap)
                foreach (int s in new[] { 0, zs.Length - 1 })
                {
                    int ci = v.Count; v.Add(centres[s]);
                    for (int j = 0; j < ring; j++) Tri(s == 0 ? 0 : zs.Length - 2, ci, s * ring + j, s * ring + (j + 1) % ring, centres[s] + new Vector3(0, 0, s == 0 ? 0.5f : -0.5f));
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

        private static Mesh CarTubMesh()
        {
            if (s_tub != null) return s_tub;
            //            nose ................................................ tail
            float[] zs   = { 2.10f, 2.03f, 1.85f, 1.55f, 1.20f, 0.80f, 0.0f, -1.0f, -1.5f, -1.85f, -2.02f, -2.10f };
            float[] y0   = { 0.38f, 0.30f, 0.26f, 0.22f, 0.20f, 0.20f, 0.20f, 0.20f, 0.20f, 0.24f, 0.30f, 0.38f };
            float[] belt = { 0.60f, 0.68f, 0.76f, 0.84f, 0.90f, 0.93f, 0.94f, 0.94f, 0.94f, 0.90f, 0.82f, 0.64f };
            float[] hw   = { 0.56f, 0.76f, 0.85f, 0.89f, 0.90f, 0.90f, 0.90f, 0.90f, 0.90f, 0.88f, 0.80f, 0.58f };
            var halves = new List<Vector2>[zs.Length];
            for (int s = 0; s < zs.Length; s++)
            {
                float w = hw[s], b = y0[s], t = belt[s];
                halves[s] = new List<Vector2>
                {
                    new Vector2(0, b), new Vector2(w * 0.78f, b), new Vector2(w * 0.96f, b + 0.07f), new Vector2(w, b + 0.20f),
                    new Vector2(w, t - 0.12f), new Vector2(w * 0.97f, t - 0.03f), new Vector2(w * 0.86f, t), new Vector2(0, t + 0.015f),
                };
            }
            return s_tub = Loft("CarTub", zs, halves, true, 1, (seg, n) => 0);
        }

        private static Mesh CarGreenhouseMesh()
        {
            if (s_greenhouse != null) return s_greenhouse;
            //             rear window base ........................................ windscreen base
            float[] zs   = { -1.62f, -1.25f, -0.85f, -0.40f, -0.14f, -0.04f, 0.40f, 0.72f, 0.98f };
            float[] bz   = { 0.94f, 0.94f, 0.94f, 0.94f, 0.94f, 0.94f, 0.94f, 0.93f, 0.91f };
            float[] roof = { 0.97f, 1.27f, 1.43f, 1.46f, 1.46f, 1.46f, 1.43f, 1.24f, 0.94f };
            float[] hb   = { 0.74f, 0.80f, 0.82f, 0.82f, 0.82f, 0.82f, 0.82f, 0.82f, 0.80f };
            var halves = new List<Vector2>[zs.Length];
            for (int s = 0; s < zs.Length; s++)
            {
                float b = bz[s], r = roof[s], w = hb[s], span = Mathf.Max(0.02f, r - b);
                float wr = Mathf.Lerp(w, w * 0.74f, Mathf.Clamp01(span / 0.5f));   // the sides lean in towards the roof (tumblehome)
                halves[s] = new List<Vector2>
                {
                    new Vector2(0, b), new Vector2(w, b), new Vector2(Mathf.Lerp(w, wr, 0.55f), b + span * 0.55f), new Vector2(wr, r - span * 0.12f),
                    new Vector2(wr * 0.78f, r), new Vector2(0, r + 0.01f),
                };
            }
            // glass (slot 0) for windows, windscreen and rear window; paint (slot 1) for the roof and the B and C pillars.
            return s_greenhouse = Loft("CarGreenhouse", zs, halves, true, 2, (seg, n) =>
            {
                if (n.y > 0.72f) return 1;                                  // roof
                if (Mathf.Abs(n.x) > 0.5f && (seg == 0 || seg == 4)) return 1;   // C pillar and B pillar
                return 0;
            });
        }

        private static GameObject BuildCarModel(string name, Transform? parent, Material paint, CarParts m, bool withMirrors)
        {
            var root = new GameObject(name);
            if (parent != null) root.transform.SetParent(parent, false);
            var t = root.transform;
            var dark = m.MirrorHousing;
            AddMeshPart(t, "Body", CarTubMesh(), new[] { paint });
            AddMeshPart(t, "Cabin", CarGreenhouseMesh(), new[] { m.Glass, paint });
            // Front: grille, headlights, number plate.
            Prim(PrimitiveType.Cube, "Grille", t, new Vector3(0, 0.50f, 2.045f), new Vector3(0.74f, 0.13f, 0.03f), dark);
            Prim(PrimitiveType.Cube, "FrontLip", t, new Vector3(0, 0.33f, 2.03f), new Vector3(1.1f, 0.07f, 0.06f), dark);
            Prim(PrimitiveType.Cube, "HeadLightL", t, new Vector3(-0.62f, 0.64f, 1.95f), new Vector3(0.24f, 0.07f, 0.08f), m.HeadLight, new Vector3(0, -10, 0));
            Prim(PrimitiveType.Cube, "HeadLightR", t, new Vector3(0.62f, 0.64f, 1.95f), new Vector3(0.24f, 0.07f, 0.08f), m.HeadLight, new Vector3(0, 10, 0));
            Prim(PrimitiveType.Cube, "FrontPlate", t, new Vector3(0, 0.36f, 2.09f), new Vector3(0.5f, 0.11f, 0.02f), m.PlateWhite);
            // Rear: lights, bumper strip, plate.
            Prim(PrimitiveType.Cube, "TailLightL", t, new Vector3(-0.62f, 0.78f, -2.04f), new Vector3(0.34f, 0.14f, 0.08f), m.TailLight);
            Prim(PrimitiveType.Cube, "TailLightR", t, new Vector3(0.62f, 0.78f, -2.04f), new Vector3(0.34f, 0.14f, 0.08f), m.TailLight);
            Prim(PrimitiveType.Cube, "RearLip", t, new Vector3(0, 0.36f, -2.05f), new Vector3(1.2f, 0.08f, 0.06f), dark);
            Prim(PrimitiveType.Cube, "RearPlate", t, new Vector3(0, 0.55f, -2.1f), new Vector3(0.5f, 0.12f, 0.02f), m.PlateYellow);
            // Sides: door lines, handles, sills.
            foreach (float x in new[] { -0.905f, 0.905f })
            {
                foreach (float z in new[] { 0.62f, -0.12f, -0.95f })
                    Prim(PrimitiveType.Cube, "DoorLine", t, new Vector3(x, 0.62f, z), new Vector3(0.012f, 0.62f, 0.014f), dark);
                foreach (float z in new[] { 0.1f, -0.9f })
                    Prim(PrimitiveType.Cube, "Handle", t, new Vector3(x * 1.002f, 0.80f, z), new Vector3(0.02f, 0.03f, 0.16f), m.MirrorHousing);
                Prim(PrimitiveType.Cube, "Sill", t, new Vector3(x * 0.99f, 0.26f, 0.0f), new Vector3(0.04f, 0.1f, 2.5f), dark);
            }
            foreach (var (side, x) in new[] { ("L", -1f), ("R", 1f) })
            {
                Prim(PrimitiveType.Cube, $"Ind{side}Rear", t, new Vector3(x * 0.8f, 0.7f, -2.0f), new Vector3(0.14f, 0.1f, 0.05f), m.Indicator).SetActive(false);
                Prim(PrimitiveType.Cube, $"Ind{side}Front", t, new Vector3(x * 0.78f, 0.56f, 1.95f), new Vector3(0.14f, 0.09f, 0.06f), m.Indicator).SetActive(false);
                Prim(PrimitiveType.Cube, $"Ind{side}Side", t, new Vector3(x * 0.9f, 0.74f, 1.45f), new Vector3(0.03f, 0.07f, 0.2f), m.Indicator).SetActive(false);
                if (withMirrors)
                {
                    Prim(PrimitiveType.Cube, $"MirrorStalk{side}", t, new Vector3(x * 0.92f, 0.99f, 0.8f), new Vector3(0.1f, 0.05f, 0.08f), m.MirrorHousing);
                    Prim(PrimitiveType.Cube, $"Mirror{side}", t, new Vector3(x * 1.0f, 1.04f, 0.78f), new Vector3(0.1f, 0.14f, 0.2f), m.MirrorHousing);
                }
            }
            var hub = Mat("Hub", new Color(0.72f, 0.74f, 0.78f));
            foreach (var (x, z) in new[] { (-0.8f, 1.32f), (0.8f, 1.32f), (-0.8f, -1.32f), (0.8f, -1.32f) })
            {
                Prim(PrimitiveType.Cylinder, "WheelArch", t, new Vector3(x * 1.13f, 0.36f, z), new Vector3(0.74f, 0.01f, 0.74f), dark, new Vector3(0, 0, 90));
                Prim(PrimitiveType.Cylinder, "Wheel", t, new Vector3(x, 0.32f, z), new Vector3(0.64f, 0.12f, 0.64f), m.Tyre, new Vector3(0, 0, 90));
                Prim(PrimitiveType.Cylinder, "Hub", t, new Vector3(x * 1.145f, 0.32f, z), new Vector3(0.36f, 0.011f, 0.36f), hub, new Vector3(0, 0, 90));
            }
            return root;
        }

        /// <summary>Renders the car alone from several sides, for quick looks: Unity -batchmode -projectPath unity -executeMethod LToLocal.EditorTools.ProjectSetup.RenderCarLab -quit (needs graphics)</summary>
        public static void RenderCarLab()
        {
            s_tub = null; s_greenhouse = null;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var m = Palette.Create();
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.localScale = new Vector3(5, 1, 5);
            ground.GetComponent<MeshRenderer>().sharedMaterial = m.Road;
            var light = GameObject.Find("Directional Light"); light.transform.rotation = Quaternion.Euler(45, -35, 0);
            var car = BuildCar("Car", null, m.PlayerBlue, m.Parts, true).transform;
            var camGo = new GameObject("Cam"); var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.8f, 0.9f, 1f); cam.fieldOfView = 30f;
            Directory.CreateDirectory("Builds/Previews");
            var views = new (string name, Vector3 at)[]
            {
                ("front34", new Vector3(-4.6f, 1.8f, 6.2f)), ("side", new Vector3(-8f, 0.9f, 0f)), ("rear34", new Vector3(4.6f, 1.8f, -6.2f)), ("front", new Vector3(0, 1.0f, 8f)), ("rear", new Vector3(0, 1.1f, -8f)), ("top", new Vector3(0, 9f, 0.1f)),
            };
            for (int pass = 0; pass < 2; pass++)
                foreach (var (name, at) in views)
                {
                    cam.transform.position = at; cam.transform.rotation = Quaternion.LookRotation(new Vector3(0, 0.7f, 0) - at);
                    var rt = new RenderTexture(1200, 600, 24); cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                    var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
                    if (pass == 1) File.WriteAllBytes($"Builds/Previews/lab_{name}.png", tex.EncodeToPNG());
                    cam.targetTexture = null; RenderTexture.active = null;
                }
            Debug.Log("[LToLocal] Car lab written.");
        }
    }
}
