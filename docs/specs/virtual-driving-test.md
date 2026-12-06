# Virtual Driving Test Specification (R79.2)

Sources checked (2026-12-06):
- [What happens during the test — GOV.UK](https://www.gov.uk/driving-test/what-happens-during-test)
- [Driving test faults and result — GOV.UK](https://www.gov.uk/driving-test/driving-test-faults-result)
- [Car "show me, tell me" vehicle safety questions — GOV.UK](https://www.gov.uk/government/publications/car-show-me-tell-me-vehicle-safety-questions/car-show-me-tell-me-vehicle-safety-questions)

## 1. The Real GB Practical Driving Test, Step by Step

| Stage | Real Test (GOV.UK) | What the Game Does Today | What It Can Do Next (v1) | What It Cannot Do (v1.1+) |
|---|---|---|---|---|
| 1. **Eyesight check** | Read a number plate from 20 m (new style) or 20.5 m (old style); failing ends the test at once. | Not implemented. | Pre-test acknowledgement card ("In the real test, you start by reading a number plate at 20 m") — skipped in-sim. | Cannot test real-world visual acuity on a phone screen. |
| 2. **"Show me, tell me"** | 1 "tell me" safety question before moving off + 1 "show me" question while driving (1 driving fault if wrong; serious/dangerous if unsafe control while answering). | Not wired into mock tests yet. | Ask 1 "tell me" question in pre-test flow and 1 "show me" prompt from `content/virtual_test/show_me_tell_me.json` (R79.3). | Physical bonnet/fluid checks cannot be touched on a 3D engine bay. |
| 3. **General driving (~40 min)** | Examiner gives route directions ("at the end of the road, turn left") and watches mirror/signal/position/speed/junctions/crossings. | 5 mock test lessons (`19`, `20`, `30`, `31`, `50`) run on connected routes with 37 C# rules. | Play examiner voice (`content/virtual_test/examiner.json`, R79.4) with Guided Coach set to `CoachLevel.Off`. | Full 40-minute real-time duration is too long for mobile sessions (use 8–12 min laps). |
| 4. **Independent driving (~20 min)** | Follow directions from a sat-nav (4 in 5 tests) or traffic signs (1 in 5 tests). | Sat-nav voice (`satnav.json`) and direction signs (`direction_signs.json`) exist. | Run an explicit independent-driving leg using `satnav.json` or sign-following without examiner turn-by-turn prompts. | Spoken route re-planning if player misses 3+ turns is limited to course lap recovery. |
| 5. **Manoeuvres** | 1 of: parallel park, bay park (forward or reverse), or pull up on the right & reverse 2 car lengths. | **Not in game.** Car has no reverse gear, handbrake, or bay data. | Explain clearly as out-of-scope in v1 briefing. | Deferred to **v1.1** (`docs/specs/manoeuvres-v1-1.md`, R79.8). |
| 6. **Emergency stop** | Asked in roughly 1 in 3 tests: examiner warns ahead, raises hand & says "Stop", marked on reaction, control, and observation after stopping. | `core/Rules.Core/EmergencyStopRule.cs` exists (placeholder thresholds). | Wire `GB.TEST.EMERGENCY_STOP` (R79.7) randomly in ~1/3 of virtual tests with examiner voice. | — |
| 7. **Fault marking & termination** | Driving fault (minor), Serious fault, Dangerous fault. **Pass:** <= 15 driving faults AND 0 serious AND 0 dangerous. Examiner can stop the test early if dangerous. | `ResultSheet.cs` and `DriveGame.TestSheet.cs` mark driving/serious/dangerous counts and <= 15 minor / 0 serious/dangerous. | Surface early termination if a dangerous fault repeats or examiner intervenes, plus full DL25-style result sheet. | — |

## 2. Recommended Virtual Mock Test Structure (v1)
1. **Pre-test briefing (30 s):** Examiner welcome (`examiner.json`), eyesight reminder card, 1 "Tell me" question (`show_me_tell_me.json`).
2. **Leg 1 — Examiner-directed driving (4–5 min):** Calm turn instructions with distances; `CoachLevel.Off`.
3. **Leg 2 — Independent driving (3–4 min):** Sat-nav or traffic-sign following (`satnav.json`), plus 1 "Show me" prompt on a straight road.
4. **Emergency stop event (~1 in 3 tests):** Triggered on a clear straight link with `GB.TEST.EMERGENCY_STOP`.
5. **Pull up on the left & debrief (30 s):** Examiner closing line (`pass` or `fail`) and `DriveGame.TestSheet` category breakdown.
