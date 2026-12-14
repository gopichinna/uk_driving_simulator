# Launch Readiness Report (R103.5)

Honest pre-release checklist across content, engineering, legal/store, and owner actions before public Google Play / App Store launch.

| Area | Owner | Status | Evidence / Open Gap |
|---|---|---|---|
| **Content freeze** | Hydrogen | Done | [content-freeze.md](../store/content-freeze.md) (0 unverified rules, 0 placeholders) |
| **Sign pictures & credits** | Hydrogen | Done | [dft-sign-images-licence.md](dft-sign-images-licence.md) & [sign-image-qa.md](sign-image-qa.md) (307/307 signs, 0 QA issues) |
| **Privacy policy & Data Safety** | Hydrogen / Owner | Done (content) | [privacy.md](../store/privacy.md) & [data-safety.md](../store/data-safety.md) (owner items listed in [needs-owner.md](needs-owner.md)) |
| **Paywall review (£14.99)** | Hydrogen / Claude | Done | [paywall-review.md](../store/paywall-review.md) & `DriveGame.Paywall.cs` (test purchase works; `UnlockAll` default off needed for release) |
| **18+ age gate** | Claude / Hydrogen | Done | [first-run-screens.md](first-run-screens.md) & `DriveGame.FirstRun.cs` (local-only check) |
| **Beta tester guide** | Hydrogen | Done | [tester-guide.md](../beta/tester-guide.md) & [OWNER_TEST_LIST.md](../OWNER_TEST_LIST.md) |
| **Store listing text & screenshots** | Hydrogen / Owner | Done (copy) | [listing-en-GB.md](../store/listing-en-GB.md), [listing-ios.md](../store/listing-ios.md), [screenshot-steps.md](../store/screenshot-steps.md) (real phone screenshots in [needs-owner.md](needs-owner.md)) |
| **Play Console & IAP product** | Owner | Not started | Create Google Play Console / App Store Connect product for £14.99 one-off unlock |
| **RevenueCat API keys** | Owner / Claude | Blocked | Waiting on Play Console / App Store Connect product IDs + RevenueCat keys |
| **Signing key & release build** | Owner / Claude | Not started | [RELEASE_BUILD.md](../RELEASE_BUILD.md) (upload keystore + IL2CPP AAB release build) |
| **ADI instructor review** | Owner | Not started | [review-sheet.md](../adi-review/review-sheet.md) & [thresholds.md](../adi-review/thresholds.md) awaiting ADI sign-off |
| **Accessibility & colour contrast** | Hydrogen / Claude | In progress | [accessibility-audit.md](accessibility-audit.md), [colour-audit.md](colour-audit.md), and `a11y.cue.*` keys in `ui.json` (wiring in `core/`/`unity/` for Claude) |
| **Performance (mid-range phone)** | Claude / Owner | In progress | [performance-budget.md](performance-budget.md) (pack thinning done; live frame-rate test on mid-range Android pending) |
| **Crash reporting decision** | Owner / Claude | Not started | Local bug-report copy exists; opt-in crash reporting SDK not yet chosen/wired |
| **Support email / URL** | Owner | Not started | [support.md](../store/support.md) (`OWNER:` support email and privacy URL placeholders) |
