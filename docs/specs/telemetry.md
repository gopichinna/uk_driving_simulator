# Telemetry Spec — L to Local ("Keep Left")

Minimal, privacy-safe event schema for understanding where learners get stuck, without tracking individuals.

**Current status:** Not yet wired in `unity/Assets/Scripts/`. The current offline build sends **zero** telemetry. Enabling this spec requires updating `docs/store/privacy-policy.md` and `docs/store/data-safety.md` (already flagged in both files).

---

## 1. Core Privacy Rules

- **Random install ID only:** Generated locally on first launch (UUIDv4), rotated if the user clears app data. Never linked to name, email, phone number, IP address, or advertising ID (IDFA / AAID).
- **No GPS or real location:** Only in-game map/lesson IDs are logged.
- **Opt-out switch in Settings:** Toggle `"Anonymous stats: on/off"` (`settings.telemetry_on` / `settings.telemetry_off`, stored in `PlayerPrefs` key `setting_telemetry`, default `1`). When off, zero events are queued or sent.
- **Under-18 gate:** Nothing is logged until the user confirms 18+ on the first-run screen (`first_run_done == 1`).

---

## 2. Events & Fields

| Event Name | When Fired | Fields (All Non-Personal) |
|---|---|---|
| `session_start` | App opens (after 18+ gate passed) | `app_version`, `platform` (`android`/`ios`), `country` (`GB`), `assist_level` (`full`/`light`/`off`), `coach_level` (`full`/`light`/`off`), `steer_mode` (`buttons`/`wheel`) |
| `lesson_started` | Player starts a lesson or mock test | `lesson_id`, `stage`, `course`, `variant_id`, `is_free_tier` (`bool`) |
| `lesson_finished` | Player finishes or exits a lesson | `lesson_id`, `completed` (`bool`), `stars` (`0..3`), `duration_s` (`int`), `minor_count`, `serious_count`, `dangerous_count` |
| `rule_fault_summary` | Once per debrief (aggregated, not per-frame) | `lesson_id`, `rule_id`, `severity` (`minor`/`serious`/`dangerous`), `count` (`int`) |
| `screen_dropoff` | App backgrounded or closed on a menu screen | `screen_name` (`first_run`, `lesson_menu`, `unlock_prompt`, `theory_test`, `settings`), `last_lesson_id` |
| `app_crash` | Unhandled exception / native crash (via Crashlytics or equivalent) | `app_version`, `os_version`, `device_model`, `screen_name`, `stack_trace` (no user text or clipboard) |

---

## 3. What Is Never Logged

- Name, email address, account ID, or payment card/receipt details.
- Device advertising IDs (IDFA / GAID), IP addresses, or coarse/fine GPS location.
- Bug report text, clipboard contents, or free-text input.
- Steering/pedal input streams or replay coordinates.
