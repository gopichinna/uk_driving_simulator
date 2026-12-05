# Next Rules Batch 2 (`R60.1`)

Specs for `GB.XNG.LIGHT_CROSSINGS`, `GB.BUS.LANE_HOURS`, `GB.VRU.CYCLE_LANE_SOLID`, and `GB.SPD.ZONE_CHANGE`, aligned with the pack files generated in Round 58 (`signalled_crossings.json`, `bus_lanes.json`, `cycle_lanes.json`, `speed_zones.json`).

---

## 1. `GB.XNG.LIGHT_CROSSINGS` — Signalled pedestrian & cycle crossings
- **Highway Code:** Rules 192, 196, 197, 198, 199 ([Using the road (159 to 203)](https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203)).
- **Force:** `MUST` (red stop line, Rules 196/197/199) / `MUST` (flashing amber give way at pelican, Rule 196) / `should` (do not block crossing in queuing traffic, Rule 192).
- **What pack data provides (`signalled_crossings.json`):** `crossingId`, `kind` (`pelican`, `puffin`, `toucan`), `linkId`, directional `stopLine` (`x`, `z`, `headingDeg`), `pedestrianSignals`, and `cycle` timings (`vehicleGreenS`, `amberS`, `redS`, `flashingAmberS`, `pedestrianGreenS`, `source`).
- **What must be assumed (`ASSUMPTION`):**
  - Default cycle (`24s` green, `3s` amber, `10s` red, `6s` flashing amber for pelicans, `6s` pedestrian green) where OSM has no timing tags (`source: "default"`).
  - Crossing deck width `3.0 m` (`±1.5 m` past `stopLine`) for "stopping on the crossing".
  - Comfortable-to-firm stopping deceleration at amber onset: **`4.5 m/s²`** (`d_stop = v² / (2 * 4.5)` from the ego's position at the onset of amber).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Stop behind `stopLine` (`<= 0.2 m/s`) on red; at amber onset, stop behind `stopLine` when distance `>= v² / 9.0` (4.5 m/s²), or proceed cleanly if closer than `v² / 9.0`; on pelican `flashingAmber`, give way to anyone on the crossing and proceed only when clear; never stop `> 4.0 s` on the crossing deck.
  - **Minor (`Driving`):** Creep `<= 0.5 m` over `stopLine` on red/amber without entering the crossing deck, OR pause `2.0–4.0 s` on the crossing deck when traffic clears.
  - **Serious (`Serious`):** Cross `stopLine` (`> 0.5 m`) on steady red or avoidable amber (`distance >= v² / 9.0` at `4.5 m/s²`), OR fail to yield during pelican `flashingAmber` when a pedestrian is on or waiting at the crossing, OR stop on the crossing deck for `> 4.0 s`.
  - **Dangerous (`Dangerous`):** Cross `stopLine` on red (`> 3.0 m/s`) while a pedestrian/cyclist is on the crossing, OR pass within `1.5 m` of someone on the crossing during `flashingAmber`.

---

## 2. `GB.BUS.LANE_HOURS` — Bus lane hours of operation
- **Highway Code:** Rule 141 ([General rules (103 to 158)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158)).
- **Force:** `MUST NOT` (during signed hours of operation).
- **What pack data provides (`bus_lanes.json`):** `linkId`, `side` (`left`, `right`, `both`), `hours` (OSM `bus:lanes:conditional` / `opening_hours`, or `null`), `kind` (`with_flow`, `contra_flow`), `widthM` (`3.2 m`).
- **What must be assumed (`ASSUMPTION`):**
  - When `hours` is `null` (OSM lacks time tags), treat the bus lane as active `24/7` (`always_active` default).
  - Exception window: entering the bus lane within `20 m` before a left turn (`indicator == left`) or brief `< 2.0 s` avoidance of a stationary obstruction.
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Stay out of the active bus lane, or enter only within `20 m` of a signalled left turn.
  - **Minor (`Driving`):** Briefly clip or drive inside an active bus lane for `1.5–4.0 s` without delaying a bus.
  - **Serious (`Serious`):** Drive inside an active bus lane for `>= 4.0 s` (or `> 30 m`), OR force a bus in that lane to brake (`> 1.5 m/s²`).
  - **Dangerous (`Dangerous`):** Drive into a `contra_flow` bus lane against oncoming bus traffic, OR cause emergency braking (`> 4.0 m/s²`).

---

## 3. `GB.VRU.CYCLE_LANE_SOLID` — Mandatory solid-line cycle lane
- **Highway Code:** Rule 140 ([General rules (103 to 158)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158)).
- **Force:** `MUST NOT` (drive or park in a mandatory cycle lane marked by a solid white line).
- **What pack data provides (`cycle_lanes.json`):** `linkId`, `side` (`left`, `right`, `both`), `kind` (`mandatory_solid`, `advisory_broken`, `cycle_track`), `widthM` (`1.5–2.0 m`).
- **What must be assumed (`ASSUMPTION`):**
  - Mandatory solid-line lanes are active unless signed hours state otherwise; crossing is only allowed at dashed gaps for turns (`<= 15 m` before junction).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Keep vehicle body right of the solid white cycle-lane line (`>= 0.1 m` clear).
  - **Minor (`Driving`):** Briefly clip the solid line (`<= 0.4 m` lateral intrusion for `< 2.5 s`) when no cyclist is within `25 m`.
  - **Serious (`Serious`):** Straddle or drive inside a `mandatory_solid` lane for `>= 2.5 s` (or `> 0.4 m` intrusion), OR park in it.
  - **Dangerous (`Dangerous`):** Enter or straddle a `mandatory_solid` lane within `15 m` of a cyclist, forcing them to brake or swerve.

---

## 4. `GB.SPD.ZONE_CHANGE` — Slow down before lower speed-limit signs
- **Highway Code:** Rule 124 ([General rules (103 to 158)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158)).
- **Force:** `MUST` (the limit applies immediately at the terminal sign).
- **What pack data provides (`speed_zones.json` + `speed_signs.json`):** `zoneId`, `linkIds`, `mph`, `signed`, `school20`, `temporary`, and exact `speed_signs.json` coordinates within `30 m` before every lap limit transition.
- **What must be assumed (`ASSUMPTION`):**
  - Applies when transitioning from a higher `mph` zone to a lower `mph` zone (`delta >= 10 mph`).
  - Grace buffer: `+1.0 mph` dial tolerance at the sign line (`0.0 m`).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Speed is `<= newLimit + 1.0 mph` when crossing the speed-limit sign.
  - **Minor (`Driving`):** Cross the sign `+2.0` to `+4.0 mph` above the new limit while actively decelerating (`<= 2.5 s` to reach limit).
  - **Serious (`Serious`):** Cross the sign `>= +5.0 mph` above the new limit, OR remain over the new limit `> 2.5 s` past the sign.
  - **Dangerous (`Dangerous`):** Cross a lower `20 mph` or `30 mph` zone sign at `>= +15.0 mph` above the new limit (or `>= +10.0 mph` in a `school20` zone).
