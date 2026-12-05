# Instructor (ADI) Review Sheet v2 (`R73.3`)

Printable review sheet for rules added or updated since Round 59. Please mark **Fair**, **Too Strict**, or **Too Lenient** next to each row.

---

## 1. Lanes, Speed & Crossings (Implemented in `core/Rules.Core/*.cs`)

| Rule ID (Highway Code) | Current Thresholds in Code | Proposed Question for ADI |
|---|---|---|
| **`GB.BUS.LANE_HOURS`** (Rule 141) | Minor after `1.5 s` inside active bus lane; Serious after `4.0 s` or `30 m`, or if a bus within `30 m` behind brakes `>= 1.5 m/s²`; excused within `20 m` of a left turn. | Is `1.5 s` enough grace for a learner drifting into a bus lane, or should Minor start at `1.0 s`? |
| **`GB.VRU.CYCLE_LANE_SOLID`** (Rule 140) | Minor after `0.3 s` over solid white line; Serious after `2.5 s` or with a cyclist within `15 m`. | Should crossing a solid cycle-lane line with no cyclist near be Minor (`0.3 s`) or immediately Serious? |
| **`GB.VRU.CYCLE_LANE_BROKEN`** (Rule 140) | Minor after `3.0 s` inside broken-line cycle lane; Serious if cyclist within `15 m`. | Is `3.0 s` fair for avoiding a broken cycle lane on narrow urban streets? |
| **`GB.XNG.LIGHT_CROSSINGS`** (Rules 196–198) | Stops behind line if stopping distance `v² / (2 × 4.5 m/s²)` fits on amber; creeping `< 2.0 m/s` on red/flashing amber with pedestrian `< 4 m` is Minor (`>= 3.0 m/s` + `< 1.5 m` = Dangerous); blocking crossing deck `4.0 m` for `2.0 s` = Minor, `4.0 s` = Serious. | Does `4.5 m/s²` comfortable amber braking feel realistic, and is `4.0 s` blocking the crossing deck fair for Serious? |
| **`GB.SPD.ZONE_CHANGE`** (Rule 124) | Triggers on `>= 10 mph` drop; `1.0 mph` tolerance, `0.5 s` debounce, `2.5 s` grace after sign before fault. | Is `2.5 s` after passing a lower speed sign fair, or should learners be at the new limit before the sign? |
| **`GB.PARK.ZIGZAG`** (Rules 191, 243) | Stopped (`< 0.3 m/s`) on crossing zig-zags: Minor after `2.0 s`, Serious after `3.0 s` (or with pedestrian `< 14 m`); excused if queued behind a stopped car within `9 m`. | Is `2.0 s` / `3.0 s` right for stopping on zig-zags when not queued behind traffic? |
| **`GB.POS.DUAL_KEEP_LEFT`** (Rule 137) | On `>= 40 mph` dual carriageways (`>= 8 m/s`), `6.0 s` in offside lane with `40 m` clear ahead = Minor; holding up a car within `40 m` behind for `6.0 s` = Serious; excused within `120 m` of a right turn. | Is `6.0 s` holding the right lane fair before marking Minor/Serious? |

---

## 2. Planned Rules & Thresholds (`docs/specs/next-rules-6.md`, `hazards.md`, `next-rules-7.md`)

| Rule ID (Highway Code) | Proposed Thresholds (`ASSUMPTION`) | Proposed Question for ADI |
|---|---|---|
| **`GB.PARK.DOUBLE_YELLOW`** (Rule 238) | Stopped on double yellow lines: Minor `< 5 s`, Serious `>= 5 s` (excused in traffic queue). | Should any deliberate pull-up on double yellow lines be Serious even under `5 s`? |
| **`GB.PARK.PAVEMENT`** (Rule 244) | Any wheel on kerb/footway when stopping: Minor (`< 0.3 m` briefly), Serious (`>= 0.3 m` or blocking footway). | Should mounting the pavement while parking always be Serious on a mock test? |
| **`GB.PARK.JUNCTION_10M`** (Rule 243) | Stopping `< 10 m` from a junction: Minor (`7–10 m`), Serious (`< 7 m`). | Is `7–10 m` Minor vs `< 7 m` Serious a fair split for learners? |
| **`GB.HAZ.PEDESTRIAN_STEP_OUT`** (Rules 146, 205) | Drop to `<= 15 mph` within `1.5 s` and keep `>= 1.5 m` clearance (`< 1.2 m` / `> 20 mph` = Serious). | Is `1.5 s` reaction + `15 mph` target realistic at 30 mph past parked cars? |
| **`GB.HAZ.CAR_DOOR_OPENS`** (Rules 239, 163) | Keep `>= 1.0 m` door-width clearance (`0.7–1.0 m` = Minor, `< 0.7 m` or `> 20 mph` = Serious). | Is `1.0 m` from an open door edge (`~1.9 m` from car body) achievable on narrow UK streets? |
| **`GB.HAZ.SIDE_ROAD_PULL_OUT`** (Rules 146, 172) | Decelerate `>= 2.0 m/s²` within `1.5 s` when `TTC <= 3.0 s` (`TTC < 1.5 s` = Serious). | Is `TTC < 1.5 s` without braking the right Serious threshold? |
| **`GB.HAZ.CYCLIST_PASS_PARKED`** (Rules 163, 213) | Hold back `>= 2.0 s` or leave `>= 1.5 m` (`< 1.5 m` alongside parked car = Serious). | Should overtaking a cyclist beside a parked car always be Serious? |
| **`GB.HAZ.BUS_PULL_OUT`** (Rule 223) | Yield to signalling bus when safe stopping distance (`<= 4.5 m/s²`) exists. | Is `4.5 m/s²` the right comfort limit for deciding whether a learner could safely yield? |
| **`GB.OVT.PARKED_GIVE_WAY`** (Rules 162–163) | Wait if oncoming `TTC < 3.5 s` (`2.8–3.5 s` = Minor, `< 2.8 s` = Serious). | Is `TTC < 3.5 s` enough margin when passing parked cars on a 30 mph street? |
| **`GB.WX.LIGHTS_REDUCED_VIS`** (Rules 113, 226) | Dipped headlights off in dusk/rain `5–10 s` = Minor; `> 10 s` in night/fog = Serious. | Should forgetting headlights at night be Serious after `10 s`? |
| **`GB.WX.WET_GAP`** (Rule 126) | Wet road (`>= 15 mph`): `< 4.0 s` = Minor, `< 2.5 s` = Serious. | Is `< 2.5 s` in rain the right point to escalate from Minor to Serious? |
| **`GB.WX.FOG_LIGHTS_MISUSE`** (Rule 236) | Fog lights on with visibility `>= 100 m`: `10–20 s` = Minor, `> 20 s` = Serious. | Is `10 s` grace fair after leaving a fog bank? |
