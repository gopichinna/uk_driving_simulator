# Store Data Safety & Privacy Labels — L to Local ("Keep Left")

Prepared from the current codebase (`unity/Assets/Scripts/`, `docs/04-architecture.md`, and `docs/store/privacy-policy.md`).
If in-app purchases, crash reporting, or user accounts are enabled in a future release, both forms below **must be updated before shipping that build**.

---

## 1. Google Play Data Safety Form

| Question | Answer | Evidence in Repo |
|---|---|---|
| Does your app collect or share any of the required user data types? | **No** | No network or analytics SDKs (`Firebase`, `Analytics`, `UnityWebRequest`, `HttpClient`, `WebClient`, `WWW`, or ad SDKs) exist in `unity/Assets/Scripts/`. |
| Is all user data processed locally on the device? | **Yes** | Settings, 18+ confirmation, and learning progress are stored locally via Unity `PlayerPrefs`. |
| Does the app require an account or login? | **No** | Offline-first; no authentication flow exists. |
| Can the user delete their local data? | **Yes** | `DriveGame.Debrief.cs` calls `PlayerPrefs.DeleteAll()` on reset, or the user can clear app storage in Android Settings / uninstall the app. |
| Does the app contain ads? | **No** | No ad SDKs are integrated. |

---

## 2. Apple App Store Privacy Labels (App Store Connect)

| Question | Answer | Notes |
|---|---|---|
| Do you or your third-party partners collect data from this app? | **No — Data Not Collected** | Applies to the current offline-first build. |
| Data Linked to You | **None** | No user accounts, device identifiers, or analytics. |
| Data Not Linked to You | **None** | No telemetry, crash logs, or usage tracking sent off-device. |
| Data Used to Track You | **None** | No IDFA, ad networks, or cross-app tracking. |

---

## 3. What Is Stored Locally on the Device (`PlayerPrefs` & Local Files)

All state stays on the user's device and is never transmitted:

| Key / Storage | Purpose | Source File |
|---|---|---|
| `first_run_done` | Records that the player completed the welcome screen, **18+ age confirmation**, and free-lessons offer. Under-18s are shown a notice and told to close the app; `first_run_done` is **not** set and nothing is stored about them. | `DriveGame.FirstRun.cs`, `DriveGame.Debrief.cs` |
| `steering_sensitivity` | Touch steering sensitivity slider value. | `TouchControls.cs` |
| `setting_sound`, `setting_voice` | Sound effects and coach voice on/off toggles. | `DriveGame.Audio.cs` |
| `setting_assist` | Steering assist level (`Full`, `Light`, `Off`). | `DriveGame.Debrief.cs` |
| `lesson_progress`, `review_schedule`, `reviews_done_today`, `practice_licence`, `setting_unlock_all` | Lesson completion stars, spaced-review schedule, and practice licence status. | `LessonSession.cs` |
| `theory_best_<set>` | Best score per theory question set. | `DriveGame.Theory.cs` |
| Clipboard + local text file | When the player taps "Copy bug report" in Settings, a plain-text report is copied to the clipboard and saved locally; nothing is sent automatically. | `DriveGame.BugReport.cs` |

**External links:** Tapping a Highway Code rule link in `DriveGame.Lessons.cs` (`Application.OpenURL`) opens `gov.uk` in the device's web browser. No app data is appended to the URL.

See also `docs/store/privacy-policy.md` for the player-facing privacy policy.

---

## 4. Depends on Later Work (Must Update Before Enabling)

The answers above assume the first build ships offline-only. Before enabling any of the following planned features (`docs/04-architecture.md`), update both Google Play Data Safety and Apple Privacy Labels:

- **In-app purchases (`£14.99` full unlock via RevenueCat / Play Billing / StoreKit):** Declare **Purchase History** and **User ID / Identifiers** (app functionality, linked to user if synced).
- **Crash reporting & anonymous telemetry (`docs/specs/telemetry.md`):** Declare **Crash Data / Diagnostics** and **App Activity / Device or Other IDs** (random install ID only, with an in-app opt-out switch).
- **User accounts or cloud progress sync (e.g., Firebase Auth / Firestore):** Declare **Email Address / User ID** and **Gameplay Progress / App Activity** (account management & app functionality).

## Needs the owner
- Confirm whether the **first public release** ships offline-only (matching the "No data collected" answers above) or will bundle RevenueCat / Firebase before launch.
