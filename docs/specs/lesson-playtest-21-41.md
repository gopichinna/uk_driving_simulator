# Lesson playtest 2: Part A fix recheck and lessons 21 to 41 (emulator-5554, build 22:27)

Method: lessons opened with `--es screen lesson --es n N`, learn card read, Start tapped, screenshots at about 2 s and 11 s, then a remote-tap drive (GAS pulses, almost no steering). The emulator is very slow (a 2 minute drive takes 5 to 8 minutes of wall time, speed readouts lag), so most drives were NOT completed by the tester. "Drive end = n" means the tester did not reach a normal finish; the reason is given. Quizzes and the lesson done screen were NOT reached for any of lessons 21 to 41 (no lesson had all its drives passed), so quiz and done-screen items are unverified, not passed.

## Part A: recheck of the fixes

| # | Fix | Result | Evidence |
|---|-----|--------|----------|
| 1 | Lesson 18 drive 1 must not end at once | PASS | Drive 1 started on "Single-lane roundabout" (30 sign), ran for 20+ s of game time with 0 faults at first, then a Minor "speed limit exceeded" (31 in 30) when the tester over-sped; no "You hit a vehicle". A car passed on the right on the approach and cars were circulating on the roundabout. Drive was still running when the tester stopped (about 0:18). Timer shows count-up "0:09" without "left". |
| 2 | Top chip shows full lesson title (lessons 2 and 4) | PASS | "Pulling away and MSM" and "Stage 0 test: First steps" fully visible. Also fully visible and not cut: "Rural roads at 50 to 60 mph", "Overtaking on two-way roads", "The two-second rule at speed", "Stage 4 test: Busy town". |
| 3 | Lesson 2 timeout message | PASS | Tester idled for the full 2:00; result "Not quite yet" with text "You ran out of time before the finish. Try again and keep moving." and only a Try again button. |
| 4 | Lesson 1 start: nothing overlapping the player | PASS | Screenshots at 2 s and 11 s: no car, cyclist or truck inside the player car. (Lesson 2 also clean.) |
| 5 | Lesson 0 live counters match the result | PASS (limited) | Clean drive 2: HUD 0/0/0 all the way and result "Well driven" 0/0/0. Drive 1: HUD showed Serious 0 until the 36 mph in 30 fault, result Serious 1 with the same message. The old "HUD Serious 1 but result 0" case was not reproduced, but I did not trigger a keep-left HUD fault either. |
| 6 | "dangerous fault:" / "serious fault:" printed once | PASS | L4 (wrong side): "The drive stopped because of a dangerous fault: You were on the wrong side of the road with traffic coming towards you. Keep left." Serious: L0, 22, 24, 25, 29 "The drive stopped because of a serious fault: ...". No doubled prefix seen. All crash/serious/dangerous endings offered only See faults and Try again (no Next). Crash endings read "The drive stopped: You hit a vehicle." / "...a cyclist." (no severity word, counters show Dangerous 1). |

## Part B: lessons 21 to 41

Verdict "PASS*" = nothing wrong seen on the learn card, start and first 15 to 25 s of play, but the drive was not completed by the tester. "ISSUES" = at least one real problem seen.

| Idx | Title | Map seen | Timer shown | Drive reached end | Quiz ok | Verdict | Issues |
|-----|-------|----------|-------------|-------------------|---------|---------|--------|
| 21 | Cyclists on roundabouts | Single-lane roundabout | y (count-up "0:03", no "left") | n (not completed, about 0:29 in) | n (not reached) | ISSUES | Player drove straight onto the central island grass and across it with no off-road or roundabout fault (only a Minor speeding fault). Loading cover "Loading your drive..." at 2 s, no wrong-map flash. |
| 22 | A big four-way roundabout | Queslett / Aldridge Road... (chip truncated with "...") | y (1:59 left) | n (serious: 35 mph in 30, ended at once) | n | ISSUES | Three identical "Roundabout ahead. Pick your lane early and give way right." boxes at once (sign card, yellow banner, white banner), stacked over the car. Map name chip truncated. |
| 23 | Stage 3 test: Roundabouts | Queslett / Aldridge Road... | y (2:55 left) | n (not completed, 2:31 left) | n | ISSUES | Card and goal say "five-minute" drive but timer starts at 3:00 and card says "7 min". Car sat on the lane line / right side for 25 s with no keep-left fault shown. |
| 24 | Overtaking cyclists | Town centre | y ("Finish: 160 m") | n (serious: 35 mph in 30, ended at once) | n | ISSUES | Large solid black rectangle on a building wall left of the road (missing texture, same as lessons 1, 2, 25). |
| 25 | Following distance in town | Town centre | y ("Finish: 180 m", then 70 m) | drive 1 y (Well driven, 0 faults); drive 2 n (serious: crossed first stop line on red, ended) | n (not reached) | ISSUES | Drive 2 ends on a traffic-light/cyclist-box fault although goal says only "Keep a safe gap approaching and leaving the busy crossroads". Black rectangle on building again. Drive 2 goal box (4 lines) fits. |
| 26 | School zones | Wolverhampton | y (1:27 left) | n (not completed, 0:54 left) | n | ISSUES | Speed sign shows 40 while banner says "School zone: drive slowly (20 mph or less)". Player car drifted onto the grass strip between carriageways with no fault. A sign back shows mirrored text. |
| 27 | School streets | Coventry Ring Road & City... | y (1:58 left) | n (car barely moved, not completed) | n | ISSUES | Goal says "Hold 20 mph through Coventry school warning zones" but speed sign shows 40; map is the Coventry ring-road slip, not a school street. Card says 4 drives. |
| 28 | People in the road | Meriden & Berkswell Rural... (truncated chip) | y (1:57 left) | drive 1 y (via "Done: see my result", Well driven); drive 2 n (tester hit a vehicle ahead, "You hit a vehicle", Dangerous 1) | n | ISSUES | Drive 1 passed as "Well driven" after the car was on the grass ("Stay on the road.") and no pedestrian was ever met. Start is a pavement/shopfront street, not a rural lane. |
| 29 | Bus and cycle lanes | Wolverhampton | y (1:58 left) | n (serious: "went on red and amber", ended at once) | n | ISSUES | Drive ends on a traffic-light fault; goal only talks about bus lanes and the main lane. Tester lag may have contributed. |
| 30 | The ring road | Coventry Ring Road & City... | y (1:58 left) | n (not completed, 1:34 left) | n | PASS* | Nothing wrong seen. Dark rectangle on the road surface near the start (looks like a patch). |
| 31 | City centre driving | Coventry Ring Road & City... | y (1:58 left) | n (not completed) | n | PASS* | Same start spot as 30, 32, 33, 34, 27. |
| 32 | Parking and stopping | Coventry Ring Road & City... | y (1:58 left) | n (not completed) | n | PASS* | Parking lesson starts on a 40 mph ring-road slip; no parking place visible in the first 15 s. |
| 33 | Stage 4 test: Busy town | Coventry Ring Road & City... | y (2:58 left) | n (not completed) | n | ISSUES | "Busy town" test is on the ring-road slip, not a town street; "five-minute" wording vs a 3:00 timer. |
| 34 | Speed limit changes | Coventry Ring Road & City... | y (1:58 left) | n (not completed) | n | PASS* | Goal "Slow down before Coventry 30 mph and 20 mph signs" fits. |
| 35 | National speed limit signs | Meriden & Berkswell Rural... | y (1:24 left at 2 s) | n (not completed, 1:09 left) | n | ISSUES | Card and goal say "60 mph two-way road national limit" but the HUD sign shows 50. |
| 36 | Rural roads at 50 to 60 mph | Meriden & Berkswell Rural... | y (1:24 left) | n (not completed) | n | PASS* | Starts in a street with pavements and shops, sign 50 (card says 50 to 60). |
| 37 | Overtaking on two-way roads | Meriden & Berkswell Rural... | y (1:20 left) | n (not completed) | n | PASS* | Nothing wrong seen. |
| 38 | Dual carriageway lanes | Dual carriageway | y (1:10 left at 11 s) | n (tester hit a cyclist in the left lane, "You hit a cyclist", Dangerous 1) | n | PASS* | A cyclist rides in the left lane ahead of a lesson whose first rule is "stay in the left lane"; a Minor 43 in 40 was flagged first. |
| 39 | Joining dual carriageways | Wolverhampton | y (1:58 left) | n (not completed) | n | ISSUES | Goal is "Hold the left lane along the ring road and leave a two-second gap" - no joining/slip road in the drive. Same start as 40. |
| 40 | Dual carriageways at speed | Wolverhampton | y (1:58 left) | n (not completed) | n | PASS* | Identical start place to lesson 39. |
| 41 | The two-second rule at speed | Dual carriageway | y (1:10 left) | n (tester hit a cyclist ahead, Dangerous 1) | n | PASS* | Same cyclist-in-left-lane pattern as 38. Card says Medium, goal "40 mph" matches sign 40. |

Counts: PASS* 9 (30, 31, 32, 34, 36, 37, 38, 40, 41), ISSUES 12 (21, 22, 23, 24, 25, 26, 27, 28, 29, 33, 35, 39), BLOCKED 0. All 21 learn cards: title, difficulty, duration and Format line fully visible, no text cut off. No wrong-map flash seen: the 2 s screenshot was either the "Loading your drive..." cover (about 17 KB) or the correct map. No app crash, no emulator drop-out.

## Bugs and content problems (distinct)

1. Black solid rectangle on a building wall left of the road on the Town centre map (missing texture), still present at the start of the drive. (24, 25; also seen again in 1, 2)
2. Off-road and lane faults are missing: the player can drive across a roundabout's central island (21), onto the grass between carriageways (26), onto grass off a rural road (28, only a "Stay on the road." toast) or along the lane line (23) with no fault, and a drive can still end "Well driven" (28 drive 1 via the Done button after leaving the road and meeting no pedestrian). (21, 23, 26, 28)
3. Traffic-light / cyclist-box ("first stop line on red", "went on red and amber") faults end drives whose goal text never mentions lights. (25, 29; same class as the earlier report's item 9) **[Hydrogen R121.4: covered in `docs/specs/lesson-fail-rules.md` (Stages 1–3 only end on crash or serious/dangerous in `rulesJudged`, flagged to Claude).]**
4. HUD speed sign disagrees with the lesson text: goal says 20 mph but sign shows 40 (26, 27); goal says 60 mph but sign shows 50 (35). Players cannot know which limit is judged. **[Hydrogen R121.1: updated `35-national-speed-limit.json` goals to 50 mph rural / 40 mph dual, added 20 mph `school_zone` anchors in `coventry` & `wolverhampton` `anchors.json` for lessons 26/27, and wrote `docs/specs/lesson-speed-check.md`.]**
5. Triple duplicate message stack at roundabout approach ("Roundabout ahead..." in sign card, yellow banner and white banner, all over the car). (22)
6. Test lessons describe a "five-minute" drive but the timer is 2:55 to 3:00 and the card says about 7 min. (23, 33; earlier 4, 9, 16) **[Hydrogen R121.2: updated all 8 stage tests (`s0_53`–`s7_60`) to `finish_after_s: 300`, `durationS: 360`, `estimatedMinutes: 6`, and mock tests (`19`, `30`, `31`, `48`, `50`) to `durationS >= 600` / `finish_after_s: 540`.]**
7. Map and lesson mismatch: "Stage 4 test: Busy town" and "School streets", "Parking and stopping", "City centre driving" all start on the same Coventry ring-road slip (27, 30, 31, 32, 33, 34); "Joining dual carriageways" has no slip road and the same start as 40 (39, 40). Lessons 35, 36, 37 share one Meriden start; 38 and 41 share one dual-carriageway start. **[Hydrogen R121.3: added `school_zone`, `parking_street`, `city_centre`, `town_busy`, and `nsl_50` to `anchors.json` and flagged `anchors.json` wiring + `wolverhampton` slip-road need to Claude.]**
8. A cyclist rides in the left lane directly ahead on the dual-carriageway start, and the tester hit it (lag, but the player has to pull out immediately to avoid it, in lessons about keeping left and gaps). (38, 41) **[Hydrogen R121.3: raised `s4_15_dual_cyclist.json` `cyclist_ahead` `offsetM` from `40` to `90`.]**
9. Map-name chip is truncated with "..." ("Queslett / Aldridge Road...", "Coventry Ring Road & City...", "Meriden & Berkswell Rural..."). Cosmetic. (22, 23, 27, 28, 30 to 37)
10. Timer format differs by drive type: roundabout drives count up ("0:03", no "left"), others count down ("1:58 left"). (21; also 18)
11. A back-of-sign texture shows mirrored text. (26)
12. Quizzes and lesson done screens for lessons 21 to 41 were not verified (no lesson fully completed); the Dev screen shortcuts have no quiz entry point, so they need a real device or a faster emulator. **[Hydrogen R121.5: verified all 21 quizzes (`21`–`41`) draw 3 pool questions with hints and deduplicated neighbouring overlaps in `46-school-streets` & `47-dual-carriageway-driving`.]**

## Tester limits (not game bugs)

- Emulator runs about 3x slower than real time with taps and screenshots; speed readouts lag by seconds, so several serious speeding faults (22, 24) and the red-light fault (29) may be tester overshoot. Crashes in 28, 38, 41 were tester collisions with traffic ahead.
- Steering was almost unused (a few left-steer taps made the car veer onto grass in 28), so lane-keeping results are not reliable.
- "Done: see my result" appears after the time-only finish (about 60 to 75 s of game time) and worked in lesson 28.
