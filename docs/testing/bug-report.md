# Tester Bug-Report Kit — L to Local ("Keep Left")

When you hit an unexpected fault, missing sign, or broken control on the phone, send a short report with the **6 facts** below.

## The 6 Facts to Send
1. **Map:** Which course/city pack you were driving (e.g. `wolverhampton`, `coventry`, `queslett_roundabout`, `ring_road_practice`, `suburb_practice`, `rural_practice`, `motorway`).
2. **Lesson or Free Drive:** Lesson number & scenario name (e.g. `Lesson 33 / s4_33_queslett_exit1_left`) or `Free Drive`.
3. **What you were doing:** One sentence describing your manoeuvre (e.g. "approaching the 4-exit roundabout in the left lane, signalling left").
4. **Speed:** Your speed on the HUD in mph when the issue happened.
5. **The fault text:** Exact fault or coach message shown on screen (or `"none"` if a real mistake was missed).
6. **A screen recording:** Short 10–30 second MP4 showing the approach, the event, and the debrief banner.

---

## How to Record the Screen on OnePlus 12 (OxygenOS)
1. Swipe down twice from the top of the screen to open **Quick Settings**.
2. Tap **Screen Recorder** (if hidden, tap the pencil/edit icon and drag **Screen Recorder** into your active tiles).
3. In the floating recorder bar, tap **Settings** (gear icon) and set **Resolution** to `720p` or `1080p` and enable **Record System Sound** so coach voice lines are captured.
4. Tap the red **Record** button, drive the scenario, and tap **Stop** when the debrief card appears.
5. OxygenOS saves the clip to **Photos -> Albums -> Screen Recordings** (folder `/Movies/Screenrecordings/`).

---

## Where to Put the File
- **Repo / PR issue:** Log a concise summary line in `docs/BUGS.md` (format: `B<n> | <pack> | <lesson/free drive> | <what happened>`) and attach the MP4 to the GitHub issue / PR comment or share the Google Drive link in the bug row.
- **In-app button (when enabled):** Tap **Send Bug Report** on the debrief screen to copy the structured report text directly.
