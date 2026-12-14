using System.Collections.Generic;
using LToLocal.Sim;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>
    /// The pieces of the Hazard perception hub: the first-time pop-up on Practise clips, the Help videos list (no videos yet) and the Advice and information pages.
    /// The hub rows themselves are in CategoryItems("hazard") (DriveGame.Home.cs). Text comes from content/hazard/guide/hub_pages.json (Resources/Content/hazard_hub_pages) and ui.json (hazard.hub.*, hazard.popup.*).
    /// </summary>
    public sealed partial class DriveGame
    {
        private const string HazardPopupHideKey = "hazard_popup_hide";
        private bool _hzPopup, _hzPopupDontShow;

        private struct HubPage { public string Id, Title, Description, Body; }
        private List<HubPage> _hzHelpVideos, _hzAdvicePages;

        private void LoadHazardHubPages()
        {
            _hzHelpVideos = new List<HubPage>();
            _hzAdvicePages = new List<HubPage>();
            var asset = Resources.Load<TextAsset>("Content/hazard_hub_pages");
            if (asset == null) return;
            try
            {
                var root = MiniJson.Obj(MiniJson.Parse(asset.text));
                ReadHubPages(root.Get("helpVideos") as List<object>, _hzHelpVideos);
                ReadHubPages(root.Get("advicePages") as List<object>, _hzAdvicePages);
            }
            catch (System.Exception e) { Debug.LogWarning("[LToLocal] Could not read hazard_hub_pages: " + e.Message); }
        }

        private static void ReadHubPages(List<object> src, List<HubPage> into)
        {
            if (src == null) return;
            foreach (var o in src)
            {
                if (!(o is Dictionary<string, object> d)) continue;
                string S(string k) => d.Get(k) as string ?? "";
                var p = new HubPage { Id = S("id"), Title = S("title"), Description = S("description"), Body = S("body") };
                if (p.Title.Length > 0) into.Add(p);
            }
        }

        private List<HubPage> HazardHelpVideos { get { if (_hzHelpVideos == null) LoadHazardHubPages(); return _hzHelpVideos; } }
        private List<HubPage> HazardAdvicePages { get { if (_hzAdvicePages == null) LoadHazardHubPages(); return _hzAdvicePages; } }

        /// <summary>Opens the clip list; the first time, with the four-bullet pop-up on top.</summary>
        private void OpenHazardClips()
        {
            OpenHazardMenu();
            _hzPopup = PlayerPrefs.GetInt(HazardPopupHideKey, 0) == 0;
            _hzPopupDontShow = false;
        }

        private void OpenHazardHelpVideos() { _hazScroll = Vector2.zero; SetMode(Mode.HazardHelpVideos); }
        private void OpenHazardAdvice() { _hazScroll = Vector2.zero; SetMode(Mode.HazardAdvice); }

        // ---------------- the first-time pop-up ----------------

        private void DrawHazardPopup(float W, float H)
        {
            if (!_hzPopup) return;
            GUI.enabled = true;
            Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.7f));
            var card = new Rect(W * 0.18f, H * 0.12f, W * 0.64f, H * 0.76f);
            KitCard(card, H, true);
            GUI.Label(new Rect(card.x + 30, card.y + H * 0.03f, card.width - 60, H * 0.1f), Ui.Get("hazard.popup.title", "Hazard perception clips"), KitText(H, 0.048f, Color.white, true, TextAnchor.MiddleCenter));
            var bullets = new[]
            {
                Ui.Get("hazard.popup.bullet1", "Our clips are computer-made for practice in this app."),
                Ui.Get("hazard.popup.bullet2", "Real DVSA test clips are only shown at test centres."),
                Ui.Get("hazard.popup.bullet3", "Each hazard scores 0 to 5 points; pass mark is 44 of 75."),
                Ui.Get("hazard.popup.bullet4", "Tap once when you see a hazard start to develop."),
            };
            float by0 = card.y + H * 0.15f, rowH = H * 0.1f, bx = card.x + card.width * 0.07f, bw0 = card.width * 0.86f;
            for (int i = 0; i < bullets.Length; i++)
            {
                float yy = by0 + i * rowH;
                Pic(new Rect(bx, yy + rowH * 0.3f, rowH * 0.2f, rowH * 0.2f), UiArt.Disc((int)(rowH * 0.2f), Teal));
                GUI.Label(new Rect(bx + rowH * 0.35f, yy, bw0 - rowH * 0.35f, rowH), bullets[i], KitText(H, 0.03f, new Color(1f, 1f, 1f, 0.92f), false, TextAnchor.MiddleLeft, true));
            }
            var checkRow = new Rect(card.x + card.width * 0.07f, card.y + H * 0.56f, card.width * 0.6f, H * 0.07f);
            _hzPopupDontShow = PracticeCheck(checkRow, Ui.Get("hazard.popup.dont_show_again", "Don't show again"), _hzPopupDontShow, H);
            float bw = card.width * 0.4f, bh = H * 0.09f;
            if (KitButton(new Rect(card.center.x - bw / 2f, card.yMax - bh - H * 0.04f, bw, bh), Ui.Get("hazard.popup.continue", "Continue"), H, true, "play"))
            {
                if (_hzPopupDontShow) { PlayerPrefs.SetInt(HazardPopupHideKey, 1); PlayerPrefs.Save(); }
                _hzPopup = false;
            }
        }

        // ---------------- Help videos ----------------

        private void DrawHazardHelpVideos(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, Ui.Get("hazard.hub.help_videos.title", "Help videos"), "video", out _)) OpenCategory("hazard");
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.06f), Ui.Get("hazard.hub.help_videos.subtitle", "See what a developing hazard looks like and how scoring works."), KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
            var list = HazardHelpVideos;
            var view = new Rect(x, H * 0.21f, w, H * 0.77f);
            _touchScrollRect = view;
            float cardH = H * 0.2f, gap = H * 0.014f;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 24, Mathf.Max(1, list.Count) * (cardH + gap) + 6));
            for (int i = 0; i < list.Count; i++)
            {
                var r = new Rect(0, i * (cardH + gap), w - 24, cardH);
                if (r.yMax < _hazScroll.y - 4 || r.y > _hazScroll.y + view.height + 4) continue;
                KitCard(r, H);
                float ts = cardH * 0.46f;
                KitIconTile(new Rect(r.x + cardH * 0.16f, r.y + (cardH - ts) / 2f, ts, ts), HzRed, "video", H);
                float tx = r.x + cardH * 0.16f + ts + cardH * 0.16f, chipW = W * 0.14f, tw = r.xMax - tx - chipW - cardH * 0.2f;
                GUI.Label(new Rect(tx, r.y + cardH * 0.06f, tw, cardH * 0.28f), list[i].Title, KitText(H, 0.032f, Color.white, true, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(tx, r.y + cardH * 0.36f, tw, cardH * 0.58f), list[i].Description.Replace("\n", " "), KitText(H, 0.024f, new Color(1f, 1f, 1f, 0.75f), false, TextAnchor.UpperLeft, true));
                var chip = new Rect(r.xMax - chipW - cardH * 0.12f, r.y + cardH * 0.12f, chipW, cardH * 0.24f);
                KitTint(chip, new Color(0.35f, 0.4f, 0.55f), new Color(0.28f, 0.33f, 0.48f), H);
                GUI.Label(chip, Ui.Get("hazard.hub.coming_soon", "Coming soon"), KitText(H, 0.022f, Color.white, true, TextAnchor.MiddleCenter));
            }
            GUI.EndScrollView();
            if (list.Count == 0) GUI.Label(view, "Nothing here yet.", KitText(H, 0.034f, Color.white, false, TextAnchor.MiddleCenter));
        }

        // ---------------- Advice and information ----------------

        private void DrawHazardAdvice(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, Ui.Get("hazard.hub.advice.title", "Advice and information"), "book", out _)) OpenCategory("hazard");
            float x = W * 0.05f, w = W * 0.9f;
            GUI.Label(new Rect(x, H * 0.135f, w, H * 0.06f), Ui.Get("hazard.hub.advice.subtitle", "Read official scoring rules and common mistakes to avoid."), KitText(H, 0.026f, new Color(1f, 1f, 1f, 0.8f), false, TextAnchor.UpperLeft, true));
            var list = HazardAdvicePages;
            var view = new Rect(x, H * 0.21f, w, H * 0.77f);
            _touchScrollRect = view;
            float rowH = H * 0.11f, gap = H * 0.014f;
            _hazScroll = GUI.BeginScrollView(view, _hazScroll, new Rect(0, 0, w - 24, Mathf.Max(1, list.Count) * (rowH + gap) + 6));
            for (int i = 0; i < list.Count; i++)
            {
                var r = new Rect(0, i * (rowH + gap), w - 24, rowH);
                if (r.yMax < _hazScroll.y - 4 || r.y > _hazScroll.y + view.height + 4) continue;
                if (TqMenuRow(r, (i + 1).ToString(), HzRed, list[i].Title, "", "", false, H)) OpenTextPage(list[i].Title, list[i].Body, Mode.HazardAdvice);
            }
            GUI.EndScrollView();
            if (list.Count == 0) GUI.Label(view, "Nothing here yet.", KitText(H, 0.034f, Color.white, false, TextAnchor.MiddleCenter));
        }
    }
}
