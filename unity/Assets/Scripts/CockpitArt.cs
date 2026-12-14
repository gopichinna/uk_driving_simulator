using System;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The inside of the car for the driver's-seat view, painted once as a picture with a see-through windscreen:
    /// thin pillars, soft-touch dashboard with a stitched seam and shadows, air vents, a hooded instrument binnacle and a leather steering wheel
    /// (stitching, spokes with buttons, a hub). Drawn over the 3D road and under the buttons.
    /// </summary>
    public static class CockpitArt
    {
        private static Texture2D s_tex;
        public static Texture2D Texture => s_tex != null ? s_tex : (s_tex = Make(1152, 518));

        private static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }
        private static float Hash(int x, int y) { unchecked { int h = x * 374761393 + y * 668265263; h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 65535f; } }
        private static float RoundBox(float x, float y, float cx, float cy, float hx, float hy, float r)
        {
            float qx = Mathf.Abs(x - cx) - (hx - r), qy = Mathf.Abs(y - cy) - (hy - r);
            return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private static float Roof(float u) { float k = 2f * u - 1f; return 0.07f - 0.025f * (1f - k * k); }
        private static float DashTop(float u) => 0.60f + 0.02f * Mathf.Cos((u - 0.5f) * Mathf.PI);
        private static float LeftEdge(float v) => 0.11f - 0.125f * (v - 0.07f) / 0.53f;
        private static float RightEdge(float v) => 0.89f + 0.125f * (v - 0.07f) / 0.53f;

        private static Texture2D Make(int W, int H)
        {
            var px = new Color32[W * H];
            float wcx = 0.5f * W, wcy = 0.905f * H, wrx = 0.19f * W, wry = 0.34f * H, wmin = Mathf.Min(wrx, wry);
            for (int y = 0; y < H; y++)
            {
                float v = (y + 0.5f) / H;
                for (int x = 0; x < W; x++)
                {
                    float u = (x + 0.5f) / W;
                    float fx = x + 0.5f, fy = y + 0.5f;
                    // ---- the windscreen opening ----
                    float dRoof = (Roof(u) - v) * H;
                    float dLeft = (LeftEdge(v) - u) * W * 0.95f;
                    float dRight = (u - RightEdge(v)) * W * 0.95f;
                    float dDash = (v - DashTop(u)) * H;
                    float d = Mathf.Max(Mathf.Max(dRoof, dLeft), Mathf.Max(dRight, dDash));
                    float alpha = Smooth(-0.8f, 0.8f, d);
                    Color c;
                    float wex = (fx - wcx) / wrx, wey = (fy - wcy) / wry, rr = Mathf.Sqrt(wex * wex + wey * wey);
                    if (dDash >= d - 0.01f && dDash > -1f)
                    {
                        // ---- dashboard: soft-touch top that falls away into shadow ----
                        float t = Mathf.Clamp01(dDash / (0.16f * H));
                        float edge = Mathf.Exp(-Mathf.Max(0f, dDash) / 3.2f) * 0.26f;
                        float g = Mathf.Lerp(0.36f, 0.16f, Mathf.Pow(t, 0.5f));
                        c = new Color(g * 0.95f + edge, g + edge, g * 1.1f + edge * 1.05f);
                        c += new Color(0.01f, 0.025f, 0.045f) * (1f - t);                 // a faint reflection of the sky
                        if (v > 0.86f) c *= Mathf.Lerp(1f, 0.8f, Smooth(0.86f, 1f, v));
                        // The stitched seam across the dash.
                        float seamV = DashTop(u) + 0.062f, dv = Mathf.Abs(v - seamV) * H;
                        if (dv < 4f) c *= 1f - 0.22f * Smooth(4f, 0.5f, dv);              // the groove
                        if (dv > 3f && dv < 5.5f && Mathf.Repeat(fx, 9f) < 5f) c += new Color(0.1f, 0.1f, 0.11f) * 0.7f;   // the stitches
                        // The wheel shades the dash around it.
                        float outside = (rr - 0.975f) * wmin;
                        if (outside > 0f) c *= 1f - 0.5f * Mathf.Exp(-outside / 26f);
                        else if (rr < 0.82f) c *= 0.72f;
                    }
                    else
                    {
                        // ---- roof lining and pillars: dark trim with a bright lip where it meets the glass ----
                        float rim = Mathf.Exp(-Mathf.Max(0f, d) / 4.5f) * 0.14f;
                        float g = 0.16f + 0.02f * Mathf.Sin(u * 6f) + rim;
                        if (dRoof >= d - 0.01f) g *= Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(v / 0.07f));
                        c = new Color(g, g * 1.04f, g * 1.15f);
                    }
                    float n = (Hash(x, y) - 0.5f) * 0.03f;
                    c += new Color(n, n, n);
                    float a = alpha;

                    // ---- air vents ----
                    foreach (float cu in new[] { 0.285f, 0.715f })
                    {
                        float vd = RoundBox(fx, fy, cu * W, 0.735f * H, 0.055f * W, 0.045f * H, 0.014f * H);
                        if (vd < 1.2f)
                        {
                            float inside = Smooth(0.6f, -0.6f, vd);
                            Color metal = Color.Lerp(new Color(0.34f, 0.36f, 0.4f), new Color(0.72f, 0.75f, 0.8f), Mathf.Clamp01(1f - (v - 0.69f) / 0.09f));
                            Color slat = Mathf.Repeat((v - 0.69f) * H, 15f) < 4f ? new Color(0.2f, 0.22f, 0.26f) : new Color(0.05f, 0.05f, 0.07f);
                            c = Color.Lerp(c, vd > -3.5f ? metal : slat, inside);
                            a = Mathf.Max(a, inside);
                        }
                    }

                    // ---- instrument binnacle: a hood over the dials ----
                    float hd = RoundBox(fx, fy, 0.5f * W, 0.745f * H, 0.126f * W, 0.138f * H, 0.045f * H);
                    if (hd < 18f)
                    {
                        if (hd > 0f) c *= 1f - 0.45f * Mathf.Exp(-hd / 9f);              // its shadow on the dash
                        float cover = Smooth(0.7f, -0.7f, hd);
                        if (cover > 0f)
                        {
                            float g = 0.045f + (-hd < 3f ? 0.12f * Smooth(3f, 0f, -hd) * (v < 0.74f ? 1f : 0.3f) : 0f);   // a lit lip along the top
                            c = Color.Lerp(c, new Color(g, g * 1.04f, g * 1.15f), cover);
                            a = Mathf.Max(a, cover);
                        }
                    }

                    // ---- steering wheel spokes (side spokes with button pads) ----
                    float spy = 0.935f * H;
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float x0 = wcx + side * 0.07f * W, x1 = wcx + side * 0.155f * W;
                        float sd = RoundBox(fx, fy, (x0 + x1) / 2f, spy, Mathf.Abs(x1 - x0) / 2f, 0.034f * H, 0.02f * H);
                        if (sd < 1.2f && rr < 1.0f)
                        {
                            float cover = Smooth(0.6f, -0.6f, sd);
                            float gl = 0.04f + 0.1f * Smooth(0.03f * H, 0f, Mathf.Abs(fy - (spy - 0.018f * H))) + (Hash(x / 2, y / 2) - 0.5f) * 0.015f;
                            Color sc = new Color(gl, gl, gl * 1.1f);
                            // three little control pads
                            for (int k = 0; k < 3; k++)
                            {
                                float bx = Mathf.Lerp(x0, x1, 0.2f + 0.3f * k);
                                float pd = RoundBox(fx, fy, bx, spy, 0.011f * W, 0.016f * H, 0.006f * H);
                                if (pd < 1f) sc = Color.Lerp(sc, new Color(0.17f, 0.18f, 0.2f) + (k == 1 ? new Color(0.02f, 0.1f, 0.18f) : Color.black), Smooth(0.6f, -0.6f, pd));
                            }
                            c = Color.Lerp(c, sc, cover);
                            a = Mathf.Max(a, cover);
                        }
                    }
                    // hub
                    float hubD = RoundBox(fx, fy, wcx, 1.01f * H, 0.07f * W, 0.1f * H, 0.07f * H);
                    if (hubD < 1.2f)
                    {
                        float cover = Smooth(0.6f, -0.6f, hubD);
                        float gl = 0.05f + 0.07f * Smooth(0.06f * H, 0f, Mathf.Abs(fy - 0.93f * H));
                        c = Color.Lerp(c, new Color(gl, gl, gl * 1.1f), cover);
                        a = Mathf.Max(a, cover);
                    }

                    // ---- the rim: dark leather, a bright line down the middle, stitching, light from the top left ----
                    float ringD = (Mathf.Abs(rr - 0.9f) - 0.075f) * wmin;
                    if (ringD < 1.2f)
                    {
                        float cover = Smooth(0.6f, -0.6f, ringD);
                        float tt = (rr - 0.9f) / 0.075f;                                // -1 inner edge .. +1 outer edge
                        Vector2 nrm = new Vector2(wex, wey).normalized;
                        float lit = Mathf.Max(0f, Vector2.Dot(nrm, new Vector2(-0.55f, -0.83f)));
                        float tube = Mathf.Pow(1f - Mathf.Abs(tt), 1.6f);               // brightest along the middle, like a round tube
                        float g = 0.022f + tube * (0.05f + 0.2f * lit * lit) + Mathf.Pow(lit, 5f) * 0.12f * (1f - Mathf.Abs(tt) * 0.5f);
                        g += (Hash(x / 2, y / 2) - 0.5f) * 0.022f * (0.4f + tube);      // leather grain
                        float ang = Mathf.Atan2(wey, wex);
                        if (Mathf.Abs(tt) < 0.09f && Mathf.Repeat(ang * 70f / (2f * Mathf.PI), 1f) < 0.55f) g += 0.085f;   // stitching
                        c = Color.Lerp(c, new Color(g, g, g * 1.08f), cover);
                        a = Mathf.Max(a, cover);
                    }
                    c.a = a;
                    px[y * W + x] = c;
                }
            }
            var flipped = new Color32[px.Length];
            for (int y = 0; y < H; y++) Array.Copy(px, y * W, flipped, (H - 1 - y) * W, W);
            var t2 = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            t2.SetPixels32(flipped); t2.Apply(false, true);
            return t2;
        }
    }
}
