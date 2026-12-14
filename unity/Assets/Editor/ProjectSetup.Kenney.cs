#nullable enable
using System.Collections.Generic;
using System.IO;
using LToLocal.Game;
using UnityEditor;
using UnityEngine;

namespace LToLocal.EditorTools
{
    /// <summary>Cars from the free Kenney Car Kit (CC0, see Assets/Models/Kenney/License-Kenney-CarKit-CC0.txt). The kit paints every car from one palette picture;
    /// the body-paint columns of that picture are swapped for a chosen colour, giving one material per colour.</summary>
    public static partial class ProjectSetup
    {
        private const string KenneyDir = "Assets/Models/Kenney";
        private const float KenneyScale = 1.65f;
        private static readonly Dictionary<string, string> KenneyModel = new Dictionary<string, string>
        {
            { "crossover", "sedan-sports" }, { "hatchback", "hatchback-sports" }, { "saloon", "sedan" }, { "estate", "van" }, { "suv", "suv" }, { "suvluxury", "suv-luxury" },
        };
        public static float KenneyYaw = 0f;   // set from the car lab if the models face the wrong way

        /// <summary>The palette picture with the body-paint columns (x column 3, 4, 6 and 7, rows 2 and 3 of an 8 x 8 grid) filled with this colour.</summary>
        private static Material KenneyPaint(Color c)
        {
            string hex = ColorUtility.ToHtmlStringRGB(c);
            string texPath = $"{KenneyDir}/Paint/paint_{hex}.png";
            Directory.CreateDirectory($"{KenneyDir}/Paint");
            if (!File.Exists(texPath))
            {
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.LoadImage(File.ReadAllBytes($"{KenneyDir}/colormap.png"));
                int H = tex.height, cell = tex.width / 8;   // the palette is an 8 x 8 grid of cells
                if (tex.width != tex.height || cell < 8) throw new System.InvalidOperationException($"Kenney colormap.png is {tex.width}x{tex.height}; expected a square 8 x 8 palette");
                var px = tex.GetPixels32();
                foreach (int cx in new[] { 3, 4, 6, 7 })
                    for (int y = cell * 2; y < cell * 4; y++)
                        for (int x = cx * cell; x < cx * cell + cell; x++)
                        {
                            float t = (y - cell * 2) / (float)(cell * 2);                  // 0 at the top of the block
                            float k = x < cx * cell + cell / 2 ? 1f : 1f - 0.22f * t;   // left half flat, right half a soft gradient, as in the original
                            px[(H - 1 - y) * tex.width + x] = (Color32)new Color(c.r * k, c.g * k, c.b * k, 1f);
                        }
                tex.SetPixels32(px); tex.Apply();
                Object.DestroyImmediate(tex);
                File.WriteAllBytes(texPath, tex.EncodeToPNG());
                AssetDatabase.ImportAsset(texPath);
                var imp = (TextureImporter)AssetImporter.GetAtPath(texPath);
                imp.mipmapEnabled = false; imp.wrapMode = TextureWrapMode.Clamp; imp.filterMode = FilterMode.Point; imp.SaveAndReimport();
            }
            string matPath = $"{MaterialsDir}/KenneyCar_{hex}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit")); AssetDatabase.CreateAsset(mat, matPath); }
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Smoothness", 0.35f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject BuildKenneyCar(string name, Transform? parent, Material paint, CarParts m, bool withMirrors, bool player)
        {
            string modelName = KenneyModel.TryGetValue(s_carStyle, out var mn) ? mn : "sedan-sports";
            var src = AssetDatabase.LoadAssetAtPath<GameObject>($"{KenneyDir}/{modelName}.fbx");
            var root = new GameObject(name);
            if (parent != null) root.transform.SetParent(parent, false);
            var body = Object.Instantiate(src);
            body.name = "KBody";
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = Vector3.one * KenneyScale;
            body.transform.localRotation = Quaternion.Euler(0, KenneyYaw, 0);
            var mat = KenneyPaint(paint.GetColor("_BaseColor"));
            Bounds b = default; bool first = true;
            foreach (var r in body.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterial = mat;
                r.name = "KBody" + r.name;
                var mf = r.GetComponent<MeshFilter>();
                if (mf != null) { var mb = mf.sharedMesh.bounds; var wb = new Bounds(r.transform.parent == body.transform ? r.transform.localPosition + Vector3.Scale(mb.center, r.transform.localScale) : mb.center, Vector3.Scale(mb.size, r.transform.localScale)); if (first) { b = wb; first = false; } else b.Encapsulate(wb); }
            }
            float hw = 0.72f * KenneyScale * 1.0f, zf = 1.30f * KenneyScale, zr = -1.30f * KenneyScale;
            // UK plates and indicators on the right ends of the car (front = +Z).
            Prim(PrimitiveType.Cube, "FrontPlate", root.transform, new Vector3(0, 0.40f, zf + 0.005f), new Vector3(0.52f, 0.11f, 0.02f), m.PlateWhite);
            Prim(PrimitiveType.Cube, "RearPlate", root.transform, new Vector3(0, 0.62f, zr - 0.005f), new Vector3(0.52f, 0.12f, 0.02f), m.PlateYellow);
            foreach (var (side, x) in new[] { ("L", -1f), ("R", 1f) })
            {
                Prim(PrimitiveType.Cube, $"Ind{side}Rear", root.transform, new Vector3(x * hw * 0.8f, 0.75f, zr - 0.01f), new Vector3(0.16f, 0.1f, 0.05f), m.Indicator).SetActive(false);
                Prim(PrimitiveType.Cube, $"Ind{side}Front", root.transform, new Vector3(x * hw * 0.8f, 0.62f, zf + 0.01f), new Vector3(0.16f, 0.09f, 0.05f), m.Indicator).SetActive(false);
            }
            if (player)
            {
                var set = root.AddComponent<CarPaintSet>();
                var list = new List<Material>();
                foreach (var c in CarPaint.Colours) list.Add(KenneyPaint(c));
                set.Variants = list.ToArray();
            }
            return root;
        }
    }
}
