# Product focus plan (2026-12-06)

Decided with the owner: **no more maps and no more new rule families before launch.** The app has three jobs, and everything is judged against them.

## Purpose
Teach the learner to pass the UK driving tests, by doing:
1. **Signs and markings**: learn every Highway Code sign, marking and signal.
2. **Theory**: practise and mock-test the theory test (questions and hazard awareness).
3. **Virtual driving test with a coach**: a guided practice drive, and a mock practical test that runs like the real one.

## Where we are (facts, checked 2026-12-06)

### 1. Signs and markings: the biggest gap
- `content/countries/gb/signs.yaml` has **17** signs. The Highway Code has roughly 300 (warning, regulatory, information, motorway, road works, level crossings, light and officers' signals, road markings).
- The maps draw only a few kinds: speed limits, direction signs, school, road humps, road narrows, give way and stop.
- **There is no signs screen in the app**, no sign pictures in any question, and no sign quiz. Theory sets "Regulatory signs" and "Road markings" describe signs in words only.
- Licence is fine: the DfT sign images are Open Government Licence (recorded in `signs.yaml`).

### 2. Theory
- Done: 10 mock tests of 50 questions (500 total), 57 minutes, pass mark 43, flagging and review, results by topic, Quick 10, practise wrong answers, 12 short topic sets (about 150 questions), revision sheets, rule cards.
- Missing: questions with **sign pictures**; **hazard awareness** (the video part of the real test; DVSA clips cannot be used, so it must be original, built from our own game); the real test's topic weighting; spaced repetition for theory questions.

### 3. Virtual driving test and coach
- Done: 5 mock driving tests, independent driving with a sat-nav (now with voice), fault categories (driving, serious, dangerous), debrief with explanations, rule cards, instant fault feedback, coach voice lines on faults, tips on repeats.
- Missing, in order of importance:
  1. **Guided coach mode**: prompts before each junction, roundabout, crossing and lane change ("mirror, signal, look") that fade as you improve. Today the coach speaks only after a fault.
  2. **Test mode that feels like the test**: a pre-test step (an examiner greeting, "show me, tell me" vehicle questions), examiner-style spoken instructions ("at the end, turn left"), and a result sheet in the style of the real one.
  3. **Manoeuvres and the emergency stop**: reverse, parallel park, bay park, pull up on the right. **The car cannot reverse today**, and there is no handbrake or parking bay data. This is a large piece of work, so it is a decision (below).

### Maps (frozen)
In the app: Wolverhampton (home city), Coventry (large city route), M54 motorway, ring road, rural, suburb, Queslett roundabout, Wolverhampton test area, plus hand-built practice scenes (town, roundabout, two-lane roundabout, dual carriageway). **Leeds and Birmingham are removed from the build** (data kept in the repo). Review after v1 scope: Queslett (1 lesson), suburb (2), roundabout (2) may be redundant.

## Plan

| # | Milestone | What | Who | Size |
|---|---|---|---|---|
| M1 | **Signs library** | Full sign catalogue as data with pictures (all categories, plain-English meanings, Highway Code references, "often confused with"); an in-app Signs screen (browse by category, search, detail); sign quiz modes (picture to meaning, meaning to picture); sign questions in the theory sets | Hydrogen: data, images, questions. Claude: screens and quiz modes | Large |
| M2 | **Theory completeness** | Picture questions in the mock tests; topic weighting like the real test; **hazard awareness mode** (original scripted drives, tap when you see a developing hazard, scored); spaced repetition for wrong questions | Hydrogen: hazard scripts, weights, question tagging. Claude: modes | Large |
| M3 | **Guided coach** | Coach mode (prompts before junctions, roundabouts, crossings, lane changes, fading with skill) and test mode (silent except instructions); switch per drive | Hydrogen: prompt script and voice. Claude: triggers and settings | Medium |
| M4 | **Virtual test flow** | Pre-test (eyesight not possible: skip; show me, tell me), examiner instructions by voice, 40-minute structure with independent driving, result sheet like the real one, emergency stop | Hydrogen: scripts, questions, voice. Claude: flow and screens | Medium |
| M5 | **Manoeuvres** | **Decided 2026-12-06: reversing exercises (parallel park, bay park, pull up on the right) are version 1.1.** The **emergency stop is in version 1** (rule, examiner instruction, 3 scenarios). | Hydrogen: R79.7, R79.8. Claude: rule and flow | Small now, very large later |
| M6 | **Quality** | Controls, smoothness on the heaviest maps, fair rule feedback, bug fixes from your testing | Claude, owner testing | Continuous |
| M7 | **Release** | Store paperwork, privacy URL, accounts, signing, beta test | Owner and Hydrogen | Medium |

Order: **M1, M2, M3 and M4 in parallel (data and screens), then M6, M7.** M5 after launch unless you decide otherwise.

## Frozen until after launch
New maps, new rule families (parking, weather, hazards as driving rules), new languages, iOS.
