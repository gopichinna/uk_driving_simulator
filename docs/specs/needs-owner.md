# Remaining Owner-Only Items Before Launch (R108.6)

Everything below requires an owner account, legal/store setup, or human sign-off and cannot be automated by Hydrogen or Claude:

| Item | What the Owner Must Do | Where Tracked |
|---|---|---|
| **1. Google Play & App Store accounts / IAP product** | Create the Google Play Console & App Store Connect app entries and the `£14.99` one-off Full Licence IAP product ID. | [launch-readiness.md](launch-readiness.md), [RELEASE_BUILD.md](../RELEASE_BUILD.md) |
| **2. RevenueCat API keys** | Create the RevenueCat project, link Play/App Store IAP products, and supply the live public API keys. | [launch-readiness.md](launch-readiness.md), [privacy.md](../store/privacy.md) |
| **3. Release signing key** | Generate and safely store the Android upload keystore (and iOS distribution certificate / provisioning profile). | [RELEASE_BUILD.md](../RELEASE_BUILD.md) |
| **4. Support email & privacy policy URL** | Replace `support@example.com` and publish the privacy policy URL on a live web domain for store forms. | [privacy.md](../store/privacy.md), [support.md](../store/support.md) |
| **5. Crash reporting decision** | Confirm whether Play Console / App Store OS crash opt-in is enough for v1 or whether Firebase Crashlytics should be added (and update `data-safety.md` if added). | [data-safety.md](../store/data-safety.md) |
| **6. ADI instructor sign-off** | Review and sign off the `Rules.Core` thresholds (`2.0 s` gap, `1.5 m` cyclist, `10 mph` / `2.0 m` horse, `15/0` marking) with a qualified ADI. | [review-sheet.md](../adi-review/review-sheet.md), [thresholds.md](../adi-review/thresholds.md) |
| **7. Sign picture spot-check (`needsOwnerReview`)** | Review the remaining `needsOwnerReview` signs (especially `UNEVEN_ROAD`, `PICNIC_AREA`, `NO_CARS_MOTORCYCLES`, `PASSING_PLACE_AHEAD`, `LANE_CLOSED_T_BAR`) against official DfT JPGs. | [sign-image-qa.md](sign-image-qa.md) |
| **8. Real-device screenshots & mid-range performance check** | Capture the 8 store screenshots on a physical phone and run a live frame-rate check on a mid-range Android device. | [screenshot-steps.md](../store/screenshot-steps.md), [performance-budget.md](performance-budget.md) |
