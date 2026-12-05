# Launch Plan — L to Local ("Keep Left")

Milestones from the current state to a Great Britain public launch on Google Play and Apple App Store.

---

## 1. What Is Already Done

- **Content & Rules (`docs/CONTENT_HEALTH.md`, `docs/08-parallel-work-plan.md` §6):**
  - 48 GB lessons (Stages 0–8), 35 implemented rules in `core/Rules.Core` with >= 2 practice drives each, 100% `RuleCoverage` parity, and 0 readability errors.
  - 9 city/practice packs (`wolverhampton`, `wolverhampton-test-area`, `m54-j2`, `suburb_practice`, `rural_practice`, `ring_road_practice`, `queslett_roundabout`, `coventry`, `birmingham-centre`), all with `lap.json` and `parking_restrictions.json`.
  - 207+ Piper voice WAVs, CC0 SFX, 10 theory test sets + 10 topic theory sets, pseudolocale `en-XA`, and `ltl_pipeline.release_check` passing with 0 failures.
- **Store Docs Prepared:** `docs/store/listing.md`, `docs/store/release-notes.md`, `docs/store/privacy-policy.md`, `docs/store/data-safety.md`, `docs/store/content-rating.md`, `docs/store/credits.md`, and `content/store/screenshots.json`.

---

## 2. Milestones to Public Launch

| # | Milestone | Owner(s) | Blocked By / Dependencies | Done Looks Like |
|---|---|---|---|---|
| 1 | **Unity UI wiring & build polish** | **Claude** | `docs/specs/ui-strings-to-wire.md`, `ui-strings-to-wire-2.md`, `colour-accessibility.md` | All UI keys wired, colour-blind shapes/prefixes added, Android & iOS builds compile cleanly. |
| 2 | **Owner phone smoke test** | **Owner** | `docs/TESTING.md`, signed APK | Owner drives free lessons + mock test on real phone and signs off controls/frame rate. |
| 3 | **Closed beta (10–20 learners)** | **Owner** (with `docs/beta/tester-guide.md`) | Milestone 2 + Play Internal Testing / TestFlight | Testers complete 15-min sessions; P0/P1 bugs triaged (`docs/beta/triage.md`) and fixed by Claude/Hydrogen. |
| 4 | **ADI (driving instructor) review** | **Instructor + Owner** | `docs/adi-review/thresholds.md`, `questions.md` | UK ADI reviews `ASSUMPTION` thresholds and mock-test fairness; Claude/Hydrogen apply adjustments. |
| 5 | **Store accounts & app signing** | **Owner** | Google Play Console (£25) + Apple Developer (£79/yr) + upload keystore (`docs/store/open-items.md`) | Accounts verified, Play App Signing enrolled, App Store Connect app record created. |
| 6 | **Legal & Privacy URL live** | **Owner** | `docs/store/privacy-policy.md`, `data-safety.md`, `content-rating.md` | `<owner legal name>` filled in; Privacy Policy, Terms, and Support page live on public HTTPS URLs. |
| 7 | **Monetisation & telemetry decision** | **Owner + Claude** | `docs/specs/purchase-flow.md`, `telemetry.md` | Either ship v1 offline-only (all free or store-paid) or integrate RevenueCat £14.99 unlock + opt-out telemetry and update Data Safety. |
| 8 | **Store listing & screenshots** | **Owner + Claude** | `docs/store/listing.md`, `release-notes.md`, `PreviewRenderer` screenshots | Store graphics, 9 screenshots, IARC age rating (18+ / PEGI), and Data Safety submitted. |
| 9 | **Soft launch (GB only)** | **Owner** | Milestones 1–8 | Public release in Great Britain; monitor crash-free rate and early reviews for 2 weeks before wider marketing. |
