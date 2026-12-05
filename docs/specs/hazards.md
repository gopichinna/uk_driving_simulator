# Developing Hazards & Parked-Vehicle Overtaking Spec (`R66.1` & `R66.5`)

Original developing-hazard situations scripted from existing pack entities (`bus_stops.json`, `parking_restrictions.json`, `roadpack.json` side-road nodes, and crossing polygons).

---

## 1. `GB.HAZ.PEDESTRIAN_STEP_OUT` — Person steps out between parked cars
- **Highway Code:** Rule 146 ([General rules (103 to 158)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158#rule146)) and Rules 204–205 ([Road users requiring extra care (204 to 225)](https://www.gov.uk/guidance/the-highway-code/road-users-requiring-extra-care-204-to-225#rule205)).
- **Pack data needed:** `roadpack.json` link width, `parking_restrictions.json` (where parked cars are spawned beside the kerb).
- **Trigger (`ASSUMPTION`):** Ego enters within `25 m` (`TTC <= 2.5 s`) of a parked-car gap where a pedestrian steps `0.5–1.5 m` into the carriageway.
- **Right response (`ASSUMPTION`):** Ease off / brake to `<= 15 mph` (`6.7 m/s`) within `1.5 s` and maintain `>= 1.5 m` lateral clearance (or stop cleanly if they cross).
- **Severities (`ASSUMPTION`):**
  - **Pass:** Speed drops to `<= 15 mph` within `1.5 s` and minimum clearance stays `>= 1.5 m`.
  - **Minor (`Driving`):** Slows late (`1.5–2.2 s`) or passes at `15–20 mph` with `>= 1.2 m` clearance.
  - **Serious (`Serious`):** Passes `> 20 mph` or within `1.0–1.2 m` without braking.
  - **Dangerous (`Dangerous`):** Passes `< 1.0 m` at `> 15 mph` or collides.

## 2. `GB.HAZ.CAR_DOOR_OPENS` — Parked car door opens
- **Highway Code:** Rule 239 ([Waiting and parking (238 to 252)](https://www.gov.uk/guidance/the-highway-code/waiting-and-parking-238-to-252#rule239)) and Rule 163.
- **Pack data needed:** `roadpack.json` link width, `parking_restrictions.json`.
- **Trigger (`ASSUMPTION`):** Ego approaches within `20 m` of a parked vehicle whose offside door opens (`0.9 m` lateral swing).
- **Right response (`ASSUMPTION`):** Hold `>= 1.0 m` door-width clearance (`>= 1.9 m` from kerbside car body) and keep speed `<= 20 mph`.
- **Severities (`ASSUMPTION`):**
  - **Pass:** Lateral clearance `>= 1.0 m` from open door edge (`>= 1.9 m` from car body).
  - **Minor (`Driving`):** Clearance `0.7–1.0 m` at `<= 20 mph`.
  - **Serious (`Serious`):** Clearance `< 0.7 m` or `> 20 mph` inside door zone.
  - **Dangerous (`Dangerous`):** Hits open door (`< 0.1 m`).

## 3. `GB.HAZ.SIDE_ROAD_PULL_OUT` — Vehicle pulls out from a side road
- **Highway Code:** Rule 146 and Rule 172 ([Using the road (159 to 203)](https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203#rule172)).
- **Pack data needed:** `roadpack.json` junction nodes (`degree >= 3`) and `junctionCentres`.
- **Trigger (`ASSUMPTION`):** Side-road vehicle edges `1.5 m` past give-way line when ego is `20–35 m` away (`TTC <= 3.0 s`).
- **Right response (`ASSUMPTION`):** Decelerate (`>= 2.0 m/s²`) within `1.5 s` to maintain `TTC >= 2.0 s` or stop cleanly if it enters the lane.
- **Severities (`ASSUMPTION`):**
  - **Pass:** Decelerates within `1.5 s`, `TTC` never drops below `2.0 s`.
  - **Minor (`Driving`):** Reacts late (`1.5–2.2 s`) or `TTC` dips to `1.5–2.0 s`.
  - **Serious (`Serious`):** Holds full speed (`> 25 mph`) with `TTC < 1.5 s`.
  - **Dangerous (`Dangerous`):** Emergency collision course (`TTC < 0.8 s` without braking).

## 4. `GB.HAZ.CYCLIST_PASS_PARKED` — Cyclist moves out to pass a parked car
- **Highway Code:** Rule 163 ([Using the road (159 to 203)](https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203#rule163)) and Rule 213.
- **Pack data needed:** `cycle_lanes.json`, `parking_restrictions.json`, `roadpack.json` link width.
- **Trigger (`ASSUMPTION`):** Ahead cyclist signals/steers `1.2 m` right to clear a parked vehicle when ego is `<= 25 m` behind.
- **Right response (`ASSUMPTION`):** Hold back behind cyclist or pass with `>= 1.5 m` clearance (`<= 30 mph`).
- **Severities (`ASSUMPTION`):**
  - **Pass:** Holds back (`gap >= 2.0 s`) or leaves `>= 1.5 m` lateral room.
  - **Minor (`Driving`):** Closes within `1.2–1.5 s` behind cyclist before easing off.
  - **Serious (`Serious`):** Overtakes cyclist alongside the parked car with `< 1.5 m` room.
  - **Dangerous (`Dangerous`):** Passes `< 0.8 m` forcing cyclist to brake/swerve.

## 5. `GB.HAZ.BUS_PULL_OUT` — Bus pulls away from a bus stop
- **Highway Code:** Rule 223 ([Road users requiring extra care (204 to 225)](https://www.gov.uk/guidance/the-highway-code/road-users-requiring-extra-care-204-to-225#rule223)).
- **Force:** `should` (give priority to buses, coaches, and trams pulling away from stops when you can do so safely).
- **Pack data needed:** `bus_stops.json` (`linkId`, `x`, `z`, `headingDeg`).
- **Trigger (`ASSUMPTION`):** Stopped bus at `bus_stops.json` switches right indicator on `2.5–4.0 s` before moving out, when ego is `15–40 m` behind (`speed <= 30 mph`).
- **Right response (`ASSUMPTION`):** Ease off and yield (`<= 0.5 m/s` or `TTC >= 3.0 s`) if safe to stop without harsh braking (`<= 4.5 m/s²`).
- **Severities (`ASSUMPTION`):**
  - **Pass:** Slows smoothly and yields to the signalling bus (or continues cleanly if already alongside `< 10 m`).
  - **Minor (`Driving`):** Hesitates or brakes late (`> 3.5 m/s²`) before yielding.
  - **Serious (`Serious`):** Accelerates past or blocks a signalling bus that had safe stopping room (`d >= v² / 9.0`).
  - **Dangerous (`Dangerous`):** Cuts across a moving bus (`clearance < 0.8 m`).

---

## 6. `GB.OVT.PARKED_GIVE_WAY` — Overtaking parked vehicles (`R66.5`)
- **Highway Code:** Rule 162 and Rule 163 ([Using the road (159 to 203)](https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203#rule162)).
- **Force:** `should` / `MUST` (do not overtake unless you are sure it is safe; give way to oncoming traffic when parked vehicles are on your side).
- **Pack data needed:** `roadpack.json` link width and two-way flag (`!oneway`).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Wait behind the parked vehicle (`>= 2.0 m` back) until oncoming traffic passes (`TTC >= 3.5 s`), then pass with `>= 1.0 m` door clearance.
  - **Minor (`Driving`):** Pull out slightly early (`TTC 2.8–3.5 s`) or pass parked car at `0.7–1.0 m` clearance.
  - **Serious (`Serious`):** Pull out past parked cars into oncoming traffic (`TTC < 2.8 s`), forcing oncoming car to brake.
  - **Dangerous (`Dangerous`):** Head-on conflict (`TTC < 1.2 s`) or `< 0.5 m` lateral clearance.
