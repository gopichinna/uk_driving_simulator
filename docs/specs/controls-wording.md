# Controls Wording Audit (`R74.1`)

Audit of `content/` and `docs/` for old control descriptions (`"steering wheel"`, `"turn the wheel"`, `"look left"`, `"look right"`, `"shoulder check button"`, `"drag the wheel"`) and updates to match the current `<` / `>` steer buttons and swipe free look.

---

## 1. Updated Strings & Docs

| File | Key / Section | Old Wording | New Wording |
|---|---|---|---|
| `content/countries/gb/strings/en/help.json` | `wheel_pedals` (`title`, `body`, `a11yDescription`) | `"Wheel and pedals"` / `"Hold the steering wheel on the left and drag gently to turn."` | `"Steering and pedals"` / `"Hold the left or right steer button to turn."` |
| `content/countries/gb/strings/en/help.json` | `mirrors_look` (`body`, `a11yDescription`) | `"Tap the look left or look right buttons..."` | `"Swipe on the screen at junctions and roundabouts to look around clearly..."` |
| `content/countries/gb/strings/en/ui.json` | `touchcontrols.how_far_degrees_you_turn_the_whe` | `"How far (degrees) you turn the wheel for full lock..."` | `"How fast steering turns when you hold the steer buttons."` |
| `content/countries/gb/strings/en/explainers.json` | `GB.SIG.MISLEADING.tip` | `"...as soon as your steering wheel straightens."` | `"...as soon as you straighten up."` |
| `docs/beta/tester-guide.md` | Question 2 | `"(steering, gas, brake, look left/right)"` | `"(steer buttons, gas, brake, swipe to look)"` |

---

## 2. Reviewed & Kept (Real-World Driving Meaning)

- **Roundabout & Give Way rules (`rules.json`, `explainers.json`, `voice.json`, `11-roundabout-give-way.json`, `roundabouts.md`):** `"Look right"` refers to looking right for oncoming roundabout traffic (not a UI button) and is kept.
- **Quiz distractors (`GB.SIG.TIMELY.json`, `GB.RBT.STAY_IN_LANE.json`, `GB.SIG.MISLEADING.json`, `weather_and_night_driving.json`):** Mentioning a real car's steering wheel in wrong-answer options is kept.
- **Legacy `ui.json` keys:** `touchcontrols.look_left` / `touchcontrols.look_right` remain in `ui.json` for backward compatibility until Unity removes the old labels.
