# Google Play Data Safety & Apple App Privacy Answers (R96.2)

## 1. Summary of Data Leaving the Device
- **Nothing leaves the device except the store purchase** (Google Play / Apple IAP receipt & RevenueCat anonymous purchase identifier) when unlocking the Full Licence (£14.99).
- All lesson progress, scores, settings, and achievements stay locally on the device (`PlayerPrefs`).

## 2. Google Play Data Safety Form Answers

| Form Question | Answer | Notes |
|---|---|---|
| Does your app collect or share any of the required user data types? | **Yes** (Financial info: Purchase history) | Only store purchase receipt / entitlement ID via RevenueCat + Google Play Billing. |
| Is all of the user data collected by your app encrypted in transit? | **Yes** | HTTPS/TLS for Google Play Billing & RevenueCat SDK. |
| Do you provide a way for users to request that their data is deleted? | **Yes** | Local data: Settings > Reset progress or uninstall. Store receipt: store account / support request. |
| **Data Type: Purchase history** | **Collected: Yes**, **Shared: No** | Purpose: **App functionality** (unlock & restore Full Licence). |
| **Data Type: Crash logs / Diagnostics** | **Collected: No** *(unless Crashlytics added)* | `OWNER:` Switch to **Yes** if Firebase Crashlytics is enabled in the release build. |
| All other types (Location, Personal info, Photos, Contacts, Device IDs, App activity) | **No** | Not collected or shared. |
| Independent security review / Ads | **No ads** | Target audience: **18+**. |

## 3. Stale Claims in Older Docs (to remove/ignore)
- Any older doc mentioning cloud save, user accounts, or Firebase Auth/Firestore sync does **not** apply to v1 (local-only `PlayerPrefs`).
- Any older doc mentioning rewarded ads does **not** apply to v1 (ads are off).
