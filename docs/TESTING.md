# Phone Tester Checklist v2 — L to Local ("Keep Left")

Use this checklist on an Android phone (for example OnePlus 12).
If something fails, write one line: `Screen / Lesson | What you tapped | What happened`.

## 1. Controls, Steering & Audio
- [ ] **Steering wheel & pedals:** Steer left/right with the redesigned wheel, accelerate, and brake smoothly in both right-hand-drive seat view and chase view.
- [ ] **Indicators:** Tap the left/right indicator buttons above the wheel and brake; confirm clear click (`indicator_on.wav` / `indicator_off.wav`).
- [ ] **Aim assist & mirrors:** Check aim assist feels natural in corners and live rear-view + door mirrors update smoothly.
- [ ] **Audio & `.tip` coach lines:** Listen for smooth engine loops (`engine_idle.mp3` -> `engine_low.wav` -> `engine_mid.mp3` -> `engine_high.wav`) and verify a short `.tip` line plays if you fail the same rule twice.

## 2. Theory Test Mode
- [ ] **10 mock tests:** Open Theory Tests, start any set (`set-01` to `set-10`), and confirm 50 questions, 57-minute timer, and 43/50 pass mark.
- [ ] **Bug check:** Any question with missing options or cut-off text -> log set number and question ID.

## 3. Core Stages (0–7) & New Rules
- [ ] **Stage 0 (Free, Lessons 1–3):** Keep left, MSM moving off, 20/30/40 mph speed limits.
- [ ] **Stage 1 (Turning & Signalling, Lesson 29):** Signal early before left/right turns and wait for safe gaps when turning right.
- [ ] **Stage 1 (STOP & Give Way, Lesson 4):** Come to a complete stop at the solid white line at STOP junctions; yield at broken give-way lines.
- [ ] **Stage 2 (Lights & Crossings, Lessons 7–10):** Stop on red/amber, keep cycle boxes and yellow box junctions clear, stop for zebra crossings, never overtake on zig-zags.
- [ ] **Stage 3 (Roundabouts, Lessons 11–14):** Give way to the right, pick approach lane early, stay in lane, and signal left to exit.
- [ ] **Stage 4 (School Zones, Lesson 28):** Slow down past school warning signs and watch for pedestrians near the school gate.
- [ ] **Stage 4 (Coventry Ring Road, Lesson 32):** Run all 6 short Coventry practice drives (`ring lanes`, `roundabout`, `signals`, `pedestrians`, `speed change`, `give way`).
- [ ] **Stages 5–7 (Dual Carriageways, Motorways, Conditions):** Check 2-second gap at speed, Red X / variable gantry limits, and night/rain/fog lights & wipers.

## 4. Difficulty, Variants & Mock Tests
- [ ] **Difficulty ladder:** Confirm each lesson starts easy (`1`) and ramps smoothly without sudden spikes.
- [ ] **Replay variants (`_b` / `_c`):** Open Lessons 2, 4, 7, 9, 10, 11, 12, 28, 29 and try a `_b` or `_c` replay variant; confirm stars are not blocked by variants.
- [ ] **Mock Driving Tests (Stage 8, Lessons 19–20, 30–31):** Complete a Wolverhampton test-area mock drive and a Coventry mock drive; verify debrief replays and fault counts.

## 5. New Build Checks (R46)

- [ ] **Free drive start (M54 / multi-lane road):**
  - **What to do:** Launch Free Drive from the main menu.
  - **What should happen:** The car spawns on the M54 motorway or a multi-lane road with clear lane markings ahead.
  - **What is a bug:** Spawning on a narrow single-lane residential street or falling back to the default Town map.
- [ ] **Theory test Exit button & drag-scrolling:**
  - **What to do:** Open Theory Tests, start a mock set, drag-scroll up and down through a long question or answer list, and tap **Exit**.
  - **What should happen:** The list scrolls smoothly under finger drag without accidental taps, and **Exit** returns cleanly to the Theory menu.
  - **What is a bug:** List fails to scroll, taps register while dragging, or **Exit** freezes / ignores input.
- [ ] **Pack roundabouts (Coventry, Ring Road, Queslett):**
  - **What to do:** Drive a roundabout in Coventry, Ring Road Practice, or Queslett (e.g. Lesson 33). Enter with a signal if turning, go clockwise, and signal left before your exit (also test exiting without signalling or turning anti-clockwise in a separate run).
  - **What should happen:** The game judges approach signals, the left exit signal, and wrong-way driving; lane choice is **not** faulted yet on these packs.
  - **What is a bug:** Being faulted for roundabout lane choice on these packs, or failing to trigger a fault when going anti-clockwise / skipping the exit signal.
- [ ] **Left-turn and right-turn rules (`GB.JCT.TURN_NEAR` / `GB.JCT.TURN_FAR_GAP`):**
  - **What to do:** In Lesson 29 or free town driving, make a left turn and a right turn across oncoming traffic (test both signalling early with a safe gap and turning across close oncoming traffic).
  - **What should happen:** Clean early signals with safe gaps pass; cutting across close oncoming traffic or turning without signalling triggers a clear turn/gap fault.
  - **What is a bug:** No fault when cutting off an oncoming car, or a false fault when waiting for a safe gap.
- [ ] **Indicator left on (`GB.SIG.MISLEADING` / `GB.SIG.CANCEL`):**
  - **What to do:** Signal left or right, complete the turn (or drive past a junction), and leave the indicator blinking for several seconds on a straight road.
  - **What should happen:** Leaving an indicator on after a turn or past a junction triggers a fault explaining that misleading signals confuse other drivers.
  - **What is a bug:** Driving indefinitely with an uncancelled indicator without any warning or fault.
