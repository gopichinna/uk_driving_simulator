using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>How a purchase happens. The beta uses <see cref="LocalPurchaseProvider"/> (nothing is charged); the store release will plug in RevenueCat here.</summary>
    public interface IPurchaseProvider
    {
        void Purchase(System.Action<bool> done);
        void Restore(System.Action<bool> done);
    }

    public sealed class LocalPurchaseProvider : IPurchaseProvider
    {
        public const string Key = "full_licence_purchased";
        public static bool Owned { get => PlayerPrefs.GetInt(Key, 0) == 1; set { PlayerPrefs.SetInt(Key, value ? 1 : 0); PlayerPrefs.Save(); } }
        public void Purchase(System.Action<bool> done) { Owned = true; done(true); }
        public void Restore(System.Action<bool> done) => done(Owned);
    }

    /// <summary>
    /// The Full Licence paywall (docs/01-product-spec.md section 6): what is free, what the one-off purchase opens, the price, restore purchases. Shown when a locked item is tapped.
    /// While the beta switch "Unlock all lessons" is on, nothing is locked, so this screen is only reached after switching that off in Settings.
    /// </summary>
    public sealed partial class DriveGame
    {
        private Entitlements _ent;
        private IPurchaseProvider _purchases = new LocalPurchaseProvider();
        private Mode _paywallReturn = Mode.LessonMenu;
        private string _paywallNote = "";

        private Entitlements Ent
        {
            get
            {
                _ent ??= new Entitlements();
                _ent.Purchased = LocalPurchaseProvider.Owned;
                _ent.BetaUnlockAll = LessonSession.UnlockAll;
                return _ent;
            }
        }

        private void OpenPaywall()
        {
            _paywallReturn = _mode == Mode.Paywall ? _paywallReturn : _mode;
            _paywallNote = "";
            SetMode(Mode.Paywall);
        }

        private void PaywallList(Rect r, float H, string[] lines, Color tick, Color text, float size)
        {
            float rowH = r.height / lines.Length;
            for (int i = 0; i < lines.Length; i++)
            {
                float cy = r.y + i * rowH, d = H * 0.036f;
                Pic(new Rect(r.x, cy + rowH / 2f - d / 2f, d, d), UiArt.Disc((int)d, tick));
                KitIcon(new Rect(r.x + d * 0.2f, cy + rowH / 2f - d * 0.3f, d * 0.6f, d * 0.6f), "check", Navy);
                GUI.Label(new Rect(r.x + d * 1.5f, cy, r.width - d * 1.5f, rowH), lines[i], KitText(H, size, text, false, TextAnchor.MiddleLeft, true));
            }
        }

        private void DrawPaywall(float W, float H)
        {
            KitBackground(W, H);
            if (KitTopBar(W, H, "Full Licence", "star", out _)) SetMode(_paywallReturn);
            float x = W * 0.05f, w = W * 0.9f, y = H * 0.15f, gap = W * 0.016f, cw = (w - gap) / 2f, ch = H * 0.6f;
            // Free.
            var free = new Rect(x, y, cw, ch);
            KitCard(free, H);
            GUI.Label(new Rect(free.x + 30, free.y + 14, free.width - 60, H * 0.075f), "Free to try", KitText(H, 0.048f, Color.white, true));
            PaywallList(new Rect(free.x + 30, free.y + H * 0.1f, free.width - 60, ch - H * 0.12f), H, new[]
            {
                "The controls tutorial", "Your first 3 lessons", $"{Ent.FreeTheorySets} theory tests", $"{Ent.FreeSignGroups} sign groups and {Ent.FreeRuleTopics} rule topics", $"{Ent.FreeHazardClips} hazard clips",
                "Flash-cards, puzzles and the glossary", $"{Ent.FreeDriveSecondsPerDay / 60} minutes of free drive a day",
            }, new Color(0.4f, 0.92f, 0.62f), new Color(1f, 1f, 1f, 0.92f), 0.03f);
            // Full Licence.
            var full = new Rect(free.xMax + gap, y, cw, ch);
            Pic(full, UiArt.Tile((int)full.width / 2, (int)full.height / 2, new Color(0.5f, 0.42f, 0.9f), new Color(0.3f, 0.25f, 0.68f), H * 0.03f));
            GUI.Label(new Rect(full.x + 30, full.y + 14, full.width * 0.6f, H * 0.075f), "Full Licence", KitText(H, 0.048f, Color.white, true));
            GUI.Label(new Rect(full.xMax - 30 - full.width * 0.38f, full.y + 10, full.width * 0.38f, H * 0.09f), Ent.PriceText, KitText(H, 0.06f, Color.white, true, TextAnchor.MiddleRight));
            GUI.Label(new Rect(full.x + 30, full.y + H * 0.085f, full.width - 60, H * 0.045f), "One payment. No subscription. No ads.", KitText(H, 0.025f, new Color(1f, 1f, 1f, 0.85f)));
            PaywallList(new Rect(full.x + 30, full.y + H * 0.14f, full.width - 60, ch - H * 0.16f), H, new[]
            {
                "Every lesson and stage", "The mock driving test with the examiner", "All theory tests", "All signs and rules", "All hazard clips and the hazard test", "Unlimited free drive", "Any city added later",
            }, Color.white, Color.white, 0.03f);
            if (_paywallNote.Length > 0) GUI.Label(new Rect(x, y + ch + H * 0.01f, w, H * 0.05f), _paywallNote, KitText(H, 0.028f, TqGold, true, TextAnchor.MiddleCenter));
            float bw = W * 0.21f, bh = H * 0.1f, by = H - bh - H * 0.03f;
            if (KitButton(new Rect(x, by, bw, bh), "Not now", H, false, "back")) SetMode(_paywallReturn);
            if (KitButton(new Rect(x + bw + W * 0.015f, by, bw * 1.15f, bh), "Restore purchase", H, false))
                _purchases.Restore(ok => { _paywallNote = ok ? "Restored." : "No purchase found on this account."; if (ok) SetMode(_paywallReturn); });
            if (KitButton(new Rect(x + w - bw * 1.5f, by, bw * 1.5f, bh), $"Unlock for {Ent.PriceText}", H, true, "star"))
                _purchases.Purchase(ok => { _paywallNote = ok ? "Unlocked. Thank you. (Beta: no money was taken.)" : "The purchase did not go through."; if (ok) { SetMode(_paywallReturn); } });
        }
    }
}
