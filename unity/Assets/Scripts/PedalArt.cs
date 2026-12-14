using System.Collections.Generic;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The brake and gas pedals: a brushed-metal plate with black grip slots, a dark label plate and a glowing coloured rim.</summary>
    public static class PedalArt
    {
        private static readonly Dictionary<(int, bool), Texture2D> s_cache = new Dictionary<(int, bool), Texture2D>();

        private static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        private static float RoundBoxDist(float x, float y, float cx, float cy, float hx, float hy, float r)
        {
            float qx = Mathf.Abs(x - cx) - (hx - r), qy = Mathf.Abs(y - cy) - (hy - r);
            return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        public static Texture2D Get(Color glow, bool pressed)
        {
            var key = (glow.GetHashCode(), pressed);
            if (s_cache.TryGetValue(key, out var t) && t != null) return t;
            return s_cache[key] = Make(glow, pressed);
        }

        private static Texture2D Make(Color glow, bool pressed)
        {
            const int W = 144, H = 270;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;                       // y runs bottom to top in a texture; flip so 0 is the top
                    float ty = H - fy;                                          // distance from the top
                    float d = RoundBoxDist(fx, ty, W / 2f, H / 2f, W / 2f - 1f, H / 2f - 1f, 26f);
                    float cover = Smooth(0.7f, -0.7f, d);
                    if (cover <= 0f) { px[y * W + x] = new Color32(0, 0, 0, 0); continue; }
                    float inside = -d;                                          // pixels in from the edge
                    // Rim and the glow just inside it.
                    float rim = Smooth(7.5f, 5.5f, inside);
                    float inner = Mathf.Exp(-Mathf.Max(0f, inside - 6f) / (pressed ? 14f : 9f)) * (pressed ? 0.75f : 0.5f);
                    Color body;
                    float v = ty / H;
                    if (v < 0.64f)
                    {
                        float g = Mathf.Lerp(0.86f, 0.46f, v / 0.64f) + (Mathf.PerlinNoise(fx * 0.9f, fy * 0.04f) - 0.5f) * 0.07f;   // brushed metal
                        if (pressed) g *= 0.88f;
                        body = new Color(g, g, g * 1.04f);
                        // Grip slots.
                        for (int k = 0; k < 6; k++)
                        {
                            float sy = H * (0.085f + k * 0.092f), sh = H * 0.027f;
                            float sd = RoundBoxDist(fx, ty, W / 2f, sy, W * 0.33f, sh / 2f, sh / 2f);
                            if (sd < 1f) body = Color.Lerp(body, new Color(0.06f, 0.06f, 0.08f), Smooth(0.7f, -0.7f, sd));
                            else if (sd < 3f && ty > sy) body = Color.Lerp(body, new Color(0.95f, 0.95f, 1f), (3f - sd) / 2f * 0.35f);   // a bright lower lip
                        }
                    }
                    else
                    {
                        float g = Mathf.Lerp(0.13f, 0.07f, (v - 0.64f) / 0.36f);
                        body = new Color(g, g * 1.05f, g * 1.2f);
                        float pd = RoundBoxDist(fx, ty, W / 2f, H * 0.8f, W * 0.4f, H * 0.12f, 14f);   // the label plate
                        if (pd < 1.5f) body = Color.Lerp(body, new Color(0.03f, 0.035f, 0.05f), Smooth(0.7f, -0.7f, pd));
                        if (Mathf.Abs(pd) < 1.2f) body = Color.Lerp(body, new Color(glow.r, glow.g, glow.b) * 0.55f, 0.35f);
                    }
                    Color c = Color.Lerp(body, glow, Mathf.Max(rim, 0f));
                    c = c + glow * (inner * 0.6f * (1f - rim));
                    c.a = cover;
                    px[y * W + x] = c;
                }
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px); tex.Apply(false, true);
            return tex;
        }
    }
}
