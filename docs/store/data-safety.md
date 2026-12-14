# Google Play Data Safety & Apple App Privacy Answers (R107.2)

**Updated:** 2026-12-14 (verified against `unity/Assets/Scripts/DriveGame.Paywall.cs` and `Scripts/*.cs`)

## 1. Summary of Data Leaving the Device
- **Nothing leaves the device except the store purchase** (Google Play / Apple IAP receipt & RevenueCat anonymous purchase identifier) when unlocking the £14.99 Full Licence in release builds (`LocalPurchaseProvider` in beta builds sends nothing).
- All lesson progress, scores, settings, and achievements stay locally on the device (`PlayerPrefs`).

## 2. Google Play Data Safety Form Answers

| Form Question | Answer | Notes / Verification |
|---|---|---|
| Does your app collect or share any of the required user data types? | **Yes** *(Financial info: Purchase history)* | Store purchase receipt / entitlement ID via Google Play Billing + RevenueCat. *(Owner to confirm live RevenueCat SDK wiring in release build.)* |
| Is all of the user data collected by your app encrypted in transit? | **Yes** | HTTPS/TLS for Google Play Billing & RevenueCat SDK. |
| Do you provide a way for users to request that their data is deleted? | **Yes** | Local data: **Settings > Reset progress** or uninstall. Store receipt: Play/Apple account or support request. |
| **Data Type: Purchase history** | **Collected: Yes**, **Shared: No** | Purpose: **App functionality** (unlock & restore £14.99 Full Licence). |
| **Data Type: Crash logs / Diagnostics** | **Collected: No** *(owner to confirm)* | No crash-reporting SDK is present in `unity/Assets/Scripts/`. Switch to **Yes** if Firebase Crashlytics is added before launch. |
| **Data Type: Ads / Device IDs / Location / Personal info** | **No** | No ads, no analytics, no GPS, and no accounts in code. |
| Target audience / Ads | **18+**, **No ads** | Confirmed in `docs/store/content-rating.md`. |
