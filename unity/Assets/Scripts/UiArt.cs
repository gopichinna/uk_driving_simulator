using System;
using System.Collections.Generic;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// Small pictures drawn by code (rounded gradient tiles, icons, illustrations, the skyline banner), so the home screen needs no image files. Each picture is drawn once into a texture
    /// with soft edges and kept. Coordinates inside a picture start at the top left; every shape is a distance function.
    /// </summary>
    public static class UiArt
    {
        private delegate float Sdf(float x, float y);
        private static readonly Dictionary<string, Texture2D> s_cache = new Dictionary<string, Texture2D>();

        // ---------------- the drawing surface ----------------
        private sealed class Canvas
        {
            public readonly int W, H; public readonly Color[] Px;
            public Canvas(int w, int h) { W = w; H = h; Px = new Color[w * h]; }
            public void Fill(Sdf d, Color c, int x0 = 0, int y0 = 0, int x1 = -1, int y1 = -1)
            {
                if (x1 < 0) x1 = W; if (y1 < 0) y1 = H;
                x0 = Mathf.Max(0, x0); y0 = Mathf.Max(0, y0); x1 = Mathf.Min(W, x1); y1 = Mathf.Min(H, y1);
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++)
                    {
                        float a = Mathf.Clamp01(0.5f - d(x + 0.5f, y + 0.5f)) * c.a;
                        if (a <= 0f) continue;
                        var p = Px[y * W + x];
                        float oa = a + p.a * (1f - a);
                        Px[y * W + x] = oa <= 0f ? Color.clear : new Color((c.r * a + p.r * p.a * (1f - a)) / oa, (c.g * a + p.g * p.a * (1f - a)) / oa, (c.b * a + p.b * p.a * (1f - a)) / oa, oa);
                    }
            }
            public void Erase(Sdf d)
            {
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float a = Mathf.Clamp01(0.5f - d(x + 0.5f, y + 0.5f));
                        if (a > 0f) { var p = Px[y * W + x]; p.a *= 1f - a; Px[y * W + x] = p; }
                    }
            }
            public Texture2D ToTexture(bool readable = false)
            {
                var flipped = new Color[Px.Length];
                for (int y = 0; y < H; y++) Array.Copy(Px, y * W, flipped, (H - 1 - y) * W, W);   // the canvas is top-down, textures are bottom-up
                var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                t.SetPixels(flipped); t.Apply(false, !readable);
                return t;
            }
        }

        // ---------------- shapes (signed distance, in pixels: negative inside) ----------------
        private static Sdf Circle(float cx, float cy, float r) => (x, y) => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r;
        private static Sdf Ring(float cx, float cy, float r, float t) => (x, y) => Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r) - t * 0.5f;
        private static Sdf RoundBox(float cx, float cy, float hx, float hy, float r) => (x, y) =>
        {
            float qx = Mathf.Abs(x - cx) - (hx - r), qy = Mathf.Abs(y - cy) - (hy - r);
            return Mathf.Sqrt(Mathf.Max(qx, 0) * Mathf.Max(qx, 0) + Mathf.Max(qy, 0) * Mathf.Max(qy, 0)) + Mathf.Min(Mathf.Max(qx, qy), 0) - r;
        };
        private static Sdf RotBox(float cx, float cy, float hx, float hy, float r, float deg)
        {
            float c = Mathf.Cos(-deg * Mathf.Deg2Rad), s = Mathf.Sin(-deg * Mathf.Deg2Rad);
            var box = RoundBox(0, 0, hx, hy, r);
            return (x, y) => box((x - cx) * c - (y - cy) * s, (x - cx) * s + (y - cy) * c);
        }
        private static Sdf Seg(float ax, float ay, float bx, float by, float r) => (x, y) =>
        {
            float pax = x - ax, pay = y - ay, bax = bx - ax, bay = by - ay;
            float h = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
            float dx = pax - bax * h, dy = pay - bay * h;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        };
        private static Sdf Tri(float ax, float ay, float bx, float by, float cx, float cy)
        {
            float area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax), sgn = area > 0 ? 1f : -1f;
            float[] px = { ax, bx, cx }, py = { ay, by, cy };
            return (x, y) =>
            {
                float d = -1e9f;
                for (int i = 0; i < 3; i++)
                {
                    int j = (i + 1) % 3; float ex = px[j] - px[i], ey = py[j] - py[i], len = Mathf.Sqrt(ex * ex + ey * ey);
                    float side = sgn * ((x - px[i]) * ey - (y - py[i]) * ex) / len;   // outside is positive
                    d = Mathf.Max(d, side);
                }
                return d;
            };
        }
        private static Sdf Arc(float cx, float cy, float r, float t, float a0, float a1)
        {
            var ring = Ring(cx, cy, r, t);
            return (x, y) =>
            {
                float ang = Mathf.Atan2(y - cy, x - cx) * Mathf.Rad2Deg;
                return ang >= a0 && ang <= a1 ? ring(x, y) : 1000f;
            };
        }
        private static Sdf Rect(float x0, float y0, float x1, float y1) => RoundBox((x0 + x1) / 2f, (y0 + y1) / 2f, (x1 - x0) / 2f, (y1 - y0) / 2f, 0f);

        private static Texture2D Cached(string key, Func<Texture2D> make)
        {
            if (!s_cache.TryGetValue(key, out var t) || t == null) s_cache[key] = t = make();
            return t;
        }

        // ---------------- tiles and buttons ----------------
        /// <summary>A rounded tile with a soft top-to-bottom gradient.</summary>
        public static Texture2D Tile(int w, int h, Color top, Color bottom, float radius) => Cached($"tile{w}x{h}{top}{bottom}{radius}", () =>
        {
            var c = new Canvas(w, h);
            var box = RoundBox(w / 2f, h / 2f, w / 2f, h / 2f, radius);
            for (int y = 0; y < h; y++)
            {
                var col = Color.Lerp(top, bottom, y / (float)Mathf.Max(1, h - 1));
                c.Fill(box, col, 0, y, w, y + 1);
            }
            return c.ToTexture();
        });

        /// <summary>A "glass" panel for the driving screen: a rounded, see-through navy fill with a thin light edge. A fill alpha of 0 gives just the edge.</summary>
        public static Texture2D Glass(int w, int h, float radius, Color top, Color bottom, Color border, float thick = 2f) => Cached($"glass{w}x{h}{radius}{top}{bottom}{border}{thick}", () =>
        {
            var c = new Canvas(w, h);
            var box = RoundBox(w / 2f, h / 2f, w / 2f, h / 2f, radius);
            var inner = RoundBox(w / 2f, h / 2f, w / 2f - thick, h / 2f - thick, Mathf.Max(1f, radius - thick));
            for (int y = 0; y < h; y++) c.Fill(inner, Color.Lerp(top, bottom, y / (float)Mathf.Max(1, h - 1)), 0, y, w, y + 1);
            c.Fill((x, y) => Mathf.Abs(box(x, y) + thick / 2f) - thick / 2f, border);
            return c.ToTexture();
        });

        /// <summary>A rounded frame for a mirror: dark navy around a see-through window with a bright inner edge. Drawn over the mirror picture, it hides the picture's square corners.</summary>
        public static Texture2D MirrorFrame(int w, int h, float radius, float thick, Color edge, Color? body = null) => Cached($"mframe{w}x{h}{radius}{thick}{edge}{body}", () =>
        {
            var c = new Canvas(w, h);
            var outer = RoundBox(w / 2f, h / 2f, w / 2f, h / 2f, radius + thick);
            var hole = RoundBox(w / 2f, h / 2f, w / 2f - thick, h / 2f - thick, radius);
            c.Fill(outer, body ?? new Color(0.05f, 0.09f, 0.2f, 1f));
            c.Erase(hole);
            c.Fill((x, y) => Mathf.Abs(hole(x, y) + 1.5f) - 1.5f, edge);
            return c.ToTexture();
        });

        public static Texture2D Disc(int s, Color col) => Cached($"disc{s}{col}", () => { var c = new Canvas(s, s); c.Fill(Circle(s / 2f, s / 2f, s / 2f - 1), col); return c.ToTexture(); });

        /// <summary>A white round button with a coloured "play" triangle.</summary>
        public static Texture2D PlayButton(int s, Color triangle) => Cached($"play{s}{triangle}", () =>
        {
            var c = new Canvas(s, s); float k = s / 100f;
            c.Fill(Circle(50 * k, 50 * k, 48 * k), Color.white);
            c.Fill(Tri(40 * k, 30 * k, 40 * k, 70 * k, 72 * k, 50 * k), triangle);
            return c.ToTexture();
        });

        // ---------------- icons (white by default) ----------------
        public static Texture2D Icon(string name, int s, Color col) => Cached($"icon{name}{s}{col}", () =>
        {
            var c = new Canvas(s, s); float k = s / 128f;
            switch (name)
            {
                case "home":
                    c.Fill(Tri(64 * k, 18 * k, 14 * k, 66 * k, 114 * k, 66 * k), col);
                    c.Fill(RoundBox(64 * k, 88 * k, 36 * k, 26 * k, 3 * k), col);
                    c.Erase(RoundBox(64 * k, 100 * k, 9 * k, 14 * k, 2 * k));
                    break;
                case "calendar":
                    c.Fill(RoundBox(64 * k, 68 * k, 50 * k, 46 * k, 10 * k), col);
                    c.Erase(RoundBox(64 * k, 78 * k, 42 * k, 30 * k, 4 * k));
                    for (int i = 0; i < 3; i++) for (int j = 0; j < 2; j++) c.Fill(Circle((40 + i * 24) * k, (68 + j * 20) * k, 5 * k), col);
                    c.Fill(RoundBox(40 * k, 24 * k, 5 * k, 12 * k, 3 * k), col); c.Fill(RoundBox(88 * k, 24 * k, 5 * k, 12 * k, 3 * k), col);
                    break;
                case "bars":
                    c.Fill(RoundBox(32 * k, 88 * k, 12 * k, 26 * k, 4 * k), col); c.Fill(RoundBox(64 * k, 70 * k, 12 * k, 44 * k, 4 * k), col); c.Fill(RoundBox(96 * k, 50 * k, 12 * k, 64 * k, 4 * k), col);
                    break;
                case "clock":
                    c.Fill(Ring(64 * k, 64 * k, 48 * k, 11 * k), col);
                    c.Fill(Seg(64 * k, 64 * k, 64 * k, 36 * k, 5 * k), col); c.Fill(Seg(64 * k, 64 * k, 86 * k, 76 * k, 5 * k), col);
                    break;
                case "trophy":
                    c.Fill(Ring(28 * k, 46 * k, 20 * k, 9 * k), col); c.Fill(Ring(100 * k, 46 * k, 20 * k, 9 * k), col);
                    c.Fill(RoundBox(64 * k, 46 * k, 32 * k, 36 * k, 13 * k), col);
                    c.Fill(RoundBox(64 * k, 94 * k, 7 * k, 14 * k, 2 * k), col); c.Fill(RoundBox(64 * k, 112 * k, 26 * k, 8 * k, 4 * k), col);
                    break;
                case "gear":
                    for (int i = 0; i < 8; i++) c.Fill(RotBox(64 * k, 64 * k, 9 * k, 50 * k, 3 * k, i * 22.5f), col);
                    c.Fill(Circle(64 * k, 64 * k, 38 * k), col);
                    c.Erase(Circle(64 * k, 64 * k, 17 * k));
                    break;
                case "user":
                    c.Fill(Circle(64 * k, 44 * k, 24 * k), col);
                    c.Fill(Circle(64 * k, 124 * k, 48 * k), col);
                    break;
                case "back":
                    c.Fill(Seg(100 * k, 64 * k, 30 * k, 64 * k, 6 * k), col); c.Fill(Seg(30 * k, 64 * k, 62 * k, 30 * k, 6 * k), col); c.Fill(Seg(30 * k, 64 * k, 62 * k, 98 * k, 6 * k), col);
                    break;
                case "chevron":
                    c.Fill(Seg(46 * k, 24 * k, 86 * k, 64 * k, 8 * k), col); c.Fill(Seg(86 * k, 64 * k, 46 * k, 104 * k, 8 * k), col);
                    break;
                case "check":
                    c.Fill(Seg(26 * k, 66 * k, 52 * k, 92 * k, 10 * k), col); c.Fill(Seg(52 * k, 92 * k, 104 * k, 36 * k, 10 * k), col);
                    break;
                case "lock":
                    c.Fill(Ring(64 * k, 50 * k, 20 * k, 10 * k), col);
                    c.Fill(RoundBox(64 * k, 82 * k, 36 * k, 28 * k, 8 * k), col); c.Erase(Circle(64 * k, 80 * k, 6 * k));
                    break;
                case "star":
                    c.Fill(Circle(64 * k, 70 * k, 24 * k), col);
                    for (int i = 0; i < 5; i++)
                    {
                        float a = (-90f + i * 72f) * Mathf.Deg2Rad, b1 = a - 0.62f, b2 = a + 0.62f;
                        c.Fill(Tri(64 * k + Mathf.Cos(a) * 58 * k, 70 * k + Mathf.Sin(a) * 58 * k, 64 * k + Mathf.Cos(b1) * 26 * k, 70 * k + Mathf.Sin(b1) * 26 * k, 64 * k + Mathf.Cos(b2) * 26 * k, 70 * k + Mathf.Sin(b2) * 26 * k), col);
                    }
                    break;
                case "plus":
                    c.Fill(RoundBox(64 * k, 64 * k, 12 * k, 42 * k, 4 * k), col); c.Fill(RoundBox(64 * k, 64 * k, 42 * k, 12 * k, 4 * k), col);
                    break;
                case "play":
                    c.Fill(Tri(44 * k, 30 * k, 44 * k, 98 * k, 100 * k, 64 * k), col);
                    break;
                case "video":
                    c.Fill(RoundBox(64 * k, 64 * k, 50 * k, 38 * k, 9 * k), col); c.Erase(Tri(54 * k, 46 * k, 54 * k, 82 * k, 86 * k, 64 * k));
                    break;
                case "search":
                    c.Fill(Ring(54 * k, 54 * k, 32 * k, 12 * k), col); c.Fill(Seg(78 * k, 78 * k, 106 * k, 106 * k, 7 * k), col);
                    break;
                case "wheel":
                    c.Fill(Ring(64 * k, 64 * k, 46 * k, 11 * k), col); c.Fill(Circle(64 * k, 64 * k, 12 * k), col);
                    c.Fill(Seg(20 * k, 64 * k, 52 * k, 64 * k, 6 * k), col); c.Fill(Seg(76 * k, 64 * k, 108 * k, 64 * k, 6 * k), col); c.Fill(Seg(64 * k, 76 * k, 64 * k, 108 * k, 6 * k), col);
                    break;
                case "book":
                    c.Fill(RoundBox(38 * k, 66 * k, 30 * k, 44 * k, 7 * k), col); c.Fill(RoundBox(90 * k, 66 * k, 30 * k, 44 * k, 7 * k), col);
                    for (int i = 0; i < 3; i++) { c.Erase(RoundBox(38 * k, (50 + i * 16) * k, 16 * k, 2.2f * k, 1 * k)); c.Erase(RoundBox(90 * k, (50 + i * 16) * k, 16 * k, 2.2f * k, 1 * k)); }
                    break;
                case "clipboard":
                    c.Fill(RoundBox(64 * k, 70 * k, 40 * k, 50 * k, 9 * k), col); c.Fill(RoundBox(64 * k, 26 * k, 18 * k, 11 * k, 5 * k), col);
                    for (int i = 0; i < 3; i++) c.Erase(RoundBox(64 * k, (56 + i * 18) * k, 24 * k, 3 * k, 1.5f * k));
                    break;
                case "triangle":
                    c.Fill(Tri(64 * k, 16 * k, 10 * k, 108 * k, 118 * k, 108 * k), col); c.Erase(Tri(64 * k, 38 * k, 30 * k, 96 * k, 98 * k, 96 * k));
                    c.Fill(RoundBox(64 * k, 66 * k, 4 * k, 16 * k, 2 * k), col); c.Fill(Circle(64 * k, 88 * k, 5 * k), col);
                    break;
                case "pin":   // a map pin: a round head with a hole, and a point
                    c.Fill(Circle(64 * k, 52 * k, 36 * k), col); c.Fill(Tri(34 * k, 74 * k, 94 * k, 74 * k, 64 * k, 118 * k), col); c.Erase(Circle(64 * k, 52 * k, 14 * k));
                    break;
                case "layers":   // a diamond on top of two chevrons
                    c.Fill(Tri(64 * k, 18 * k, 14 * k, 39 * k, 114 * k, 39 * k), col); c.Fill(Tri(14 * k, 39 * k, 114 * k, 39 * k, 64 * k, 60 * k), col);
                    c.Fill(Seg(14 * k, 68 * k, 64 * k, 92 * k, 5 * k), col); c.Fill(Seg(64 * k, 92 * k, 114 * k, 68 * k, 5 * k), col);
                    c.Fill(Seg(14 * k, 88 * k, 64 * k, 112 * k, 5 * k), col); c.Fill(Seg(64 * k, 112 * k, 114 * k, 88 * k, 5 * k), col);
                    break;
                case "eye":
                    c.Fill(RoundBox(64 * k, 64 * k, 54 * k, 30 * k, 30 * k), col); c.Erase(RoundBox(64 * k, 64 * k, 46 * k, 22 * k, 22 * k));
                    c.Fill(Circle(64 * k, 64 * k, 18 * k), col); c.Erase(Circle(64 * k, 64 * k, 7 * k));
                    break;
                case "people":
                    c.Fill(Circle(90 * k, 50 * k, 15 * k), col); c.Fill(Circle(90 * k, 122 * k, 30 * k), col);
                    c.Erase(Circle(46 * k, 46 * k, 24 * k)); c.Erase(Circle(46 * k, 118 * k, 42 * k));
                    c.Fill(Circle(46 * k, 46 * k, 19 * k), col); c.Fill(Circle(46 * k, 118 * k, 37 * k), col);
                    break;
                case "doc":
                    c.Fill(RoundBox(64 * k, 64 * k, 36 * k, 48 * k, 7 * k), col); c.Erase(RoundBox(64 * k, 64 * k, 29 * k, 41 * k, 3 * k));
                    for (int i = 0; i < 3; i++) c.Fill(RoundBox(64 * k, (50 + i * 16) * k, 16 * k, 3 * k, 1.5f * k), col);
                    break;
                case "sign":   // a sign board on a post
                    c.Fill(RoundBox(64 * k, 40 * k, 46 * k, 22 * k, 7 * k), col); c.Erase(RoundBox(64 * k, 40 * k, 38 * k, 14 * k, 3 * k));
                    c.Fill(RoundBox(64 * k, 88 * k, 6 * k, 32 * k, 2 * k), col); c.Fill(RoundBox(64 * k, 118 * k, 24 * k, 6 * k, 3 * k), col);
                    break;
                case "aid":   // a first-aid box
                    c.Fill(RoundBox(64 * k, 72 * k, 52 * k, 40 * k, 9 * k), col); c.Erase(RoundBox(64 * k, 72 * k, 45 * k, 33 * k, 5 * k));
                    c.Fill(RoundBox(64 * k, 72 * k, 6 * k, 20 * k, 2 * k), col); c.Fill(RoundBox(64 * k, 72 * k, 20 * k, 6 * k, 2 * k), col);
                    c.Fill(RoundBox(64 * k, 26 * k, 18 * k, 7 * k, 4 * k), col);
                    break;
                case "car":
                    c.Fill(RoundBox(64 * k, 78 * k, 52 * k, 18 * k, 8 * k), col); c.Fill(RoundBox(64 * k, 54 * k, 32 * k, 16 * k, 9 * k), col);
                    c.Erase(RoundBox(64 * k, 56 * k, 24 * k, 9 * k, 4 * k));
                    c.Erase(Circle(34 * k, 98 * k, 16 * k)); c.Erase(Circle(94 * k, 98 * k, 16 * k));
                    c.Fill(Circle(34 * k, 98 * k, 11 * k), col); c.Fill(Circle(94 * k, 98 * k, 11 * k), col);
                    break;
                case "list":
                    for (int i = 0; i < 3; i++) { c.Fill(Circle(24 * k, (36 + i * 28) * k, 7 * k), col); c.Fill(RoundBox(76 * k, (36 + i * 28) * k, 40 * k, 5 * k, 2.5f * k), col); }
                    break;
                case "target":
                    c.Fill(Ring(64 * k, 64 * k, 44 * k, 12 * k), col); c.Fill(Circle(64 * k, 64 * k, 14 * k), col);
                    break;
                case "terms":   // a box with the letter A
                    c.Fill(RoundBox(64 * k, 64 * k, 48 * k, 48 * k, 10 * k), col); c.Erase(RoundBox(64 * k, 64 * k, 40 * k, 40 * k, 5 * k));
                    c.Fill(Seg(46 * k, 90 * k, 64 * k, 38 * k, 4.5f * k), col); c.Fill(Seg(82 * k, 90 * k, 64 * k, 38 * k, 4.5f * k), col); c.Fill(Seg(53 * k, 74 * k, 75 * k, 74 * k, 4 * k), col);
                    break;
                case "refresh":   // a round arrow
                    c.Fill(Arc(64 * k, 64 * k, 40 * k, 12 * k, -150f, 100f), col);
                    c.Fill(Tri(36 * k, 102 * k, 62 * k, 84 * k, 62 * k, 120 * k), col);
                    break;
                case "scales":
                    c.Fill(RoundBox(64 * k, 66 * k, 4 * k, 44 * k, 2 * k), col); c.Fill(RoundBox(64 * k, 110 * k, 24 * k, 5 * k, 2.5f * k), col); c.Fill(RoundBox(64 * k, 30 * k, 48 * k, 4 * k, 2 * k), col);
                    c.Fill(Tri(26 * k, 34 * k, 8 * k, 78 * k, 44 * k, 78 * k), col); c.Fill(Tri(102 * k, 34 * k, 84 * k, 78 * k, 120 * k, 78 * k), col);
                    break;
                case "logo":
                    DrawLogo(c, 0f, 0f, k, col);
                    break;
            }
            return c.ToTexture();
        });

        /// <summary>The app logo: a speedometer arc (blue then red) over a car, in a 128-point box placed at (ox, oy) and scaled by k.</summary>
        private static void DrawLogo(Canvas c, float ox, float oy, float k, Color car)
        {
            c.Fill(Arc(ox + 64 * k, oy + 74 * k, 52 * k, 9 * k, -172f, -98f), new Color(0.2f, 0.55f, 1f));
            c.Fill(Arc(ox + 64 * k, oy + 74 * k, 52 * k, 9 * k, -82f, -8f), new Color(0.95f, 0.25f, 0.25f));
            c.Fill(RoundBox(ox + 64 * k, oy + 82 * k, 30 * k, 13 * k, 7 * k), car); c.Fill(RoundBox(ox + 64 * k, oy + 62 * k, 20 * k, 12 * k, 6 * k), car);
            c.Fill(Circle(ox + 44 * k, oy + 98 * k, 8 * k), new Color(0.1f, 0.13f, 0.25f)); c.Fill(Circle(ox + 84 * k, oy + 98 * k, 8 * k), new Color(0.1f, 0.13f, 0.25f));
        }

        /// <summary>The launcher icon: "full" (square, navy with the logo), "round" (a disc), "background" (navy only) or "foreground" (the logo alone, inside the safe middle for adaptive icons). Readable, so the editor can save it as a PNG.</summary>
        public static Texture2D AppIcon(int s, string layer)
        {
            var c = new Canvas(s, s);
            Color top = new Color(0.09f, 0.2f, 0.45f), bottom = new Color(0.04f, 0.08f, 0.2f);
            bool bg = layer != "foreground";
            if (bg)
            {
                Sdf shape = layer == "round" ? Circle(s / 2f, s / 2f, s / 2f - 1) : layer == "full" ? RoundBox(s / 2f, s / 2f, s / 2f, s / 2f, s * 0.2f) : Rect(0, 0, s, s);
                for (int y = 0; y < s; y++) c.Fill(shape, Color.Lerp(top, bottom, y / (float)(s - 1)), 0, y, s, y + 1);
            }
            float scale = layer == "foreground" ? 0.42f : 0.56f;   // the adaptive foreground must stay inside the middle two thirds
            float k = s * scale / 128f * 1.55f, ox = (s - 128f * k) / 2f, oy = (s - 128f * k) / 2f - s * 0.03f;
            DrawLogo(c, ox, oy, k, Color.white);
            return c.ToTexture(true);
        }

        // ---------------- illustrations on the tiles (256 x 256) ----------------
        public static Texture2D Illustration(string name, int s) => Cached($"art{name}{s}", () =>
        {
            var c = new Canvas(s, s); float k = s / 256f;
            Color blue = new Color(0.10f, 0.42f, 0.95f), darkBlue = new Color(0.07f, 0.30f, 0.80f), tyre = new Color(0.07f, 0.08f, 0.11f), red = new Color(0.93f, 0.2f, 0.22f), yellow = new Color(1f, 0.82f, 0.15f);
            switch (name)
            {
                case "car":
                    c.Fill(RoundBox(128 * k, 150 * k, 96 * k, 40 * k, 20 * k), blue);
                    c.Fill(RoundBox(128 * k, 98 * k, 64 * k, 36 * k, 18 * k), darkBlue);
                    c.Fill(RoundBox(128 * k, 98 * k, 54 * k, 27 * k, 12 * k), new Color(0.75f, 0.88f, 1f, 0.95f));
                    c.Fill(RoundBox(66 * k, 142 * k, 17 * k, 10 * k, 4 * k), red); c.Fill(RoundBox(190 * k, 142 * k, 17 * k, 10 * k, 4 * k), red);
                    c.Fill(RoundBox(128 * k, 170 * k, 28 * k, 9 * k, 3 * k), yellow);
                    c.Fill(RoundBox(128 * k, 186 * k, 90 * k, 10 * k, 5 * k), darkBlue);
                    c.Fill(Circle(62 * k, 200 * k, 22 * k), tyre); c.Fill(Circle(194 * k, 200 * k, 22 * k), tyre);
                    break;
                case "clipboard":
                    c.Fill(RoundBox(128 * k, 140 * k, 76 * k, 96 * k, 14 * k), new Color(0.94f, 0.97f, 0.95f));
                    c.Fill(RoundBox(128 * k, 56 * k, 32 * k, 15 * k, 7 * k), new Color(0.10f, 0.42f, 0.25f));
                    for (int i = 0; i < 3; i++)
                    {
                        float y = (100 + i * 42) * k;
                        c.Fill(Circle(86 * k, y, 13 * k), new Color(0.2f, 0.7f, 0.35f));
                        c.Fill(Seg(80 * k, y, 85 * k, y + 5 * k, 2.2f * k), Color.white); c.Fill(Seg(85 * k, y + 5 * k, 93 * k, y - 5 * k, 2.2f * k), Color.white);
                        c.Fill(RoundBox(154 * k, y, 34 * k, 5 * k, 2.5f * k), new Color(0.6f, 0.66f, 0.63f));
                    }
                    break;
                case "video":
                    c.Fill(RoundBox(128 * k, 130 * k, 108 * k, 76 * k, 12 * k), new Color(0.10f, 0.10f, 0.13f));
                    for (int i = 0; i < 9; i++) { c.Fill(RoundBox((38 + i * 22) * k, 68 * k, 5 * k, 4 * k, 1.5f * k), new Color(0.75f, 0.75f, 0.8f)); c.Fill(RoundBox((38 + i * 22) * k, 192 * k, 5 * k, 4 * k, 1.5f * k), new Color(0.75f, 0.75f, 0.8f)); }
                    c.Fill(RoundBox(128 * k, 130 * k, 90 * k, 52 * k, 6 * k), new Color(0.55f, 0.75f, 0.95f));
                    c.Fill(RoundBox(128 * k, 152 * k, 90 * k, 30 * k, 6 * k), new Color(0.35f, 0.38f, 0.42f));
                    c.Fill(Circle(104 * k, 130 * k, 20 * k), red); c.Fill(Tri(98 * k, 120 * k, 98 * k, 140 * k, 116 * k, 130 * k), Color.white);
                    c.Fill(Tri(170 * k, 112 * k, 150 * k, 148 * k, 190 * k, 148 * k), yellow); c.Fill(RoundBox(170 * k, 134 * k, 3 * k, 8 * k, 1 * k), Color.black); c.Fill(Circle(170 * k, 144 * k, 2.4f * k), Color.black);
                    break;
                case "book":
                    c.Fill(RoundBox(96 * k, 140 * k, 66 * k, 78 * k, 8 * k), new Color(0.94f, 0.96f, 1f)); c.Fill(RoundBox(162 * k, 140 * k, 66 * k, 78 * k, 8 * k), new Color(0.88f, 0.92f, 1f));
                    c.Fill(Rect(127 * k, 66 * k, 131 * k, 214 * k), new Color(0.7f, 0.76f, 0.9f));
                    c.Fill(Tri(96 * k, 96 * k, 64 * k, 156 * k, 128 * k, 156 * k), red); c.Fill(Tri(96 * k, 112 * k, 78 * k, 148 * k, 114 * k, 148 * k), Color.white);
                    c.Fill(RoundBox(96 * k, 130 * k, 2.6f * k, 8 * k, 1 * k), Color.black); c.Fill(Circle(96 * k, 142 * k, 2.6f * k), Color.black);
                    c.Fill(RoundBox(164 * k, 132 * k, 34 * k, 34 * k, 6 * k), new Color(0.12f, 0.45f, 0.85f));
                    c.Fill(Tri(164 * k, 112 * k, 150 * k, 150 * k, 178 * k, 150 * k), Color.white);
                    break;
                case "signs":
                    c.Fill(Circle(150 * k, 90 * k, 56 * k), red); c.Fill(Circle(150 * k, 90 * k, 40 * k), Color.white);
                    c.Fill(Tri(66 * k, 150 * k, 24 * k, 226 * k, 108 * k, 226 * k), red); c.Fill(Tri(66 * k, 172 * k, 44 * k, 214 * k, 88 * k, 214 * k), Color.white);
                    c.Fill(RoundBox(66 * k, 196 * k, 4 * k, 12 * k, 1 * k), Color.black); c.Fill(RoundBox(66 * k, 196 * k, 12 * k, 4 * k, 1 * k), Color.black);
                    c.Fill(Circle(200 * k, 190 * k, 44 * k), new Color(0.06f, 0.4f, 0.85f)); c.Fill(Ring(200 * k, 190 * k, 52 * k, 7 * k), Color.white);
                    c.Fill(Tri(196 * k, 156 * k, 218 * k, 166 * k, 198 * k, 176 * k), Color.white); c.Fill(Tri(232 * k, 196 * k, 218 * k, 218 * k, 210 * k, 194 * k), Color.white); c.Fill(Tri(170 * k, 204 * k, 192 * k, 222 * k, 168 * k, 224 * k), Color.white);
                    break;
                case "gift":
                    c.Fill(RoundBox(128 * k, 166 * k, 74 * k, 50 * k, 8 * k), new Color(0.98f, 0.35f, 0.5f));
                    c.Fill(RoundBox(128 * k, 116 * k, 86 * k, 26 * k, 8 * k), new Color(1f, 0.48f, 0.62f));
                    c.Fill(RoundBox(128 * k, 150 * k, 11 * k, 78 * k, 2 * k), yellow);
                    c.Fill(Ring(106 * k, 84 * k, 30 * k, 12 * k), yellow); c.Fill(Ring(150 * k, 84 * k, 30 * k, 12 * k), yellow); c.Fill(Circle(128 * k, 96 * k, 11 * k), yellow);
                    break;
            }
            return c.ToTexture();
        });

        // ---------------- a road with trees and a car (headers) ----------------
        private static void DrawCarRear(Canvas c, float cx, float cy, float cs)
        {
            Color glow = new Color(1f, 0.55f, 0.1f, 0.35f);
            c.Fill(Circle(cx - cs * 0.72f, cy + cs * 0.05f, cs * 0.3f), glow); c.Fill(Circle(cx + cs * 0.72f, cy + cs * 0.05f, cs * 0.3f), glow);   // tail-light glow
            c.Fill(RoundBox(cx, cy + cs * 0.38f, cs * 1.0f, cs * 0.2f, cs * 0.12f), new Color(0.05f, 0.07f, 0.14f));   // shadow under the car
            c.Fill(RoundBox(cx, cy, cs * 1.05f, cs * 0.46f, cs * 0.2f), new Color(0.1f, 0.38f, 0.92f));
            c.Fill(RoundBox(cx, cy - cs * 0.42f, cs * 0.72f, cs * 0.32f, cs * 0.16f), new Color(0.08f, 0.28f, 0.75f));
            c.Fill(RoundBox(cx, cy - cs * 0.42f, cs * 0.6f, cs * 0.22f, cs * 0.1f), new Color(0.1f, 0.16f, 0.35f));
            c.Fill(RoundBox(cx - cs * 0.78f, cy + cs * 0.02f, cs * 0.2f, cs * 0.1f, cs * 0.04f), new Color(1f, 0.3f, 0.15f)); c.Fill(RoundBox(cx + cs * 0.78f, cy + cs * 0.02f, cs * 0.2f, cs * 0.1f, cs * 0.04f), new Color(1f, 0.3f, 0.15f));
            c.Fill(RoundBox(cx, cy + cs * 0.12f, cs * 0.2f, cs * 0.07f, cs * 0.02f), new Color(1f, 0.85f, 0.2f));
            c.Fill(RoundBox(cx - cs * 0.72f, cy + cs * 0.44f, cs * 0.2f, cs * 0.12f, cs * 0.05f), new Color(0.03f, 0.03f, 0.06f)); c.Fill(RoundBox(cx + cs * 0.72f, cy + cs * 0.44f, cs * 0.2f, cs * 0.12f, cs * 0.05f), new Color(0.03f, 0.03f, 0.06f));
        }

        /// <summary>A car seen from behind, with glowing tail-lights, on a transparent picture.</summary>
        public static Texture2D CarRear(int w, int h) => Cached($"carrear{w}x{h}", () => { var c = new Canvas(w, h); DrawCarRear(c, w / 2f, h * 0.45f, Mathf.Min(w * 0.4f, h * 0.9f)); return c.ToTexture(); });

        /// <summary>A night road running away into the distance with a car on it (transparent around the road), for the welcome and look-around screens.</summary>
        public static Texture2D NightRoad(int w, int h) => Cached($"nroad{w}x{h}", () =>
        {
            var c = new Canvas(w, h);
            float vx = w * 0.5f, horizon = h * 0.3f;
            c.Fill(Tri(vx, horizon, w * 0.06f, h, w * 0.94f, h), new Color(0.09f, 0.12f, 0.21f));
            c.Fill(Seg(vx, horizon, w * 0.06f, h, 1.8f), new Color(0.85f, 0.9f, 1f, 0.9f)); c.Fill(Seg(vx, horizon, w * 0.94f, h, 1.8f), new Color(0.85f, 0.9f, 1f, 0.9f));
            for (int i = 0; i < 6; i++)
            {
                float t0 = 0.12f + i * 0.15f, t1 = t0 + 0.07f;
                c.Fill(Seg(vx, horizon + (h - horizon) * t0 * t0, vx, horizon + (h - horizon) * t1 * t1, 1f + t1 * 3.5f), Color.white);
            }
            DrawCarRear(c, w * 0.5f, h * 0.7f, h * 0.2f);
            return c.ToTexture();
        });

        /// <summary>A steering wheel: dark grip ring, three spokes and a hub, with a soft highlight.</summary>
        public static Texture2D Wheel(int s) => Cached($"wheel{s}", () =>
        {
            var c = new Canvas(s, s); float m = s / 2f;
            c.Fill(Ring(m, m, m * 0.82f, m * 0.3f), new Color(0.2f, 0.23f, 0.32f));
            c.Fill(Ring(m, m, m * 0.88f, m * 0.05f), new Color(0.55f, 0.6f, 0.72f));
            c.Fill(Seg(m * 0.2f, m, m * 1.8f, m, m * 0.07f), new Color(0.2f, 0.23f, 0.32f)); c.Fill(Seg(m, m, m, m * 1.82f, m * 0.07f), new Color(0.2f, 0.23f, 0.32f));
            c.Fill(Circle(m, m, m * 0.2f), new Color(0.3f, 0.34f, 0.45f)); c.Fill(Circle(m, m, m * 0.12f), new Color(0.15f, 0.17f, 0.25f));
            return c.ToTexture();
        });

        /// <summary>The soft blue gradient behind every first-launch screen.</summary>
        public static Texture2D OnboardBg(int w, int h) => Cached($"obg{w}x{h}", () =>
        {
            var c = new Canvas(w, h);
            for (int y = 0; y < h; y++) c.Fill(Rect(0, 0, w, h), Color.Lerp(new Color(0.08f, 0.2f, 0.45f), new Color(0.02f, 0.05f, 0.15f), Mathf.Pow(y / (float)h, 0.8f)), 0, y, w, y + 1);
            return c.ToTexture();
        });

        public static Texture2D RoadBanner(int w, int h) => Cached($"road{w}x{h}", () =>
        {
            var c = new Canvas(w, h);
            for (int y = 0; y < h; y++) c.Fill(Rect(0, 0, w, h), Color.Lerp(new Color(0.32f, 0.62f, 0.95f), new Color(0.78f, 0.9f, 0.99f), y / (float)h), 0, y, w, y + 1);
            float horizon = h * 0.52f;
            c.Fill(Rect(0, horizon, w, h), new Color(0.35f, 0.7f, 0.3f), 0, (int)horizon, w, h);
            for (int i = 0; i < 9; i++)   // trees on both sides
            {
                float tx = i < 5 ? w * (0.04f + i * 0.09f) : w * (0.62f + (i - 5) * 0.09f), ty = horizon - h * 0.06f, tr = h * (0.14f + 0.02f * (i % 3));
                c.Fill(Circle(tx, ty, tr), new Color(0.12f, 0.45f, 0.2f), (int)(tx - tr) - 1, (int)(ty - tr) - 1, (int)(tx + tr) + 1, (int)(ty + tr) + 1);
                c.Fill(Circle(tx + tr * 0.3f, ty - tr * 0.2f, tr * 0.7f), new Color(0.18f, 0.55f, 0.25f), (int)(tx - tr) - 1, (int)(ty - tr) - 1, (int)(tx + tr) + 1, (int)(ty + tr) + 1);
            }
            float vx = w * 0.62f;
            c.Fill(Tri(vx, horizon, w * 0.28f, h, w * 0.98f, h), new Color(0.32f, 0.35f, 0.4f), (int)(w * 0.28f) - 2, (int)horizon - 2, w, h);
            for (int i = 0; i < 6; i++)   // centre dashes
            {
                float t0 = i / 6f, t1 = t0 + 0.07f;
                float y0 = horizon + (h - horizon) * (t0 * t0), y1 = horizon + (h - horizon) * (t1 * t1), x0 = vx + (w * 0.63f - vx) * (t0 * t0), x1 = vx + (w * 0.63f - vx) * (t1 * t1);
                c.Fill(Seg(x0, y0, x1, y1, 1f + t1 * 3f), Color.white, (int)(w * 0.28f), (int)horizon - 2, w, h);
            }
            float cx = vx + (w * 0.63f - vx) * 0.12f, cy = horizon + (h - horizon) * 0.5f, cs = h * 0.22f;   // the car
            c.Fill(RoundBox(cx, cy, cs * 1.1f, cs * 0.5f, cs * 0.2f), new Color(0.1f, 0.4f, 0.95f)); c.Fill(RoundBox(cx, cy - cs * 0.42f, cs * 0.75f, cs * 0.34f, cs * 0.16f), new Color(0.08f, 0.3f, 0.8f));
            c.Fill(RoundBox(cx, cy - cs * 0.42f, cs * 0.62f, cs * 0.24f, cs * 0.1f), new Color(0.75f, 0.88f, 1f));
            c.Fill(RoundBox(cx - cs * 0.75f, cy - cs * 0.05f, cs * 0.18f, cs * 0.1f, 2), new Color(0.95f, 0.2f, 0.2f)); c.Fill(RoundBox(cx + cs * 0.75f, cy - cs * 0.05f, cs * 0.18f, cs * 0.1f, 2), new Color(0.95f, 0.2f, 0.2f));
            c.Fill(Circle(cx - cs * 0.7f, cy + cs * 0.5f, cs * 0.2f), new Color(0.07f, 0.08f, 0.11f)); c.Fill(Circle(cx + cs * 0.7f, cy + cs * 0.5f, cs * 0.2f), new Color(0.07f, 0.08f, 0.11f));
            for (int x = 0; x < w * 0.62f; x++)   // fade into the dark background on the left, so the title reads
            {
                float a = Mathf.Clamp01(1f - x / (w * 0.62f)); a = a * a;
                c.Fill(Rect(0, 0, w, h), new Color(0.04f, 0.07f, 0.15f, a * 0.97f), x, 0, x + 1, h);
            }
            return c.ToTexture();
        });

        /// <summary>A circular progress ring: a dim track and a bright arc from the top, clockwise, covering <paramref name="frac"/> of the circle.</summary>
        public static Texture2D ProgressRing(int s, float frac, Color fill, Color track) => Cached($"pring{s}{Mathf.RoundToInt(frac * 200)}{fill}{track}", () =>
        {
            var c = new Canvas(s, s); float cx = s / 2f, cy = s / 2f, r = s * 0.4f, t = s * 0.12f;
            c.Fill(Ring(cx, cy, r, t), track);
            float sweep = Mathf.Clamp01(frac) * 360f;
            if (sweep > 0.5f)
            {
                var ring = Ring(cx, cy, r, t);
                c.Fill((x, y) => { float ang = (Mathf.Atan2(y - cy, x - cx) * Mathf.Rad2Deg + 90f + 360f) % 360f; return ang <= sweep ? ring(x, y) : 1000f; }, fill);
                float a0 = -90f * Mathf.Deg2Rad, a1 = (-90f + sweep) * Mathf.Deg2Rad;   // round the two ends
                c.Fill(Circle(cx + r * Mathf.Cos(a0), cy + r * Mathf.Sin(a0), t / 2f), fill);
                c.Fill(Circle(cx + r * Mathf.Cos(a1), cy + r * Mathf.Sin(a1), t / 2f), fill);
            }
            return c.ToTexture();
        });

        // ---------------- the skyline banner ----------------
        public static Texture2D Banner(int w, int h) => Cached($"banner{w}x{h}", () =>
        {
            var c = new Canvas(w, h);
            var left = new Color(0.05f, 0.10f, 0.24f); var right = new Color(0.12f, 0.30f, 0.62f);
            for (int x = 0; x < w; x++) c.Fill(Rect(0, 0, w, h), Color.Lerp(left, right, Mathf.Pow(x / (float)w, 0.8f)), x, 0, x + 1, h);
            var sil = new Color(0.07f, 0.13f, 0.30f, 0.92f);
            float baseY = h * 0.98f;
            int seed = 7;
            for (float x = w * 0.46f; x < w; x += 14 + (seed * 5) % 13)
            {
                seed = (seed * 31 + 11) % 97;
                float bh = h * (0.22f + (seed % 40) / 100f), bw = 12 + seed % 18;
                c.Fill(Rect(x, baseY - bh, x + bw, baseY), sil, (int)x - 1, (int)(baseY - bh) - 1, (int)(x + bw) + 2, h);
                if (seed % 5 == 0) c.Fill(Tri(x, baseY - bh, x + bw, baseY - bh, x + bw / 2f, baseY - bh - 16), sil, (int)x - 1, (int)(baseY - bh) - 18, (int)(x + bw) + 2, (int)(baseY - bh) + 2);
            }
            float tx = w * 0.745f;   // Big Ben
            c.Fill(Rect(tx - 14, baseY - h * 0.78f, tx + 14, baseY), sil, (int)tx - 16, (int)(baseY - h * 0.78f) - 1, (int)tx + 16, h);
            c.Fill(Tri(tx - 16, baseY - h * 0.78f, tx + 16, baseY - h * 0.78f, tx, baseY - h * 0.98f), sil, (int)tx - 18, 0, (int)tx + 18, (int)(baseY - h * 0.78f) + 2);
            c.Fill(Circle(tx, baseY - h * 0.64f, 9), new Color(0.75f, 0.85f, 1f, 0.9f), (int)tx - 11, (int)(baseY - h * 0.64f) - 11, (int)tx + 11, (int)(baseY - h * 0.64f) + 11);
            float ex = w * 0.915f, ey = h * 0.55f, er = h * 0.5f;   // the London Eye
            int ex0 = (int)(ex - er) - 4, ey0 = (int)(ey - er) - 4, ex1 = (int)(ex + er) + 4, ey1 = Mathf.Min(h, (int)(ey + er) + 4);
            c.Fill(Ring(ex, ey, er, 3), sil, ex0, ey0, ex1, ey1);
            for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; c.Fill(Seg(ex, ey, ex + er * Mathf.Cos(a), ey + er * Mathf.Sin(a), 1.2f), sil, ex0, ey0, ex1, ey1); }
            c.Fill(Tri(ex, ey, ex - er * 0.5f, baseY, ex + er * 0.5f, baseY), new Color(0.07f, 0.13f, 0.30f, 0.7f), ex0, (int)ey - 2, ex1, h);
            return c.ToTexture();
        });
    }
}
