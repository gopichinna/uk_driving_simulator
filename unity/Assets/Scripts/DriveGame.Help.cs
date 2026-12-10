using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>"How to play": the short help pages (strings/en/help.json), opened from Settings.</summary>
    public sealed partial class DriveGame
    {
        private int _helpPage;
        private bool _helpFromDrive;

        private void DrawHelp(float W, float H)
        {
            KitBackground(W, H);
            var pages = new System.Collections.Generic.List<LToLocal.Rules.HelpPages.Page>(Help.Pages);
            pages.AddRange(Judging.Pages); // how you are judged: minor, serious and dangerous faults, stars, the mock test
            if (KitTopBar(W, H, "How to Play", "book", out _)) { if (_helpFromDrive) { _helpFromDrive = false; SetMode(Mode.Driving); } else SetMode(Mode.Settings); }
            float x = W * 0.06f, w = W * 0.88f;
            var card = new Rect(x, H * 0.16f, w, H * 0.54f);
            KitCard(card, H);
            if (pages.Count == 0)
            {
                GUI.Label(card, Ui.Get("help.no_help_pages_found", "No help pages found."), KitText(H, 0.034f, Color.white, false, TextAnchor.MiddleCenter));
            }
            else
            {
                _helpPage = Mathf.Clamp(_helpPage, 0, pages.Count - 1);
                var p = pages[_helpPage];
                GUI.Label(new Rect(card.x + 30, card.y + 14, card.width - 60, H * 0.08f), p.Title, KitText(H, 0.05f, Color.white, true));
                float size = 0.032f, avail = card.height - H * 0.12f;
                while (size > 0.022f && KitText(H, size, Color.white, false, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(p.Body), card.width - 60) > avail) size -= 0.002f;
                GUI.Label(new Rect(card.x + 30, card.y + H * 0.11f, card.width - 60, avail), p.Body, KitText(H, size, new Color(1f, 1f, 1f, 0.92f), false, TextAnchor.UpperLeft, true));
                // Page dots.
                float d = H * 0.018f, gap = d * 1.7f, x0 = W * 0.5f - (pages.Count * gap) / 2f + (gap - d) / 2f;
                for (int i = 0; i < pages.Count; i++) Pic(new Rect(x0 + i * gap, card.yMax + H * 0.025f, d, d), UiArt.Disc((int)d + 1, i == _helpPage ? Teal : new Color(1f, 1f, 1f, 0.3f)));
                GUI.Label(new Rect(x, card.yMax + H * 0.05f, w, H * 0.05f), $"Page {_helpPage + 1} of {pages.Count}", KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.65f), false, TextAnchor.MiddleCenter));
            }
            float bw = W * 0.22f, bh = H * 0.1f, by = H * 0.83f;
            if (_helpPage > 0 && KitButton(new Rect(x, by, bw, bh), Ui.Get("nav.previous", "Previous"), H, false, "back")) _helpPage--;
            if (KitButton(new Rect(W * 0.5f - bw * 0.8f, by, bw * 1.6f, bh), Ui.Get("settings.show_welcome", "Show welcome again"), H, false)) { PlayerPrefs.SetInt(FirstRunKey, 0); StartFirstRun(); }
            if (pages.Count > 0 && _helpPage < pages.Count - 1 && KitButton(new Rect(x + w - bw, by, bw, bh), Ui.Get("nav.next", "Next"), H, true, "play")) _helpPage++;
        }
    }
}
