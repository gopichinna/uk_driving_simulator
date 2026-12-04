# Store Release Open Items (Owner-Only)

Generated alongside `python -m ltl_pipeline.release_check` (0 automated failures in `content/**` and `docs/store/**`).

The following items require the product owner or legal sign-off and cannot be completed by automation:

1. **Owner legal / trading name**
   - [docs/store/privacy-policy.md](privacy-policy.md#L4): replace `<owner legal name / trading name>` with the legal entity or trading name.
   - [docs/store/privacy-policy.md](privacy-policy.md#L37): confirm controller details in the "Needs the owner" section.
   - [docs/store/release-checklist.md](release-checklist.md#L26): record the confirmed legal or trading name.

2. **Hosted privacy policy URL**
   - [docs/store/privacy-policy.md](privacy-policy.md#L37): publish `privacy-policy.md` at a public HTTPS URL and link it in Google Play Console.
   - [docs/store/release-checklist.md](release-checklist.md#L26): paste the live HTTPS URL into Play Console.

3. **Store accounts, Data Safety & IARC declarations**
   - [docs/store/data-safety.md](data-safety.md#L22-L23): confirm whether v1 ships offline-only or includes Firebase / RevenueCat before submitting Data Safety.
   - [docs/store/content-rating.md](content-rating.md#L22-L23): confirm whether the £14.99 one-off unlock is active for the first submission when completing the IARC questionnaire.
   - [content/store/en/privacy-draft.md](../../content/store/en/privacy-draft.md#L1-L14): final legal review of analytics/ads statements and removal of `DRAFT` banner once approved.
   - [content/store/en/listing.md](../../content/store/en/listing.md#L1-L4): owner sign-off on the Play Store copy and removal of `DRAFT` banner.

4. **Android upload signing key**
   - [docs/store/release-checklist.md](release-checklist.md#L9): generate and securely back up the dedicated Android upload keystore (outside Git).
   - [docs/store/release-checklist.md](release-checklist.md#L25): enrol the app in Google Play App Signing.
