# Paywall & Price Wording Review (R96.1)

Review of `unity/Assets/Scripts/DriveGame.Paywall.cs` against Google Play and Apple App Store rules for paid unlocks.

## 1. Findings & Required Changes

1. **Future-content promise ("and any city added later"):** Store guidelines forbid selling unbuilt future content as guaranteed. **Change:** remove `"and any city added later"` and shorten the paragraph to `<= 25` words.
2. **"No ads." claim:** Accurate for v1 because optional rewarded ads are off. If rewarded ads are ever enabled later, remove `"No ads."` before shipping.
3. **Price & restore clarity:** `"Unlock for £14.99"` and `"Restore purchase"` are clear; add `"One-off payment."` in the body so users know there is no subscription.
4. **Beta notice:** Keep `"(Beta: no money was taken.)"` on the test unlock confirmation while `LocalPurchaseProvider` is active.

## 2. Replacement Copy (<= 25 words per paragraph, CEFR B1)

- **Paragraph 1 (24 words):**
  `Free: the controls tutorial, your first 3 lessons, all signs, the Highway Code, flash-cards, puzzles, 2 theory tests and 3 hazard clips.`
- **Paragraph 2 (20 words):**
  `Full Licence opens every lesson, stage test, mock driving test, all theory tests, all hazard clips, and the hazard test.`
- **Paragraph 3 (6 words):**
  `One-off £14.99 payment. No subscription. No ads.`

### `en-XA` Pseudolocalised Copy
- **Paragraph 1:** `[Ƒŕéé: ţĥé çőñţŕőļš ţûţőŕîåļ, ýőûŕ ƒîŕšţ 3 ļéššőñš, åļļ šîğñš, ţĥé Ĥîğĥŵåý Çőðé, ƒļåšĥ-çåŕðš, þûžžļéš, 2 ţĥéőŕý ţéšţš åñð 3 ĥåžåŕð çļîþš. ───]`
- **Paragraph 2:** `[Ƒûļļ Ļîçéñçé őþéñš éṽéŕý ļéššőñ, šţåğé ţéšţ, ɱőçķ ðŕîṽîñğ ţéšţ, åļļ ţĥéőŕý ţéšţš, åļļ ĥåžåŕð çļîþš, åñð ţĥé ĥåžåŕð ţéšţ. ──]`
- **Paragraph 3:** `[Őñé-őƒƒ £14.99 þåýɱéñţ. Ñő šûþšçŕîþţîőñ. Ñő åðš. ─]`
