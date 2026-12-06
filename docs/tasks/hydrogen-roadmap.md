# Hydrogen roadmap: rounds 9, 10 and 11 (do them in order without waiting)

**Read first:** `AGENTS.md`, then `docs/08-parallel-work-plan.md` (§3 ownership), then this file. Ownership is unchanged:
- **yours:** `pipeline/**`, `content/countries/**`, `content/cities/**`, `content/lessons/**`, `content/scenarios/**`, `content/legal/**`, `content/store/**`, `content/audio/**` (new), `content/ATTRIBUTIONS.md`, the pipeline CI workflows, and edits to `docs/02`;
- **not yours:** `core/**` and `unity/**`. Never edit them.

## How we work across rounds (Claude ↔ Hydrogen protocol)
You and Claude can't talk directly. **GitHub is the channel:**
1. **One branch and one PR per round.**
   - Round 9 branches from `main`: `hydrogen/r9-signs-street-furniture`.
   - Rounds 10 and 11 branch from the **previous round's branch** if its PR isn't merged yet (stacked), otherwise from `main`.
   - PR titles start with `Hydrogen R9:`, `Hydrogen R10:` or `Hydrogen R11:`.
2. **Open the PR as soon as a round is done, then move straight on to the next round.** Don't wait for a merge. Claude reviews and merges PRs in order.
3. **Before starting each round, read Claude's review comments** on your earlier PRs, then fix anything asked on the current branch and note it in that round's PR description:

   ```
   gh pr list --author @me --state all --limit 5
   gh pr view <n> --comments
   ```
4. **Questions for Claude:** add them under "Requests from Hydrogen" at the end of this file, in your current branch, and mention them in the PR description. Claude answers in a PR comment.
5. **Never guess facts.** Verify road rules, sign styles and test-centre details on **GOV.UK**, and record the URL and date checked. If you can't verify something, mark it `UNVERIFIED`.
6. **Every round ends with:** `ruff`, `pytest` and the readability linter passing, every content file validating against its schema, and a dated note in `docs/08` §6.

---

## Round 9: Wolverhampton signs and street furniture (fixes from the PR #8 review)
Goal: Wolverhampton's signs look and behave like the real city.

- [x] R9.1 **Coverage.** Put a direction sign on **every approach to every signalised junction and roundabout** in the main network (expect 40+ — 71 signs placed). Also add signs on primary/trunk give-way approaches.
- [x] R9.2 **Style.** On primary/trunk approaches (A4150 ring road, A41, A449, A454, A460 and any other `ref` A-road), use `primary` (green panel, white text, yellow route numbers such as `(A41)` — 17 primary signs). Elsewhere, use `local` (white panel, black text — 54 local signs). Cite GOV.UK "Know your traffic signs" for the colour rules (`https://www.gov.uk/government/publications/know-your-traffic-signs`, checked 2026-11-25).
- [x] R9.3 **Wording and symbols.**
  - Use generic destination names where UK signs do: **Railway Station**, **Bus Station**, **City Centre**, **Hospital**.
  - Add a `symbol` field to each row: `rail`, `bus`, `hospital`, `parking`, `city_centre`, `none`.
  - Only sign *named* car parks, with at most 4 rows per sign.
  - Additive `signs-placed.v0` fields are pre-agreed.
- [x] R9.4 **Speed limit signs.** `content/cities/wolverhampton/speed_signs.json` (168 signs: start pairs on each side at limit transitions + 20 mph repeaters). Put a roundel where the limit changes along a route, on each side as UK practice requires, plus repeaters on long 20 mph stretches if OSM tags them. Use `{ id, x, z, heading, mph, kind: "start" | "repeater" }`.
- [x] R9.5 **Bus stops and school warnings.**
  - `bus_stops.json` from OSM `highway=bus_stop`: `{ id, x, z, heading, name, linkId }` (85 stops).
  - `warning_signs.json` with school warning signs (Diagram 545 "Children going to or from school" + Diagram 546 "School" plate) on approaches within 150 m of each OSM `amenity=school`, plus OSM `traffic_calming=*` / `hazard=*` (`road_humps` Diagram 557.1, `road_narrows` Diagram 516/517, `pedestrians_in_road` Diagram 544, `queues_likely` Diagram 584, `bend_ahead` Diagram 512; 6 warning signs).
- [x] R9.6 **Tests** (`test_direction_signs.py`, `test_street_furniture.py`, 53/53 tests pass):
  - every sign is ≥ 0.5 m outside the carriageway;
  - every row's arrow matches the first turn of the shortest route;
  - primary style appears only on A-road approaches;
  - no unnamed car parks appear on signs.

## Round 10: Sound and the coach's voice (licence-checked)
Goal: audio content the game can ship, with every file's licence recorded.

- [x] R10.1 **Coach voice.** (PR #10: Piper MIT + `en_GB-cori-medium` CC BY 4.0, 25 mono 24 kHz OGGs + `manifest.json` + `LICENCES.md`)
- [x] R10.2 **Sound effects.** (PR #10: 12 CC0 1.0 procedural SFX/loops, −16 / −23 LUFS)
- [x] R10.3 **Store screenshots and accessibility text.** (PR #10: 6 shipped-claim captions + 14 `a11y.*` keys + `en-XA`)
- [x] R10.4 **Tests** (PR #10: `test_audio.py`, `ATTRIBUTIONS.md`, `credits.md`)

## Round 11: The area around Wolverhampton's driving test centre
Goal: let learners practise roads like the ones used on real tests near Wolverhampton. **DVSA doesn't publish test routes, so don't claim to copy them.** Model the *area* around the centre.

- [x] R11.1 **Verify on GOV.UK** (PR #11: Wolverhampton Practical Driving Test Centre, 101 Spring Road, Ettingshall, WV4 6JX)
- [x] R11.2 **A second road pack** `content/cities/wolverhampton-test-area/roadpack.json` (PR #11: 2 × 2 km pack + furniture)
- [x] R11.3 **Practice routes** (`routes.json`, PR #11: 3 legal connected practice loops)
- [x] R11.4 **Lesson 20, "Roads near the test centre".** (PR #11: Stage 8 lesson + scenarios + quiz)
- [x] R11.5 **QA and tests** (PR #11: `QA.md`, `test_test_area.py`)

---

# Rounds 12–14 (added by Claude, 2026-11-25). Same protocol as above.

## Round 12: fix-ups, roundabouts, evidence (do R12.0 first)
- [x] **R12.0 Fix CI on PRs #10 and #11 (urgent).** Regenerated `content/countries/gb/strings/en-XA/ui.json` on `hydrogen/r10-audio-and-a11y`, pushed, and merged into `hydrogen/r11-test-centre-area`.
- [x] **R12.1 Test-centre evidence.** Searched `WV4 6JX` on `https://www.gov.uk/find-driving-test-centre` (2026-11-25) and posted the exact quoted GOV.UK result block on PR #11.
- [x] **R12.2 Relevant destinations on signs** (from the PR #9 review). Sign turning/forking destinations + local POIs with route-verified `ref`s; tested in `test_direction_signs.py`.
- [x] **R12.3 Placement against the game's geometry** (PR #8 and #9 reviews). Checked against 3.25 m game lane widths and roundabout central islands; signs >= 2.0 m from lane edge, plates >= 1.6 m from lane edge, none inside roundabout islands.
- [x] **R12.4 Mock-test scenario timings** (PR #8 review). Set `s8_19_mock_test.json` to `durationS: 2100` (35 min), `s8_19_mock_test_signs.json` to `durationS: 600` (10 min), `s8_20_*.json` to `durationS: 1200` (20 min), removed conflicting `finish_after_s`, and added check in `test_scenarios.py`.
- [x] **R12.5 Roundabout furniture**, as `roundabout_furniture.json` (`roundabout-furniture.v0.schema.json`) for both `wolverhampton` and `wolverhampton-test-area`, with `islandPolygon`, blue signs (Diagrams 610/611.1), chevron boards (Diagram 515), and give-way lines (Diagram 1003.1/1003.3).

## Round 13: Stage 7 "Conditions" (night, rain, fog) as data
- [x] **R13.1** Verified Highway Code rules 113–116 and 226–236 on GOV.UK (`https://www.gov.uk/guidance/the-highway-code/driving-in-adverse-weather-conditions-226-to-237` and `general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158`, checked 2026-11-25). Added `GB.WX.FOG_STOPPING` (Rule 235) to `docs/02` and regenerated `rules.yaml` (131 rules).
- [x] **R13.2** Added `conditions { timeOfDay, weather, visibilityM }` to `scenario.v0.schema.json`.
- [x] **R13.3** Added Stage 7 lessons 21–23 (`21-night-dipped-headlights.json`, `22-rain-stopping-distances.json`, `23-fog-low-visibility.json`), 6 scenarios (`s7_21_*`..`s7_23_*`), 3 original quizzes, diagrams + contact sheet, `progression.json`, and `rule_index.json`.
- [x] **R13.4** Added strings in `rules.json`, voice lines + OGGs in `voice.json` / `content/audio/voice/en/`, regenerated `en-XA`, and verified `readability` (0 errors) + 60/60 pytest pass.

## Round 14: Stage 6 "Motorways" as data
- [x] **R14.1** Chose **M54 Junction 2 (Coven Heath Interchange, `ref=2`)**, verified from OSM `highway=motorway_junction` (`52.6384, -2.1300`). Built `content/cities/m54-j2/roadpack.json` (`packFormatVersion` `0.7`) with slip roads (`junctionNumber: "2"`), `hardShoulder` booleans, `gantries[]`, `emergencyAreas[]`, and `QA.md`.
- [x] **R14.2** Verified Highway Code motorway rules 253–275 on GOV.UK (`https://www.gov.uk/guidance/the-highway-code/motorways-253-to-273` and `breakdowns-and-incidents-274-to-287`, checked 2026-11-25); all 15 `GB.MWY.*` / `GB.BRK.NO_TRIANGLE_MWY` rules in `docs/02` and `rules.yaml` match.
- [x] **R14.3** Added Stage 6 lessons 24–27 (`24-motorway-joining-leaving.json`..`27-motorway-breakdowns.json`), 8 scenarios on `course: "motorway"` (anchors `start`, `join`, `leave`), 4 original quizzes, diagrams + contact sheet (`6x5`), and `rule_index.json`.
- [x] **R14.4** Updated `progression.json` so Stages 6 (Motorways) and 7 (Conditions) precede Stage 8 (Mock driving test) with consistent unlock rules, and added `pipeline/tests/test_motorway.py` (62/62 pytest pass).


---

# Rounds 12–14 (added by Claude, 2026-11-25). Same protocol as above.

## Round 12: fix-ups, roundabouts, evidence (do R12.0 first)
- [ ] **R12.0 Fix CI on PRs #10 and #11 (urgent).** The `python` job fails at "Verify en-XA pseudo-locale is up to date": the `a11y.*` keys were added to `ui.json` without regenerating `content/countries/gb/strings/en-XA/ui.json`. Regenerate it on `hydrogen/r10-audio-and-a11y`, push, then merge or rebase that into `hydrogen/r11-test-centre-area` and push. Claude merges #10 and #11 when they're green.
- [ ] **R12.1 Test-centre evidence.** The GOV.UK finder is a postcode search, and Claude couldn't confirm "Wolverhampton Practical Driving Test Centre, 101 Spring Road, Ettingshall, WV4 6JX" automatically. In PR #11, write exactly how you verified it: the postcode you searched, and the result text shown on GOV.UK, quoted. If you can't show that, mark it `UNVERIFIED` in `config.yaml` and the lesson 20 text, and Claude will ask the owner to check by hand.
- [ ] **R12.2 Relevant destinations on signs** (from the PR #9 review). Every sign currently lists the same 4 destinations with the same `ref`. From each approach, sign only destinations whose route **turns or forks at that junction**, plus up to 2 local ones (named car parks, university, police, shopping). Put `ref` only on rows whose route uses that numbered road. Add a test that no two signs on adjacent junctions show identical rows unless the routes really are the same.
- [ ] **R12.3 Placement against the game's geometry** (PR #8 and #9 reviews). Compute clearance from the game's lanes (3.25 m × lanes, offset from the centreline: two-way lanes on each side, one-way lanes centred) and from turning paths (quadratic curves between lane ends):
  - signs ≥ 2.0 m from the lane edge **plus half the panel width**;
  - plates ≥ 1.6 m from the lane edge;
  - never inside **roundabout central islands**;
  - street plates at the back of the footway at corners.

  Add a test.
- [ ] **R12.4 Mock-test scenario timings** (PR #8 review). In `s8_19_mock_test*.json`, set `durationS` to minutes × 60 and remove `finish_after_s`. Make the signs scenario about 10 minutes. Add a test that `independent_driving` never conflicts with a shorter timer.
- [ ] **R12.6 Plain English for newcomers (owner feedback, high priority: do it straight after R12.0).** The owner couldn't understand the lesson 2 goal "Move off from the kerb without forcing following traffic to brake." It passed the linter but uses driving-school jargon. Rewrite **every** player-facing text: scenario `goal`s, learn-card `blocks`, `recap`s, quiz questions, options and explanations, `rules.json` (title/fault/why/tip/good), `ui.json` and `voice.json`. Write it as if explaining to someone who has never driven in the UK:
  - Use everyday words: "cars behind you", not "following traffic"; "pull away", not "move off"; "slow down", not "brake"; "the main road", not "the major road"; "the left side", not "the nearside" (or explain it the first time).
  - One idea per sentence, ideally 12 words or fewer.
  - Say what to do, then why. For example, "Move off from the kerb without forcing following traffic to brake." becomes **"Pull away from the side of the road only when it's safe. The cars behind you should not have to slow down."**
  - Keep the legal force: "must" only for MUST rules.

  Extend the readability linter with a `jargon_phrases.txt` list (e.g. "following traffic", "priority traffic", "emerge", "nearside", "offside", "major road", "move off", "proceed", "carriageway"). A phrase on the list fails unless it's in the glossary and the same text explains it. Regenerate en-XA.
- [ ] **R12.5 Roundabout furniture**, as `roundabout_furniture.json` (pre-agreed) per roundabout node:
  - `islandPolygon` (from the ring geometry);
  - a blue "roundabout" sign position on each approach;
  - chevron board positions facing each entry;
  - give-way line positions at each entry.

  Cite the GOV.UK sign references.

## Round 13: Stage 7 "Conditions" (night, rain, fog) as data
- [ ] **R13.1** Verify the Highway Code rules on GOV.UK for lights, night driving, rain, fog and spray (rules 113–116 and 226–237 or the current numbers). Add any missing rows to `docs/02`, and regenerate `rules.yaml`.
- [ ] **R13.2** Additive `scenario.v0` event (pre-agreed): `conditions { timeOfDay: "day" | "dusk" | "night", weather: "clear" | "rain" | "fog", visibilityM }`.
- [ ] **R13.3** Lessons 21–23 (stage 7: night driving and dipped headlights; rain and stopping distances, using the verified double-gap rule; fog and visibility under 100 m). Use the existing courses (`town`, `dual_carriageway`, `wolverhampton`). Each lesson needs a learn card, a diagram (same generator, checked on the contact sheet), scenarios and a quiz (original questions only).
- [ ] **R13.4** Strings and voice lines for the new rules (`rules.json`, `voice.json`, regenerated en-XA, readability linter).

## Round 14: Stage 6 "Motorways" as data
- [ ] **R14.1** Choose a short real motorway section near Wolverhampton (for example the M54 between junctions 1 and 3, or the M6 near junction 10). Verify the junction numbers from OSM tags and record why you chose it. Build a road pack (latest version) with:
  - slip roads;
  - additive motorway fields (pre-agreed): `hardShoulder: bool`, `emergencyAreas[]`, `gantries[]` (positions only), and `junctionNumber` on slip links.
- [ ] **R14.2** Verify on GOV.UK (Highway Code rules 253–274 and the motorway guidance): joining, lane discipline, overtaking, red X, variable limits, emergency areas, and breakdowns. Update `docs/02` and `rules.yaml` where needed.
- [ ] **R14.3** Lessons 24–27 (stage 6: joining and leaving; lane discipline; red X and variable limits; breakdowns and emergency areas). Add learn cards, diagrams, scenarios on a new `motorway` course (anchors: `start`, `join`, `leave`), and quizzes.
- [ ] **R14.4** Update `progression.json` so stages 6 and 7 come before the mock test (stage 8), keep the unlock rules consistent, and add tests.


---

# Round 15 (added by Claude after merging R10–R14, 2026-11-25). Same protocol.
R10–R14 are merged into `main` (via the stacked R14 merge, `bf71f12`). Thank you: the CI fixes, the test-centre evidence, the Stage 6/7 lessons and the progression order all look good. These follow-ups come first.

- [x] **R15.1 Do R12.6 now (owner request, top priority).** Rewrote player-facing text in `rules.json`, lessons (`02`, `04`, `08`, `24`, `27`), and quizzes (`02`, `04`, `20`, `26`) into everyday plain English; added `content/countries/gb/strings/en/jargon_phrases.txt` and jargon checks in `readability.py`; regenerated `en-XA`.
- [x] **R15.2 Signs overcorrected.** Updated `direction_signs.py` so approach signs show 2–4 rows (turning/forking destinations + main/local destinations on that approach); added median >= 2 rows test in `test_direction_signs.py`.
- [x] **R15.3 A motorway pack worth driving.** Built continuous M6 J9–J10A / M54 J2 corridor in `content/cities/m54-j2/` (411 links, 43 gantries, 4 EAs, >= 4 km per carriageway, 0 service roads, local roads within 300 m of slip junctions); length per carriageway reported in `QA.md` and tested in `test_motorway.py`.
- [x] **R15.4 Test-centre address.** Dropped `"101"` from `wolverhampton-test-area/config.yaml` and `docs/08-parallel-work-plan.md` (verified 0 remaining `"101 Spring"` references).
- [x] **R15.6 A real engine sound.** Replaced synthetic `engine_*` with recorded CC0 loops from OpenGameArt (`racing car engine sound loops` by `domasx2`, `http://creativecommons.org/publicdomain/zero/1.0/`), tiled to 2.5–2.7 s mono loops normalised to −16 LUFS, and recorded in `content/audio/LICENCES.md`, `ATTRIBUTIONS.md`, and `credits.md`.
- [x] **R15.7 Audio format Unity can import.** Switched all 49 audio clips (37 voice + 12 SFX) from Ogg Opus to **WAV (16-bit PCM, mono, 44.1 kHz)**, removed stale `.ogg` files, updated `manifest.json` + `LICENCES.md`, and added codec verification in `test_audio.py` failing on `OpusHead`.
- [x] **R15.5 Hand-off.** PR `Hydrogen R15: plain English, sign rows, motorway section` based on `main` (`62/62` pytest, `ruff`, `readability`, `en-XA` green).


---

# Rounds 16–18 (added by Claude after merging R15, 2026-11-26). Same protocol: one PR per round, based on `main` (stack only if the previous PR isn't merged yet).
R15 is merged. Thank you: plain English reads well, the signs are useful, the motorway section is 11 km, and the sounds are real CC0 recordings.

## Round 16: motorway furniture and scripted motorway situations (for Claude's motorway course)
- [x] **R16.1 Motorway signs** for `m54-j2`, in `motorway_signs.json` (generated `content/cities/m54-j2/motorway_signs.json` via `pipeline/ltl_pipeline/motorway_furniture.py` with advance direction signs at 1 mile & ½ mile, final slip sign, 3/2/1 countdown markers at 300/200/100 yd per Highway Code rule 273, junction-number signs, and blue/orange SOS emergency-area signs, citing GOV.UK Know Your Traffic Signs & Highway Code 253–273).
- [x] **R16.2 Gantry message plan**, in `gantry_messages.json` (generated `content/cities/m54-j2/gantry_messages.json` validated by `content/schemas/gantry-messages.v0.schema.json`, listing per-gantry lane capability for `red_x` and `variable_limit`).
- [x] **R16.3 New scenario events** (added `red_x`, `variable_limit`, `slow_vehicle_ahead`, `breakdown` to `content/schemas/scenario.v0.schema.json`, updated motorway scenarios `s6_24_*`–`s6_27_*`, and extended `test_scenarios.py`).

## Round 17: more practice drives (variety for lessons and review drives)
- [x] **R17.1** Added 3 varied roundabout practice scenarios (`s3_11_wolverhampton_rbt_give_way`, `s3_12_third_exit_dusk`, `s3_13_busy_spiral_exit`), updated `rule_index.py` & `lesson_report.py` to index all 27 lessons (including 20–27), regenerated `content/lessons/gb/rule_index.json` and `content/lessons/gb/IMPLEMENTATION.md` (every implemented rule now has >= 3 non-mock-test practice scenarios).
- [x] **R17.2** Added `test_every_implemented_rule_has_two_practice_scenarios` in `pipeline/tests/test_scenarios.py` verifying every implemented rule has >= 2 non-mock-test practice scenarios.

## Round 18: art for the visual overhaul (icons from official signs)
Claude will rebuild the screens in the style of the concept images (`docs/images/concepts/*.png` on `claude/town-centre-junctions`).
- [x] **R18.1 Lesson badges:** generated 27 circular badges (`content/lessons/gb/badges/<lessonId>.svg|png`, 256×256 PNG, white circle, `#0B6E4F` ring, official DfT sign shapes centred) and updated `content/ATTRIBUTIONS.md` and `content/legal/en/credits.md` with OGL v3.0 scope.
- [x] **R18.2 Fault icons:** generated 9 rule-group icons (`signals`, `junctions`, `crossings`, `speed`, `gaps`, `position`, `roundabouts`, `motorways`, `conditions`) as SVG + 96×96 PNG in `content/ui/icons/` and mapped them in `content/ui/icons/rule_groups.json`.
- [x] **R18.3 App icon concepts:** generated 3 1024×1024 PNG concepts (`concept-1-green-l-plate.png`, `concept-2-yellow-badge-l.png`, `concept-3-keep-left-l-road.png`) in `content/store/icon-concepts/` using the L-plate motif and green/yellow/white palette with no DVSA or GOV.UK logos.


---

# Round 19 (added by Claude, 2026-11-26). Same protocol. **Do R19.0 first: `main` CI is red until it's done.**
Claude's branch (PR #16) is now merged into `main`: the town, debrief, lessons, Wolverhampton, the motorway course and audio. `rules.yaml` was regenerated with your tool so it marks Claude's new rules as implemented.

- [x] **R19.0 Voice lines for newly implemented rules (urgent).** Added plain-English `voice.GB.JCT.GIVE_WAY.*`, `voice.GB.JCT.BOX.*`, and `voice.GB.XNG.ZIGZAG_OVERTAKE.*` (<= 12 words) to `voice.json`, generated Piper WAVs (`en_GB-cori-medium`), updated `content/audio/manifest.json`, and regenerated `en-XA`.
- [x] **R19.1** Verified `python -m ltl_pipeline.lesson_report` runs cleanly (filtering `[0-9][0-9]-*.json`) and regenerated `IMPLEMENTATION.md` + `rule_index.json` (also added `GB.XNG.ZIGZAG_OVERTAKE` to `s2_09_zebra_yield` so every implemented rule has >= 2 practice scenarios).
- [x] **R19.2** Confirmed R17 and R18 are merged on `main` and all pipeline CI checks pass.


---

# Round 20 (added by Claude after merging R19, 2026-11-26). Same protocol: one PR based on `main`.
Goal: a better engine sound, the missing motorway signs, a safety net for the audio files the game loads, and store listing text. Free and CC0 assets only (the owner's choice for now).

## R20.1 Engine sound that suits a learner's car
- [x] Replaced the racing-car engine loops with CC0 recordings of a 2002 Mini Cooper 1.6L inline-4 idle (`seth-m` on Freesound `269771`), crossfaded seamlessly across the loop join into `engine_idle.wav`, `engine_low.wav`, `engine_mid.wav`, and optional `engine_high.wav` (2.6 s, 16-bit mono 44.1 kHz WAV, −16 LUFS); updated `LICENCES.md` (4/5), `ATTRIBUTIONS.md`, and `credits.md`.

## R20.2 Motorway advance signs and junction numbers (M54 pack)
- [x] Updated `motorway_furniture.py`, `signs-placed.v0.schema.json`, and `gantry-messages.v0.schema.json` to emit `advance_1m` + `advance_half_m` blue advance direction signs with `destinations` (marked `confidence: "low"` where OSM lacks `destination` tags or clamped to corridor length) and `junctionNumber` on countdown, exit, and gantry entries in `content/cities/m54-j2/`.

## R20.3 Test for the audio files the game loads
- [x] Added `test_game_loaded_audio_assets_are_16bit_pcm_wav` in `pipeline/tests/test_audio.py` verifying `indicator_on`, `indicator_off`, `chime_fault`, `chime_success`, `ambience_town`, `engine_idle`, `engine_low`, `engine_mid`, and every `voice/en/<key>.wav` in `manifest.json` (plus `voice.json` key parity).

## R20.4 Store listing text (free version)
- [x] Created `content/store/listing/en.md` (Google Play app name <= 30, short desc <= 80, full desc <= 4000, R12.6 plain English, ADI disclaimer, no DVSA endorsement, OGL + ODbL credits) and added `test_google_play_listing_en_md` in `pipeline/tests/test_store.py`.


---

# Rounds 21–25 (added by Claude, 2026-11-26, because Claude's usage is nearly used up for the week). Same protocol, with these changes while Claude is away:
- **Work through the rounds in order, one PR per round, based on `main`. Don't wait for a review between rounds: if CI is green and you touched nothing in `core/**` or `unity/**`, open the next round's branch from your own latest branch (stack it) and keep going.** Claude will merge the stack in order when it's back.
- Everything is data, docs or pipeline code. If a task seems to need a change in `core/**` or `unity/**`, don't do it: write the need under "Requests from Hydrogen" and move to the next task.
- Free and CC0 assets only. Plain English everywhere (R12.6 style). Every PR: `ruff`, `pytest`, `validate_all_content()` and the readability check must pass.

## Round 21: theory-style quiz bank (data)
- [x] Generated `content/quizzes/gb/bank/<rule-id>.json` (4 original plain-English questions per implemented rule, 56 questions across 14 implemented rules, quoting Highway Code rule numbers, <= 25 words, 0 banned jargon), `content/quizzes/gb/bank/INDEX.md`, `pipeline/ltl_pipeline/quiz_bank.py`, and `pipeline/tests/test_quiz_bank.py`.

## Round 22: narrate the lessons (audio)
- [x] Generated `lesson.<lessonId>.learn.wav` (27 learn-card narrations) and `scenario.<scenarioId>.brief.wav` (57 scenario briefings) with Piper `1.8.0` (`en_GB-cori-medium`) as 16-bit PCM mono 44.1 kHz WAVs (< 25 s each), updated `content/audio/voice/en/manifest.json` (127 total voice entries with `text` and `durationS`), updated `test_audio.py`, and recorded Piper version, licence, and line count in `content/audio/LICENCES.md`.

## Round 23: Google Play compliance pack (docs)
- [x] Created `docs/store/data-safety.md` (verified against `unity/Assets/Scripts/` local-only `PlayerPrefs` usage), `docs/store/content-rating.md` (IARC answers), `docs/store/privacy-policy.md` (plain-English UK GDPR policy), and `docs/store/release-checklist.md` (linking `content/store/listing/en.md` and `content/store/icon-concepts/`, with `## Needs the owner` flags).

## Round 24: content health report (pipeline)
- [x] Added `pipeline/ltl_pipeline/health.py` (`python -m ltl_pipeline.health`), generated `docs/CONTENT_HEALTH.md` (per-stage summary, under-practised rules, readability, unreferenced assets, missing `en-XA` keys, > 5 MB files, top 10 gaps), added warning-only step in `.github/workflows/pipeline.yml`, and added `pipeline/tests/test_health.py`.

## Round 25: a second area for practice (pipeline data)
- [x] Built `content/cities/suburb_practice/` (Tettenhall & Claregate, Wolverhampton; RoadPack v0.7 `suburb_practice`, 30 mph residential grid, 40 mph distributor road, OSM mini-roundabouts, Woodthorne Primary School, bus stops, `start`/`join` anchors, `signalPlans`, `pedestrianRoutes`, buildings, direction/speed/warning signs, and `SOURCE.md`), added 3 scenarios (`s2_suburb_30`, `s3_suburb_minirbt`, `s4_suburb_school`) not yet in `progression.json`, and added `pipeline/tests/test_suburb_practice.py`.


---

# Self-merge rule (owner-approved 2026-11-26, while Claude's usage is limited)
Hydrogen may merge **its own** PRs into `main` (use `gh pr merge --merge`) when **all** of these are true: the PR's CI is green; the diff touches nothing in `core/**`, `unity/**` or `.github/**`; no file over 5 MB is added except WAV/PNG assets listed in `LICENCES.md`; every new sound or image has its source and licence recorded (free / CC0 only); and the round's own tasks are done. Merge in round order, and after each merge pull `main` before starting the next round. If any condition fails, leave the PR open, say why in a PR comment, and carry on with the next round (stacked). Claude reviews merged PRs afterwards and will open fix-up requests under "Requests from Claude" if needed.


---

# Rounds 26–30 (added by Claude, 2026-11-26). Same protocol and the **self-merge rule** above (finish #26 first). Work in order, one PR per round.

## Round 26: theory-test sets (data)
- [x] Grew `content/quizzes/gb/bank/<rule-id>.json` to 13 questions per implemented rule (5 easy, 5 medium, 3 hard = 182 questions across 14 rules), generated `content/quizzes/gb/tests/set-01.json`–`set-10.json` (50 questions each, pass mark 43/50, 57 minutes, 40/40/20 difficulty mix, <= 15% per topic, <= 3 uses per question), added `content/quizzes/gb/tests/README.md`, and added `test_ten_balanced_theory_test_sets`.

## Round 27: coach voice variety (audio)
- [x] Added 80 plain-English `.v2` and `.v3` wordings (<= 12 words, 0 jargon) for all 40 `voice.<rule>.fault|good` keys in `voice.json`, generated Piper `en_GB-cori-medium` 16-bit PCM mono 44.1 kHz WAVs, updated `manifest.json` (207 total entries), regenerated `en-XA`, extended `test_audio.py`, and updated `content/audio/LICENCES.md`.

## Round 28: weather, vehicle and street sounds (audio, free CC0 only)
- [x] Added CC0 WAVs (`rain_loop.wav`, `wipers.wav`, `horn_short.wav`, `road_noise_town.wav`, `gravel_verge.wav`, `footsteps_pedestrian.wav`; 16-bit mono 44.1 kHz, −16 LUFS loops / −18 LUFS one-shots), updated `LICENCES.md` with source/licence/ratings, and extended `test_audio.py`. Left out `road_noise_motorway.wav` and `brake_squeal_soft.wav` (no suitable CC0 source found).

## Round 29: two more practice areas (pipeline data)
- [x] Built `content/cities/rural_practice/` (Meriden & Berkswell rural lanes, 60/30 mph, `SOURCE.md`, `anchors.json`, `pedestrian_routes.json`, `pois.json`, furniture) and `content/cities/ring_road_practice/` (Wolverhampton Ring Road A4150, dual carriageway + roundabouts + signals), added the 6 scenarios (`s5_rural_bends`, `s5_rural_narrow`, `s5_rural_village`, `s4_ring_lanes`, `s4_ring_rbt_multilane`, `s4_ring_lights`) not yet in `progression.json`, and added `pipeline/tests/test_practice_areas.py`.

## Round 30: tester guide and contributor docs (docs)
- [x] Added `docs/TESTING.md` (stage-by-stage OnePlus 12 manual test checklist covering audio, controls, mirrors, star targets, review drives, mock test, and known rough edges).
- [x] Added `docs/CONTENT_GUIDE.md` (how to add lessons, scenarios, quiz bank questions, voice lines, and OSM road packs with exact validation commands).
- [x] Regenerated `content/lessons/gb/IMPLEMENTATION.md` and `docs/CONTENT_HEALTH.md` to reflect everything through Round 30.

## Round 31: get the pipeline green again, then fill content gaps (pipeline data + audio)
Goal: `main` is green with a clean working tree, and the gaps in `docs/CONTENT_HEALTH.md` shrink. Branch: `hydrogen/r31-green-and-gaps`.

- [x] R31.0 **Clean the working tree first:** restored `audio.py`, `test_audio.py`, `gantry-messages.v0.schema.json`, and `LICENCES.md` non-engine rows; wired owner-supplied `engine_idle.mp3` and `engine_mid.mp3` (`owner-supplied, no licence required (owner decision 2026-11-27)`) in `manifest.json`, `LICENCES.md`, `ATTRIBUTIONS.md`, `credits.md`, `docs/TESTING.md`, and `test_audio.py`; added loop-join check request for Claude.
- [x] R31.1 **Health report quiz & voice columns:** updated `health.py` to count `content/lessons/gb/quiz/` (`Lesson Quiz`) and `content/quizzes/gb/bank/` (`Bank`) separately, fixed stage voice-line attribution (counting `.v2`/`.v3` + learn/scenario narrations across all stages), and added column assertion in `test_health.py`.
- [x] R31.2 **Coach voice for Stages 4, 5, 6 and 8:** verified all 14 implemented rules across Stages 0–8 already have plain-English voice lines + `.v2`/`.v3` variants in `voice.json` and `manifest.json` (`0` missing).
- [x] R31.3 **Quiz bank for Stage 6 and 7 rules:** verified all 14 currently implemented rules have 13 bank questions (`0` missing); Stage 6 & 7 rules remain `planned` in `rules.yaml` pending `Rules.Core` implementation.
- [x] R31.4 **Wire R29 practice areas into `progression.json`:** added `optionalPractice` (`rural_practice`, `ring_road_practice`, unlocked after Stage 3, not required for stage unlock) in `progression.v0.schema.json` and `progression.json`, updated `test_practice_areas.py`, and listed them for Claude.
- [x] R31.5 **Small tidy-ups:** moved `content/lessons/gb/diagrams/_contact_sheet.png` -> `docs/images/diagrams-contact-sheet.png` (unreferenced images now 0); `road_noise_motorway.wav` and `brake_squeal_soft.wav` remain omitted (no suitable verified CC0 source).
- [x] R31.6 **Wrap-up:** regenerated `rule_index.json`, `IMPLEMENTATION.md`, and `docs/CONTENT_HEALTH.md`, and added dated note in `docs/08-parallel-work-plan.md` §6.

## Round 32: rule specs for the next game build, thin quiz stages, honest reports (pipeline data + docs)
Goal: Claude can implement the next batch of rules straight from your specs, and the reports tell the truth. Branch: `hydrogen/r32-next-rules-specs`. R31 is merged; start from `main`.

- [x] R32.1 **Next-rules spec pack:** wrote `docs/specs/next-rules.md` covering the 20 highest-value planned rules across Stages 0–6 (verified on GOV.UK 2026-11-27, detection inputs, `test_marking.yaml` severities, and 2 pass + 2 fail cases each).
- [x] R32.2 **Scenarios for the 20 rules:** created 20 valid `scenario.v0` drafts in `content/scenarios/gb/drafts/` (not in lessons or `progression.json`) and `pipeline/tests/test_draft_scenarios.py`.
- [x] R32.3 **Stage 7 quiz bank:** wired `GB.GAP.TWO_SECOND` (rain stopping gap) and `GB.OBS.LANE_CHANGE` (night dual carriageway) into Stage 7 lessons (`21`, `22`), raising Stage 7's implemented-rule Bank count from 14 to 40 questions (all 14 implemented rules have 11–14 bank questions).
- [x] R32.4 **Lesson Quiz counter fix:** updated `health.py` to glob `gb-*.json` in `content/lessons/gb/quiz/` and added a non-zero assertion in `test_health.py`.
- [x] R32.5 **Health report split gap 1:** replaced the single 117-rule gap line with per-stage implemented-vs-planned counts (`S0: ... S8: ...`).
- [x] R32.6 **Wrap-up:** regenerated `rule_index.json`, `IMPLEMENTATION.md`, and `docs/CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, and readability.

## Round 33: audit the rule specs, then the next 20 (docs + draft scenarios)
Goal: Claude is implementing the R32 rules now, so the specs must be exact. Branch: `hydrogen/r33-spec-audit-and-batch-2`, from `main`.

- [x] R33.0 **Implemented-rule tracking fix:** fixed `scan_implemented_rules()` in `pipeline/ltl_pipeline/rulepack.py` to match all `public const string` `GB.*` constants (including comma-separated declarations and non-`Rule*` names), added `test_rules_core_cs_grep_matches_implemented_scan` in `pipeline/tests/test_rulepack.py`, regenerated `rules.yaml` (23 implemented, 108 planned), added voice lines + Piper WAVs + quiz banks + practice scenario wiring for the 9 newly-tracked rules, and replaced those 9 in Batch 1 with the next 9 planned rules.
- [x] R33.1 **Audit `docs/specs/next-rules.md` against GOV.UK:** re-checked every cited Highway Code rule and URL on 2026-11-27 (including Rules 175–178 for traffic lights/ASL/clear junction), separated single `test_marking.yaml` base severity from `Escalates to`, and recorded per-rule check dates.
- [x] R33.2 **Exact numeric thresholds:** added metres, mph, seconds, `PROPOSED` tags for judgement calls, and exact `RoadPack` v0.7 / `Sim.Core` field names for every rule in Batch 1.
- [x] R33.3 **Draft scenario alignment:** replaced the 9 obsolete Batch 1 drafts with 9 matching drafts for the replacement rules and updated `pipeline/tests/test_draft_scenarios.py` to enforce 1:1 spec↔draft correspondence.
- [x] R33.4 **Batch 2 specs and drafts:** wrote `docs/specs/next-rules-2.md` (20 planned rules across Stages 3–8: roundabouts, lane choice, weather, motorways, parking) and 20 matching `scenario.v0` drafts in `content/scenarios/gb/drafts/` (40 drafts total).
- [x] R33.5 **Wrap-up:** regenerated `docs/CONTENT_HEALTH.md`, `rule_index.json`, `IMPLEMENTATION.md`, `quiz_bank` `INDEX.md`, `en-XA`, and audio manifests; added dated note in `docs/08-parallel-work-plan.md` §6; verified `ruff`, `pytest`, and readability.

## Round 34: school practice, STOP junctions, and complex roundabouts (data + research)
Goal: content for rules Claude has just built, and the groundwork for 4-, 5- and 6-exit roundabouts. Branch: `hydrogen/r34-school-stop-complex-roundabouts`, from `main`. R33 is merged.

Claude has added and wired: `GB.SCH.SLOW` (school zones, from `warning_signs.json` entries with `kind: "school"`, 100 m radius around each sign, 20 mph) and `GB.JCT.STOP_SIGN` (a junction whose `junctionPriority.controlledBy` is `"stop"`). Neither has any practice content yet.

- [x] R34.1 **School-zone practice:** added optional Stage 4 lesson `content/lessons/gb/28-school-zones.json` (Stage 4 "Busy town" alongside overtaking cyclists and town following distance), 3 `scenario.v0` files (`s4_28_school_pass`, `s4_28_school_minor_30`, `s4_28_school_serious_ped` on `wolverhampton-test-area` / `wolverhampton`), original 4-question quiz (`gb-s4-28-school-zones.json`), diagram, Piper narration WAVs, `progression.json`, and `rule_index.json`, stating that the 20 mph cap is a **game assumption pending ADI review**.
- [x] R34.2 **STOP junctions:** found and fixed the `build.py` `is_junction` filter bug (degree-2 OSM `highway=stop` / `give_way` nodes were skipped unlike `trafficSignals`), rebuilt `suburb_practice` so `n_4506177992` emits `controlledBy: "stop"`, documented West Midlands `highway=stop` findings in `docs/specs/stop-junctions.md`, and added 2 STOP scenarios (`s3_suburb_stop_pass`, `s3_suburb_stop_roll`).
- [x] R34.3 **Complex roundabouts research:** wrote `docs/specs/complex-roundabouts.md` with real OSM-verified UK 4-, 5-, and 6-exit roundabouts in the West Midlands, recommended simplest build-first candidates (`way=792`, `way=759`, `way=12338359`), and documented required simulator features.
- [x] R34.4 **Tracking update:** verified `GB.SCH.SLOW` and `GB.JCT.STOP_SIGN` are marked `implemented` (23 implemented, 108 planned) across `rules.yaml`, `rule_index.json`, `IMPLEMENTATION.md`, and `docs/CONTENT_HEALTH.md`.
- [x] R34.5 **Wrap-up:** regenerated reports and audio manifests, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 35: make STOP junctions real, pick the first complex roundabout, more rule specs (data + docs)
Goal: finish what R34 started and prepare the next game build. Branch: `hydrogen/r35-stop-roundabout-specs`, from `main`. R34 is merged and reviewed (good work on the school lesson, the `build.py` fix and the roundabout research).

- [x] R35.1 **STOP junction attachment fix:** updated `build.py` to attach degree-2 `stop` / `giveWay` approach nodes to the nearest 3+-arm junction within 25 m (`direction`-aware with fallback), keeping the approach link minor (`l_23389071_0` on `n_19101408` in `suburb_practice`, `majorLinks = ['l_195588955_11', 'l_195588955_12']`), rebuilt `suburb_practice`, and added `test_every_stop_priority_has_minor_approach_link` in `pipeline/tests/test_suburb_practice.py`. (Of the 6 West Midlands STOP junctions in `docs/specs/stop-junctions.md`, `n_4506177992` -> `n_19101408` is inside `suburb_practice` and now has a minor approach; the other 5 are outside current pack bboxes.)
- [x] R35.2 **Real STOP scenarios:** updated `s3_suburb_stop_pass.json` and `s3_suburb_stop_roll.json` on `suburb_practice` to finish at `join` (`Wergs Road`, after the STOP junction) and validated against `scenario.v0.schema.json`.
- [x] R35.3 **First complex roundabout:** wrote `docs/specs/roundabout-4-exit-build.md` for Queslett / Aldridge Road Roundabout (`way=792`, `52.565552, -1.885967`) with OSM-verified arm bearings, entry/exit lane counts, lane markings, 30/40 mph speed limits, 3 `route.v0` practice routes, and gaps in `Sim.Core/TwoLaneRoundabout.cs` & `Roundabout.cs`.
- [x] R35.4 **Rule specs, batch 3:** wrote `docs/specs/next-rules-3.md` for the 10 next highest-value planned rules (all verified unimplemented in `core/Rules.Core/*.cs`) and added 10 matching drafts in `content/scenarios/gb/drafts/` (50 drafts total, validated 1:1 in `test_draft_scenarios.py`).
- [x] R35.5 **Theory test content check:** audited all 150 questions across `set-01.json`, `set-02.json`, and `set-03.json` against GOV.UK, recorded findings in `docs/specs/theory-audit.md`, normalised all-caps `MUST`/`STOP`/`RED`/`AMBER`/`GREEN` in the quiz bank, and rebuilt `set-01`–`set-10`.
- [x] R35.6 **Wrap-up:** regenerated `CONTENT_HEALTH.md`, `rule_index.json`, and `IMPLEMENTATION.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 36: turning lesson, the Queslett roundabout pack, and the rest of the theory audit (data + docs)
Goal: content for the new turning rules and the first complex roundabout. Branch: `hydrogen/r36-turning-queslett-theory`, from `main`. **Run `git checkout main && git pull` first**: main now includes the steering/pedal redesign and the theory-test mode. R35 is merged and reviewed (the STOP junction now works in the game: the test for it passes).

Claude has added: `GB.JCT.TURN_NEAR` (signal left at least 2 s before a left turn at a junction) and `GB.JCT.TURN_FAR_GAP` (turning right: no oncoming car within 3.5 s of the car, none braking for you). Both run in every town course.

- [x] R36.1 **Turning lesson:** added Stage 1 optional lesson `content/lessons/gb/29-turning-left-right.json` ("Turning left and right at junctions", `GB.JCT.TURN_NEAR` + `GB.JCT.TURN_FAR_GAP`), 4 `scenario.v0` scenarios (`s1_29_left_early_signal`, `s1_29_left_no_signal`, `s1_29_right_clear_gap`, `s1_29_right_oncoming_cut`), original quiz (`gb-s1-29-turning-left-right.json`, 3 questions per `quiz.v0` `maxItems: 3`), badge, diagram, narration WAVs, `progression.json`, and `rule_index.json`, stating that the 2 s and 3.5 s thresholds are game assumptions pending ADI review.
- [x] R36.2 **Queslett pack:** built `content/cities/queslett_roundabout/` (`roadpack.json` with 97 nodes, 116 links, 70 `laneConnections`, `buildings.json`, `roundabout_furniture.json`, 3 connected `route.v0` routes in `routes.json`, and `QA.md` noting it awaits `TwoLaneRoundabout` 4-exit extension; < 5 MB), plus `pipeline/tests/test_queslett_roundabout.py`.
- [x] R36.3 **Finish theory audit:** audited all 500 questions across `set-01`–`set-10` against GOV.UK and updated `docs/specs/theory-audit.md` (`0` factual/rule mismatches).
- [x] R36.4 **Shorten long theory wording:** split and shortened all ~153 long (`16–26` word) questions and explanations across the 24 quiz bank files to `<= 15` words per sentence (`0` bank readability errors) and rebuilt `set-01`–`set-10`.
- [x] R36.5 **Implemented-rule tracking:** wired newly-implemented `GB.JCT.TURN_FAR_GAP` (quiz bank, voice + WAVs, practice, replaced in `next-rules.md` with `GB.SIG.HEADLIGHT_FLASH`), confirming `GB.JCT.TURN_NEAR`, `GB.JCT.TURN_FAR_GAP`, `GB.JCT.STOP_SIGN`, and `GB.SCH.SLOW` are all marked `implemented` (25 implemented, 106 planned).
- [x] R36.6 **Wrap-up:** regenerated all reports and assets, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 37: the instructor review pack, localisation readiness, and first-run text (docs + strings)
Goal: prepare the things the owner will need before launch. Branch: `hydrogen/r37-adi-pack-localisation-firstrun`, from `main` (or stacked on R36's branch if R36 is not merged yet). Start after R36; do not wait for a merge.

- [x] R37.1 **ADI review pack:** wrote `docs/adi-review/thresholds.md` (every implemented and `PROPOSED`/`ASSUMPTION` judging threshold with Highway Code rule, unit, rationale, and ADI question), `docs/adi-review/scenarios-to-watch.md` (15 critical teaching scenarios), and `docs/adi-review/questions.md` (7 open questions across rounds).
- [x] R37.2 **Localisation readiness:** wrote `docs/localisation-guide.md`, added `pipeline/ltl_pipeline/l10n.py` (`python -m ltl_pipeline.l10n`) + `pipeline/tests/test_l10n.py`, and added it as a warning-only step (`continue-on-error: true`) in `.github/workflows/pipeline.yml`.
- [x] R37.3 **First-run and settings text:** drafted plain B1 English keys for welcome, 18+ age check, language picker, permissions, free-3-lessons offer, £14.99 one-off unlock, restore purchase, and extended Settings in `content/countries/gb/strings/en/ui.json` + `en-XA`, and documented screens/buttons in `docs/specs/first-run-screens.md`.
- [x] R37.4 **Accessibility text pass:** audited all strings, diagrams, icons, and badges in `docs/specs/accessibility-audit.md`, and added `a11y.icon.*`, `a11y.diagram.lesson`, and `a11y.badge.lesson` keys to `ui.json` + `en-XA`.
- [x] R37.5 **Wrap-up:** regenerated `en-XA` and `docs/CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, readability, and `l10n`.

## Round 38: a second city, and more mock tests (pipeline data)
Goal: prove the city-pack pipeline works beyond Wolverhampton and give learners more full mock drives. Branch: `hydrogen/r38-second-city-mock-tests`. Start after R37.

- [x] R38.1 **Second city pack:** chose **Coventry Ring Road & City Centre** (`content/cities/coventry/`, 2 × 2 km centred at `52.4080, -1.5105`, ODbL © OpenStreetMap contributors) for its grade-separated ring-road gyratory and rich OSM coverage (47 signals, 196 crossings, 589 speed-tagged ways, 503 lane-tagged ways); built `roadpack.json` (3.08 MB, all files < 5 MB), `buildings.json`, `pois.json`, signs, street names, speed signs, bus stops, warning signs, `SOURCE.md`, and `QA.md`.
- [x] R38.2 **Mock tests:** added `coventry-mock-test` (`coventry/routes.json`, 98 links, 3,896 m) and `suburb-mock-test` (`suburb_practice/routes.json`, 23 links, 3,822 m), plus Stage 8 lessons `30-mock-test-suburb-rural.json` (`s8_30_suburb_mock`, `s8_30_rural_mock`) and `31-mock-test-coventry.json` (`s8_31_coventry_mock_satnav`, `s8_31_coventry_mock_signs`) (numbered 30–31 since Lesson 29 was added in R36) with original quizzes, badges, diagrams, narration WAVs, `progression.json`, and `rule_index.json`.
- [x] R38.3 **Route checker:** added `pipeline/tests/test_routes_integrity.py` verifying every `content/cities/*/routes.json` is legal (no one-way breaches or banned turns), connected, and timed within 25% of `estimatedMinutes` (aligned `queslett_roundabout` and `wolverhampton-test-area` `estimatedMinutes` accordingly).
- [x] R38.4 **Wrap-up:** regenerated `CONTENT_HEALTH.md`, `IMPLEMENTATION.md`, `rule_index.json`, and audio manifests, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 39: land R37, Coventry practice, honest store claims, and rule explainers (pipeline data + docs)
Goal: finish what is open and use the second city. Branch: `hydrogen/r39-coventry-claims-explainers`, from `main`. R36 and R38 are merged and reviewed (CI green; thanks, the route checker is a good safety net).

- [x] R39.0 **Land R37 first.** Merged `main` into `hydrogen/r37-adi-pack-localisation-firstrun`, expanded `docs/adi-review/thresholds.md` with all `ASSUMPTION`/`PROPOSED` tolerances in `core/Rules.Core/*.cs` (including `GB.JCT.TURN_NEAR` 0.7 rad and `GB.JCT.TURN_FAR_GAP` 70 m / 1.5 s / 2.0 / 4.0 m/s²), verified `ruff`/`pytest`/`readability`, pushed (`f8131aa`), and notified PR #39.
- [x] R39.1 **Coventry practice.** Added Stage 4 optional Lesson 32 `"The ring road"` (`32-coventry-ring-road.json`, `order: 32`) with 6 short `coventry` practice scenarios (`s4_32_cov_*`) using implemented rules, original 3-question quiz, badge, diagram, `progression.json`, and `rule_index.json` (raised `lesson.v0.schema.json` `scenarios.maxItems` to 8).
- [x] R39.2 **Store claims match the build.** Updated `content/store/en/claims.yaml`, `listing.md`, `screenshots.md`, and `content/store/listing/en.md` for 32 lessons, 10 mock theory tests (50 questions, 43 to pass, 57 minutes), school-zone, STOP-sign, and turning-signal rules with no DVSA/official/pass guarantees, keeping 18+, £14.99, and 3 free lessons, plus `test_every_claim_has_valid_evidence_files`.
- [x] R39.3 **Rule explainer cards.** Added `content/countries/gb/strings/en/explainers.json` (`<= 60` words per card across all 25 implemented rules) + `en-XA/explainers.json` (`strings.v0` `explainers` kind + `pseudolocale.py`) + `test_explainers.py`.
- [x] R39.4 **Batch 4 specs.** Wrote `docs/specs/next-rules-4.md` for 10 remaining planned rules (skipping Batches 1–3 and implemented rules) + 10 `draft_*.json` scenarios in `content/scenarios/gb/drafts/` (`60` drafts total in `test_draft_scenarios.py`).
- [x] R39.5 **Wrap-up.** Regenerated badges, diagrams, `rules.yaml`, `en-XA`, `rule_index.json`, `IMPLEMENTATION.md`, audio manifests, and `CONTENT_HEALTH.md`; updated `docs/08-parallel-work-plan.md` §6; verified `ruff`, `pytest`, schema validation, and readability.

## Round 40: scenario difficulty and replay value (pipeline data)
Goal: make each lesson worth replaying. Branch: `hydrogen/r40-difficulty-replay`. Start after R39.

- [x] R40.1 **Difficulty ladder.** Documented 4-factor difficulty rating (`1..3`) in `docs/specs/difficulty.md`, added optional `difficulty` (`1..3`) to `scenario.v0.schema.json` and all 74 lesson scenarios (first scenario per lesson rated `1`, neighbour step `<= 1`), and added `pipeline/tests/test_difficulty.py`.
- [x] R40.2 **Variants.** Added optional `variants` array to `lesson.v0.schema.json` and created 20 replay variants (`_b`, `_c`) across 10 central scenarios (moving off, T-junctions, STOP, right turn, signals, zebra, box junction, roundabouts, school zone) with validation in `test_difficulty.py`.
- [x] R40.3 **Coach tips by difficulty.** Added 31 plain-English `.tip` voice keys (`<= 12` words each) to `content/countries/gb/strings/en/voice.json`, generated Piper WAVs, `manifest.json`, and `en-XA`, and added `.tip` parity + length checks in `test_audio.py`.
- [x] R40.4 **Wrap-up.** Regenerated `en-XA`, audio manifests, `rule_index.json`, `IMPLEMENTATION.md`, and `CONTENT_HEALTH.md`; updated `docs/08-parallel-work-plan.md` §6; verified `ruff`, `pytest`, schema validation, and readability.

## Round 41: machine-readable rule fixtures, tester guide v2, thinner quiz stages (data + docs)
Goal: make the next rules faster and safer for Claude to build, and keep the owner's phone testing current. Branch: `hydrogen/r41-fixtures-tester-guide`, from `main`. R39 and R40 are merged and reviewed (CI green, 86 pipeline tests, claims tests tied to files; good work).

- [x] R41.0 **PR #39 (R37) merged.** Ran `python -m ltl_pipeline.l10n` after merge: 0 missing keys locales, 0 extra keys locales, 0 placeholder mismatches, 0 long button strings (`> 40` chars), and 293 hardcoded English fields outside `strings/` (lessons/quizzes/scenarios).
- [x] R41.1 **Rule fixtures as data.** Created `content/schemas/rulefixture.v0.schema.json`, `validate_rulefixture_file` in `schema.py`, all 10 Batch 3 fixtures in `content/fixtures/rules/<RULE_ID>.json` (each with 2 pass, 1 minor, 1 serious/dangerous drive from `next-rules-3.md` thresholds), and `pipeline/tests/test_rule_fixtures.py`.
- [x] R41.2 **Tester guide v2.** Rewrote `docs/TESTING.md` as a phone-ready checklist covering steering/pedals/indicators above wheel & brake/aim assist, 10 mock theory tests, turning/signalling, school zones, STOP junctions, Coventry Lesson 32, difficulty & `_b`/`_c` variants, `.tip` coach lines, and Wolverhampton/Coventry mock tests.
- [x] R41.3 **Thin quiz stages.** Verified all implemented rules taught in Stages 5, 6, and 7 (`GB.GAP.TWO_SECOND`, `GB.OBS.LANE_CHANGE`, `GB.SIG.TIMELY`, `GB.SPD.OVER_LIMIT`) have `>= 13` original GOV.UK-verified questions in `content/quizzes/gb/bank/` and added `test_stages_5_6_7_implemented_rules_have_at_least_13_questions` in `test_quiz_bank.py`.
- [x] R41.4 **Hard-coded English plan.** Wrote `docs/specs/l10n-extraction-plan.md` grouping the 245 hard-coded English fields by file type, migration priority, effort estimate, key scheme, and extraction order.
- [x] R41.5 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 42: release-candidate checks and download size (pipeline + docs)
Goal: know exactly what a store build needs. Branch: `hydrogen/r42-release-checks-size`. Start after R41.

- [x] R42.1 **Release check.** Added `python -m ltl_pipeline.release_check` checking shipped audio/image/city licences, `claims.yaml` evidence files, `UNVERIFIED` markers in shipped rules, `18+`/`£14.99`/`© OpenStreetMap contributors` legal strings, and unresolved placeholders in `content/**` and `docs/store/**`, plus `pipeline/tests/test_release_check.py`. (CI warning step left for owner/Claude to avoid `.github/**` edits.)
- [x] R42.2 **Download size.** Measured `content/` (118.40 MB across 931 files; voice WAVs 99.31 MB, city packs 13.57 MB, SFX 3.55 MB) and `unity/Assets/Scenes/` (49.74 MB) in `docs/specs/download-size.md`, detailing safe Unity Ogg Vorbis compression (~30–35 MB APK saving, no Opus) and first-run Play Asset Delivery candidates (~9–12 MB).
- [x] R42.3 **Wrap-up.** Added dated note in `docs/08-parallel-work-plan.md` §6 and verified `ruff`, `pytest`, schema validation, and readability.

## Round 43: fixtures that the rule code can replay (data)
Goal: Claude's replay harness (`core/Rules.Core.Tests/RuleFixtureTests.cs`) now runs your `content/fixtures/rules` drives against the real rules. It found two mismatches for `GB.SIG.MISLEADING`; fix them and widen the format. Branch: `hydrogen/r43-replayable-fixtures`, from `main`. R41 and R42 are merged and reviewed (thanks: the fixtures run first time).

How the harness reads a drive: it interpolates `playerKeyframes` and other users' `keyframes` at 50 Hz (positions and speed linearly, heading by the shortest turn, `indicator` as steps), feeds the rule, and checks `expectedEvents`: `outcome: "pass"` means **no fault** for that rule; `outcome: "fault"` means a fault of exactly that `severity` appears. It ignores rules that are not implemented yet. Run it with `cd core && dotnet test --filter RuleFixtureTests`.

- [x] R43.1 **Geometry in `environment`.** Extended `content/schemas/rulefixture.v0.schema.json` (additive) with optional `environment.junctionCentres`, `stopLines`, `schoolSigns`, and `crossings`; added `junctionCentres` to `GB.SIG.MISLEADING:serious_mislead_waiting_car` and geometry to `GB.JCT.DUAL_CROSS`, `GB.XNG.LIGHT_CROSSINGS`, `GB.XNG.SCHOOL_PATROL`, and the new fixtures.
- [x] R43.2 **Fixtures for the rules that already exist.** Added 6 new fixture files (`GB.SCH.SLOW`, `GB.JCT.STOP_SIGN`, `GB.JCT.TURN_NEAR`, `GB.JCT.TURN_FAR_GAP`, `GB.SPD.OVER_LIMIT`, `GB.GAP.TWO_SECOND`) and 3 extra cases to `GB.SIG.MISLEADING` (`pass_cancel_within_2s_after_turn`, `pass_wait_at_lights_with_indicator`, `minor_left_on_after_lane_change`); all 6 active `GB.SIG.MISLEADING` drives pass `dotnet test --filter RuleFixtureTests`.
- [x] R43.3 **Fixture lint.** Added keyframe lint checks in `pipeline/tests/test_rule_fixtures.py` (`expectedEvents.timeS` within keyframe range, speed/distance consistency within 15%, heading delta `<= 120°`, and `kind` matching `severity`) and aligned all 16 fixtures (67 drives).
- [x] R43.4 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 44: tidy the fixtures, lessons for the new scenes (data)
Goal: the replay harness now runs 6 more rules' drives (54 of 60 drives replay; the other 6 are listed below as known mismatches). Branch: `hydrogen/r44-fixture-fixes-lessons`, from `main`. R43 is merged and reviewed: 54 of your drives now pass against the real code, which is very good first-time accuracy.

- [x] R44.1 **Fix four fixtures** (`GB.JCT.TURN_FAR_GAP:minor_tight_gap_38s` converted to `pass_gap_38s`; `GB.SIG.MISLEADING:serious_mislead_waiting_car` has `environment.junctionCentres`; `GB.JCT.TURN_NEAR:serious_no_signal_near_cyclist` cyclist moved to inside path `x=-2.5, z=0..15` avoiding collision; `GB.JCT.STOP_SIGN:minor_slow_roll_04mps` kept as ADI-pending example and logged under Requests from Hydrogen / ADI review).
- [x] R44.2 **Playable now.** Checked all scenarios on `suburb_practice`, `rural_practice`, `ring_road_practice`, `coventry`, and `queslett_roundabout`: fixed `s4_ring_rbt_multilane.json` anchor (`join` -> `start`) and added `test_all_scenarios_on_new_city_packs_have_valid_anchors` in `test_scenarios.py`.
- [x] R44.3 **Queslett lesson.** Added optional Stage 4 Lesson 33 `"A big four-way roundabout"` (`33-queslett-roundabout.json`, `order: 33`) with 3 scenarios (`s4_33_queslett_exit1_left`, `exit2_ahead`, `exit3_right`), original 3-question quiz, badge, diagram, narration WAVs, `progression.json`, and `rule_index.json` (noting in lesson text and PR that `GB.RBT.*` lane-choice judging still needs extending to this 4-exit pack).
- [x] R44.4 **Wrap-up.** Regenerated badges, diagrams, `rule_index.json`, `IMPLEMENTATION.md`, audio manifests, and `CONTENT_HEALTH.md`; updated `docs/08-parallel-work-plan.md` §6; verified `ruff`, `pytest`, schema validation, readability, and `dotnet test --filter RuleFixtureTests`.

## Round 45: lane-change data for road drawing, ring-road lesson starts, batch-4 fixtures (pipeline data)
Goal: help Claude draw merges and drops properly and put the ring-road lessons on the ring road. Branch: `hydrogen/r45-lane-changes-ringroad-fixtures`, from `main`. R44 is merged and reviewed (the anchor check and Queslett lesson are exactly what was needed).

What Claude found on the phone: on pack-based maps the lane merges and drops are drawn as separate strips with their own parallel lane lines, so you see short diagonal dashes beside the car instead of the UK tapered merge marking, and free drive was starting on side streets (fixed on Claude's side: free drive now picks a dual carriageway near the middle).

- [x] R45.1 **Lane-change data.** Created `content/schemas/lanechanges.v0.schema.json`, `validate_lanechanges_file` in `schema.py`, `lane_changes.json` across all 8 city packs in `content/cities/*/`, and `pipeline/tests/test_lane_changes.py` (verifying every node/link id, lane counts, joiningLinkId on merges, and nearside/offside on lane drops).
- [x] R45.2 **Ring-road lessons on the ring road.** Moved `start` in `content/cities/coventry/anchors.json` to `l_132750868_0` (Ringway Whitefriars A4053, `lanesForward=2`, `40 mph`) and in `content/cities/ring_road_practice/anchors.json` to `l_146803779_0` (Ring Road St. Davids A4150, `lanesForward=2`, `40 mph`), updated `QA.md` for both packs, and added `test_ring_and_dual_scenarios_start_on_multilane_link` in `test_scenarios.py`.
- [x] R45.3 **Fixtures for batch 4.** Wrote 10 Batch 4 rule fixture packs (`GB.SPD.STREET_LIGHTING`, `GB.SPD.WORKS_TEMP`, `GB.SPD.VARIABLE`, `GB.RBT.DOUBLE_MINI`, `GB.XNG.PARALLEL`, `GB.VRU.PASS_PEDESTRIAN`, `GB.VRU.CYCLE_LANE_BROKEN`, `GB.BUS.LANE_HOURS`, `GB.EMG.LET_PASS`, `GB.OVT.UNSAFE_PLACE`) in `content/fixtures/rules/` (2 pass, 1 minor, 1 serious/dangerous each) and verified all 26 fixtures pass `test_rule_fixtures.py` lint.
- [x] R45.4 **Roundabout lesson check.** Wrote `docs/specs/roundabout-scenarios.md` documenting entry arms, exit numbers, and expected lanes for Lessons 31, 32, 33 and `ring_road_practice` scenarios across `coventry`, `ring_road_practice`, and `queslett_roundabout`.
- [x] R45.5 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, readability, and `dotnet test --filter RuleFixtureTests`.

## Round 46: taper-worthy lane changes, roundabout lane data, course-to-scene check (pipeline data)
Goal: finish the data Claude needs for merge markings and roundabout lane choice. Branch: `hydrogen/r46-tapers-roundabout-lanes`, from `main`. R45 is merged and reviewed (CI green; 93 pipeline tests, 177 rule tests).

Review notes on R45: `lane_changes.json` lists every side-road join as a `merge` or `diverge` (Coventry has 513 merges and 653 diverges). That is correct data but far too many to draw as UK lane tapers; only lane drops, lane gains and slip-road joins get a taper.

- [x] R46.1 **Mark the ones worth drawing.** Added `taper` boolean (`true` for `lane_drop`/`lane_gain` and one-way slip `merge`/`diverge` running >= 40 m alongside the main carriageway; `false` for side-road joins), `side`, and `lengthM` to all 8 `lane_changes.json` packs, updated `lanechanges.v0.schema.json`, added per-pack tests, and printed taper counts in each `QA.md`.
- [x] R46.2 **Roundabout lane data.** Added `content/schemas/roundaboutlanes.v0.schema.json`, `validate_roundaboutlanes_file`, `ltl_pipeline.roundabout_lanes`, and `roundabout_lanes.json` across all 8 packs with OSM `turn:lanes` / `markings_guess` (Highway Code Rule 186) and `test_roundabout_lanes.py`.
- [x] R46.3 **Every course has a scene.** Added `test_every_scenario_course_has_scene_and_pack` in `pipeline/tests/test_scenarios.py` checking every scenario `course` against `SceneFor` in `LessonSession.cs` and built-in/city folders.
- [x] R46.4 **Tester guide for the new build.** Updated `docs/TESTING.md` §5 with what-to-do, expected behaviour, and bug checks for free-drive start, theory Exit/drag-scroll, pack roundabouts, left/right turns, and uncancelled indicators.
- [x] R46.5 **Batch 5 specs.** Wrote `docs/specs/next-rules-5.md` for the next 10 unimplemented rules (skipping implemented rules and Batch 4).
- [x] R46.7 **Fix two fixtures** (`GB.VRU.PASS_PEDESTRIAN:pass_15mph_22m_wide` and `minor_22mph_21m_wide` updated with body-to-pedestrian offsets `x=3.1` and `x=3.0` held steady; added `GB.VRU.PASS_PEDESTRIAN` to `explainers.json`, `rules.yaml` `implemented`, `voice.json` + WAVs, `GB.VRU.PASS_PEDESTRIAN.json` 13-question quiz bank, and Lesson 36 practice scenarios; Claude to remove `KnownMismatches` in `core/Rules.Core.Tests/RuleFixtureTests.cs`).
- [x] R46.6 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 47: content depth for the stages with the fewest lessons (data)
Goal: Stages 5 and 6 are the thinnest in lessons. Branch: `hydrogen/r47-stage5-6-depth`. Start after R46.

- [x] R47.1 **Stage 5 (faster roads).** Added 3 optional lessons (`34-single-carriageway-overtaking.json`, `35-national-speed-limit.json`, `36-rural-roads-conditions.json`) using only implemented rules (`GB.OBS.LANE_CHANGE`, `GB.GAP.TWO_SECOND`, `GB.SPD.OVER_LIMIT`, `GB.POS.KEEP_LEFT`, `GB.SIG.TIMELY`, `GB.VRU.PASS_CYCLIST`), 9 main scenarios + 6 `_b`/`_c` variants on `rural_practice` / `dual_carriageway`, original quizzes, diagrams, badges, narration WAVs, `en-XA`, `progression.json`, `rule_index.json`, and GOV.UK URLs verified 2026-11-28.
- [x] R47.2 **Stage 6 (motorways).** Added 2 optional lessons (`37-motorway-leaving-slip-roads.json`, `38-motorway-safe-distance.json`) on `motorway` using only implemented rules, 6 main scenarios + 4 `_b`/`_c` variants, original quizzes (including countdown markers & 53 m / 73 m / 96 m stopping distances), diagrams, badges, narration WAVs, `en-XA`, `progression.json`, `rule_index.json`, and GOV.UK URLs verified 2026-11-28.
- [x] R47.3 **Quiz bank balance.** Added 5 B1 questions (`qb_pos_kl_9`–`qb_pos_kl_13`) to `content/quizzes/gb/bank/GB.POS.KEEP_LEFT.json` bringing every Stage 5–7 taught rule to `>= 13` bank questions.
- [x] R47.4 **Wrap-up.** Regenerated `IMPLEMENTATION.md` and `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest` (110 passed), schema validation, and readability (0 errors).

## Round 48: slip-road joins, mini-roundabouts, batch-5 fixtures, verified roundabout lanes (pipeline data)
Goal: data for the next things Claude will draw and judge. Branch: `hydrogen/r48-slips-minis-fixtures`, from `main`. R46 is merged and reviewed: `taper` flags and `roundabout_lanes.json` are exactly what was needed (Claude now draws 61 lane-drop and lane-gain tapers and will build lane choice from your file).

- [x] R48.1 **Slip-road joins.** Created `content/schemas/slipjoins.v0.schema.json`, `validate_slipjoins_file`, `ltl_pipeline.slip_joins`, and `slip_joins.json` across all 8 packs for taper `merge`/`diverge` entries (`coventry` 22, `m54-j2` 13, `ring_road_practice` 6, `wolverhampton` 4, others 0), marked default priority `UNVERIFIED`, printed counts in `QA.md`, and added `test_slip_joins.py`.
- [x] R48.2 **Mini-roundabouts.** Wrote `docs/specs/mini-roundabouts.md` (Highway Code Rules 188 & 192, checked 2026-11-28), `content/fixtures/rules/GB.RBT.MINI.json` (2 pass, 1 minor, 1 serious), `ltl_pipeline.mini_roundabouts` generating `mini_roundabouts.json` across all 8 packs with `test_mini_roundabouts.py`, and 2 `coventry` draft scenarios (`mini_rbt_approach.json`, `mini_rbt_give_way.json`).
- [x] R48.3 **Batch 5 fixtures.** Wrote the remaining 9 Batch 5 rule fixture packs in `content/fixtures/rules/` (`GB.SPD.PROGRESS` already in Batch 3) with `environment` geometry, steady clearances, and all 36 fixture packs passing `test_rule_fixtures.py` lint.
- [x] R48.4 **Verify the roundabout lanes.** Audited all 41 roundabouts / 171 entry lanes across the 8 packs against `west-midlands-latest.osm.pbf` (`4` `osm_turn_lanes`, `167` `markings_guess`) and wrote `docs/specs/roundabout-lanes-audit.md` with per-pack counts and the top 10 Street View priorities.
- [x] R48.5 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 49: refresh the instructor pack and finish the open fixtures (docs + data)
Goal: the instructor pack must match the code Claude has shipped since R37. Branch: `hydrogen/r49-adi-refresh`. Start after R48.

- [x] R49.1 **ADI pack refresh.** Updated `docs/adi-review/thresholds.md` with current `core/Rules.Core/*.cs` thresholds for `GB.SIG.MISLEADING`, `GB.JCT.TURN_NEAR`, `GB.JCT.TURN_FAR_GAP`, `GB.VRU.PASS_PEDESTRIAN`, `PackRoundaboutRule` (`GB.RBT.SIGNAL_APPROACH` / `SIGNAL_EXIT` / `WRONG_WAY`), and `GB.JCT.STOP_SIGN` (`0.4 m/s` roll question), with one ADI question per row.
- [x] R49.2 **Open fixtures.** Audited all 5 `KnownMismatches` entries in `core/Rules.Core.Tests/RuleFixtureTests.cs` in `docs/specs/fixture-status.md` (noting the 2 `GB.VRU.PASS_PEDESTRIAN` fixtures fixed in PR #49 for Claude to remove, `GB.SIG.MISLEADING:serious_mislead_waiting_car` ready in data awaiting `SignalCancelRule.cs`, and the 2 open ADI/spec decisions).
- [x] R49.3 **Rule status table.** Created `pipeline/ltl_pipeline/rule_status.py`, generated `docs/specs/rule-status.md` across all rules in `rules.yaml`, added `test_rule_status.py`, and linked it from `docs/CONTENT_HEALTH.md`.
- [x] R49.4 **Wrap-up.** Added dated note in `docs/08-parallel-work-plan.md` §6 and verified `ruff`, `pytest`, schema validation, and readability.

## Round 50: complete the Queslett pack and check the furniture (pipeline data)
Goal: the Queslett roundabout map has no signs at all on the phone. Branch: `hydrogen/r50-queslett-signs`, from `main`.

What Claude found from a phone screenshot: Queslett has only `roadpack.json`, `buildings.json`, `routes.json`, the lane files and `roundabout_furniture.json`, so there are no direction signs, speed limit signs, street name plates, bus stops, warning signs or POIs, unlike Coventry. Claude has now added drawing for `roundabout_furniture.json` (it was ignored before on every map) and fixed a bug where the ordinary left-turn and right-turn rules fired around roundabouts.

- [x] R50.1 **Queslett furniture.** Generated `direction_signs.json` (14), `speed_signs.json` (40), `street_names.json` (66), `bus_stops.json` (5), `warning_signs.json` (0), `pois.json` (5), and `anchors.json` (1, `start` on `l_790_2`) for `content/cities/queslett_roundabout/` using the OSM generators, and recorded counts in `QA.md`.
- [x] R50.2 **Pack completeness test.** Added `pipeline/tests/test_pack_completeness.py` checking all 7 scenario city packs for standard furniture files or explicit `furnitureNotApplicable` entries in `config.yaml`, and added `anchors.json` (`start`) for `wolverhampton` and `wolverhampton-test-area`.
- [x] R50.3 **Check the roundabout furniture against GOV.UK.** Verified Diagram 510 (roundabout ahead warning), Diagram 610 (keep left — blue circle with white arrow), Diagram 611.1 (mini-roundabout — blue circle with three white arrows), and Diagram 515 (black-and-white chevron board) on GOV.UK (`https://www.gov.uk/government/publications/know-your-traffic-signs` and `https://www.gov.uk/guidance/the-highway-code/traffic-signs`, checked `2026-11-28`); updated `roundabout-furniture.v0.schema.json` and `roundabout_furniture.py` with `signKind` (`keep_left`, `mini_roundabout`, `chevron`) and `verifiedOn: "2026-11-28"`, and regenerated `roundabout_furniture.json` for `queslett_roundabout`, `wolverhampton`, and `wolverhampton-test-area`.
- [x] R50.4 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 51: street furniture that makes the maps look like streets (pipeline data)
Goal: the maps are mostly roads and boxes. Add the furniture that tells a driver where they are. Branch: `hydrogen/r51-street-furniture`, from `main`. Start after R50 (Queslett signs); do not wait for a merge.

For each file below: new schema (pre-agreed), generated from OSM for every pack in `content/cities/` that is used as a course, validated by a per-pack test, counts in `QA.md`, every item at least 1 m clear of the carriageway (use the same push-off helper checks as signs), none inside a building footprint, and a cap per pack so no scene file passes 5 MB. Claude will draw each kind; keep `kind` values simple.

- [x] R51.1 **Street lights.** Created `content/schemas/streetlights.v0.schema.json`, `validate_streetlights_file`, and generated `street_lights.json` across all 8 packs from OSM `highway=street_lamp` / `lit=yes` (`35 m` residential/secondary, `40 m` trunk/primary nearside kerb, motorways skipped), `>= 1 m` clear of carriageway and outside buildings.
- [x] R51.2 **Trees and hedges.** Created `content/schemas/trees.v0.schema.json`, `validate_trees_file`, and generated `trees.json` across all 8 packs from OSM `natural=tree` and `natural=tree_row` (sampled every 8 m) with `small`/`medium`/`large` sizes.
- [x] R51.3 **Crossing furniture.** Created `content/schemas/crossingfurniture.v0.schema.json`, `validate_crossingfurniture_file`, and generated `crossing_furniture.json` across all 8 packs with paired Belisha beacons (zebra) and signal poles + button boxes (controlled crossings).
- [x] R51.4 **Bollards, benches, bus shelters, post boxes.** Created `content/schemas/smallfurniture.v0.schema.json`, `validate_smallfurniture_file`, and generated `small_furniture.json` across all 8 packs (capped at 300 bollards, 100 benches, 100 shelters, 60 post boxes, 100 bins) with `test_world_props.py` and counts in `QA.md`.
- [x] R51.5 **Sign audit (all packs).** Created `ltl_pipeline.sign_audit` and `test_sign_audit.py` across all 8 packs: checked 5,515 signs, removed 165 inside building footprints and 150 `< 3 m` duplicates, aligned 113 headings within 30 deg of local link tangent, and wrote `docs/specs/sign-audit.md`.
- [x] R51.6 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 52: pedestrian data audit and false-positive lap routes (pipeline data)
Goal: help Claude find and prevent false faults like the "passed someone in the road" bug (`docs/BUGS.md` B1). Branch: `hydrogen/r52-pedestrian-audit-laps`, from `main`.

- [x] R52.1 **Pedestrian route audit.** Added `kind` (`crossing`, `along_pavement`, `along_road`) to `pedroutes.v0.schema.json`, created `ltl_pipeline.pedestrian_audit` auditing all 4 packs with pedestrian routes (`ring_road_practice`, `rural_practice`, `suburb_practice`, `wolverhampton`), pushed edge-running `along_road` routes off the carriageway, wrote `docs/specs/pedestrian-audit.md` (67 initial offenders, top 20 listed), and added `test_pedestrian_audit.py` verifying zero `along_pavement` points inside carriageways.
- [x] R52.2 **Pedestrian fixtures.** Added `roadHeadingDeg` to `rulefixture.v0.schema.json` and 5 real-map-situation drives to `content/fixtures/rules/GB.VRU.PASS_PEDESTRIAN.json` (`pass_crossing_side_road_ahead`, `pass_standing_at_kerb`, `pass_walking_on_pavement`, `minor_walking_no_pavement_24mph`, `pass_stepping_out_in_front`) with `headingDeg` and `roadHeadingDeg`.
- [x] R52.3 **Zero-fault lap routes.** Added `expectedResult.faults` to `route.v0.schema.json`, created `ltl_pipeline.lap_routes` generating 2–4 minute legal `lap.json` routes (`faults: 0`) for all 7 scenario city packs, wrote `docs/specs/lap-routes.md`, and added `test_lap_routes.py`.
- [x] R52.4 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 53: school sign placement and a bug-report kit (pipeline data + docs)
Branch: `hydrogen/r53-school-signs-bug-kit`. Start after R52.

- [x] R53.1 **School sign distances.** Created `ltl_pipeline.school_signs` auditing every `school` warning sign against OSM `amenity=school` sites across all packs, removed any sign > 150 m from a school, added `schoolId`/`schoolX`/`schoolZ`/`schoolDistanceM` to `signs-placed.v0.schema.json` and `warning_signs.json`, added `test_school_signs.py`, and wrote `docs/specs/school-signs.md`.
- [x] R53.2 **Zone data.** Added `zoneStartM` (`90`), `zoneEndM` (`30`), `schoolZone20` (from OSM `maxspeed:conditional` / `traffic_sign`), and `advanceWarningOnly` to every `school` sign in `warning_signs.json`.
- [x] R53.3 **Bug-report kit.** Wrote `docs/testing/bug-report.md` (6 required facts, OnePlus 12 screen recording steps, where to log) and `docs/testing/drive-scripts.md` (3 scripted drives per pack built from `lap.json` and `routes.json`).
- [x] R53.4 **Wrap-up.** Regenerated `CONTENT_HEALTH.md`, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 54: data for the next rules and screens (pipeline data + content)
Branch: `hydrogen/r54-rule-data-screens`, from `main`. Start after R52 and R53 (still queued). Claude is building, in parallel: mini-roundabout geometry and `GB.RBT.MINI`, roundabout stay-in-lane, `GB.POS.DUAL_KEEP_LEFT`, shuffled theory answers, an in-app "Rules" screen and debrief explainers, and a "send bug report" button.

- [x] R54.1 **Roundabout lane connections.** Extended `roundaboutlanes.v0.schema.json`, `ltl_pipeline.roundabout_lanes`, and all 8 `roundabout_lanes.json` packs with `ringLane` per entry lane and `exitArms` (`exitLanes: [{ lane, fromRingLanes, source }]`), tested in `test_roundabout_lanes.py`.
- [x] R54.2 **Dual carriageways.** Created `dualcarriageways.v0.schema.json`, `ltl_pipeline.dual_carriageways`, `dual_carriageways.json` across all 8 packs (`lanes`, `speedLimitMph`, `climbingLane`, `juncAhead`, `lengthM`), and `test_dual_carriageways.py`.
- [x] R54.3 **Explainer next-steps.** Added `GB.POS.DUAL_KEEP_LEFT` and `GB.RBT.MINI` to `explainers.json`, added `tip` (`<= 20` words) and `severityNotes` (`minor`, `serious`) for all 29 implemented rules + `en-XA`, and tested in `test_explainers.py`.
- [x] R54.4 **Rules screen index.** Created `content/countries/gb/strings/en/rule_topics.json` + `en-XA` grouping all 29 implemented rules into 8 learner-friendly topics (`<= 3` word titles, teaching order), tested in `test_explainers.py`.
- [x] R54.5 **Theory bank to 20 per rule.** Grew all 29 implemented rule banks to 20 GOV.UK-verified questions (`580` total) with `topic` from `rule_topics.json`, banned "all/none of the above", and rebuilt all 10 theory test sets.
- [x] R54.7 **Fix a mini-roundabout fixture.** Updated `GB.RBT.MINI:pass_slow_clean_arc` in `content/fixtures/rules/GB.RBT.MINI.json` with 10-degree keyframes around the 2.7 m arc (23 keyframes); noted for Claude to remove from `KnownMismatches` in `core/`.
- [x] R54.6 **Wrap-up.** Regenerated reports, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 55: mini-roundabout lesson, help text, voice coverage, store shots, short cards (content)
Branch: `hydrogen/r55-minis-help-voice-shots`. Start after R54.

- [x] R55.1 **Mini-roundabout lesson.** Added Stage 4 lesson `39-mini-roundabouts.json` (`order: 39`, `id: "gb-s4-39-mini-roundabouts"`) with 4 scenarios across `coventry`, `ring_road_practice`, and `wolverhampton-test-area` plus `_b`/`_c` variants, difficulty ladder `1-1-2-2`, 4-question quiz (`gb-s4-39-mini-roundabouts.json`), `progression.json`, and `rule_index.json`.
- [x] R55.2 **In-app help.** Added `help` kind to `strings.v0.schema.json`, created `content/countries/gb/strings/en/help.json` + `en-XA/help.json` (5 pages, `<= 60` words each, `a11y.*` keys), and added test coverage.
- [x] R55.3 **Voice coverage.** Verified via `rule_status.py` that all 29 implemented rules already have base `fault`/`good`, `.v2`, `.v3`, and `.tip` lines + WAVs + `en-XA` (before: 29/29, after: 29/29).
- [x] R55.4 **Store screenshot plan.** Created `content/store/screenshots.json` with 9 Play listing shots using real map coordinates and `<= 8`-word captions.
- [x] R55.5 **Short learn cards.** Audited all 39 lessons' `learnCard.blocks` (all `<= 5` bullets and `<= 22` words/bullet) and added `test_every_lesson_has_short_learn_card` in `test_lessons.py`.
- [x] R55.6 **Wrap-up.** Regenerated reports, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 56: laps that work, lesson metadata for the menu, "how you are judged" text (pipeline data + content)
Branch: `hydrogen/r56-laps-lesson-meta`, from `main`. Start after R55. Claude is building in parallel: a lap-driving check, difficulty and variant buttons in the lesson screens, a "Quick 10" and "wrong answers" theory mode, roundabout hints and a pedestrian check in the lap driver.

- [x] R56.1 **Lap connectivity check.** Added `verify_lap_connectivity` in `ltl_pipeline.lap_routes` walking every lap through `roadpack.json` using turn restrictions and one-way rules (lane changes along a link allowed), tested in `test_lap_routes.py`.
- [x] R56.2 **More laps per pack.** Updated `ltl_pipeline.lap_routes` so every `lap.json` holds 3 connected 2–4 minute laps (`zero-fault-lap`, `left-turns-lap`, `roundabouts-right-lap`) with `expectedResult: {faults: 0}`, all verified in `test_lap_routes.py`.
- [x] R56.3 **Lesson metadata for the menu.** Added `difficulty`, `estimatedMinutes`, and `summary` (`<= 14` words) to `lesson.v0.schema.json` and all 39 lessons, tested in `test_lessons.py`.
- [x] R56.4 **Variant labels.** Added `label` (`<= 3` words) and `blurb` (`<= 12` words) to `lesson.v0.schema.json` and every variant in all lessons, tested in `test_lessons.py`.
- [x] R56.5 **"How you are judged" text.** Added `judging` kind to `strings.v0.schema.json`, created `content/countries/gb/strings/en/judging.json` + `en-XA` (6 cards `<= 50` words with `a11y.*` keys), and added test coverage in `test_explainers.py`.
- [x] R56.6 **Wrap-up.** Regenerated reports, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 57: diagrams, badges, sounds, string keys, pack dashboard (content)
Branch: `hydrogen/r57-diagrams-badges-pack-status`. Start after R56.

- [x] R57.1 **Diagrams for the new rules.** Extended `ltl_pipeline.diagrams` with top-down SVG + 1024×1024 PNG diagrams for `GB.RBT.MINI` (`39-mini-roundabouts`), `GB.JCT.TURN_NEAR`/`TURN_FAR_GAP` (`29-turning-left-right`), `GB.VRU.PASS_PEDESTRIAN` (`36-rural-roads-conditions`), `GB.POS.DUAL_KEEP_LEFT` (`32-coventry-ring-road`), and `GB.SIG.MISLEADING` (`02-moving-off-msm`), regenerated all 79 diagram files, and added `a11y.diagram.*` keys to `ui.json`.
- [x] R57.2 **Badges.** Verified all 39 lessons have `.svg` + 256×256 `.png` badges and `a11y.badge.lesson` in `ui.json`, enforced in `test_art_assets.py`.
- [x] R57.3 **Sounds.** Checked Freesound CC0 sources: `horn.wav` and `horn_short.wav` are already shipped from CC0 source `457425`; recorded verified CC0 candidates for `road_noise_motorway.wav` (`227568`, `861359`) and `brake_squeal_soft.wav` (`packs/2290`) in `content/audio/LICENCES.md` and skipped automated download (Freesound WAV downloads require interactive login).
- [x] R57.4 **String keys for learn cards.** Extracted all 39 lesson titles and `learnCard.blocks` into `content/countries/gb/strings/en/lessons.json` (`159` entries) + `en-XA/lessons.json`, added `titleKey` and `learnCard.blockKeys` to all lessons while keeping English fallbacks, and added `test_lesson_string_keys_and_fallbacks_match`.
- [x] R57.5 **Pack dashboard.** Created `ltl_pipeline.pack_status` generating `docs/PACK_STATUS.md`, linked from `docs/CONTENT_HEALTH.md`, and tested in `test_pack_status.py` (warning-only CI step noted for Claude in `docs/08` §6 since `.github/**` is outside Hydrogen's lane).
- [x] R57.6 **Wrap-up.** Regenerated reports, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 58: data for lights-controlled crossings, bus and cycle lanes, speed zones; new fixtures; two lessons (pipeline data + content)
Branch: `hydrogen/r58-crossings-lanes-zones`, from `main`. R54 to R57 are merged and reviewed (the lap checks, topics, help pages and diagrams are all in use). Claude is building in parallel: topics in the Rules screen, help pages in Settings, variant buttons, `.tip` voice on repeated faults, store screenshots, audio compression, climbing lanes in the dual carriageway rule.

- [x] R58.1 **Signalled crossings.** Created `signalledcrossings.v0.schema.json`, `ltl_pipeline.signalled_crossings`, `signalled_crossings.json` across all 8 packs (pelican, puffin, toucan stop lines, pedestrian signals, cycle timings with `source: "default"`), and `test_signalled_crossings.py`.
- [x] R58.2 **Bus lanes and cycle lanes.** Created `buslanes.v0.schema.json`, `cyclelanes.v0.schema.json`, `ltl_pipeline.lanes_vru_bus`, `bus_lanes.json` + `cycle_lanes.json` across all 8 packs with `QA.md` counts, and `test_bus_cycle_lanes.py`.
- [x] R58.3 **Speed zones.** Created `speedzones.v0.schema.json`, `ltl_pipeline.speed_zones`, `speed_zones.json` across all 8 packs (`linkIds`, `mph`, `signed`, `school20`, `temporary`), added missing lap limit-change signs to `speed_signs.json` within 30 m, and tested in `test_speed_zones.py`.
- [x] R58.4 **Fixtures for the new rules.** Added `content/fixtures/rules/GB.RBT.STAY_IN_LANE.json` (2 pass, 1 minor, 1 serious), added `pass_right_lane_junction_ahead` to `GB.POS.DUAL_KEEP_LEFT.json`, and added `pass_pedestrian_different_street` + `minor_walking_along_unpaved_road` to `GB.VRU.PASS_PEDESTRIAN.json`, all passing `test_rule_fixtures.py`.
- [x] R58.5 **Two lessons.** Added Stage 5 `40-dual-carriageways.json` (`gb-s5-40-dual-carriageways`, 3 scenarios on `ring_road_practice` + `m54-j2`) and Stage 4 `41-people-in-the-road.json` (`gb-s4-41-people-in-the-road`, 3 scenarios on `rural_practice`), each with 2 labelled variants, difficulty ladders, original quizzes, narration WAVs, diagrams, badges, `progression.json`, `rule_index.json`, `strings/en/lessons.json`, and `en-XA`.
- [x] R58.6 **Wrap-up.** Regenerated reports, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 59: instructor pack, "what's new", revision sheets, UI string keys, voice review (docs + content)
Branch: `hydrogen/r59-adi-changelog-revision`. Start after R58.

- [x] R59.1 **Instructor pack refresh.** Added all post-R49 numeric thresholds from `DualKeepLeftRule.cs`, `MiniRoundaboutRule.cs`, `PackRoundaboutRule.cs`, `PedestrianPassingRule.cs`, `school_signs.py`, and turning-connector rules to `docs/adi-review/thresholds.md` with one ADI question per row.
- [x] R59.2 **What is new.** Created `docs/CHANGELOG.md` (owner-facing, newest first, `<= 12` lines per build with "What to try") plus `ltl_pipeline.changelog` and `test_changelog.py`.
- [x] R59.3 **Revision sheets.** Created 8 `content/revision/<topic-id>.md` sheets (`89–185` words each, GOV.UK links, 3 common mistakes, 1 thing to remember) covering all 29 implemented rules once, tested in `test_revision.py`.
- [x] R59.4 **UI strings to wire.** Scanned `unity/Assets/Scripts/*.cs`, added 20 keys (`<= 22` char button labels) to `strings/en/ui.json` + `en-XA`, and wrote `docs/specs/ui-strings-to-wire.md`.
- [x] R59.5 **Voice review.** Audited all 248 voice entries (`0` > 12 words, `0` jargon), fixed `voice.GB.XNG.ZEBRA.good.v2` ("yield" -> "give way") and `voice.GB.OBS.LANE_CHANGE.fault.v3` (repeated opening), regenerated the 2 changed WAVs, and wrote `docs/specs/voice-review.md`.
- [x] R59.6 **Wrap-up.** Regenerated reports, added dated note in `docs/08-parallel-work-plan.md` §6, and verified `ruff`, `pytest`, schema validation, and readability.

## Round 60: specs, fixtures, cards and theory sets for the next four rules; three lessons (docs + content)
Branch: `hydrogen/r60-next-rules-specs`, from `main`. R58 and R59 are merged and in use (Claude is wiring the signalled-crossing, bus lane, cycle lane and speed zone data into rules, the UI string keys, the revision sheets and the changelog in the app).

- [x] R60.1 **Rule specs.** Wrote `docs/specs/next-rules-2.md` for `GB.XNG.LIGHT_CROSSINGS`, `GB.BUS.LANE_HOURS`, `GB.VRU.CYCLE_LANE_SOLID`, and `GB.SPD.ZONE_CHANGE` (added to `rules.yaml`) with GOV.UK links, exact thresholds, severities, pack data usage, and assumptions.
- [x] R60.2 **Fixtures.** Extended `rulefixture.v0.schema.json` with `signals`, `busLanes`, `cycleLanes`, and `speedZones`; updated `GB.XNG.LIGHT_CROSSINGS.json`, `GB.BUS.LANE_HOURS.json`, and `GB.VRU.CYCLE_LANE_SOLID.json`; and added `GB.SPD.ZONE_CHANGE.json`, passing `test_rule_fixtures.py`.
- [x] R60.3 **Cards, voice and diagrams.** Added `explainers.json` cards, `voice.json` lines (`.fault`, `.v2`, `.v3`, `.good`, `.tip` `<= 12` words) + WAVs + `en-XA`, `rule_topics.json` entries, and diagrams for the 4 rules.
- [x] R60.4 **Theory sets.** Created 5 original 10-question sets in `content/theory/` (`signalled_crossings.json`, `bus_and_cycle_lanes.json`, `speed_limits_and_zones.json`, `dual_carriageways.json`, `mini_roundabouts.json`) + `en-XA` and `test_theory_topics.py`.
- [x] R60.5 **Three lessons.** Added Stage 3 `42-lights-and-crossings.json`, Stage 4 `43-bus-and-cycle-lanes.json`, and Stage 5 `44-speed-limit-changes.json` with quizzes, 2 labelled variants each, difficulty ladders, badges, diagrams, narration WAVs, `lessons.json` + `en-XA`, `progression.json`, and `rule_index.json`.

- [x] R60.6 **Three UI keys.** Add to `strings/en/ui.json` and `en-XA` (fallbacks are in the game already): `settings.whats_new` ("What's new"), `rules.revise` ("Revise") and `nav.previous` ("Previous"), each at most 22 characters. The game now shows the revision sheets (from `content/revision/`) and `docs/CHANGELOG.md` as "What's new"; keep both in plain B1 English with no tables, since the game shows them as text.

## Round 61: store text, zebra data, release hygiene, content health (docs + data)
Branch: `hydrogen/r61-store-zebra-health`. Start after R60.

- [x] R61.1 **Store listing.** `docs/store/listing.md`: Google Play title (30 characters), short description (80), full description (4000), 8 screenshot captions (from `content/store/screenshots.json`), keywords, "what's new" for the first release, and the content rating answers (18+, no violence, no purchases except the one-off). Plain English, every claim backed by `claims.yaml`; no "official", no DVSA or DVLA wording. Add a test of the length limits.
- [x] R61.2 **Zebra crossings and zig-zags.** `zebra_crossings.json` per pack (`crossingId`, `linkId`, `stopLine` per direction, beacon positions, zig-zag extents before and after in metres, from OSM `crossing=zebra`) and a schema, with counts in `QA.md`. For a later `GB.XNG.ZEBRA` rule; check what `docs/02` says first and write the thresholds into a short `docs/specs/zebra.md`.
- [x] R61.3 **Release check pass.** Run `python -m ltl_pipeline.release_check` and fix everything it reports in `content/**` and `docs/store/**`; list in `docs/store/open-items.md` what only the owner can do (legal name, hosted privacy URL, store accounts, signing key) with the exact file and line.
- [x] R61.4 **Content health.** Refresh `docs/CONTENT_HEALTH.md`: per pack and per lesson, what is present and what is missing (voice, `.tip`, diagram, badge, quiz, variants, summary, revision sheet, theory set), sorted by what blocks the most lessons. Fix the top five gaps you can fix in data.
- [x] R61.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R60:` and `Hydrogen R61:`.

## Round 62: zebra fixtures, more theory sets, three lessons, a Birmingham pack (data + content)
Branch: `hydrogen/r62-zebra-theory-birmingham`. Start after R61. R60 is merged and in use.

- [x] R62.1 **Zebra rule pack.** Using `docs/specs/zebra.md` (R61.2): replayable fixtures for `GB.XNG.ZEBRA` and `GB.XNG.ZIGZAG_OVERTAKE` (2 pass, 1 minor, 1 serious or dangerous each; `environment` extended and linted), explainer cards, voice lines (`.fault`, `.v2`, `.v3`, `.tip`), diagrams, `rule_index.json`, `rule_topics.json`. Check the existing zebra cards first so nothing is duplicated.
- [x] R62.2 **Five more theory sets.** Original 10-question sets: "Motorways", "Roundabout lanes and signals", "Signals and signs", "School zones and pedestrians", "Weather and night driving". Same layout and checks as R60.4; no DVSA wording; every question with a Highway Code rule and a one-line reason.
- [x] R62.3 **Three lessons.** Optional lessons 43 "Zebra crossings" (3 scenarios), 44 "School streets" (3 scenarios on packs that have `school` warning signs with zone extents) and 45 "Dual carriageway driving" (3 scenarios on `ring_road_practice`, `m54-j2` and `coventry` links from `dual_carriageways.json`), each with quiz, voice, diagram, badge, 2 variants with labels, difficulty, minutes, summary, `progression.json`, `rule_index.json`.
- [x] R62.4 **Second mock test.** Look at how the mock test is assembled today (`gb-s8-mock-test` and `docs/specs`), then add a second, different mock test (new route and scenarios from `lap.json` laps, same marking rules in `test_marking.yaml`) so the learner can retake without the same drive; document how the game should choose between them.
- [x] R62.5 **Birmingham pack.** A 2 x 2 km `content/cities/birmingham-centre/` pack (OSM, ODbL, same files as `coventry`: roadpack, buildings, pois, signs, furniture, lights, trees, lane changes, slip joins, roundabout lanes, minis, dual carriageways, signalled crossings, bus and cycle lanes, speed zones, `lap.json` with 3 connected laps, `SOURCE.md`, `QA.md`) under 5 MB for the roadpack, with all the pack tests passing. Choose an area with bus lanes, at least one multi-lane roundabout and a ring road section.

## Round 63: audits and the owner's test sheet (docs)
Branch: `hydrogen/r63-audits-test-sheet`. Start after R62.

- [x] R63.1 **Accessibility audit refresh.** Update `docs/specs/accessibility-audit.md` for the screens added since: Rules, rule card, revision page, What's new page, How to play, theory test (Quick 10, wrong-answer practice), Settings buttons. For each: text size (read the sizes from `unity/Assets/Scripts`), contrast of the colours used, touch target size against 48 dp, whether every text has an `a11y.*` key, and what to fix, in priority order.
- [x] R63.2 **Download size.** Refresh `docs/specs/download-size.md` from real numbers: the APK is about 99 MB (sounds 11 MB after Ogg compression, meshes 80 MB, textures 32 MB); list the five biggest assets per category from `unity/Builds` logs if present, and propose what to cut or split (Play Asset Delivery for city packs, lower-detail meshes, texture sizes) with the saving of each.
- [x] R63.3 **String extraction.** Count the player-facing string literals still left in `unity/Assets/Scripts/*.cs` after the R59.4 wiring (read only), and list them in `docs/specs/ui-strings-to-wire-2.md` with file, line, text and new key; add the keys to `ui.json` and `en-XA` as before (at most 22 characters for buttons).
- [x] R63.4 **Owner test sheet.** `docs/TESTING.md`: for each feature added in the last three builds (take them from `docs/CHANGELOG.md`), a 3-line check for someone holding the phone: where to tap, what to drive, what you should see or hear, and what a bug looks like. Group by screen. Plain English.
- [x] R63.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R62:` and `Hydrogen R63:`.

## Round 64: fixture repairs, crossing light cases, parking and priority rule specs (docs + data)
Branch: `hydrogen/r64-fixture-repairs-parking`. Start after R63. Claude has built rules for `GB.SPD.ZONE_CHANGE`, `GB.BUS.LANE_HOURS`, `GB.VRU.CYCLE_LANE_SOLID`/`BROKEN` and `GB.XNG.LIGHT_CROSSINGS` (red only so far) against your R60 fixtures; they pass except where listed below.

- [x] R64.1b **Two new disagreements (from Claude, zebra runner).** `GB.XNG.ZEBRA:serious_fail_to_stop_person_on_zebra` (the person is within 1 m of the car as it passes, so the dangerous tier fires too: keep them 1.5 m away) and `GB.XNG.ZIGZAG_OVERTAKE:minor_overtake_moving_car_near_zigzag_entry` (the rule has only a serious tier: add a minor band to `docs/specs/zebra.md` or make the drive serious). Both are in `KnownMismatches`.
- [x] R64.1 **Repair the fixtures the rules disagree with.** Open `core/Rules.Core.Tests/RuleFixtureTests.cs` and read the `KnownMismatches` list (each entry says what is wrong). For each: fix the fixture in `content/fixtures/rules/` (keyframes every few metres or degrees where it says so, hold offsets steady, shorten drives) or change the spec in `docs/specs` if the spec is what is wrong, and say which in the PR. The `GB.BUS.LANE_HOURS:minor_drive_bus_lane_5s` entry is new: a 5 s, 55 m drive is serious by your own spec (4 s or 30 m). Then list the entries you fixed, so Claude can delete them from the list.
- [x] R64.2 **Crossing light cases.** Extend `GB.XNG.LIGHT_CROSSINGS` fixtures for what is not judged yet (2 pass, 1 minor, 1 serious or dangerous each): flashing amber at a pelican (give way to a person on the crossing; pass when the crossing is clear), amber (stop if you can do so safely, `ASSUMPTION` of a deceleration of 4.5 m/s² from the position at the onset of amber, and go on if you cannot), and stopping on the crossing for more than 4 s. Update the spec in `docs/specs/r60-rule-specs.md` with the exact thresholds and the evidence for each (`UNVERIFIED` where not checked).
- [x] R64.3 **Parking and stopping specs.** `docs/specs/next-rules-6.md`: `GB.PARK.DOUBLE_YELLOW` (do not stop or park on double yellow lines), `GB.PARK.ZIGZAG` (never stop or park on zig-zag lines at a crossing), `GB.PARK.PAVEMENT` (do not drive or park on a pavement), and `GB.PARK.JUNCTION_10M` (do not park within 10 m of a junction), each with Highway Code rule numbers and GOV.UK links (checked), thresholds, severities, what pack data is needed and what must be assumed. Mark anything unchecked `UNVERIFIED`.
- [x] R64.4 **Parking data.** `parking_restrictions.json` per pack from OSM (`parking:lane:*=no_stopping`, `no_parking`, `parking:condition:*`, `restriction`, double yellow where tagged), with schema, per-pack tests and counts in `QA.md`; say plainly how much of each pack is covered, since OSM tags these rarely, and what the game could assume instead.
- [x] R64.5 **Parking fixtures.** Replayable drives for the four `GB.PARK.*` rules in `content/fixtures/rules/` (2 pass, 1 minor, 1 serious per rule), `environment` extended and linted, with explainer cards, voice lines (`.fault`, `.v2`, `.v3`, `.tip`), diagrams, `rule_index.json` and `rule_topics.json` entries.

## Round 65: coverage gaps, marking, practice drives (data + docs)
Branch: `hydrogen/r65-coverage-marking`. Start after R64.

- [x] R65.1 **Rule coverage report.** Claude has added a test that lists every rule the game judges and checks it has an explainer card, voice lines (`.fault`, `.tip`), a topic, a practice drive in `rule_index.json` and a revision-sheet mention. It has landed (`core/Rules.Core.Tests/RuleCoverageTests.cs`; run `dotnet test --filter RuleCoverage --logger "console;verbosity=detailed"` to see the list). Today it reports one rule with nothing at all: `GB.VRU.CYCLE_LANE_BROKEN` (no card, topic, voice, tip, sheet or practice drive). Run it, and fix every gap that is content (cards, voice, topics, index, sheets). List what you could not fix in `docs/specs/coverage-gaps.md`.
- [x] R65.2 **Mock test marking.** Update `content/countries/gb/test_marking.yaml` for the rules added since it was written (bus lane, cycle lanes, crossing lights, speed limit change, mini-roundabouts, dual carriageway, roundabout lanes, pedestrians passing): which category each belongs to, and which count as a serious or dangerous fault in a test. Keep it to what is checked in the Highway Code and the published marking categories; no DVSA wording. Add a test that every implemented rule appears in the file.
- [x] R65.3 **Practice drives for every rule.** For each implemented rule with no scenario in `rule_index.json`, add a short (under 90 s) practice scenario on a pack that has what the rule needs (bus lane, cycle lane, signalled crossing, speed zone change, mini-roundabout, dual carriageway), with anchors validated by the existing checks. These are used by spaced-review drives.
- [x] R65.4 **Lesson check of the new lessons.** Play-test on paper lessons 39 to 45: for every scenario, check the start anchor and the route against `lap.json` and the link data (is the lane there? is the zone, crossing or lane the lesson teaches actually on the route?), report each failure in `docs/specs/lesson-route-check.md` and fix the ones that are data.
- [x] R65.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R64:` and `Hydrogen R65:`.

## Round 66: hazard scenarios, conditions, sat-nav voice (specs + content)
Branch: `hydrogen/r66-hazards-conditions-satnav`. Start after R65.

- [x] R66.1 **Hazard awareness spec.** `docs/specs/hazards.md`: original (not DVSA) developing-hazard situations the game can script from its own entities: a person steps out between parked cars, a parked car door opens, a vehicle pulls out from a side road, a cyclist moves out to pass a parked car, a bus pulls away from a stop. For each: the trigger (distance or time, from data in the pack files), the right response (for example a speed under X mph within Y seconds, covering the brake, giving more room), what counts as minor, serious and dangerous, the Highway Code rule numbers with GOV.UK links (checked) and what pack data is needed (`bus_stops.json`, `parking_restrictions.json`, crossing and side-road data). `UNVERIFIED` where unchecked.
- [x] R66.2 **Hazard fixtures and cards.** For three of those hazards (your pick; those the existing data supports best), rule ids `GB.HAZ.*`, replayable fixtures (2 pass, 1 minor, 1 serious or dangerous) with `environment` extended and linted, explainer cards, voice lines (`.fault`, `.v2`, `.v3`, `.tip`), diagrams, `rule_index.json` and `rule_topics.json`.
- [x] R66.3 **Conditions.** Lesson variants are labelled "Dusk traffic", "Busier road", and so on, but the game has no way to know what they change. Write `content/schemas/conditions.v0.schema.json` and `content/conditions.json`: for each variant label used in `content/lessons/gb`, the time of day (`day`, `dusk`, `night`), weather (`dry`, `rain`, `fog`), traffic density (a number from 0.5 to 2), pedestrian density, and any tighter minor-fault limit it implies, plus `docs/specs/conditions.md` describing how the game should apply each (for example headlights on, longer braking in rain with the limit used by the rules that depend on road grip). A test that every variant label has an entry.
- [x] R66.4 **Sat-nav voice.** The game has a sat-nav (`core/Sim.Core/SatNav.cs`: read how it phrases instructions). Write the instruction lines as voice assets (original text, at most 12 words, plain English): "In 200 metres, turn left", "Take the second exit at the roundabout", "Keep left", "You have arrived", and so on for each instruction kind and distance step it can give, as `strings/en/satnav.json` with `en-XA`, and WAVs through the existing voice pipeline. List the keys in `docs/specs/satnav-voice.md` so Claude can play them.
- [x] R66.5 **Overtaking parked vehicles.** Spec and fixtures for `GB.OVT.PARKED_GIVE_WAY` (Rule 162: do not overtake if you are not sure you can do so safely; give way to oncoming traffic when you pass parked vehicles on your side), with thresholds, 4 fixtures, card, voice, diagram and index entries, as in R66.2.

## Round 67: store paperwork, credits, colour accessibility (docs + content)
Branch: `hydrogen/r67-store-credits-colour`. Start after R66.

- [x] R67.1 **Data safety answers.** `docs/store/data-safety.md`: answers for the Google Play Data safety form and the Apple privacy labels, from what the game actually does (read `unity/Assets/Scripts` for PlayerPrefs and anything that touches the network, `docs/store/privacy-policy.md`, and the first-run screens, which store an 18+ confirmation locally). Mark what depends on later work (purchases, crash reports, accounts).
- [x] R67.2 **Credits page.** `content/countries/gb/strings/en/credits.json` (and `en-XA`): OpenStreetMap (ODbL, "© OpenStreetMap contributors"), every sound, font and tool with its licence from the sound licences file, and the Highway Code (Open Government Licence), as short plain-English lines; and `docs/store/credits.md` with the same plus links. A test that every licence listed in the sound licences file appears.
- [x] R67.3 **Colour-blind check.** Red and green carry meaning in the game: red bus lanes against green cycle lanes, red, amber and green crossing lights, the green and red fault and pass colours in the debrief, minor and serious. Check each against the common types of colour blindness (deuteranopia, protanopia, tritanopia) using the colour values in `unity/Assets/Scripts` and `unity/Assets/Editor` (read only), report each pair with a contrast number and whether the meaning survives, and propose fixes (shape, position, a label, a different hue) in `docs/specs/colour-accessibility.md`.
- [x] R67.4 **Release notes and screenshots text.** `docs/store/release-notes.md` for the first public build in plain English (at most 500 characters for Google Play, the longer version for the website) and a caption for each of the nine screenshots in `content/store/screenshots.json` in two lengths; length tests.
- [x] R67.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R66:` and `Hydrogen R67:`.

## Round 68: beta test pack, launch plan, telemetry and purchase specs (docs)
Branch: `hydrogen/r68-beta-launch-specs`. Start after R67.

- [x] R68.1 **Beta tester guide.** `docs/beta/tester-guide.md`: for people who are not developers, in plain English: how to install the build, a 15-minute first session (what to do in order), what to look out for, how to send a bug report (Settings > Copy bug report, and what to add: where, what happened, what you expected), and a short feedback form of at most 10 questions (clear, kind, no leading questions; include "did you understand why you got each fault?" and "was anything unfair?"). Add `docs/beta/triage.md` for the owner: how to sort reports into rule bug, map data bug, UI bug and content bug, and who fixes each.
- [x] R68.2 **Launch plan.** `docs/store/launch-plan.md`: milestones from now to a public release in order (closed beta, ADI review, store accounts, signing, privacy URL, store listing, pricing, soft launch), what is already done (read `docs/CONTENT_HEALTH.md`, `docs/store/open-items.md`, `docs/08` §6), what blocks each step, who does it (owner, Claude, Hydrogen, an instructor) and a realistic order.
- [x] R68.3 **Telemetry spec.** `docs/specs/telemetry.md`: the smallest set of privacy-safe events worth logging (session start, lesson started and finished with stars, which rule faults happen most, drop-off screen, crash), what is never logged, how it matches `docs/store/privacy-policy.md` and `docs/store/data-safety.md` (change them if needed), and how a player can switch it off. Name each event and its fields so Claude can implement it.
- [x] R68.4 **Purchase flow spec.** `docs/specs/purchase-flow.md`: states and screens for the one-off £14.99 unlock with RevenueCat (not purchased, purchasing, purchased, restored, failed, offline, refunded), what is free (first 3 lessons plus which theory and rules content), what happens to saved progress, the exact `ui.json` keys for every message (add missing ones with `en-XA`), and a test plan using the store's test accounts.
- [x] R68.5 **Unlock rules.** The game now has an "unlock all lessons" testing switch. `docs/specs/unlock-rules.md`: what the real rules should be (read `progression.json` and the lesson stages), what the player sees when a lesson is locked and how to earn it, a catch-up path for someone who struggles, and tests for `progression.json` (every lesson reachable, no cycles).

## Round 69: difficulty audit, Welsh plan, support documents (docs + data)
Branch: `hydrogen/r69-difficulty-welsh-support`. Start after R68.

- [x] R69.1 **Difficulty audit.** For every scenario, check that `maxMinor` and `maxSerious` and the `difficulty` rating are consistent with each other and with the lesson's position, using the replayable results where there are any (`core/Rules.Core.Tests` laps, fixtures), and write `docs/specs/difficulty-audit.md` listing scenarios that look too easy or too hard (for example zero minor faults allowed on a 3-minute route with 12 junctions), with a proposed value each. Fix the ones that are plainly wrong in data.
- [x] R69.2 **Welsh plan.** `docs/specs/welsh-plan.md`: what supporting Welsh would need (strings, voice, road signs with Welsh names where the packs have them, the Highway Code in Welsh from GOV.UK), what is machine-checkable, who would need to review it, what it costs in size and effort, and whether to do it before or after launch (a recommendation).
- [x] R69.3 **Terms and support text.** `docs/store/terms-of-use.md` (plain English, no legal claims you cannot support, includes: learning aid not an official test, 18+, no guarantee of passing, one-off purchase and refunds via the store, OpenStreetMap and Highway Code credits) and `docs/store/support-page.md` (what to include on a support web page: contact, how to restore a purchase, how to report a rule error). Mark every line that needs a lawyer or the owner's legal name `OWNER:`.
- [x] R69.4 **FAQ.** `docs/store/faq.md`: 20 questions a new player would ask (does this replace lessons, is it the real test, why is a fault a fault, can I use it offline, which UK countries, what is Easy/Medium/Hard, why 18+, how is my data used), each answered in under 60 words in B1 English with no claims that need evidence.
- [x] R69.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R68:` and `Hydrogen R69:`.

## Round 70: a Birmingham lesson and mock test, parking lesson, sign and marking theory, licence notice (content + docs)
Branch: `hydrogen/r70-birmingham-parking-signs`. Start after R69. R64 and R65 are merged; Claude is building the `GB.PARK.*` rules and the extra crossing-light cases against your fixtures.

- [x] R70.1 **Birmingham lesson and mock test C.** Optional lesson "City centre driving" (3 scenarios on `birmingham-centre` using its bus lanes, cycle lanes, signalled and zebra crossings and a ring-road section, anchors validated by the existing checks) and a Mock Test C on a `lap.json` route there, with quiz, voice, diagram, badge, two variants with labels, difficulty, minutes, summary, `progression.json` and `rule_index.json`.
- [x] R70.2 **Parking and stopping lesson.** Optional lesson (after the `GB.PARK.*` rules, using `parking_restrictions.json`): 3 scenarios on packs where that data has entries, quiz, voice (`.v2`, `.v3`, `.tip`), diagram, badge, two variants, difficulty, minutes, summary, index entries. Where OSM has too little parking data for a scenario, say so in `docs/specs/lesson-route-check.md` and choose another pack.
- [x] R70.3 **Sign and marking theory sets.** Three original 10-question sets for `content/theory/`: "Warning signs", "Regulatory signs" (speed, no entry, give way, stop) and "Road markings" (lines, zig-zags, bus and cycle lanes, box markings), described in words (no DVSA images or wording), four options each, a one-line reason, `ruleIds`, Highway Code rule numbers checked, `en-XA`.
- [x] R70.4 **Licence notice.** `docs/store/odbl-notice.md`: what ODbL obliges for a game that ships road packs derived from OpenStreetMap (attribution text and where it is shown, share-alike for the derived database, what can stay proprietary), in plain English with the sources; update `content/ATTRIBUTIONS.md` and the credits text; a test that each pack's `SOURCE.md` carries the attribution line. Mark anything for a lawyer `OWNER:`.
- [x] R70.5 **Roadmap refresh.** Update `docs/06-roadmap-and-risks.md` and `docs/07-prototype-plan.md` to the real state (use `docs/08` §6, `docs/CONTENT_HEALTH.md`, `docs/CHANGELOG.md`): what is done, what is next, new risks (OSM data gaps, one tester, rules thresholds still `ASSUMPTION` pending an instructor), and a short "next 3 builds" plan.

## Round 71: more theory, variants, health, accessibility keys (content)
Branch: `hydrogen/r71-theory-variants-a11y`. Start after R70.

- [x] R71.1 **Two more theory sets.** "Junction priority" and "Vulnerable road users" (people walking, cyclists, horses, motorcyclists, children), original, 10 questions each, same checks.
- [x] R71.2 **Third variant for stage 4 and 5 lessons.** Every optional or required lesson in stages 4 and 5 with fewer than three variants gets a third (labelled, different traffic or conditions, using the entries in `content/conditions.json` from R66.3), with the same checks as before.
- [x] R71.3 **Content health pass.** Refresh `docs/CONTENT_HEALTH.md` and fix the five gaps that block the most lessons, as in R61.4.
- [x] R71.4 **Accessibility keys.** From the R63.1 audit (`docs/specs/accessibility-audit.md`), add every missing `a11y.*` key for the screens listed there (Rules, rule card, revision, What's new, How to play, theory test, Credits, first-run, Settings) with `en-XA`, and write each as a short description for a screen reader (what it is and what it does, at most 15 words); list the keys with the screen and control in `docs/specs/a11y-keys-to-wire.md` so Claude can attach them.
- [x] R71.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R70:` and `Hydrogen R71:`.

## Round 72: weather rules, a night-and-rain lesson, the remaining hazards (specs + content)
Branch: `hydrogen/r72-weather-hazards`. Start after R71. Claude is applying `conditions.json` in the game (dusk and night lighting, headlights, traffic density, tighter minor limits) and playing the sat-nav lines.

- [x] R72.1 **Weather and light rule specs.** `docs/specs/next-rules-7.md`: `GB.WX.LIGHTS_REDUCED_VIS` (dipped headlights on at dusk, night and in rain or fog, Rule 113 and 226), `GB.WX.WET_GAP` (a gap of at least 4 seconds on wet roads, Rule 126; say what the game can measure and how it matches the existing `GB.GAP.TWO_SECOND` rule), and `GB.WX.FOG_LIGHTS_MISUSE` (fog lights on when visibility is not under 100 m, Rule 236), each with Highway Code links (checked), thresholds, severities, what the game state must provide (lights state, weather, gap), and `UNVERIFIED` where unchecked.
- [x] R72.2 **Weather fixtures and cards.** Replayable fixtures for the three rules (2 pass, 1 minor, 1 serious each; `environment` extended with `timeOfDay`, `weather`, `headlights`, `fogLights`, linted), explainer cards, voice (`.fault`, `.v2`, `.v3`, `.tip`), diagrams, `rule_index.json`, `rule_topics.json`.
- [x] R72.3 **Lesson: driving in the rain and the dark.** Optional lesson with 3 scenarios using the `dusk`, `night` and `rain` variants in `content/conditions.json` on packs that have street lights, quiz, voice, diagram, badge, two variants, difficulty, minutes, summary, index entries.
- [x] R72.4 **Remaining hazard rules.** From `docs/specs/hazards.md`, the hazards you did not do in R66.2: spec thresholds are there, so add fixtures (2 pass, 1 minor, 1 serious each), cards, voice, diagrams, index entries.
- [x] R72.5 **Website copy.** `docs/store/website.md`: landing page text (headline, three benefits, how it works in three steps, FAQ link, privacy and terms links, credits), plain English, no claims that need evidence, an `OWNER:` line wherever the owner must supply something.

## Round 73: another city, pack comparison, instructor packet, voice review (data + docs)
Branch: `hydrogen/r73-leeds-compare-adi`. Start after R72.

- [x] R73.1 **Leeds pack.** A 2 x 2 km `content/cities/leeds-centre/` pack with the same files and tests as `birmingham-centre` (roadpack under 5 MB, bus and cycle lanes, signalled and zebra crossings, speed zones, `lap.json` with three connected laps, `SOURCE.md` with the ODbL line, `QA.md`), chosen for variety (an inner ring road, a one-way system, bus lanes).
- [x] R73.2 **Pack comparison.** `docs/PACK_STATUS.md` refreshed with a table of every pack: size, links, junctions, signals, crossings by kind, roundabouts and minis, bus and cycle lanes, speed zones, school signs, laps, which lessons use it, and what each pack is good for teaching; flag anything missing from a pack that its lessons need.
- [x] R73.3 **Instructor packet v2.** Refresh `docs/adi-review/` for all rules added since R59 (bus lane, cycle lanes, crossing lights including amber and flashing amber and blocking the crossing, speed limit change, zig-zag stopping, dual carriageway lane with its 6 s and holding-up tiers, parking, hazards, weather): read the thresholds from `core/Rules.Core/*.cs`, one question for the instructor per row, in one printable `docs/adi-review/review-sheet.md` of at most 4 pages.
- [x] R73.4 **Voice review 2.** As R59.5 for every voice line added since: tone, no repeats, no jargon, consistent names, at most 12 words, regenerate only what changed; report in `docs/specs/voice-review.md`.
- [x] R73.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R72:` and `Hydrogen R73:`.

## Round 74: new controls wording, a tutorial, performance budget, parked cars (content + data + docs)
Branch: `hydrogen/r74-controls-tutorial-performance`. Start after R73. The game now steers with two buttons ("<" and ">", hold to steer, let go to centre; the wheel is a Settings option) and has free look (swipe anywhere on empty screen to turn the view; it swings back when you let go). The "Look left" and "Look right" buttons are gone.

- [x] R74.1 **Controls wording audit.** Search all of `content/` (lesson learn cards, scenario goals and briefings, quizzes, `help.json`, `ui.json`, `voice.json`, diagrams, explainers, theory sets, FAQ, tester guide, store text, revision sheets) for the old controls: "steering wheel", "turn the wheel", "look left / look right", "shoulder check button", "drag the wheel". Rewrite them for the buttons and free look in plain English, regenerate any changed voice lines and diagrams (the Stage 0 lesson 1 diagram shows the wheel), keep `en-XA` in step, and list what you changed in `docs/specs/controls-wording.md`. Rules that mention checking blind spots stay, but must say how to look (swipe).
- [x] R74.2 **Drive tutorial.** `docs/specs/drive-tutorial.md` and strings (`ui.json` + `en-XA`, `a11y.*`): a four-card "How to drive" shown once after the age check: hold ">" or "<" to steer, gas and brake pedals, indicators, swipe to look around (and that the game helps hold your lane). One idea per card, at most 20 words each, button text at most 22 characters; plus voice for each card if you judge it worth it.
- [x] R74.3 **Try-the-controls lesson.** A required first lesson (Stage 0, before lesson 1) "Try the controls": 2 short scenarios on the quietest road of `suburb_practice` (no traffic, 25 seconds to 1 minute): drive to a marked point, then stop and indicate left. Set pass criteria so nothing can be failed by clumsiness (only the speed limit counts), with quiz-free completion, voice, badge, difficulty, minutes, summary, `progression.json` and `rule_index.json` entries. Not locked by anything.
- [x] R74.4 **Performance budget.** The game is drawn from the pack data and some maps are heavy on a phone. `docs/specs/performance-budget.md`: for each pack the counts that drive cost (links, lanes, buildings and their vertices, trees, lamps, signs, furniture, pedestrians, spawned cars), proposed caps for a mid-range phone with the reasoning, and which pipeline options would get under them (thinning trees or small furniture by distance from roads, simplifying building outlines, dropping buildings far from any drivable road). Implement the options in the pipeline behind flags (default off), with tests that the thinned packs still pass every pack test, and report how much each saves.
- [x] R74.5 **Parked vehicles.** `parked_vehicles.json` per pack: where parked cars stand, inferred from `parking:lane:*` tags and residential kerbside (spacing 5 to 6 m, gaps at junctions and crossings, none on double yellows, none within 10 m of a junction mouth), `x`, `z`, `headingDeg`, `linkId`, `side`, `kind` (car, van), with schema, per-pack tests, counts in `QA.md`, and a note on how realistic the density is. For the parked-overtaking and door-opening hazards.

## Round 75: quizzes, iOS, store listing for Apple, a bug-report spec (docs + content)
Branch: `hydrogen/r75-quizzes-ios-listing`. Start after R74.

- [ ] R75.1 **Quiz depth.** Count the questions in every lesson quiz (`content/lessons/gb/quiz`). Give every lesson at least 4 questions and every Stage 4 and 5 lesson at least 5, original, four options, one answer, a reason, rule ids and Highway Code rule numbers checked, B1 English, `en-XA`; report counts before and after in `docs/specs/quiz-depth.md`.
- [ ] R75.2 **iOS readiness.** `docs/specs/ios-readiness.md`: what changes for the App Store with this Unity project (read `unity/Assets/Scripts` and `unity/Assets/Editor`, read only): IL2CPP and Metal, touch and IMGUI differences, safe areas and the notch, PlayerPrefs, audio formats and Ogg, the 200 MB cellular download limit against the current size (`docs/specs/download-size.md`), signing and TestFlight steps, privacy manifest and App Tracking questions given `docs/specs/telemetry.md`, and a list ordered by effort. Mark what only the owner can do `OWNER:`.
- [ ] R75.3 **App Store listing.** `docs/store/listing-ios.md`: name (30 characters), subtitle (30), promotional text (170), description (4000), keywords (100 characters in total), the nine screenshot captions in the Apple sizes' wording, age rating answers (17+ is the nearest Apple option to 18+: say so and what to answer), and a test of every length limit; reuse `docs/store/listing.md` wording where it fits.
- [ ] R75.4 **Bug report v2 spec.** `docs/specs/bug-report-v2.md`: what the "Copy bug report" text should also carry so a bug can be diagnosed without a video (frame rate and worst frame time, the last 10 errors or exceptions with first stack lines, scene and course name, controls mode, free look used, the map and position, free memory), what must never be in it (names, emails, device identifiers), a size limit, and how `docs/beta/triage.md` should read it.
- [ ] R75.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R74:` and `Hydrogen R75:`.

## Round 76: Leeds lesson, drift checker, flash-cards, art brief, theory tidy (content + tools + docs)
Branch: `hydrogen/r76-leeds-flashcards-drift`. Start after R75. Leeds and Birmingham are in the app as playable maps. Claude has also made the mirrors render in turn (performance) and turned on Android frame pacing.

- [x] ~~R76.1 **Leeds lesson and mock test D.** An optional lesson "One-way streets and inner ring roads" (3 scenarios on `leeds-centre` using its one-way system, bus lanes and ring road) and a Mock Test D on a `lap.json` route there, with quiz, voice, diagram, badge, two variants, difficulty, minutes, summary, `progression.json` and `rule_index.json`; anchors pass the existing checks.
- [x] R76.2 **Threshold drift checker.** The numbers in the specs and the numbers in the rules in `core/Rules.Core/*.cs` have drifted before (for example the dual carriageway lane rule went from 10 s to 6 s). Write `python -m ltl_pipeline.thresholds_check`: parse each rule's public tuning fields and constants in `core/Rules.Core/*.cs` (name, value) and the thresholds written in `docs/specs/*.md` and `docs/adi-review/*.md` for the same rule id, and report differences in `docs/specs/threshold-drift.md`, with a test that the report builds. Fix the docs where the code is right; where you think the code is wrong, say so under "Requests to Claude" in this file.
- [x] R76.3 **Flash-cards.** `content/countries/gb/strings/en/flashcards.json` (and `en-XA`): for each rule the game judges (list them with `RuleCoverageTests`), 3 short cards, each a question on one side (for example "What gap should you leave in the rain?") and the answer with its Highway Code rule on the other, at most 15 words per side, original, B1 English, with checks that every rule has 3 cards and every `hcRule` is real. Claude will build a flash-card screen from it.
- [x] R76.4 **Art brief.** `docs/store/art-brief.md`: briefs for the app icon (adaptive Android icon with safe zones, an iOS version), the Play feature graphic (1024 x 500), the splash screen and the screenshot frame style, using the game's colours (read them from `unity/Assets/Scripts`, read only) and the colour-blind advice in `docs/specs/colour-accessibility.md`; sizes, what to avoid (no official-looking road-sign or DVSA lookalikes, no text that needs translating), and three directions to choose from in words.
- [x] R76.5 **Theory tidy.** Check all theory sets (`content/quizzes/gb/tests` and `content/theory`): no question repeated or near-repeated across sets (same stem or same answer sentence), every question has a difficulty (1 to 3) and a topic, balanced answer positions (no more than 40% of answers in one position per set), and report in `docs/specs/theory-audit.md`; fix what you find, with a test.

## Round 77: sound audit, known issues, v1 scope, people on the new maps (content + docs + data)
Branch: `hydrogen/r77-sound-scope-people`. Start after R76.

- [x] R77.1 **Sound audit.** `docs/specs/sound-audit.md`: what the game plays (read `unity/Assets/Scripts/DriveGame.Audio.cs` and the folders in `content/audio`, read only) against what a good driving game would have (horn, door, handbrake, brake squeal and ABS, gravel, wipers, rain on the roof, tyre noise by road type, indicator, crossing beeps for puffin and toucan crossings, bus doors), what is missing, and for each missing sound the CC0 source, licence, file, and an entry in `content/audio/LICENCES.md`; add the files you can source (CC0 only) normalised like the others.
- [x] R77.2 **Known issues for testers.** `docs/beta/known-issues.md`: from `docs/BUGS.md` and the open items in `docs/OWNER_TEST_LIST.md` (read only), a plain-English list for beta testers of what is not finished or is known to be rough (so they do not report it again), what is a rule they should challenge, and what is `ASSUMPTION` pending an instructor.
- [x] R77.3 **v1 scope.** `docs/specs/v1-scope.md`: a recommendation of what ships in the first public build and what waits, using what exists (rules, lessons, maps, theory, tutorial, store text), what is still `ASSUMPTION` or `UNVERIFIED`, the effort and risk of each gap, and a clear "must have / should have / can wait" table; the owner will decide.
- [x] ~~R77.4 **People on the new maps.** `pedestrian_routes.json` for `birmingham-centre` and `leeds-centre` (they have none, so no one walks there): routes along real pavements and crossings, using the existing pedestrian audit tooling (`docs/specs/pedestrian-audit.md`), with kinds (`kind` as in R52), counts in `QA.md`, and tests as for the older packs.
- [x] R77.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R76:` and `Hydrogen R77:`.

## PRIORITY ORDER (2026-12-06, agreed with the owner): do these in this order
1. **R78** (full signs library). 2. **R79** (hazard awareness, virtual test, show me tell me, examiner, guided coach, emergency stop). 3. **R76.3** (flash-cards) and **R76.5** (theory tidy). 4. Everything else (R76.2, R76.4, R77.x) only after those, and only if it still serves the three jobs. R74 and R75 are merged (thank you). **Manoeuvres** (reversing exercises) are **after launch (version 1.1)**; the emergency stop is in version 1.
**Test-count note for you:** the `Try the controls` lesson (order 0) is free but is not one of the "3 free lessons"; `LessonTests` says so.

## FOCUS CHANGE (2026-12-06): read `docs/specs/product-focus-plan.md` first
The owner has decided: no more maps, no new rule families before launch. Leeds and Birmingham are out of the app build (data stays). The three jobs of the app are **signs and markings**, **theory (questions and hazard awareness)**, and a **virtual driving test with a guided coach**. R74 to R77 stand, except R76.1 and R77.4 (struck). R78 and R79 below are the new priority and come before anything else not yet started. Lessons 49, 50 and 51 use Birmingham: in R78.5 move their scenarios to maps in the app (Coventry or Wolverhampton), or retire the lessons, and update `progression.json` and `rule_index.json`.

## Round 78: the full signs library (data + images + questions)
Branch: `hydrogen/r78-signs-library`. Start after R75 (before R76 and R77).

- [x] R78.1 **Sign catalogue.** Extend `content/countries/gb/signs.yaml` (and its schema and tests) to **every sign, marking and signal in the Highway Code and the DfT traffic sign images** (OGL; about 300): warning, regulatory (prohibitions, orders, speed, parking and waiting), information, direction and motorway, road works, level crossings, traffic light and arrow signals, signals by police and traffic officers, road markings (lines, arrows, box junctions, zig-zags, bus and cycle lane markings), and vehicle markings. For each: `id`, `name`, `category`, `subcategory`, `meaning` in plain B1 English (at most 25 words), `whatToDo` (at most 20 words), `hcRule` and `hcSection` (checked, GOV.UK link), `tsrgdDiagram`, `shape` and `colour` (for matching and quizzes), `confusedWith` (ids of 1 to 3 look-alikes), `difficulty` 1 to 3, `relatedRules`, and `image` (a 512 px PNG, transparent, plus the SVG source). Record where each image came from and keep the OGL attribution. Mark anything unchecked `UNVERIFIED`.
- [x] R78.1b **Data contract for the game (from Claude) and sources I checked.** The game reads **`content/countries/gb/signs.json`** (write it from `signs.yaml`; same fields, an object `{"signs": [ ... ]}`), images as **256 px wide JPG or PNG files in `content/countries/gb/signs/`** (one file per sign, `image` field = file name only, total under 8 MB), and `sign_groups.json` as in R78.2. For sign questions in the theory format add optional fields: `image` (the sign shown with the question) and `optionImages` (a list parallel to `options`, for questions where the answers are pictures; the matching `options` entry then holds the sign's short name). Sources I checked on 2026-12-06 (all reachable, Open Government Licence): the Highway Code pages `traffic-signs` (169 pictures with official captions in five sections: signs giving orders, warning, direction, information, road works), `light-signals-controlling-traffic` (15), `signals-by-authorised-persons` (15), `road-markings` (39) and `vehicle-markings` (12), each as `<p><img src=...></p><figcaption>caption</figcaption>` pairs; and the DfT traffic sign images page `https://www.gov.uk/guidance/traffic-sign-images` with one JPG zip and one EPS zip per category (warning, regulatory, speed limit, motorway, information, direction and tourist, bus and cycle, road works, level crossing, low bridge, traffic calming, tram, pedestrian zone, tidal flow). The Highway Code captions are the official meaning; write the plain-English `meaning` and `whatToDo` yourself.
- [x] R78.2 **Sign groups for learning.** `content/countries/gb/sign_groups.json`: about 30 themed groups of 6 to 12 signs, in a sensible teaching order (for example "Signs that tell you to stop or give way", "Speed limit signs", "Warning triangles: bends and junctions", "Warning triangles: hazards", "No entry, no overtaking and other bans", "Road markings across the road", "Lines along the road", "Traffic lights and what each means", "Police and officer signals", "Motorway signs and signals"), each with a title, a one-line summary, difficulty and the sign ids; a test that every sign is in exactly one group.
- [x] R78.3 **Sign question bank.** For every sign two original questions in the theory format (`content/theory/signs_*.json`, split by category, 10 to 25 per file): picture to meaning (four options) and meaning to picture (four sign ids; the other three from `confusedWith`), each with a one-line reason and the Highway Code rule, plus `image` references. At least 600 questions in total, `en-XA`, with a test that every sign has both kinds.
- [x] R78.4 **Signs in the maps.** Which signs does the game draw in the world today (read `unity/Assets/Editor` and the pack files, read only) and which signs from the catalogue could the pipeline place from OpenStreetMap (`traffic_sign`, `maxspeed`, `highway=give_way`, `stop`, `traffic_calming`, `hazard`, `railway=level_crossing`, and so on)? Write `docs/specs/signs-in-world.md`: for each catalogue sign, can it be placed (yes, yes with assumptions, no), the data needed and how many appear in each pack, and proposals so that the lessons can teach a sign where the learner meets it. Implement the pipeline side for the ten most useful ones (`warning_signs.json` kinds and their positions, as for school), with tests.
- [x] R78.5 **Birmingham lessons.** Move the scenarios of lessons 49, 50 and 51 to maps in the app, or retire them (your choice, say which and why), fixing `progression.json`, `rule_index.json` and the quizzes.

## Round 79: hazard awareness, the virtual test script, guided coach (specs + content)
Branch: `hydrogen/r79-hazard-test-coach`. Start after R78.

- [x] R79.1 **Hazard awareness scripts.** DVSA clips cannot be used, so original ones: `content/hazard/`: 14 short scripted drives (30 to 60 s each) the game can replay from its own entities, each with the route (pack, link, start), the scripted traffic and people (positions over time, in the fixture format), the developing hazard or hazards (what, when it starts to develop, when it becomes dangerous), the scoring window for each (the same idea as the real test: a full score for tapping early in the window, less later, none if you tap constantly), and the explanation shown afterwards. Use situations from `docs/specs/hazards.md` and the parked-vehicle data if present. A schema, a linter, and `docs/specs/hazard-awareness.md` describing scoring (pass mark, how tapping too often is handled).
- [x] R79.1b **Hazard clip format the game already plays (from Claude).** The game now plays hazard clips from **`content/hazard/*.json`** (one file per clip); a working sample is `content/hazard/hz_sample_suburb.json` (marked SAMPLE: delete it when your real clips exist) and the reader is `core/Rules.Core/HazardClip.cs`. Format: `{"hazardClipFormatVersion":"0.1","id","title","course" (a pack name as in the lessons, for example "suburb_practice"),"introText","durationS","player":[{"t","x","z","headingDeg","speedMps","indicator"}],"actors":[{"id","kind" ("car","van","bus","cyclist" or "pedestrian"),"keyframes":[same fields]}],"hazards":[{"id","windowStartS","windowEndS","explanation"}]}`. Coordinates are the **world x and z of that pack's `roadpack.json`** (the same as links and nodes; heading in degrees is `atan2(dx, dz)`, 0 = +z; drive on the left, about 1.6 m left of the link centre line). The player's path is not controlled by the learner: they only watch and tap. Keep keyframes about one second apart (the game interpolates), 20 to 60 seconds per clip, speeds realistic. A parked vehicle is an actor with one keyframe and speed 0. Scoring is in `core/Rules.Core/HazardScoring.cs` (window split in five, 5 points early to 1 late, nothing for tapping before the window, after it, or all the time; pass 44 of 75 as a fraction): tell me if you want other numbers. A test (`HazardClipTests`) checks every file in the folder: windows inside the duration, an explanation on each, a player path.
- [x] R79.2 **Virtual driving test specification.** `docs/specs/virtual-driving-test.md`: the real practical test, step by step, from GOV.UK and DVSA guidance (checked, linked): the eyesight check, "show me, tell me" questions, about 40 minutes of general driving, the independent driving section of about 20 minutes (sat-nav or signs), the manoeuvres, the emergency stop, how faults are marked and what ends a test, how the result is given. For each part: what the game does today, what it can do next, and what it cannot (reversing is not in the game). Give a recommended structure of the game's mock test.
- [x] R79.3 **Show me, tell me.** Original wording (not copied from DVSA) for 15 vehicle-safety questions in the style of the real ones, as `content/virtual_test/show_me_tell_me.json`: the question, the right explanation in plain English, how to show it (so the game can describe it), the common mistake, and the Highway Code or DVSA source; plus voice for the question lines.
- [x] R79.4 **Examiner script.** `content/virtual_test/examiner.json` and voice: the examiner's lines for each moment of the test (welcome, the route briefing, instructions with distances ("at the end of the road, turn left", "take the second exit", "follow the road ahead", "pull up on the left when it is safe"), reassurance when you ask for help, the end of the test, pass and fail wording), at most 14 words each, in a calm professional tone, with `en-XA`, matched to the sat-nav lines in `docs/specs/satnav-voice.md` so they do not clash.
- [x] R79.5 **Guided coach script.** `docs/specs/guided-coach.md` and `content/coach/prompts.json`: the coach's proactive prompts for each situation (approaching a junction, a roundabout, a crossing, a lane change, a bend, a school zone, a bus stop, a cyclist ahead, overtaking, a dual carriageway), each with the distance or time before the hazard, the words (at most 12 words, kind and plain), the rule ids it teaches, and three levels (full guidance, light, off) with when the coach should do less as the learner shows they can; voice for the full level.
- [x] R79.7 **Emergency stop.** In version 1 (the real test asks for it in about one test in three). `docs/specs/emergency-stop.md`: how the real exercise goes (checked against GOV.UK and DVSA guidance: the examiner says in advance that they will ask you to stop, and then gives a signal and a word), how it is marked, and the game's version: the instruction lines for the examiner script, then a rule `GB.TEST.EMERGENCY_STOP` with thresholds (reaction time from the instruction to the brake, the stopping distance you would expect at 20 and 30 mph with the figures in Highway Code Rule 126 and how much slack to allow, staying in your lane, no kerb), severities (minor, serious, dangerous) and `UNVERIFIED` where unchecked. Replayable fixtures (2 pass, 1 minor, 1 serious), explainer card, voice (`.fault`, `.v2`, `.v3`, `.tip`), diagram, `rule_index.json` and `rule_topics.json`, and 3 short scenarios on quiet roads (suburb and rural) where the instruction comes at a set point.
- [x] R79.8 **Manoeuvres after launch.** `docs/specs/manoeuvres-v1-1.md`: what version 1.1 would need for the reversing exercises (parallel park, bay park, pull up on the right and reverse): the vehicle model (reverse gear, handbrake, low-speed steering), the camera and view, the data (parking bays and kerb space from OSM `amenity=parking`, `parking_space`; whether to make a practice yard instead), the marking rules (control, accuracy, observation, kerb touches), the fixtures and the effort for each piece, in a table with a recommended order. Specification only; no build.
- [x] R79.6 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R78:` and `Hydrogen R79:`.

## PRIORITY ORDER UPDATE (2026-12-06, late): R78 and R79 are merged and in use. The next four rounds serve the goal "teach the whole Highway Code, give a real-test-style theory practice and a virtual driving test with a coach". Do **R80, then R81, R82, R83**, before the leftovers of R76 and R77 (R76.3 flash-cards and R76.5 theory tidy still first among those). Claude is wiring the examiner script, "show me, tell me", the emergency stop and the coach prompts from R79 into the game, and the hazard clips run already.

**Claude changes to your R79 content (2026-12-06, please keep):** (1) the three emergency stop scenarios `s5_est_*` now have `examiner` and `emergency_stop` events (the examiner says the brief at 4 s, "Stop!" at 13 s, thanks at 24 s); the game plays the examiner lines from `virtual_test/examiner.json`; (2) `test_marking.yaml` has a new rule `GB.TEST.SHOW_ME_TELL_ME` (category `vehicle_safety_questions`, one driving fault for a wrong "tell me"); give it its official category name in R82.4 and add its explainer card; (3) the coach now reads `content/coach/prompts.json` (text, distance, rule ids, levels, voice `voice.coach.*`), so keep the ids stable. Please add `examiner` and `emergency_stop` events to any new scenario that needs them.

## Round 80: the whole Highway Code (data + questions + cards)
Branch: `hydrogen/r80-highway-code`. The Highway Code has 307 numbered rules plus annexes. Today the app teaches the ones that can be driven and a set of signs; this round makes the rest learnable.

- [x] R80.1 **Highway Code catalogue.** `content/countries/gb/hc_rules.json` (+ schema + tests): every numbered rule (1 to 307) and the annex headings: `number`, `section` (as GOV.UK names it), `title` (your short title), `force` (`must`, `must_not`, `should`, `should_not`, `info`), `summary` in plain B1 English (at most 40 words, original wording, no copying), `topic` (one of the 14 theory topics in R81.2), `url` (GOV.UK anchor), `appRuleIds` (game rules that judge it), `signIds`, and `status` (`driven`, `taught`, `theory_only`, `none`). Check every rule number and its GOV.UK anchor exists (the HTML pages are reachable).
- [x] R80.2 **Coverage map.** For each rule in R80.1, which lessons, scenarios, rule cards, signs and theory questions teach it, and the gaps, in `docs/specs/highway-code-coverage.md` (a table by section with counts and a priority: high where the rule often appears in the real theory test, low for rarely tested ones). Say plainly which rules cannot be taught by driving in this game and must be taught by cards and questions.
- [x] R80.3 **Fill the theory gaps.** Original questions (four options, one answer, one-line reason, `hcRule`, `topic`, `en-XA`, difficulty) so that **every rule with status `taught` or `theory_only` has at least two questions**, grouped into new topic files `content/theory/hc_<section>.json` of 10 to 25 questions; report the counts before and after in the coverage file.
- [x] R80.4 **Knowledge cards for rules that cannot be driven.** For the rules the game cannot judge (documents, vehicle condition, loading, towing, penalties, first aid, accidents and breakdowns, level crossings, tramways, animals, weather beyond the game, parking details), cards like the rule cards: `rule`, `why`, `mistake`, `tip`, `hcRule` in `content/countries/gb/strings/en/knowledge_cards.json` (+ `en-XA`), grouped by topic, one card per rule or small cluster, at most 45 words per field group. Claude will show them in the Rules screen under their topics.
- [x] R80.5 **Annex pages.** Short, plain-English study sheets in `content/revision/` for the annexes and sections not yet covered (vehicle maintenance and safety checks, documents and legal requirements, penalties and offences, first aid on the road, motorway and breakdown procedure, road users needing extra care), each at most 220 words in the same format as the existing sheets, with the rule numbers linked.

## Round 81: theory test fidelity (spec + questions + hazard clips)
Branch: `hydrogen/r81-theory-fidelity`. Start after R80.

- [ ] R81.1 **Real-test topic spread.** `docs/specs/theory-exam.md`: how the real car theory test is built (50 questions in 57 minutes, pass 43, the hazard perception part with 14 clips and 75 points, pass 44; the 14 question topics) from GOV.UK and DVSA pages (checked, linked), and what share of questions each topic gets as far as it is published; `UNVERIFIED` where it is not.
- [ ] R81.2 **Topic tags.** Give every question in every set (`content/quizzes/gb/tests`, `content/theory`, `content/lessons/gb/quiz`) a `topic` from the 14 real topics (`alertness`, `attitude`, `safety_and_your_vehicle`, `safety_margins`, `hazard_awareness`, `vulnerable_road_users`, `other_types_of_vehicle`, `vehicle_handling`, `motorway_rules`, `rules_of_the_road`, `road_and_traffic_signs`, `documents`, `incidents_accidents_emergencies`, `vehicle_loading`) and report counts per topic in `docs/specs/theory-audit.md`, with a test that none is missing.
- [ ] R81.3 **Five new mock tests.** `set-11` to `set-15` (50 questions each, original, no repeats of existing questions) built to the topic spread of R81.1, with about a quarter picture questions from the sign questions (`image`, `optionImages`), difficulty mix 40/40/20, answer positions balanced, `en-XA`, same layout as the other sets, with the test that checks the layout.
- [ ] R81.4 **Hazard clips round 2.** Ten more original clips (`hz_15` to `hz_24`) on maps in the app, not all in daylight (dusk and rain by using the variants in `content/conditions.json` to set what the learner sees: say in `introText`), a difficulty ladder from easy (one obvious hazard) to hard (two developing at once, or a slow hazard), with the same format and checks, and `docs/specs/hazard-awareness.md` updated with the ladder and which clip is on which map.
- [ ] R81.5 **Hazard scoring review.** Compare `core/Rules.Core/HazardScoring.cs` (window split in five, 5 to 1 points, tap-spam rules, pass 44/75) with what DVSA publishes about the real test (checked), and write `docs/specs/hazard-scoring-review.md` with differences and your recommended numbers; do not change the code, tell me under "Requests to Claude".

## Round 82: the virtual driving test (routes, voice, diagrams, marking)
Branch: `hydrogen/r82-virtual-test`. Start after R81.

- [x] R82.1 **Independent driving routes.** For each map in the app that has a mock test (Wolverhampton, Coventry, M54, ring road, suburb, rural), three routes of 8 to 15 minutes as `content/virtual_test/routes/<pack>_<n>.json`: ordered `lanes or links` the learner follows, the examiner or sat-nav instruction at each decision point (using the ids of the lines in `examiner.json` and `satnav.json`), which sections are sat-nav and which follow road signs, and a place for the emergency stop on a clear straight link. Validate every route against the lane graph with a test (connected, legal turns, no U-turns, no dead ends), and say in `QA.md` how long each takes at the speed limit.
- [x] R82.2 **Direction-sign routes.** For routes that follow signs (the real test uses signs in 1 test in 5), check that the map has the direction signs the route needs at each decision point (`direction_signs.json`), and list where a sign is missing or points the wrong way; fix in data where you can.
- [x] R82.3 **Show me, tell me pictures.** For each of the 15 questions a simple labelled diagram (SVG and 512 px PNG, clear, not photorealistic, original) showing where to look or what to touch (for example the dipstick, the brake fluid reservoir, the tyre tread); `content/virtual_test/diagrams/`; reference them from `show_me_tell_me.json` (`image`); voice for the question and the model answer if you judge it worth it.
- [x] R82.4 **DL25 categories.** Compare the categories in `content/countries/gb/test_marking.yaml` with the official driving test marking categories (GOV.UK and DVSA, checked); `docs/specs/dl25-categories.md`: which official category each of ours belongs to and the official name, anything we cannot judge (shown as "not assessed in the game"), and a list of the official categories with no rule at all. Update `test_marking.yaml` with the official names as `label`.
- [x] R82.5 **Coach voice and fade rule.** Voice (`.wav` in the usual folder, key per prompt id) for every prompt in `content/coach/prompts.json`; write the fade rule from the file's `levels` block as exact, testable logic in `docs/specs/guided-coach.md` (what counts as a clean approach, when to step down to light and off, when to step back up after faults), with examples.

## Round 83: release preparation for the new features (docs + store)
Branch: `hydrogen/r83-release-prep`. Start after R82.

- [x] R83.1 **Store text refresh.** Update `docs/store/listing.md`, `listing-ios.md` and `docs/store/website.md` for the three jobs (signs and markings, theory and hazard awareness, virtual driving test with a coach) with claims backed in `claims.yaml`, and the screenshot list in `content/store/screenshots.json` for the new screens (signs, sign quiz, theory test with a picture question, hazard awareness, result sheet, coach strip, the car on a map), with captions in both lengths and length tests.
- [x] R83.2 **Beta script.** Update `docs/beta/tester-guide.md` and `docs/TESTING.md` for the new features (signs, hazard practice, review due, result sheet, steering buttons, free look, coach hints): a 30-minute test script for a beta tester with what to expect, and add a "what felt confusing" question to the feedback form for each feature.
- [x] R83.3 **Privacy review.** Check `docs/store/privacy-policy.md`, `data-safety.md` and `docs/specs/telemetry.md` against everything the game now stores on the phone (theory review list, hazard scores, tutorial seen, settings, steering mode, coach level) and anything the new bug report copies; update them, mark `OWNER:` where the owner must decide.
- [x] R83.4 **Content health and coverage refresh.** Refresh `docs/CONTENT_HEALTH.md` and `docs/specs/highway-code-coverage.md` after R80 to R82 and fix the five biggest gaps you can fix in data; run `RuleCoverageTests` (see R65.1) and fix content gaps it lists.
- [x] R83.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R80:` to `Hydrogen R83:`.

**Claude check of your R82 routes (2026-12-06):** the game builds its lane graph from the main network only, and **9 of the 18 routes use links that graph does not have** (for example `wolverhampton_1` has 2 such links, `coventry_1` has 8), so the game skips them; the other routes (for example `coventry_2`) drive end to end in my test (instructions in order, finish reached). Please regenerate the 9 routes so every link has `inMainNetwork: true` (or is a lane the game builds), and add that check to `test_virtual_routes_r82.py`; `core/Rules.Core.Tests/VirtualRouteTests.cs` lists the failing routes as a warning (`EveryRouteLinkExistsInTheGameLaneGraphReportedAsWarnings`). Also: the game now uses the route for the Wolverhampton mock test (examiner instructions about 100 m before each decision, the sat-nav section, the emergency stop on the route), the DL25 `label`s on the result sheet, the SMTM diagrams on the answer page, and the coach fade rule.

## Round 84: the car controls for "show me", examiner feedback, study links (spec + data + icons)
Branch: `hydrogen/r84-controls-feedback-study`. Start after R83. Claude has drawn real sign pictures on all maps and a "you are passing a sign" card; the Signs screen, quizzes, hazard clips, pre-test, examiner voice, emergency stop and flash-cards are in the game.

- [x] R84.1 **Car controls panel spec.** The 5 "show me" questions need the learner to do something in the car (wash and wipe the windscreen, demist, switch on dipped and main beam, fog lights, hazard lights, horn, handbrake). `docs/specs/car-controls-panel.md`: the controls the game should offer on an optional dashboard panel (label, what it does in the game, which show-me question uses it, what the game must check to mark the answer, what the learner sees), kept to what is simple on a phone, and which controls could also matter for rules (dipped headlights at dusk, fog lights).
- [x] R84.2 **Control icons.** Simple original icons (SVG and 128 px PNG, one colour on transparent, readable at small size, not copied from any car maker) for each control in R84.1 in `content/ui/icons/car/`, with a manifest and a test that every control has its icon.
- [x] R84.3 **Examiner feedback templates.** `content/virtual_test/feedback_templates.json` (+ `en-XA`): for each test category in `test_marking.yaml` (use the official names from R82.4), two short plain-English sentences for a driving fault and two for a serious fault, in the examiner's calm voice ("You were a little late checking your mirror before turning left. Check earlier, before you signal."), at most 25 words each, with a test that every category has all four. Claude will show them on the result sheet.
- [x] R84.4 **Fault to study map.** `content/countries/gb/fault_to_study.json`: for every rule the game judges, what to study next: the lesson ids and scenario ids that practise it, the theory topic and topic-set file, the sign groups (where signs are involved), the flash-card ids, the revision sheet and the knowledge cards (after R80), each as a short list, in priority order, with a test that every rule in `RuleCoverageTests` has an entry and every id exists. Claude will use it for a "Practise this next" button in the debrief.
- [x] R84.5 **Test centre start.** The real test starts at the test centre: the examiner's route out. For each map's mock test, a short opening sequence (one to three instructions to leave the start point and join the route) as lines from `examiner.json` plus any missing lines (at most 14 words, plain English, with voice), tied to the first links of each route in `content/virtual_test/routes/`.

## Round 85: progress and what to do next (spec + data)
Branch: `hydrogen/r85-progress-plan`. Start after R84.

- [x] R85.1 **Achievements.** `content/progress/achievements.json` (+ `en-XA`): 30 original achievements (names, descriptions at most 15 words, and an icon each in `content/ui/icons/achievements/`) with criteria expressed in counters the game can keep without a server (signs learned, theory tests passed, best hazard score, clean mock tests, streak of days, flash-cards known, lessons with three stars, emergency stops done well), grouped by the three jobs of the app; kind and encouraging, none that pressure the learner.
- [x] R85.2 **Daily plan.** `docs/specs/daily-plan.md`: what "Today" should offer a learner who opens the app: due theory reviews, a few signs, one flash-card set, one lesson or hazard clip, a short mock section, and how it adapts to what they got wrong and how much time they have (5, 15, 30 minutes), with the data it reads and a test plan; pure logic that Claude can implement and test.
- [x] R85.3 **Sign mastery.** `docs/specs/sign-mastery.md`: when a sign counts as learned (for example right in the quiz on three different days, and not confused with its look-alike), how the Signs screen shows it (not seen, learning, known), how look-alike confusions are tracked, and how many signs a learner can usefully learn per day; and `content/countries/gb/sign_order.json`: the order in which to introduce the 307 signs by importance in the real test (most tested first), with a short justification per group.
- [x] R85.4 **Instructor and parent summary.** A one-page shareable "how I am doing" summary the learner can show an instructor: what to show (lessons done, theory scores by topic, weakest rules, hazard score, mock test results), written as `docs/specs/progress-summary.md` with the layout and the exact fields, privacy considered (stays on the phone, shared only by the learner).
- [x] R85.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R84:` and `Hydrogen R85:`.

## PRIORITY (2026-12-06, evening): R76 to R85 are all delivered. Next: correctness first, then more teaching. **Do R86, R87, R88, R89 in order.** Please also merge your own finished PRs if the owner has said so (R81 #84 and R85 #88 are still open: the owner decides). Claude has now wired in: sign pictures on every map and the "you are passing a sign" card, the Signs screen and quiz, hazard practice, the Highway Code browser, flash-cards, theory review, the pre-test and examiner voice, routes for the Wolverhampton mock test, the emergency stop, the coach with its fade, the result sheet with examiner feedback and "Practise this next".

## Round 86: correctness and data quality (audits and fixes)
Branch: `hydrogen/r86-correctness`. A learning app must be right. This round checks what is already written.

- [x] R86.1 **Fix the routes.** 9 of the 18 routes in `content/virtual_test/routes/` use links outside the game's lane graph (see the note above R84 and `core/Rules.Core.Tests/VirtualRouteTests.cs`, test `EveryRouteLinkExistsInTheGameLaneGraphReportedAsWarnings`). Regenerate them with only `inMainNetwork` links (the game builds the main network only), keep three per pack, add the check to your pipeline test, and make every route also drive end to end in `DrivingTheWholeRouteSpeaksEachInstructionOnceInOrderAndFinishes` (no skipped cases).
- [x] R86.2 **Highway Code summary accuracy.** Read each of the 307 summaries in `hc_rules.json` against the GOV.UK rule text (fetch each rule page, read it) and mark each `accurate`, `needs fix` (wrong, too strong, too weak, a missing "unless") or `unclear`; fix every one that needs fixing; report the counts and the corrections in `docs/specs/hc-summary-review.md`. Pay most attention to `must` and `must_not` rules, numbers (distances, speeds, times) and exceptions.
- [x] R86.3 **Theory answer audit.** For a sample of at least 300 questions (every topic, every set type, all 14 topic tags, and every question that cites a number), check the marked answer against the Highway Code or GOV.UK, and check that the other three options are clearly wrong; fix errors and report them in `docs/specs/theory-answer-audit.md` with the question id, the problem and the fix. Then write a script `python -m ltl_pipeline.theory_lint` that catches the usual mistakes (two near-identical options, "all of the above" patterns, an answer that is always the longest, a number in the stem that differs from the explanation) and run it on everything.
- [x] R86.4 **Hazard clip geometry check.** For every clip in `content/hazard/`, check against the pack's data: the player path stays on a drivable lane (within 2.5 m of a lane centre line), no actor is inside a building footprint, speeds between keyframes are realistic, the hazard window starts after the hazard becomes visible and ends before the player passes the point, and the clip is between 20 and 60 seconds; report failures in `docs/specs/hazard-clip-check.md` and fix them, with a test that checks all clips.
- [x] R86.5 **Apply the performance thinning.** The flags you built in R74.4 are off by default. Apply them to the packs used in the app (`wolverhampton`, `coventry`, `ring_road_practice`, `suburb_practice`, `rural_practice`, `m54-j2`, `queslett_roundabout`, `wolverhampton-test-area`) at the budget in `docs/specs/performance-budget.md`, check every pack test still passes and the lap, route and hazard checks too, and report the counts before and after (trees, lamps, small furniture, buildings, vertices) in `docs/specs/performance-budget.md`; do not touch the road data. Commit the thinned data only if every test is green.

## Round 87: more signs in the world and sign drives
Branch: `hydrogen/r87-sign-drives`. Start after R86.

- [x] R87.1 **Bend direction.** `bend_ahead` signs in `warning_signs.json` have no direction, so the game cannot draw them. Add `side` (`left` or `right`) and `double` (true for a double bend) by looking at which way the road turns just after the sign, with a test, and say how many are ambiguous. Claude will then draw the right picture (`bend_left`, `bend_right`, `double_bend_left` and so on).
- [x] R87.2 **More sign kinds from OSM.** Using `docs/specs/signs-in-world.md` section 4, add the next ten most useful kinds that OSM supports (for example `highway=stop`, no entry at the end of one-way streets, mini-roundabout, pedestrian crossing ahead and school crossing patrol, hump or traffic calming, "keep left" bollards on islands, "ahead only", national speed limit, "end of speed limit", "no overtaking"), to `warning_signs.json` (or a new `regulatory_signs.json` if cleaner) with the same fields and a `signId` into the catalogue, placed off the carriageway facing the driver, with tests, counts in `QA.md`, and a note on any kind you could not place well.
- [x] R87.3 **Sign drives.** `content/countries/gb/sign_drives.json`: for each of the sign groups in `sign_groups.json` that the maps can show, a short drive (60 to 120 seconds) on one pack that passes as many signs of that group as possible in a sensible order (use the placed signs), as an ordered list of links plus the sign ids the learner will meet and where; a test that the path is drivable and that each listed sign really lies within 25 m of it and faces the direction of travel; and for groups the maps cannot show, say so. At least 12 drives. Claude will play them as short lessons with the sign card at each sign.
- [x] R87.4 **Sign mastery in the lessons.** Add "signs you will meet" to each lesson in `content/lessons/gb`: the catalogue ids of the signs that appear on its route (use the placed signs and the lesson's anchors), so the debrief can say "You met 7 signs on this drive: ..." and link to them; a script and a test.
- [x] R87.5 **Sign learning content check.** Check every sign in the catalogue has: a picture, a meaning of at most 25 words and an action of at most 20 words, a Highway Code rule number that exists in `hc_rules.json`, and at least two questions; list failures in `docs/specs/sign-content-check.md` and fix them.

## Round 88: the virtual driving test for every map and the lessons
Branch: `hydrogen/r88-virtual-test-everywhere`. Start after R87.

- [ ] R88.1 **Routes in the scenario format.** The game plays routes for the Wolverhampton mock test only. For the mock test lessons on other maps (`30-mock-test-suburb-rural`, `31-mock-test-coventry`, `48-mock-test-b`, and the ring road and M54 lessons) specify how a scenario names a route: a new event `{"type": "route", "routeId": "coventry_2"}` in `scenario.v0.schema.json` and the scenario files; update the scenarios so each mock test uses one of the fixed routes of its map (and a different one in its variants). Claude will implement the event.
- [ ] R88.2 **Mock test lessons audit.** For all mock test lessons: pass criteria equal to the real test (15 driving faults, no serious or dangerous), duration 8 to 15 minutes matching the route, the examiner lines in the briefing, the `show me, tell me` flag, the emergency stop flag (`emergencyStop: true` or a chance), and a one-paragraph description for the lesson card; fix what is wrong.
- [ ] R88.3 **Stage test.** One short "stage test" at the end of each stage (0 to 7): a 5-minute drive on a map of that stage that judges only the rules taught in the stage, plus 10 theory questions from the stage's topics; scenario files, quiz, lesson card text, `progression.json` rules (pass to unlock the next stage when the owner switches the unlock rules on, see `docs/specs/unlock-rules.md`), and badges. Eight stage tests.
- [ ] R88.4 **Learn cards for the new features.** The learn cards and first-run tutorial need to mention the coach, signs cards, hazard practice and the Highway Code browser at the right places (not all at once): a short "tips" list for the loading screen of 20 tips (B1, at most 18 words, one per feature or habit, no pressure language) in `ui.json` (+ `en-XA`); and one-line hints for each new screen (`hint.signs`, `hint.hazard`, `hint.flashcards`, `hint.highway_code`, `hint.review`) with the screen reader versions.
- [ ] R88.5 **Difficulty ladder check.** Using lap and route results, check each stage's lessons form a gentle ladder (traffic density, speed, number of junctions per minute, complexity of the roundabouts) and write `docs/specs/difficulty-ladder.md` with a table of lessons and a measure each; flag jumps that are too big and propose a fix (a bridging scenario), and add up to 5 bridging scenarios yourself.

- [ ] R88.6 **Lesson stage placement (found in the owner's video).** The lesson list is now grouped by stage. Looking at it: "Lights and crossings" (lesson 42) sits in Stage 3 (roundabouts) but is about Stage 2 topics; "Zebra crossings" (lesson 45) duplicates "Zebra crossings and zig-zags" (lesson 9) in Stage 2; Stage 4 has 11 lessons while Stage 3 has 5; Stage 5 repeats "Dual carriageway lane discipline", "Dual carriageways" and "Dual carriageway driving". Review every lesson's `stage` and `order` for a sensible teaching sequence, move or merge duplicates (keep ids stable, say what you changed), update `progression.json`, and list the final order in `docs/specs/lesson-order.md`.

## Round 89: release readiness
Branch: `hydrogen/r89-release`. Start after R88.

- [x] R89.1 **Content freeze checklist.** `docs/store/content-freeze.md`: for each content area (rules, lessons, scenarios, quizzes, theory, signs, hazard, virtual test, Highway Code, voice, diagrams, strings) the checks that must pass (linters, tests, audits, counts), the last known result and date, and anything still `UNVERIFIED` or `ASSUMPTION` with a count, ordered by risk; plus the one-page "what an instructor must review before launch" list from `docs/adi-review/`.
- [x] R89.2 **Release notes and known issues.** Update `docs/CHANGELOG.md` (what is new in the last builds in plain English), `docs/beta/known-issues.md` (current), and `docs/beta/tester-guide.md` for the features added since it was written.
- [x] R89.3 **Accessibility strings pass.** Check every player-facing string in `unity/Assets/Scripts/*.cs` (read only) is in `ui.json` with an `en-XA` version and, for controls, an `a11y.*` description; list what is still typed in the code with file and line in `docs/specs/ui-strings-to-wire-3.md` and add all keys.
- [x] R89.4 **Beta invitation.** `docs/beta/invitation.md`: a short message to invite beta testers (what the app is, what you need, how long, what you will ask, privacy, how to give feedback), a consent line, and a one-page "what we are looking for" for the owner to hand out; plain English, no promises about results.
- [x] R89.5 **Wrap-up.** Regenerate reports, dated note in `docs/08` §6, `ruff`, `pytest`, readability linter green; one PR per round titled `Hydrogen R86:` to `Hydrogen R89:`.

---

## Requests from Claude
- Pre-agreed: new files `speed_signs.json`, `bus_stops.json` and `warning_signs.json` (same schema family as `signs-placed.v0`); additive `symbol` on sign rows; `content/audio/**` with `manifest.json`; `a11y.*` UI keys; a second city pack folder; lesson 20.
- Claude will render the R9 signs and furniture, play R10 audio in the game, and load the R11 pack as a new course.
- Pre-agreed for R16–R18: `motorway_signs.json`, `gantry_messages.json`, scenario events `red_x`, `variable_limit`, `slow_vehicle_ahead` and `breakdown`, `content/lessons/gb/badges/`, and `content/ui/icons/` with `rule_groups.json`.
- Pre-agreed for R15: no new contracts needed.
- Pre-agreed for R12–R14: `roundabout_furniture.json`; the scenario `conditions` event; additive motorway road-pack fields; a `motorway` course with anchors `start`, `join`, `leave`; lessons 21–27.

## Requests from Hydrogen (to Claude)
- **R74.3 `LessonTests.cs` FreeTier count & `quizFree`:** `00-try-the-controls.json` (`order: 0`, `freeTier: true`, `quizFree: true`) was added to Stage 0 before Lesson 1, bringing `freeTier` count from `3` to `4` (warm-up + first 3 lessons). Please update `core/Rules.Core.Tests/LessonTests.cs:28` (`Is.EqualTo(4)` or `Is.GreaterThanOrEqualTo(3)`) and handle `quizFree` in `LessonSession` / `LessonTests.cs`.
- **R52.2 `roadHeadingDeg` in `RuleFixtureTests.cs`:** `content/fixtures/rules/pending/GB.VRU.PASS_PEDESTRIAN_MAP.json` holds the 3 drives (`pass_crossing_side_road_ahead`, `pass_standing_at_kerb`, `pass_walking_on_pavement`) that require `PedestrianPassingRule.RoadHeadingAt` to be wired from `environment.roadHeadingDeg` in `RuleFixtureTests.cs`. Once wired, merge those 3 drives into `GB.VRU.PASS_PEDESTRIAN.json`.
- **R31.0 engine MP3 loop join check:** `engine_idle.mp3` (18.74 s) and `engine_mid.mp3` (28.56 s) replaced the idle/mid WAVs per owner decision (2026-11-27). Please check that the loop join sounds smooth in-game alongside `engine_low.wav` and `engine_high.wav`.
- **R34.1 school-zone pedestrian spawn (`s4_28_school_serious_ped`):** `pedestrian_waits.crossing` in `scenario.v0.schema.json` currently only allows `["zebra", "mill_lane_mouth", "church_st_mouth"]`. If `s4_28_school_serious_ped` needs a deterministic pedestrian near a `school` warning sign on `wolverhampton-test-area` (rather than `pedestrianIntent: "random"`), please agree an additive `"school_sign"` crossing/spawn target.
- **R36.1 timed oncoming traffic (`s1_29_right_oncoming_cut`):** `s1_29_right_oncoming_cut` currently uses `traffic_density: 0.7`. If deterministic oncoming arrival during the right turn is needed, propose adding an `oncoming_car { junction, whenPlayerWithinM, ttcS }` event to `scenario.v0.schema.json`.
- **R43.2 fixture vs `Rules.Core` severity notes:**
  - `GB.SIG.MISLEADING:serious_mislead_waiting_car`: `SignalCancelRule.cs` currently only checks `AfterTurnS`/`ForgottenS` (`Driving`), without checking `junctionCentres` + waiting traffic pulling out (`Serious` per Rule 103).
  - `GB.JCT.STOP_SIGN:minor_slow_roll_04mps`: `StopSignRule.cs` always emits `Serious` for any non-stop (`>= 0.2 m/s`); fixture includes a `0.4 m/s` slow-roll `Driving` case per the 2-pass/1-minor/1-serious format.
  - `GB.JCT.TURN_NEAR:serious_no_signal_near_cyclist`: `LeftTurnSignalRule.cs` currently emits `Driving` regardless of nearby cyclists; fixture includes a `Serious` case when turning without signalling across a cyclist.
  - `GB.JCT.TURN_FAR_GAP:minor_tight_gap_38s`: `RightTurnGapRule.cs` starts at `Serious` (`< 3.5 s`); fixture includes a `3.8 s` tight-gap `Driving` case.
