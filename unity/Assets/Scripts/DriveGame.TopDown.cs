using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>2D top-down vehicles for the "Who goes first?" junction picture, drawn from rounded tiles and discs and turned with the GUI matrix.</summary>
    public sealed partial class DriveGame
    {
        private Rect _tdBounds;   // the diagram box: labels are kept inside it (zero = no clamp)

        /// <summary>(width, length) in pixels of a vehicle kind when a car is u pixels long.</summary>
        private static Vector2 TdSize(string kind, float u)
        {
            switch (kind)
            {
                case "van": return new Vector2(0.6f * u, 1.2f * u);
                case "ambulance": return new Vector2(0.6f * u, 1.2f * u);
                case "lorry": return new Vector2(0.62f * u, 1.6f * u);
                case "bus": return new Vector2(0.64f * u, 1.7f * u);
                case "cyclist": return new Vector2(0.22f * u, 0.8f * u);
                case "pedestrian": return new Vector2(0.45f * u, 0.4f * u);
                default: return new Vector2(0.55f * u, 1.0f * u);
            }
        }

        /// <summary>A sensible body colour for a kind when the road user's id gives none (e.g. "bus", "lorry").</summary>
        private static Color TdKindColour(string kind)
        {
            switch (kind)
            {
                case "bus": return new Color(0.85f, 0.2f, 0.2f);
                case "lorry": return new Color(0.9f, 0.6f, 0.2f);
                case "van": return new Color(0.9f, 0.9f, 0.92f);
                case "ambulance": return Color.white;
                case "cyclist": return new Color(0.2f, 0.7f, 0.5f);
                case "pedestrian": return new Color(0.95f, 0.55f, 0.2f);
                default: return new Color(0.9f, 0.75f, 1f);
            }
        }

        private static Color TdParkedColour(int i)
        {
            switch (i % 3)
            {
                case 0: return new Color(0.75f, 0.3f, 0.3f);
                case 1: return new Color(0.35f, 0.5f, 0.7f);
                default: return new Color(0.8f, 0.75f, 0.6f);
            }
        }

        private static Color Lighter(Color k, float t) { var m = Color.Lerp(k, Color.white, t); m.a = k.a; return m; }

        // A rounded rectangle, x/y/w/h in pixels relative to the vehicle centre c (before the GUI matrix turns it).
        private static void TdPart(Vector2 c, float x, float y, float w, float h, Color col, float rad)
        {
            int tw = Mathf.Max(8, Mathf.RoundToInt(w / 4f) * 4), th = Mathf.Max(8, Mathf.RoundToInt(h / 4f) * 4);
            var bottom = new Color(col.r * 0.82f, col.g * 0.82f, col.b * 0.82f, col.a);
            var t = UiArt.Tile(tw, th, col, bottom, Mathf.Round(Mathf.Min(tw, th) * rad));
            GUI.DrawTexture(new Rect(c.x + x, c.y + y, w, h), t, ScaleMode.StretchToFill, true);
        }

        private static void TdDot(Vector2 c, float x, float y, float d, Color col)
        {
            int s = Mathf.Max(6, Mathf.RoundToInt(d / 2f) * 2);
            GUI.DrawTexture(new Rect(c.x + x - d / 2, c.y + y - d / 2, d, d), UiArt.Disc(s, col), ScaleMode.StretchToFill, true);
        }

        /// <summary>Draws one road user seen from above inside box (box's shorter side is the length of a car), pointing along heading (screen direction, y down). parked dims it and swaps the headlights for hazard dots. A non-empty label goes under it, kept inside _tdBounds.</summary>
        private void DrawTopDownVehicle(Rect box, string kind, Color body, Vector2 heading, bool parked, string label)
        {
            float u = Mathf.Min(box.width, box.height);
            if (heading.sqrMagnitude < 0.0001f) heading = new Vector2(0, -1);
            heading.Normalize();
            Vector2 c = box.center;
            Vector2 sz = TdSize(kind, u);
            float W = sz.x, L = sz.y;
            float a = parked ? 0.6f : 1f;
            Color Cl(Color k) => new Color(k.r, k.g, k.b, k.a * a);
            var wheel = Cl(new Color(0.08f, 0.08f, 0.1f));
            var glass = Cl(new Color(0.1f, 0.15f, 0.22f));
            var light = Cl(new Color(1f, 0.92f, 0.45f));
            var amber = Cl(new Color(1f, 0.65f, 0.1f));
            var outline = new Color(0f, 0f, 0f, parked ? 0.55f : 0.4f);
            body = Cl(body);

            float angle = Mathf.Atan2(heading.x, -heading.y) * Mathf.Rad2Deg;   // 0 = pointing up the screen, 90 = right
            var old = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, c);
            float hw = W / 2, hl = L / 2;
            bool wheeled = kind != "cyclist" && kind != "pedestrian";
            if (wheeled)
            {
                float ww = 0.09f * u, wh = 0.2f * u;
                float[] ys = kind == "lorry" ? new[] { -0.36f * u, 0.3f * u, 0.55f * u } : kind == "bus" ? new[] { -0.55f * u, 0.5f * u } : new[] { -0.28f * L, 0.28f * L };
                foreach (float y in ys)
                {
                    TdPart(c, -hw - ww * 0.55f, y - wh / 2, ww, wh, wheel, 0.3f);
                    TdPart(c, hw - ww * 0.45f, y - wh / 2, ww, wh, wheel, 0.3f);
                }
            }
            switch (kind)
            {
                case "van":
                case "ambulance":
                    {
                        bool amb = kind == "ambulance";
                        TdPart(c, -hw - 0.025f * u, -hl - 0.025f * u, W + 0.05f * u, L + 0.05f * u, outline, 0.3f);
                        TdPart(c, -hw, -hl, W, L, amb ? Cl(Color.white) : body, 0.22f);
                        TdPart(c, -hw * 0.82f, -hl + 0.1f * u, W * 0.82f, 0.15f * u, glass, 0.3f);          // windscreen
                        if (amb)
                        {
                            TdPart(c, -hw, -0.02f * u, W, 0.1f * u, Cl(new Color(0.85f, 0.1f, 0.1f)), 0.1f);   // red stripe across the roof
                            TdPart(c, -0.04f * u, -0.17f * u, 0.08f * u, 0.4f * u, Cl(new Color(0.85f, 0.1f, 0.1f)), 0.1f);
                            if (!parked) TdDot(c, 0, -hl + 0.32f * u, 0.1f * u, new Color(0.3f, 0.55f, 1f));      // tiny blue light
                        }
                        else TdPart(c, -hw * 0.78f, -hl + 0.32f * u, W * 0.78f, L - 0.42f * u, Lighter(body, 0.35f), 0.15f);   // cargo roof panel
                        break;
                    }
                case "lorry":
                    {
                        float cab = 0.5f * u;
                        TdPart(c, -hw * 0.95f - 0.025f * u, -hl + cab - 0.02f * u, W * 0.95f + 0.05f * u, L - cab + 0.05f * u, outline, 0.1f);
                        TdPart(c, -hw * 0.95f, -hl + cab, W * 0.95f, L - cab, Cl(new Color(0.82f, 0.84f, 0.88f)), 0.08f);   // box trailer
                        TdPart(c, -hw - 0.025f * u, -hl - 0.025f * u, W + 0.05f * u, cab + 0.05f * u, outline, 0.3f);
                        TdPart(c, -hw, -hl, W, cab, body, 0.3f);                                                              // cab
                        TdPart(c, -hw * 0.8f, -hl + 0.08f * u, W * 0.8f, 0.14f * u, glass, 0.3f);
                        break;
                    }
                case "bus":
                    {
                        TdPart(c, -hw - 0.025f * u, -hl - 0.025f * u, W + 0.05f * u, L + 0.05f * u, outline, 0.2f);
                        TdPart(c, -hw, -hl, W, L, body, 0.2f);
                        TdPart(c, -hw * 0.82f, -hl + 0.06f * u, W * 0.82f, 0.13f * u, glass, 0.3f);                           // windscreen
                        TdPart(c, -0.12f * u, -hl + 0.24f * u, 0.24f * u, L - 0.34f * u, Lighter(body, 0.3f), 0.2f);   // roof stripe
                        int slots = 6; float step = (L - 0.4f * u) / slots;
                        for (int i = 0; i < slots; i++)
                        {
                            float y = -hl + 0.24f * u + i * step;
                            TdPart(c, -hw + 0.03f * u, y, 0.07f * u, step * 0.7f, glass, 0.3f);
                            TdPart(c, hw - 0.10f * u, y, 0.07f * u, step * 0.7f, glass, 0.3f);
                        }
                        break;
                    }
                case "cyclist":
                    {
                        float wl = 0.3f * u;
                        TdPart(c, -0.035f * u, -hl, 0.07f * u, wl, wheel, 0.5f);                                              // front wheel
                        TdPart(c, -0.035f * u, hl - wl, 0.07f * u, wl, wheel, 0.5f);                                          // back wheel
                        TdPart(c, -0.02f * u, -hl + wl * 0.7f, 0.04f * u, L - wl * 1.4f, Cl(new Color(0.55f, 0.55f, 0.6f)), 0.5f);   // frame
                        TdPart(c, -0.17f * u, -hl + 0.1f * u, 0.34f * u, 0.04f * u, wheel, 0.5f);                             // handlebars
                        TdPart(c, -0.15f * u, -0.1f * u, 0.3f * u, 0.16f * u, body, 0.5f);                                    // shoulders
                        TdDot(c, 0, -0.02f * u, 0.17f * u, Cl(new Color(0.3f, 0.3f, 0.4f)));                                  // helmet
                        break;
                    }
                case "pedestrian":
                    {
                        TdPart(c, -0.2f * u, -0.1f * u, 0.4f * u, 0.2f * u, body, 0.5f);                                      // shoulders
                        TdDot(c, 0, 0, 0.2f * u, Cl(new Color(0.35f, 0.25f, 0.2f)));                                          // head
                        if (!parked)
                        {
                            TdPart(c, -0.025f * u, -0.46f * u, 0.05f * u, 0.22f * u, Cl(Color.white), 0.5f);                  // small walking arrow
                            TdDot(c, 0, -0.5f * u, 0.14f * u, Cl(Color.white));
                        }
                        break;
                    }
                default:   // car
                    {
                        TdPart(c, -hw - 0.025f * u, -hl - 0.025f * u, W + 0.05f * u, L + 0.05f * u, outline, 0.3f);
                        TdPart(c, -hw, -hl, W, L, body, 0.3f);
                        TdPart(c, -hw * 0.78f, -hl + 0.2f * L, W * 0.78f, 0.14f * L, glass, 0.3f);                            // windscreen
                        TdPart(c, -hw * 0.78f, hl - 0.28f * L, W * 0.78f, 0.1f * L, glass, 0.3f);                             // rear window
                        break;
                    }
            }
            if (wheeled)
            {
                if (parked)
                {
                    TdDot(c, -hw * 0.7f, hl - 0.05f * u, 0.07f * u, amber);                                                   // hazard dots at the back
                    TdDot(c, hw * 0.7f, hl - 0.05f * u, 0.07f * u, amber);
                }
                else
                {
                    TdDot(c, -hw * 0.65f, -hl + 0.04f * u, 0.09f * u, light);                                                 // headlights
                    TdDot(c, hw * 0.65f, -hl + 0.04f * u, 0.09f * u, light);
                }
            }
            GUI.matrix = old;

            if (string.IsNullOrEmpty(label)) return;
            float halfY = Mathf.Abs(heading.y) * hl + Mathf.Abs(heading.x) * hw;   // how far the turned vehicle reaches below its centre
            var content = new GUIContent(label);
            int fs = Mathf.Max(10, Mathf.RoundToInt(u * 0.26f));
            var st = new GUIStyle(_smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = fs, wordWrap = false, fontStyle = FontStyle.Bold };
            var size = st.CalcSize(content);
            float maxW = _tdBounds.width > 0 ? _tdBounds.width - 4 : Screen.width;
            while (size.x > maxW && fs > 9) { fs--; st.fontSize = fs; size = st.CalcSize(content); }
            float lw = size.x + 8, lh = size.y + 2;
            float lx = c.x - lw / 2, ly = c.y + halfY + 2;
            if (_tdBounds.width > 0)
            {
                lx = Mathf.Clamp(lx, _tdBounds.x + 2, Mathf.Max(_tdBounds.x + 2, _tdBounds.xMax - lw - 2));
                ly = Mathf.Min(ly, Mathf.Max(_tdBounds.y, _tdBounds.yMax - lh - 2));
            }
            var lr = new Rect(lx, ly, lw, lh);
            Fill(lr, new Color(0f, 0f, 0f, 0.5f));
            var oc = GUI.contentColor; GUI.contentColor = Color.white;
            GUI.Label(lr, content, st);
            GUI.contentColor = oc;
        }
    }
}
