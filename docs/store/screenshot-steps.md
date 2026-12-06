# Store Screenshot Shot List (R92.4)

Exact steps and 3D camera coordinates (from `content/store/screenshots.json`) for all 8+ store screenshots.

**Device & Orientation:** Android 6.4" phone (`1080x2400` or `2400x1080` landscape for driving shots, portrait for menu/debrief) and iPhone 6.7" (`1290x2796`).  
**Must avoid on every shot:** Personal data, `OWNER:` markers, Unity development console, FPS/debug overlays, and placeholder text.

| # | Shot ID | Steps in App | Map & 3D Camera `(x, z, headingDeg, height)` | Must Be Visible |
|---|---|---|---|---|
| 1 | `free_lessons` | Launch app -> confirm `18+` -> close tutorial -> stay on **Lessons** menu (Stage 0). | `suburb_practice` (`-83.779, -315.296, 0°, 14 m`) | First 3 lessons marked Free + £14.99 full GB unlock. |
| 2 | `signs_library` | Main menu -> tap **Signs** -> open **Speed limits** or **Warning** group. | `wolverhampton` (`0.0, 0.0, 0°, 12 m`) | Crisp 307-sign grid, group title, plain-English card. |
| 3 | `sign_quiz` | **Signs** -> tap **Sign quiz** -> stop on a picture question. | `wolverhampton` (`0.0, 0.0, 0°, 12 m`) | Sign image, 4 clean options, progress counter. |
| 4 | `theory_picture` | Main menu -> **Theory** -> start **Set 01** -> step to a picture question. | `suburb_practice` (`-83.779, -315.296, 0°, 12 m`) | Sign/road picture, 57-min timer, 4 answer buttons. |
| 5 | `hazard_awareness` | Main menu -> **Hazard practice** -> play `hz_01` at `t=12 s` with pedestrian stepping out. | `wolverhampton` (`37.717, 122.406, 180°, 10 m`) | 3D street, parked van, pedestrian, tap prompt. |
| 6 | `result_sheet` | Finish Mock Test (`Lesson 19`) -> tap **Result sheet**. | `wolverhampton` (`-83.779, -315.296, 0°, 6 m`) | Pass/Fail header, DL25 categories, Driving/Serious/Dangerous counts. |
| 7 | `coach_strip` | Start **Lesson 32 (Coventry ring road)** -> drive approaching junction with coach hint active. | `coventry` (`856.0, 66.0, 90°, 12 m`) | Calm coach hint strip at top, left-hand road, clean HUD. |
| 8 | `car_on_map` | Start **Lesson 33 (Queslett roundabout)** -> enter roundabout in left lane. | `queslett_roundabout` (`155.408, 129.385, 45°, 18 m`) | Low-poly 3D player car, lane markings, roundabout signs. |
