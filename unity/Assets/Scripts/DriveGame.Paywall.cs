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

        private void DrawPaywall(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0.05f, 0.06f, 0.08f, 0.98f));
            float x = W * 0.1f, w = W * 0.8f, y = H * 0.04f;
            GUI.Label(new Rect(x, y, w, H * 0.09f), "Full Licence", _bigStyle);
            y += H * 0.1f;
            string text =
                $"Free: the controls tutorial, your first 3 lessons, {Ent.FreeTheorySets} theory tests, {Ent.FreeSignGroups} sign groups, {Ent.FreeRuleTopics} rule topics, {Ent.FreeHazardClips} hazard clips, flash-cards, puzzles, the glossary, and {Ent.FreeDriveSecondsPerDay / 60} minutes of free drive a day.\n\n" +
                "Full Licence opens everything: every lesson and stage, the mock driving test with the examiner, all theory tests, all signs and rules, all hazard clips and the hazard test, unlimited free drive, and any city added later.\n\n" +
                "One payment. No subscription. No ads.";
            float th = _textStyle.CalcHeight(new GUIContent(text), w);
            GUI.Label(new Rect(x, y, w, th), text, _textStyle);
            y += th + H * 0.03f;
            if (_paywallNote.Length > 0) GUI.Label(new Rect(x, y, w, H * 0.08f), _paywallNote, _smallStyle);
            float bw = W * 0.28f, bh = H * 0.1f, by = H - bh - H * 0.05f;
            if (GUI.Button(new Rect(W * 0.5f - bw * 1.6f, by, bw, bh), $"Unlock for {Ent.PriceText}", _buttonStyle))
                _purchases.Purchase(ok => { _paywallNote = ok ? "Unlocked. Thank you. (Beta: no money was taken.)" : "The purchase did not go through."; if (ok) { SetMode(_paywallReturn); } });
            if (GUI.Button(new Rect(W * 0.5f - bw * 0.5f, by, bw, bh), "Restore purchase", _buttonStyle))
                _purchases.Restore(ok => { _paywallNote = ok ? "Restored." : "No purchase found on this account."; if (ok) SetMode(_paywallReturn); });
            if (GUI.Button(new Rect(W * 0.5f + bw * 0.6f, by, bw, bh), "Not now", _buttonStyle)) SetMode(_paywallReturn);
        }
    }
}
