using System.Collections.Generic;
using LToLocal.Rules;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The lights at pelican, puffin and toucan crossings, drawn at runtime at each stop line: a pole on the kerb side with a head of three lenses
    /// (red, amber, green) facing the traffic. They show the same cycle the rule judges (<see cref="LightCrossingSet"/>), read from the drive clock.
    /// </summary>
    public static class CrossingLights
    {
        private sealed class Head
        {
            public int Index;
            public Renderer Red, Amber, Green;
        }

        private static readonly List<Head> s_heads = new List<Head>();
        private static LightCrossingSet s_set;
        private static Material s_off, s_red, s_amber, s_green;
        private static CrossingPhase[] s_last = new CrossingPhase[0];

        /// <summary>Forgets the lights (they belong to a scene that has been unloaded).</summary>
        public static void Clear()
        {
            s_heads.Clear();
            s_set = null;
        }

        public static void Build(LightCrossingSet set, double roadHalfWidthM = 5.0)
        {
            s_heads.Clear();
            s_set = set;
            if (set == null || set.Count == 0) return;
            // No GameObject.CreatePrimitive: it adds physics colliders, and the phone build leaves those out ("Can't add component CapsuleCollider").
            // The lights are plain boxes drawn with a copy of a material the scene already uses.
            Material source = null;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.sharedMaterial != null) { source = r.sharedMaterial; break; }
            if (source == null) { s_set = null; return; }
            Material Copy(Color c) { var m = new Material(source); m.color = c; return m; }
            s_off = Copy(new Color(0.08f, 0.08f, 0.09f));
            s_red = Copy(new Color(1f, 0.15f, 0.12f));
            s_amber = Copy(new Color(1f, 0.7f, 0.1f));
            s_green = Copy(new Color(0.0f, 0.9f, 0.6f));   // blue-green, so it is not mistaken for amber (colour-blind check, docs/specs/colour-accessibility.md)

            var root = new GameObject("CrossingLights").transform;
            for (int i = 0; i < set.Count; i++)
            {
                var forward = Vec2.FromHeading(set.Headings[i]);
                var kerb = set.Points[i] + forward.LeftNormal * roadHalfWidthM;   // the nearside kerb, a little before the line
                var pos = new Vector3((float)kerb.X, 0, (float)kerb.Z);
                var rot = Quaternion.Euler(0, (float)(set.Headings[i] * Mathf.Rad2Deg) + 180f, 0); // lenses face back towards the oncoming traffic
                Part(root, pos + Vector3.up * 1.4f, new Vector3(0.1f, 2.8f, 0.1f), Quaternion.identity, s_off);
                var head = new Head { Index = i };
                var box = Part(root, pos + Vector3.up * 2.9f, new Vector3(0.4f, 1.0f, 0.3f), rot, s_off);
                Renderer Lens(float dy) => Part(root, pos + Vector3.up * (2.9f + dy) + rot * Vector3.forward * 0.16f, new Vector3(0.26f, 0.26f, 0.05f), rot, s_off).GetComponent<Renderer>();
                head.Red = Lens(0.32f); head.Amber = Lens(0f); head.Green = Lens(-0.32f);
                s_heads.Add(head);
            }
            s_last = new CrossingPhase[set.Count];
            for (int i = 0; i < s_last.Length; i++) s_last[i] = (CrossingPhase)(-1);
        }

        private static Mesh s_cube;

        private static Mesh CubeMesh()
        {
            if (s_cube != null) return s_cube;
            var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>();
            void Face(Vector3 normal, Vector3 up)
            {
                Vector3 right = Vector3.Cross(up, normal);
                int i = v.Count;
                v.Add((normal - right - up) * 0.5f); v.Add((normal + right - up) * 0.5f); v.Add((normal + right + up) * 0.5f); v.Add((normal - right + up) * 0.5f);
                for (int k = 0; k < 4; k++) n.Add(normal);
                t.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
            }
            Face(Vector3.forward, Vector3.up); Face(Vector3.back, Vector3.up); Face(Vector3.right, Vector3.up);
            Face(Vector3.left, Vector3.up); Face(Vector3.up, Vector3.forward); Face(Vector3.down, Vector3.forward);
            s_cube = new Mesh { name = "CrossingLightCube" };
            s_cube.SetVertices(v); s_cube.SetNormals(n); s_cube.SetTriangles(t, 0);
            return s_cube;
        }

        private static GameObject Part(Transform parent, Vector3 pos, Vector3 scale, Quaternion rot, Material m)
        {
            var go = new GameObject("Part");
            go.AddComponent<MeshFilter>().sharedMesh = CubeMesh();
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            go.transform.localScale = scale;
            return go;
        }

        /// <summary>Sets every head to the phase of the cycle at this drive time.</summary>
        public static void Tick(double timeS)
        {
            if (s_set == null) return;
            // The lights live in the scene that built them. After a change of course they are destroyed, but these statics survive: drop them
            // instead of touching them (that threw an exception every frame, which was the stutter on the roundabout course).
            if (s_heads.Count > 0 && (s_heads[0].Red == null || s_heads[0].Amber == null || s_heads[0].Green == null)) { Clear(); return; }
            foreach (var h in s_heads)
            {
                var ph = s_set.Phase(h.Index, timeS);
                bool flash = ph == CrossingPhase.FlashingAmber && ((int)(timeS * 2) % 2 == 0);
                var shown = ph == CrossingPhase.FlashingAmber && !flash ? (CrossingPhase)(-2) : ph;
                if (s_last[h.Index] == shown) continue;
                s_last[h.Index] = shown;
                h.Red.sharedMaterial = ph == CrossingPhase.Red ? s_red : s_off;
                h.Amber.sharedMaterial = ph == CrossingPhase.Amber || (ph == CrossingPhase.FlashingAmber && flash) ? s_amber : s_off;
                h.Green.sharedMaterial = ph == CrossingPhase.Green ? s_green : s_off;
            }
        }
    }
}
