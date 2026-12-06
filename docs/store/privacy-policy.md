# Privacy Policy — L to Local ("Keep Left")

**Effective date:** 2026-11-26  
**Controller / Developer:** `<owner legal name / trading name>`  
**Contact:** gopi.parthiban.uk@gmail.com

## 1. Overview
**L to Local** ("we", "our") is an offline-first UK driving rules practice app. We respect your privacy under the **UK General Data Protection Regulation (UK GDPR)** and the **Data Protection Act 2018**.

## 2. What Data We Collect
In the current offline version of the app, **we do not collect, transmit, or store any personal data on our servers**. There are no user accounts, no advertisements, and no third-party analytics SDKs.

## 3. Data Stored on Your Phone
To remember your preferences and learning progress, the app saves simple settings locally on your device using Android/iOS app storage (`PlayerPrefs`):
- Your steering sensitivity, steering mode (buttons/wheel), steering assist, coach level (`Full` / `Light` / `Off`), sound, and voice settings
- Whether you have seen the welcome/18+ screen and controls tutorial
- Which lessons, mock tests, and review drives you have completed
- Your theory and flash-card review-due list and best scores
- Your hazard awareness clip best scores and seen sign counts

When you tap **Copy bug report** in Settings, the app writes a plain-text diagnostic report (timestamp, app/Unity version, device model/OS/screen size, current map/lesson/car state, settings, and last 25 drive events) to your clipboard and a local file on your phone; nothing is sent automatically unless you choose to paste and email it.

This data stays on your phone and is never sent to us or any third party.

## 4. How to Delete Your Data
You can delete all saved progress at any time by:
1. Using the reset option inside the app, or
2. Clearing the app's storage in your phone's Settings, or
3. Uninstalling the app.

## 5. Third-Party Services & Open Data
The app includes pre-packaged map and road-rule data from **OpenStreetMap** (ODbL-1.0) and **GOV.UK / The Highway Code & DfT Traffic Sign Images** (Open Government Licence v3.0). Using those offline files does not send any data to OpenStreetMap or GOV.UK.

## 6. Children
L to Local is designed for learner drivers aged **18 and over**. We do not knowingly collect personal data from children.

## 7. Changes & Contact
If we add optional cloud sync, crash reporting, anonymous opt-out telemetry (`docs/specs/telemetry.md`), or in-app purchases in a future update, we will update this policy before releasing that version.  
Questions? Email gopi.parthiban.uk@gmail.com.

## Needs the owner
- `OWNER:` Replace `<owner legal name / trading name>` with your real legal or trading name (the contact email is set) and host this policy at a public HTTPS URL for the Play Console and App Store Connect listings.
- `OWNER:` Confirm whether any crash reporting, analytics, or RevenueCat/Firebase SDKs will be enabled before launch (currently zero off-device transmission).
