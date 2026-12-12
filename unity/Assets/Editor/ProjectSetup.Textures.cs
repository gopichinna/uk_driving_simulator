using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace LToLocal.EditorTools
{
    /// <summary>
    /// Realistic surfaces for the world: tarmac, paving, grass, kerb stone, brick and rendered walls with windows, and leaves.
    /// Textures are painted here by code (no outside images, so no licences) and saved as PNGs; every scene gets them when it is saved:
    /// each mesh with one of these materials is given UVs from world positions (so a texture always has the same size in metres).
    /// </summary>
    public static partial class ProjectSetup
    {
        private const string TextureDir = "Assets/Textures/World";
        private const int TextureVersion = 8;   // bump to repaint the PNGs

        private enum Surface { None, Ground, Building, Leaves, Bark }

        private sealed class SurfaceInfo
        {
            public string Texture; public float TileX, TileY; public Surface Kind; public float Smoothness; public Color Tint = Color.white;
        }

        private static readonly Dictionary<string, SurfaceInfo> s_surfaces = new Dictionary<string, SurfaceInfo>
        {
            ["Road"] = new SurfaceInfo { Texture = "asphalt", TileX = 5f, TileY = 5f, Kind = Surface.Ground, Smoothness = 0.12f },
            ["Pavement"] = new SurfaceInfo { Texture = "paving", TileX = 2.4f, TileY = 2.4f, Kind = Surface.Ground, Smoothness = 0.08f },
            ["Kerb"] = new SurfaceInfo { Texture = "concrete", TileX = 3f, TileY = 3f, Kind = Surface.Ground, Smoothness = 0.06f },
            ["Grass"] = new SurfaceInfo { Texture = "grass", TileX = 6f, TileY = 6f, Kind = Surface.Ground, Smoothness = 0.02f },
            ["Verge"] = new SurfaceInfo { Texture = "verge", TileX = 4f, TileY = 4f, Kind = Surface.Ground, Smoothness = 0.02f },
            ["BuildingBrick"] = new SurfaceInfo { Texture = "wall_brick", TileX = 3f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.05f },
            ["BuildingSand"] = new SurfaceInfo { Texture = "wall_sand", TileX = 3f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.05f },
            ["BuildingGrey"] = new SurfaceInfo { Texture = "wall_grey", TileX = 3f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.05f },
            ["BuildingCream"] = new SurfaceInfo { Texture = "wall_cream", TileX = 3f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.05f },
            ["Leaves"] = new SurfaceInfo { Texture = "leaves", TileX = 1.6f, TileY = 1.6f, Kind = Surface.Leaves, Smoothness = 0.04f },
            ["LeavesAtlas"] = new SurfaceInfo { Texture = "leaves_atlas", TileX = 1f, TileY = 1f, Kind = Surface.Leaves, Smoothness = 0.04f },
            ["Hedge"] = new SurfaceInfo { Texture = "leaves_dark", TileX = 1.0f, TileY = 1.0f, Kind = Surface.Leaves, Smoothness = 0.03f },
            ["RoadPatch"] = new SurfaceInfo { Texture = "asphalt", TileX = 5f, TileY = 5f, Kind = Surface.Ground, Smoothness = 0.1f, Tint = new Color(0.62f, 0.62f, 0.64f) },
            ["Manhole"] = new SurfaceInfo { Texture = "", Kind = Surface.None, Smoothness = 0.3f },
            ["Shop0"] = new SurfaceInfo { Texture = "shop_0", TileX = 6f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.2f },
            ["Shop1"] = new SurfaceInfo { Texture = "shop_1", TileX = 6f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.2f },
            ["Shop2"] = new SurfaceInfo { Texture = "shop_2", TileX = 6f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.2f },
            ["Shop3"] = new SurfaceInfo { Texture = "shop_3", TileX = 6f, TileY = 3.3f, Kind = Surface.Building, Smoothness = 0.2f },
            ["LeavesLight"] = new SurfaceInfo { Texture = "leaves_light", TileX = 1.6f, TileY = 1.6f, Kind = Surface.Leaves, Smoothness = 0.04f },
            ["LeavesDark"] = new SurfaceInfo { Texture = "leaves_dark", TileX = 1.6f, TileY = 1.6f, Kind = Surface.Leaves, Smoothness = 0.04f },
            ["Trunk"] = new SurfaceInfo { Texture = "bark", TileX = 0.5f, TileY = 1.2f, Kind = Surface.Bark, Smoothness = 0.02f },
        };

        private static readonly Dictionary<string, Texture2D> s_texCache = new Dictionary<string, Texture2D>();

        // ---------------- applying to a scene ----------------

        /// <summary>Gives every textured material its picture and every mesh using one its UVs. Called as each scene is saved.</summary>
        private static void ApplyWorldTextures(UnityEngine.SceneManagement.Scene scene)
        {
            var done = new HashSet<Mesh>();
            foreach (var root in scene.GetRootGameObjects())
                foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var mat = mr.sharedMaterial;
                    if (mat == null || !s_surfaces.TryGetValue(mat.name, out var info)) continue;
                    var mf = mr.GetComponent<MeshFilter>();
                    if (mf == null || mf.sharedMesh == null) continue;
                    if (info.Kind == Surface.None) continue;
                    var tex = LoadWorldTexture(info.Texture);
                    if (tex != null)
                    {
                        mat.SetTexture("_BaseMap", tex);
                        mat.SetColor("_BaseColor", info.Tint);
                        mat.SetFloat("_Smoothness", info.Smoothness);
                        EditorUtility.SetDirty(mat);
                    }
                    var mesh = mf.sharedMesh;
                    if (mat.name == "LeavesAtlas") continue;   // those meshes carry their own UVs
                    bool ours = AssetDatabase.GetAssetPath(mesh).StartsWith("Assets/") && !AssetDatabase.GetAssetPath(mesh).StartsWith("Library");
                    if (!ours) { mesh = Object.Instantiate(mesh); mesh.name = mf.sharedMesh.name + "_uv"; mf.sharedMesh = mesh; }   // the built-in cube and plane are shared: copy before changing
                    else if (!done.Add(mesh)) continue;
                    SetWorldUvs(mesh, mr.transform.localToWorldMatrix, info);
                    if (ours) EditorUtility.SetDirty(mesh);
                }
        }

        private static void SetWorldUvs(Mesh mesh, Matrix4x4 toWorld, SurfaceInfo info)
        {
            var verts = mesh.vertices; var normals = mesh.normals;
            if (normals == null || normals.Length != verts.Length) { mesh.RecalculateNormals(); normals = mesh.normals; }
            var uv = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 p = toWorld.MultiplyPoint3x4(verts[i]);
                Vector3 n = toWorld.MultiplyVector(normals[i]).normalized;
                switch (info.Kind)
                {
                    case Surface.Ground:
                        uv[i] = new Vector2(p.x / info.TileX, p.z / info.TileY);
                        break;
                    case Surface.Building:
                        if (Mathf.Abs(n.y) > 0.5f) uv[i] = new Vector2(0.03f, 0.03f);   // roofs: the plain wall colour, no windows
                        else uv[i] = new Vector2((-p.x * n.z + p.z * n.x) / info.TileX, p.y / info.TileY);
                        break;
                    case Surface.Leaves:
                        uv[i] = new Vector2((p.x + p.z * 0.7f) / info.TileX, (p.y + p.z * 0.3f) / info.TileY);
                        break;
                    default:   // bark: streaks run up the trunk
                        uv[i] = new Vector2((p.x + p.z) / info.TileX, p.y / info.TileY);
                        break;
                }
            }
            mesh.uv = uv;
        }

        private static Texture2D LoadWorldTexture(string name)
        {
            if (s_texCache.TryGetValue(name, out var cached) && cached != null) return cached;
            string path = $"{TextureDir}/{name}.png";
            string stamp = $"{TextureDir}/.version";
            bool current = File.Exists(stamp) && File.ReadAllText(stamp).Trim() == TextureVersion.ToString();
            if (!File.Exists(path) || !current) PaintWorldTextures();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null) s_texCache[name] = tex;
            return tex;
        }

        /// <summary>Repaints every world texture now (run after changing a painting function, without rebuilding the scenes).</summary>
        public static void RepaintWorldTextures() { s_painted = false; PaintWorldTextures(); AssetDatabase.SaveAssets(); }

        private static bool s_painted;

        private static void PaintWorldTextures()
        {
            if (s_painted) return;
            s_painted = true;
            Directory.CreateDirectory(TextureDir);
            var all = new Dictionary<string, Color[]>();
            const int N = 512;
            all["asphalt"] = Paint(N, PaintAsphalt);
            all["paving"] = Paint(N, PaintPaving);
            all["concrete"] = Paint(N, PaintConcrete);
            all["grass"] = Paint(N, (u, v) => PaintGrass(u, v, 0f));
            all["verge"] = Paint(N, (u, v) => PaintGrass(u, v, 1f));
            all["wall_brick"] = Paint(N, (u, v) => PaintWall(u, v, 0));
            all["wall_sand"] = Paint(N, (u, v) => PaintWall(u, v, 1));
            all["wall_grey"] = Paint(N, (u, v) => PaintWall(u, v, 2));
            all["wall_cream"] = Paint(N, (u, v) => PaintWall(u, v, 3));
            all["leaves"] = Paint(256, (u, v) => PaintLeaves(u, v, 0));
            all["leaves_light"] = Paint(256, (u, v) => PaintLeaves(u, v, 1));
            all["leaves_dark"] = Paint(256, (u, v) => PaintLeaves(u, v, 2));
            all["leaves_atlas"] = Paint(256, (u, v) => { int band = Mathf.Min(2, Mathf.FloorToInt(u * 3f)); float lu = Mathf.Repeat(u * 3f, 1f); return PaintLeaves(lu, v, band == 0 ? 2 : band == 1 ? 0 : 1); });
            all["bark"] = Paint(128, PaintBark);
            all["sky"] = Paint(512, PaintSky);
            for (int style = 0; style < 4; style++) { int st = style; all[$"shop_{st}"] = Paint(N, (u, v) => PaintShop(u, v, st)); }
            foreach (var kv in all)
            {
                int size = Mathf.RoundToInt(Mathf.Sqrt(kv.Value.Length));
                var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
                t.SetPixels(kv.Value); t.Apply();
                File.WriteAllBytes($"{TextureDir}/{kv.Key}.png", t.EncodeToPNG());
                Object.DestroyImmediate(t);
            }
            File.WriteAllText($"{TextureDir}/.version", TextureVersion.ToString());
            AssetDatabase.Refresh();
            foreach (var key in all.Keys)
            {
                var imp = AssetImporter.GetAtPath($"{TextureDir}/{key}.png") as TextureImporter;
                if (imp == null) continue;
                imp.textureType = TextureImporterType.Default; imp.sRGBTexture = true; imp.mipmapEnabled = true; imp.wrapMode = TextureWrapMode.Repeat;
                imp.filterMode = FilterMode.Trilinear; imp.anisoLevel = 8; imp.maxTextureSize = 512;
                imp.textureCompression = TextureImporterCompression.Compressed;
                imp.SaveAndReimport();
            }
            s_texCache.Clear();
        }

        // ---------------- painting ----------------

        private static Color[] Paint(int size, System.Func<float, float, Color> f)
        {
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++) px[y * size + x] = f((x + 0.5f) / size, (y + 0.5f) / size);
            return px;
        }

        /// <summary>0 below <paramref name="a"/>, 1 above <paramref name="b"/>, smooth in between (Mathf.SmoothStep works differently).</summary>
        private static float EdgeStep(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        private static float H2(int x, int y, int seed) { unchecked { int h = x * 374761393 + y * 668265263 + seed * 1442695041; h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 65535f; } }

        /// <summary>Smooth value noise that repeats every <paramref name="period"/> cells, so the picture tiles with no seam.</summary>
        private static float TNoise(float u, float v, int period, int seed)
        {
            float x = u * period, y = v * period; int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y); float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
            int xa = ((x0 % period) + period) % period, xb = (xa + 1) % period, ya = ((y0 % period) + period) % period, yb = (ya + 1) % period;
            float a = H2(xa, ya, seed), b = H2(xb, ya, seed), c = H2(xa, yb, seed), d = H2(xb, yb, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        private static float Fbm(float u, float v, int basePeriod, int octaves, int seed)
        {
            float sum = 0, amp = 0.5f, norm = 0; int p = basePeriod;
            for (int o = 0; o < octaves; o++) { sum += TNoise(u, v, p, seed + o * 17) * amp; norm += amp; amp *= 0.5f; p *= 2; }
            return sum / norm;
        }

        private static Color PaintAsphalt(float u, float v)
        {
            float broad = Fbm(u, v, 4, 3, 11), mid = Fbm(u, v, 32, 3, 21);
            float g = 0.30f + (broad - 0.5f) * 0.08f + (mid - 0.5f) * 0.08f;
            int px = Mathf.FloorToInt(u * 512), py = Mathf.FloorToInt(v * 512);
            float grain = (H2(px, py, 5) - 0.5f) * 0.10f;
            float speck = H2(px / 2, py / 2, 9);
            if (speck > 0.985f) g += 0.20f;            // pale stones in the surface
            else if (speck < 0.03f) g -= 0.07f;        // dark tar
            g += grain;
            return new Color(g * 1.0f, g * 1.02f, g * 1.06f, 1f);
        }

        private static Color PaintConcrete(float u, float v)
        {
            int px = Mathf.FloorToInt(u * 512), py = Mathf.FloorToInt(v * 512);
            float g = 0.74f + (Fbm(u, v, 6, 4, 31) - 0.5f) * 0.12f + (H2(px, py, 3) - 0.5f) * 0.06f;
            return new Color(g, g, g * 0.98f, 1f);
        }

        private static Color PaintPaving(float u, float v)
        {
            const int slabs = 4;
            float su = u * slabs, sv = v * slabs; int ix = Mathf.FloorToInt(su), iy = Mathf.FloorToInt(sv);
            float fu = su - ix, fv = sv - iy;
            float tone = 0.68f + (H2(ix, iy, 41) - 0.5f) * 0.10f + (Fbm(u, v, 8, 3, 51) - 0.5f) * 0.06f;
            int px = Mathf.FloorToInt(u * 512), py = Mathf.FloorToInt(v * 512);
            tone += (H2(px, py, 7) - 0.5f) * 0.05f;
            float joint = Mathf.Min(Mathf.Min(fu, 1 - fu), Mathf.Min(fv, 1 - fv)) * 512f / slabs;   // pixels from the nearest slab edge
            if (joint < 2.4f) tone *= Mathf.Lerp(0.50f, 1f, joint / 2.4f);
            else if (joint < 4.5f) tone *= 1.03f;       // a light bevel
            return new Color(tone, tone, tone * 0.97f, 1f);
        }

        private static Color PaintGrass(float u, float v, float verge)
        {
            float patches = Fbm(u, v, 3, 4, 61), fine = Fbm(u, v, 48, 2, 71);
            Color dark = verge > 0.5f ? new Color(0.27f, 0.38f, 0.15f) : new Color(0.24f, 0.42f, 0.15f);
            Color mid = verge > 0.5f ? new Color(0.36f, 0.48f, 0.20f) : new Color(0.33f, 0.52f, 0.20f);
            Color light = verge > 0.5f ? new Color(0.50f, 0.58f, 0.26f) : new Color(0.46f, 0.62f, 0.27f);
            Color c = patches < 0.5f ? Color.Lerp(dark, mid, patches * 2f) : Color.Lerp(mid, light, (patches - 0.5f) * 2f);
            int px = Mathf.FloorToInt(u * 512), py = Mathf.FloorToInt(v * 512);
            float blade = H2(px, py, 13);
            c *= 0.88f + (fine - 0.5f) * 0.3f + (blade - 0.5f) * 0.22f;
            if (blade > 0.97f) c = Color.Lerp(c, new Color(0.62f, 0.72f, 0.32f), 0.5f);    // a few bright blades
            return new Color(c.r, c.g, c.b, 1f);
        }

        private static Color PaintLeaves(float u, float v, int tone)
        {
            Color a = tone == 1 ? new Color(0.30f, 0.52f, 0.17f) : tone == 2 ? new Color(0.12f, 0.27f, 0.10f) : new Color(0.20f, 0.40f, 0.14f);
            Color b = tone == 1 ? new Color(0.50f, 0.68f, 0.24f) : tone == 2 ? new Color(0.20f, 0.38f, 0.15f) : new Color(0.34f, 0.55f, 0.20f);
            float blob = Fbm(u, v, 10, 3, 81), leaf = TNoise(u, v, 28, 91);
            Color c = Color.Lerp(a, b, Mathf.Clamp01(blob * 1.3f - 0.1f));
            float shade = 0.7f + leaf * 0.5f;
            int px = Mathf.FloorToInt(u * 256), py = Mathf.FloorToInt(v * 256);
            shade += (H2(px, py, 2) - 0.5f) * 0.16f;
            return new Color(c.r * shade, c.g * shade, c.b * shade, 1f);
        }

        /// <summary>The sky picture: blue at the top fading to a pale haze at the horizon, with soft clouds. v runs from the bottom (below the horizon) to the top.</summary>
        private static Color PaintSky(float u, float v)
        {
            float el = Mathf.Clamp01((v - 0.5f) * 2f);                      // 0 at the horizon, 1 straight up
            Color horizon = new Color(0.80f, 0.89f, 0.98f), zenith = new Color(0.27f, 0.52f, 0.88f);
            Color c = Color.Lerp(horizon, zenith, Mathf.Pow(el, 0.55f));
            if (v <= 0.5f) return horizon;                                      // below the horizon: the haze colour (the ground hides it)
            float n = Fbm(u, v * 2.2f, 5, 5, 131);
            n = (n - 0.5f) * 2.6f + 0.5f;                                   // value noise sits near the middle: stretch it so there is real cloud and real gap
            float cloud = EdgeStep(0.46f, 0.72f, n) * EdgeStep(0.01f, 0.12f, el) * (1f - 0.5f * EdgeStep(0.65f, 1f, el));
            float shade = Mathf.Lerp(0.82f, 1f, EdgeStep(0.45f, 0.85f, n));   // flatter, greyer undersides
            Color cl = new Color(shade, shade, Mathf.Min(1f, shade + 0.03f));
            return Color.Lerp(c, cl, cloud * 0.92f);
        }

        /// <summary>A shop ground floor, 6 m wide and 3.3 m tall: a shop window bay on the left, a door bay on the right, a coloured fascia (sign band) across the top. Style picks the fascia colour.</summary>
        private static Color PaintShop(float u, float v, int style)
        {
            int px = Mathf.FloorToInt(u * 512), py = Mathf.FloorToInt(v * 512);
            Color[] fascia = { new Color(0.62f, 0.12f, 0.14f), new Color(0.12f, 0.22f, 0.45f), new Color(0.13f, 0.38f, 0.24f), new Color(0.10f, 0.10f, 0.12f) };
            float g = 0.55f + (Fbm(u, v, 10, 3, 151) - 0.5f) * 0.1f + (H2(px, py, 14) - 0.5f) * 0.04f;
            Color wall = new Color(g, g * 0.97f, g * 0.92f);                    // stone pillars and stall riser
            float y = v * 3.3f, x = u * 6f;                                      // metres
            // fascia band
            if (y > 2.55f && y < 3.15f)
            {
                Color fc = fascia[style];
                bool text = y > 2.75f && y < 2.95f && x > 0.5f && x < 5.5f && Mathf.Repeat(x * 6.5f, 1f) < 0.62f && H2(Mathf.FloorToInt(x * 6.5f), 3, style + 20) > 0.25f;
                wall = text ? new Color(0.95f, 0.92f, 0.8f) : fc * (0.92f + (H2(px, py, 6) - 0.5f) * 0.06f);
            }
            else if (y >= 3.15f) wall = new Color(g * 0.9f, g * 0.88f, g * 0.84f);
            // left bay: display window 0.3..2.7 m wide, 0.55..2.4 m high
            bool win = x > 0.35f && x < 2.65f && y > 0.55f && y < 2.4f;
            bool door = x > 3.35f && x < 4.5f && y < 2.4f;
            bool sideWin = x > 4.65f && x < 5.7f && y > 0.55f && y < 2.4f;
            if (win || sideWin || door)
            {
                bool frame = win ? (x < 0.45f || x > 2.55f || y < 0.65f || y > 2.3f || Mathf.Abs(x - 1.5f) < 0.04f) : sideWin ? (x < 4.75f || x > 5.6f || y < 0.65f || y > 2.3f) : (x < 3.45f || x > 4.4f || y > 2.3f || Mathf.Abs(x - 3.92f) < 0.03f);
                if (frame) wall = new Color(0.11f, 0.11f, 0.12f);
                else
                {
                    float t = Mathf.Clamp01(y / 2.4f);
                    Color glass = Color.Lerp(new Color(0.55f, 0.46f, 0.32f), new Color(0.10f, 0.12f, 0.16f), t * 0.9f);   // a lit shop inside, a dark reflection higher up
                    int block = Mathf.FloorToInt(x * 2.2f);
                    if (win && y < 1.3f && y > 0.7f && H2(block, 1, style + 30) > 0.45f) glass = Color.Lerp(glass, fascia[(block + style) % 4] * 1.4f, 0.7f);   // goods on display
                    wall = glass;
                }
            }
            if (y < 0.05f) wall *= 0.6f;
            return new Color(Mathf.Clamp01(wall.r), Mathf.Clamp01(wall.g), Mathf.Clamp01(wall.b), 1f);
        }

        private static Color PaintBark(float u, float v)
        {
            float streak = TNoise(u, v * 0.25f + 0.0f, 12, 101);
            float g = 0.30f + streak * 0.22f + (H2(Mathf.FloorToInt(u * 128), Mathf.FloorToInt(v * 128), 4) - 0.5f) * 0.08f;
            return new Color(g * 1.0f, g * 0.78f, g * 0.58f, 1f);
        }

        /// <summary>One bay of a wall (about 3 m wide and 3.3 m tall: a floor): brick or render with a window, sill and lintel. Style: 0 brick, 1 sand render, 2 grey concrete, 3 cream render.</summary>
        private static Color PaintWall(float u, float v, int style)
        {
            int px = Mathf.FloorToInt(u * 512), py = Mathf.FloorToInt(v * 512);
            // The wall surface (v runs up the wall).
            Color wall;
            if (style == 0)
            {
                float rowH = 0.075f / 3.3f; int row = Mathf.FloorToInt(v / rowH);
                float brickW = 0.215f / 3f, off = (row % 2) * brickW * 0.5f;
                float bu = (u + off) / brickW; int col = Mathf.FloorToInt(bu);
                float fu = bu - col, fv = v / rowH - row;
                float tone = 0.80f + (H2(col, row, 3) - 0.5f) * 0.32f;
                Color brick = new Color(0.58f, 0.27f, 0.20f) * tone;
                wall = brick * (0.95f + (H2(px, py, 8) - 0.5f) * 0.12f);
                if (fu < 0.045f || fv < 0.10f) wall = new Color(0.62f, 0.58f, 0.52f) * (0.9f + (H2(px, py, 6) - 0.5f) * 0.1f);   // mortar
            }
            else
            {
                Color baseCol = style == 1 ? new Color(0.80f, 0.72f, 0.58f) : style == 2 ? new Color(0.66f, 0.68f, 0.70f) : new Color(0.88f, 0.85f, 0.76f);
                float n = (Fbm(u, v, 12, 3, 111) - 0.5f) * 0.12f + (H2(px, py, 12) - 0.5f) * 0.05f;
                wall = baseCol * (1f + n);
                if (style == 2) { float panel = Mathf.Abs(u * 3f - Mathf.Round(u * 3f)); if (panel < 0.01f) wall *= 0.82f; }   // concrete panel joints
            }
            // The window: centred, 1.15 m wide and 1.6 m tall.
            float cx = 0.5f, cy = 0.52f, hw = 0.19f, hh = 0.245f;
            float dx = Mathf.Abs(u - cx), dy = Mathf.Abs(v - cy);
            float sillY = cy - hh - 0.018f;
            // lintel (above) and sill (below), in pale stone
            if (dx < hw + 0.03f && v > cy + hh && v < cy + hh + 0.035f) wall = Color.Lerp(wall, new Color(0.75f, 0.73f, 0.68f), 0.85f);
            if (dx < hw + 0.04f && v < cy - hh && v > sillY - 0.012f) wall = Color.Lerp(wall, new Color(0.80f, 0.78f, 0.73f), 0.9f);
            if (dx < hw + 0.012f && dy < hh + 0.014f)
            {
                // frame
                float fx = (hw - dx), fy = (hh - dy);
                bool frame = fx < 0.03f || fy < 0.03f || Mathf.Abs(u - cx) < 0.010f || Mathf.Abs(v - cy - 0.04f) < 0.010f;
                if (dx > hw || dy > hh) wall *= 0.55f;                                     // a shadow line round the opening
                else if (frame) wall = new Color(0.93f, 0.93f, 0.91f);
                else
                {
                    // glass: a sky reflection fading to a dark room
                    float t = Mathf.Clamp01((v - (cy - hh)) / (2 * hh));
                    Color glass = Color.Lerp(new Color(0.08f, 0.10f, 0.14f), new Color(0.42f, 0.55f, 0.70f), Mathf.Pow(t, 1.6f));
                    float diag = Mathf.Repeat((u + v) * 5f, 1f); if (diag < 0.12f) glass *= 1.25f;   // a streak of reflected light
                    wall = glass;
                }
            }
            // a thin string course at the bottom of each floor
            if (v < 0.018f) wall = Color.Lerp(wall, new Color(0.72f, 0.70f, 0.65f), 0.7f);
            return new Color(Mathf.Clamp01(wall.r), Mathf.Clamp01(wall.g), Mathf.Clamp01(wall.b), 1f);
        }
    }
}
