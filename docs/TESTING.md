# Owner Phone Test Sheet

Plain-English checks for every feature added in the last three builds (`docs/CHANGELOG.md`, newest first). Group by screen on the phone.

---

## First-Run & Onboarding Screen
- **18+ age check & welcome flow:**
  - **Tap / Drive:** Open the app fresh (or tap **Settings -> Show welcome**), tap **Get started**, then **I am 18 or older**.
  - **See / Hear:** Clean welcome card, age check, and free-3-lessons screen ending on the Lessons menu.
  - **Bug looks like:** Screen freezes, text overlaps the button, or tapping **I am under 18** still lets you into lessons.

## Lessons & Driving Screen
- **Free 3 lessons / £14.99 unlock:**
  - **Tap / Drive:** Open Lessons 1–3, then tap Lesson 4.
  - **See / Hear:** Lessons 1–3 launch straight away; Lesson 4 shows the unlock prompt (unless **Unlock all lessons** is on in Settings).
  - **Bug looks like:** Lesson 1 asks for payment, or Lesson 4 opens with unlock turned off.
- **Stage 5 & 6 lessons + variants (difficulty ladders):**
  - **Tap / Drive:** Pick Lesson 32 (Coventry ring road), Lesson 33 (Queslett roundabout), or Lesson 39 (Mini-roundabouts), and try a variant.
  - **See / Hear:** Learn card, voice brief, and scenario launch cleanly; curved mini-roundabouts steer round the painted circle.
  - **Bug looks like:** Car spawns off the road, voice brief is silent, or mini-roundabout path cuts straight across the centre.
- **Signalled crossings, bus/cycle lanes & speed zones:**
  - **Tap / Drive:** Drive Lesson 42 (Lights and crossings), Lesson 43 (Bus and cycle lanes), and Lesson 44 (Speed limit changes).
  - **See / Hear:** Crossing lights cycle red/amber/green, bus lanes show red markings, cycle lanes show green, and speed signs drop limits at the sign.
  - **Bug looks like:** Crossing lights stay dark, bus-lane fault triggers outside active hours, or speed fault triggers before the sign.
- **Pedestrian sideways clearance & school zones:**
  - **Tap / Drive:** Drive Lesson 28 (School zones) or Lesson 41 (People in the road).
  - **See / Hear:** 20 mph zone applies through the marked school extent; passing pedestrians closely triggers a clear fault and chime.
  - **Bug looks like:** Fault triggers from the opposite pavement, or school zone never ends.
- **Mock Driving Test (Lessons 30 & 31):**
  - **Tap / Drive:** Open Stage 8 and drive Lesson 30 (Suburbs & rural) or Lesson 31 (Coventry ring road).
  - **See / Hear:** Connected lap with zero-fault path possible, sat-nav/sign prompts, and full pass/fail marking (`<= 15` minor, `0` serious).
  - **Bug looks like:** Route hits a dead end, or a serious fault still shows **Practice pass**.

## Debrief Screen
- **Explainer cards, tips & fault notes:**
  - **Tap / Drive:** Finish any drive with at least one fault, then tap the fault row on the debrief screen.
  - **See / Hear:** Plain-English rule card with **Tip**, **Minor/Serious** notes, and replay of that moment.
  - **Bug looks like:** Raw key name (`GB.XNG.ZEBRA`) appears instead of English text, or replay shows an empty sky.

## Rules & Revision Screens
- **Topic-grouped Rules, rule card & Revise page:**
  - **Tap / Drive:** Tap **Rules**, pick **Roundabouts**, tap a rule, then tap **Revise**.
  - **See / Hear:** Rules grouped cleanly by topic; rule card shows why/mistake/tip; Revise page shows plain-English bullets with no broken tables.
  - **Bug looks like:** Empty topic list, raw Markdown `|---|` pipes, or **Back** button stuck off-screen.

## Theory Test Screen
- **Quick 10, Practise wrong ones & shuffled answers:**
  - **Tap / Drive:** Tap **Theory test -> Quick 10**, answer 10 questions (get at least 1 wrong), finish, then tap **Practise wrong ones**.
  - **See / Hear:** Answer choices appear in varied order, wrong-answer review shows the rule and one-line reason, and **Practise wrong ones** drills missed items.
  - **Bug looks like:** Correct answer is always option A, or **Practise wrong ones** shows zero questions when you missed one.

## Settings & Help Screens
- **How to play, What's new & Copy bug report:**
  - **Tap / Drive:** Open **Settings**, tap **How to play** (page through with **Next**/**Previous**), open **What's new**, and tap **Copy bug report**.
  - **See / Hear:** Plain-English help pages and changelog text load cleanly; **Copy bug report** confirms text was copied to clipboard.
  - **Bug looks like:** Blank page on **How to play**/**What's new**, or **Copy bug report** crashes on tap.

## New Features (Signs, Hazard Practice, Review Due, Result Sheet, Controls & Coach)
- **Signs & sign quizzes:**
  - **Tap / Drive:** Open **Signs**, pick a group, tap a sign, then start its **Sign quiz**.
  - **See / Hear:** Crisp sign image, Highway Code rule & what-to-do card, and 4-option picture/meaning questions.
  - **Bug looks like:** Missing sign PNG (white square) or quiz fails to score.
- **Hazard practice:**
  - **Tap / Drive:** Open **Hazard awareness**, start a clip, and tap once as a hazard starts to develop.
  - **See / Hear:** Replayable 3D drive, 5-to-1 point score inside the window, and spam warning only if tapping repeatedly.
  - **Bug looks like:** Tapping once gives 0 points inside the obvious window, or clip freezes.
- **Theory Review due:**
  - **Tap / Drive:** Miss a theory question, finish the set, then open **Review due**.
  - **See / Hear:** Missed question appears in the review queue and clears when answered right.
  - **Bug looks like:** **Review due** stays empty after missing questions.
- **Result sheet & Coach hints:**
  - **Tap / Drive:** Drive a lesson or mock test with **Coach** set to `Full` or `Light`, using **steering buttons** and **free look**, then view the **Result sheet**.
  - **See / Hear:** Coach strip + voice fires before junctions/crossings; steering buttons & swipe look respond smoothly; Result sheet groups faults by official test category.
  - **Bug looks like:** Coach repeats every second, free look locks camera, or Result sheet shows raw category keys.
