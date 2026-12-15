using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>The shared look of the redesigned screens: a dark navy background, a header with a back arrow, rounded dark cards, coloured icon tiles, chips and play buttons.</summary>
    public sealed partial class DriveGame
    {
        private static readonly Color Navy = new Color(0.04f, 0.07f, 0.15f, 1f);
        private static readonly Color CardTop = new Color(0.12f, 0.17f, 0.32f), CardBottom = new Color(0.09f, 0.13f, 0.26f), Teal = new Color(0.1f, 0.78f, 0.7f);

        private GUIStyle KitText(float H, float size, Color c, bool bold = false, TextAnchor a = TextAnchor.MiddleLeft, bool wrap = false) =>
            new GUIStyle(_textStyle) { fontSize = UiScale.Font(H, size), fontStyle = bold ? FontStyle.Bold : FontStyle.Normal, alignment = a, wordWrap = wrap, clipping = TextClipping.Clip, normal = { textColor = c } };

        private void KitBackground(float W, float H) => Fill(new Rect(0, 0, W, H), Navy);

        /// <summary>Header: a back arrow, the title, optional text on the right, and optionally the road picture behind it. Returns true if the back arrow was tapped.</summary>
        private bool KitHeader(float W, float H, string title, string right = "", bool road = false, Color? accent = null)
        {
            float hh = H * 0.19f;
            if (road) Pic(new Rect(W * 0.3f, 0, W * 0.7f, hh), UiArt.RoadBanner((int)(W * 0.7f), (int)hh));
            else if (accent.HasValue) Pic(new Rect(0, 0, W, hh), UiArt.Tile((int)W, (int)hh, accent.Value, accent.Value * 0.55f, 0f));
            float disc = H * 0.095f;
            var back = new Rect(W * 0.02f, (hh - disc) / 2f, disc, disc);
            Pic(back, UiArt.Disc((int)disc, new Color(0.1f, 0.16f, 0.3f, 0.9f)));
            Pic(new Rect(back.x + disc * 0.2f, back.y + disc * 0.2f, disc * 0.6f, disc * 0.6f), UiArt.Icon("back", 128, Color.white));
            GUI.Label(new Rect(back.xMax + W * 0.02f, 0, W * 0.6f, hh), title, KitText(H, 0.062f, Color.white, true));
            if (right.Length > 0) GUI.Label(new Rect(W * 0.55f, 0, W * 0.43f, hh * 0.5f), right, KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.9f), false, TextAnchor.MiddleRight));
            return GUI.Button(back, GUIContent.none, GUIStyle.none);
        }

        private void KitCard(Rect r, float H, bool lit = false) =>
            Pic(r, UiArt.Tile((int)r.width, (int)r.height, lit ? new Color(0.14f, 0.34f, 0.5f) : CardTop, lit ? new Color(0.1f, 0.27f, 0.42f) : CardBottom, H * 0.02f));

        /// <summary>A rounded coloured square with a white icon in it.</summary>
        private void KitIconTile(Rect r, Color colour, string icon, float H)
        {
            Pic(r, UiArt.Tile((int)r.width, (int)r.height, Color.Lerp(colour, Color.white, 0.18f), colour * 0.8f, H * 0.018f));
            Pic(new Rect(r.x + r.width * 0.2f, r.y + r.height * 0.2f, r.width * 0.6f, r.height * 0.6f), UiArt.Icon(icon, 128, Color.white));
        }

        private bool KitChip(Rect r, string text, bool selected, float H, string icon = "")
        {
            Pic(r, UiArt.Tile((int)r.width, (int)r.height, selected ? Teal : new Color(0.13f, 0.18f, 0.33f), selected ? Teal * 0.85f : new Color(0.1f, 0.15f, 0.29f), r.height * 0.45f));
            float x = r.x;
            if (icon.Length > 0) { float s = r.height * 0.5f; Pic(new Rect(r.x + r.height * 0.3f, r.y + (r.height - s) / 2f, s, s), UiArt.Icon(icon, 64, selected ? Navy : new Color(1f, 1f, 1f, 0.85f))); x += r.height * 1.05f; }
            GUI.Label(new Rect(x, r.y, r.xMax - x, r.height), text, KitText(H, r.height > H * 0.069f ? 0.026f : 0.028f, selected ? Navy : Color.white, true, icon.Length > 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter));
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private void KitPlay(Rect r, Color colour) => Pic(r, UiArt.PlayButton((int)r.width, colour));
        private void KitIcon(Rect r, string icon, Color c) => Pic(r, UiArt.Icon(icon, 128, c));

        /// <summary>A slim top bar for the lesson screens: a back arrow, an optional round icon, the title, and a teal line under it. Returns whether back was tapped; the right edge of the title goes to <paramref name="titleEnd"/>.</summary>
        private bool KitTopBar(float W, float H, string title, string icon, out float titleEnd)
        {
            float bh = H * 0.118f;
            Fill(new Rect(0, 0, W, bh), new Color(0.06f, 0.11f, 0.22f));
            Fill(new Rect(0, bh - 3f, W, 3f), Teal);
            KitIcon(new Rect(W * 0.015f, bh * 0.2f, bh * 0.6f, bh * 0.6f), "back", Color.white);
            bool back = GUI.Button(new Rect(0, 0, W * 0.07f, bh), GUIContent.none, GUIStyle.none);
            float x = W * 0.075f;
            if (icon.Length > 0)
            {
                float d = bh * 0.62f;
                Pic(new Rect(x, (bh - d) / 2f, d, d), UiArt.Disc((int)d, Teal));
                KitIcon(new Rect(x + d * 0.18f, (bh - d) / 2f + d * 0.18f, d * 0.64f, d * 0.64f), icon, Navy);
                x += d + W * 0.012f;
            }
            var st = KitText(H, 0.05f, Color.white, true);
            GUI.Label(new Rect(x, 0, W * 0.62f, bh), title, st);
            titleEnd = x + Mathf.Min(W * 0.62f, st.CalcSize(new GUIContent(title)).x) + W * 0.015f;
            return back;
        }

        /// <summary>The largest text size (a fraction of H, from <paramref name="size"/> down to 0.016) at which the text fits on one line in <paramref name="maxW"/>.</summary>
        private float KitFitSize(float H, float size, string text, float maxW, bool bold)
        {
            while (size > 0.016f && KitText(H, size, Color.white, bold).CalcSize(new GUIContent(text)).x > maxW) size -= 0.002f;
            return size;
        }

        /// <summary>A rounded card with a one-colour outline (for a selected row): the outline colour behind, the card colours inset on top.</summary>
        private void KitOutlined(Rect r, Color outline, Color top, Color bottom, float radius, float thick)
        {
            Pic(r, UiArt.Tile((int)r.width, (int)r.height, outline, outline, radius));
            var inner = new Rect(r.x + thick, r.y + thick, r.width - thick * 2f, r.height - thick * 2f);
            Pic(inner, UiArt.Tile((int)inner.width, (int)inner.height, top, bottom, Mathf.Max(1f, radius - thick)));
        }

        private void KitTint(Rect r, Color top, Color bottom, float H) => Pic(r, UiArt.Tile((int)r.width, (int)r.height, top, bottom, H * 0.02f));

        /// <summary>A big button: filled teal (primary) or an outlined dark one, with an optional icon.</summary>
        private bool KitButton(Rect r, string text, float H, bool primary, string icon = "")
        {
            if (primary) Pic(r, UiArt.Tile((int)r.width, (int)r.height, new Color(0.12f, 0.85f, 0.7f), new Color(0.08f, 0.68f, 0.58f), r.height * 0.3f));
            else { Pic(r, UiArt.Tile((int)r.width, (int)r.height, new Color(0.35f, 0.5f, 0.75f), new Color(0.35f, 0.5f, 0.75f), r.height * 0.3f)); Pic(new Rect(r.x + 3, r.y + 3, r.width - 6, r.height - 6), UiArt.Tile((int)r.width - 6, (int)r.height - 6, new Color(0.08f, 0.13f, 0.26f), new Color(0.07f, 0.11f, 0.23f), r.height * 0.27f)); }
            var st = KitText(H, 0.034f, primary ? Navy : Color.white, true, TextAnchor.MiddleCenter);
            float tw = st.CalcSize(new GUIContent(text)).x, ic = icon.Length > 0 ? r.height * 0.5f : 0f, total = tw + (ic > 0 ? ic + 14f : 0f), x0 = r.x + (r.width - total) / 2f;
            if (ic > 0) { KitIcon(new Rect(x0, r.y + (r.height - ic) / 2f, ic, ic), icon, primary ? Navy : Color.white); x0 += ic + 14f; }
            GUI.Label(new Rect(x0, r.y, tw + 10f, r.height), text, KitText(H, 0.034f, primary ? Navy : Color.white, true, TextAnchor.MiddleLeft));
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }
    }
}
