# Privacy Policy — L to Local ("Keep Left") (R107.2)

**Effective date:** 2026-12-14  
**Age requirement:** 18+ (Great Britain learners and newcomers aged 18 or over)

## 1. What stays on your phone
All driving progress, stars, fault history, sign mastery, flash-card reviews, achievements, settings (text size, left-handed controls, coach level, car colour), and your "How I am doing" summary are stored **only on your device** in local storage (`PlayerPrefs`). No account is created and no personal profile leaves the phone.

## 2. Store purchases (the only data that leaves the phone)
- **Beta builds:** Purchases use a local test switch (`LocalPurchaseProvider` in `DriveGame.Paywall.cs`). No money is taken and no purchase data leaves your device.
- **Release builds:** Unlocking the Full Licence (£14.99 one-off) uses Google Play Billing / Apple In-App Purchase via RevenueCat *(owner to confirm RevenueCat project & live store product IDs before release)*. RevenueCat receives an anonymous app user ID and store purchase receipt/transaction identifier solely to verify and restore your entitlement.

## 3. What we do NOT collect
- No user accounts, names, emails, phone numbers, or addresses.
- No GPS or location data.
- No advertising IDs or third-party ad SDKs (ads are disabled in `unity/Assets/Scripts/`).
- No analytics or tracking SDKs in `unity/Assets/Scripts/`.
- **Crash reporting:** Off in code (`unity/Assets/Scripts/` has no Crashlytics/Sentry SDK). *(Owner to confirm before launch whether Play Console / App Store OS crash opt-in or Firebase Crashlytics will be enabled; if Crashlytics is added, update this policy and the Data Safety form first.)*

## 4. Deleting your data
Tap **Settings > Reset progress** in the app, or uninstall the app, to erase all local progress from your phone.

## 5. Contact
*(Owner to confirm live support email address before store submission — currently placeholder in `docs/store/support.md`.)*
