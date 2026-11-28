# Next 10 Rules Specification Pack (Batch 5 — Positioning, Progress, Junctions & Vulnerable Road Users)

**Checked against GOV.UK:** 2026-11-28 (`https://www.gov.uk/guidance/the-highway-code`, OGL v3.0).  
**Severity mapping:** Matches `content/countries/gb/test_marking.yaml` (`Driving` = minor fault, max 15; `Serious` = fail; `Dangerous` = fail). Numeric judgement-call thresholds not fixed by statute are marked **`PROPOSED`**.

## Scope
Batch 5 covers the next 10 high-value unimplemented rules across dual-carriageway lane discipline, route positioning, appropriate speed and progress, following-gap recovery, right-turn positioning, Rule H3 cyclist priority, traffic-light clearance/filter arrows, and roundabout cyclist priority (verified against `core/Rules.Core/*.cs` and Batch 4 on 2026-11-28).

---

## 1. `GB.POS.DUAL_KEEP_LEFT` — Keep left on a dual carriageway
- **Highway Code:** Rule 137 (`https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158`, checked 2026-11-28)
- **Rule:** On a two-lane dual carriageway you should stay in the left-hand lane; use the right-hand lane only for overtaking or turning right, then return to the left lane when safe.
- **Game detection & thresholds:** On `dual_carriageway` `links[]` (`lanesForward >= 2`): flag if `PlayerState.laneIndex > 0`, no slower vehicle ahead within `80.0 m` (`PROPOSED`), and no right turn within `200.0 m` (`PROPOSED`) for `> 6.0 s` (`PROPOSED`).
- **Base severity:** `Driving`
- **Escalates to:** `Serious` if sustained `> 15.0 s` (`PROPOSED`) while faster following traffic catches within `2.0 s` (`PROPOSED`).
- **Pass cases:** (1) Drive in lane 0 (left) at 60 mph on a clear two-lane dual carriageway. (2) Move to lane 1 to overtake a lorry, then return to lane 0 once `> 20.0 m` clear.
- **Fail cases:** (1) Cruise in lane 1 for `10.0 s` with an empty left lane. (2) Stay in lane 1 for `18.0 s` blocking faster traffic behind.

## 2. `GB.POS.LANE_FOR_ROUTE` — Choose your lane early and follow lane arrows
- **Highway Code:** Rules 133–134 (`https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158`, checked 2026-11-28)
- **Rule:** Get into the correct lane in good time as signs and road markings direct; do not change lanes at the last moment or force your way across.
- **Game detection & thresholds:** On multi-lane approaches with `turn:lanes` or route arrows within `30.0 m` (`PROPOSED`) of a junction stop/give-way line: flag if player is in a lane that does not serve the route's next turn, or crosses a solid lane line `< 15.0 m` (`PROPOSED`) before the stop line.
- **Base severity:** `Driving`
- **Escalates to:** `Serious` if late lane change forces an adjacent `TrafficAgent` to brake (`decel > 2.5 m/s²`, `PROPOSED`).
- **Pass cases:** (1) Move into the right-turn lane `50.0 m` before the junction arrows. (2) Follow the straight-ahead lane markings through a multi-lane signalised junction.
- **Fail cases:** (1) Stay in the left-only lane past the arrow markings and turn straight ahead. (2) Swerve across lanes `8.0 m` before the stop line in front of another car.

## 3. `GB.SPD.APPROPRIATE` — Adjust speed for bends, road width, and hazards
- **Highway Code:** Rule 125 (`https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158`, checked 2026-11-28)
- **Rule:** The speed limit is the absolute maximum and does not mean it is safe to drive at that speed in all conditions; slow down for sharp bends, narrow roads, pedestrians, cyclists, and poor visibility.
- **Game detection & thresholds:** Compute curvature/hazard target speed `safeSpeedMph` (`PROPOSED`: bend radius `< 60.0 m` -> `30 mph`, `< 30.0 m` -> `20 mph`, narrow single-track `< 4.5 m` -> `25 mph`): flag if `PlayerState.speedMph > safeSpeedMph + 8.0` (`PROPOSED`) for `> 1.5 s` (`PROPOSED`).
- **Base severity:** `Driving`
- **Escalates to:** `Serious` if `speedMph > safeSpeedMph + 15.0` (`PROPOSED`) or vehicle leaves its lane on a bend.
- **Pass cases:** (1) Ease from 50 mph down to 28 mph before a sharp blind rural bend. (2) Slow to 20 mph past parked cars with pedestrians near the kerb.
- **Fail cases:** (1) Enter a tight rural bend (`R = 25 m`) at 48 mph. (2) Pass a narrow pinch point with oncoming traffic at 40 mph.

## 4. `GB.SPD.PROGRESS` — Make safe progress without undue hesitation
- **Highway Code / Assessment:** Rule 169 & DVSA DL25 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`, checked 2026-11-28)
- **Rule:** Do not hold up a long queue of traffic unnecessarily; on clear open roads make reasonable progress and take safe, clear gaps at junctions.
- **Game detection & thresholds:** On clear unobstructed `links[]` (`aheadClearM > 80.0`, `speedLimitMph >= 30`): flag if `PlayerState.speedMph < 0.65 * speedLimitMph` (`PROPOSED`) for `> 8.0 s` (`PROPOSED`), OR at a give-way/roundabout when `>= 2` consecutive safe gaps (`gapS >= 6.0`, `PROPOSED`) are refused.
- **Base severity:** `Driving`
- **Escalates to:** `Serious` if repeated hesitation blocks following traffic for `> 15.0 s` (`PROPOSED`) or causes a stall/stop in a live lane without hazard.
- **Pass cases:** (1) Build speed smoothly to 36–40 mph on a clear 40 mph road. (2) Pull out promptly into a `6.5 s` clear roundabout gap.
- **Fail cases:** (1) Crawl at 16 mph on an empty 40 mph dual carriageway for `10.0 s`. (2) Sit stationary at an empty roundabout for `10.0 s` despite `7.0 s` clear gaps.

## 5. `GB.GAP.CUT_IN` — Drop back after another vehicle cuts in ahead
- **Highway Code:** Rule 168 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`, checked 2026-11-28)
- **Rule:** If a vehicle overtakes and pulls into the gap in front of you, drop back to restore a safe two-second following distance.
- **Game detection & thresholds:** When a `TrafficAgent` changes into the player's lane within `< 2.0 s` headway (`cutInEvent`): start a `3.0 s` (`PROPOSED`) recovery window; flag if player fails to ease off (`headwayS < 1.8` after `3.0 s` and `PlayerState.accelMps2 >= -0.3`, `PROPOSED`).
- **Base severity:** `Driving`
- **Escalates to:** `Serious` if player maintains `< 1.0 s` headway for `> 4.0 s` (`PROPOSED`) or accelerates into the cut-in vehicle.
- **Pass cases:** (1) Lift off the accelerator when a car merges into your lane ahead and rebuild a `2.2 s` gap within `3.0 s`. (2) Brake gently when a lorry pulls in on a motorway.
- **Fail cases:** (1) Hold cruise speed at `1.1 s` behind a car that just cut in for `5.0 s`. (2) Accelerate to close the gap to `0.7 s` after being overtaken.

## 6. `GB.JCT.TURN_FAR_POSITION` — Position just left of the centre line to turn right
- **Highway Code:** Rules 179–180 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`, checked 2026-11-28)
- **Rule:** When turning right, position your vehicle just to the left of the centre line (or in the marked right-turn pocket) without crossing into oncoming traffic, so following traffic can see and pass on the left if there is room.
- **Game detection & thresholds:** On approach (`< 25.0 m` before junction) with `turnIntent == "offside"`: flag if player stays hugging the nearside kerb (`distFromCentreLineM > 2.2`, `PROPOSED`) when road width permits positioning, OR crosses the centre line (`distFromCentreLineM < -0.2`, `PROPOSED`) while waiting.
- **Base severity:** `Driving`
- **Escalates to:** `Serious` if player's nose crosses into the oncoming lane (`< -0.5 m`, `PROPOSED`) facing approaching `TrafficAgent` (`ttc < 4.0 s`).
- **Pass cases:** (1) Move smoothly just left of the centre line `20.0 m` before turning right, wheels straight while waiting. (2) Use the painted right-turn pocket at a staggered junction.
- **Fail cases:** (1) Wait tight against the left kerb to turn right, blocking traffic behind. (2) Angle over the centre line into the oncoming lane while waiting for a gap.

## 7. `GB.JCT.H3_CYCLISTS` — Do not cut across cyclists going straight ahead
- **Highway Code:** Rule H3 (`https://www.gov.uk/guidance/the-highway-code/introduction`, checked 2026-11-28)
- **Rule:** You should not cut across cyclists, horse riders, or horse-drawn vehicles going ahead when you are turning into or out of a junction or changing direction or lane.
- **Game detection & thresholds:** During a left/right turn or lane change across a cycle lane or kerbside path: flag if a `CyclistAgent` going straight ahead has `ttc < 3.5 s` (`PROPOSED`) or lateral/longitudinal clearance `< 2.0 m` (`PROPOSED`).
- **Base severity:** `Serious`
- **Escalates to:** `Dangerous` if the cyclist must brake hard (`decel > 3.0 m/s²`, `PROPOSED`) or swerve (`latJerk`) to avoid a collision.
- **Pass cases:** (1) Wait before turning left into a side road until a cyclist travelling straight up the nearside passes clear. (2) Hold back before merging left across a cycle lane.
- **Fail cases:** (1) Overtake a cyclist and immediately turn left across their path. (2) Turn right into a side road across an oncoming cyclist going straight ahead.

## 8. `GB.TL.CLEAR_JUNCTION` — On green, only go if your exit is clear
- **Highway Code:** Rule 176 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`, checked 2026-11-28)
- **Rule:** You MUST NOT move forward over the white line when the red light is showing, and even on green you should only go if the road beyond the junction is clear enough that you will not block cross-traffic.
- **Game detection & thresholds:** At a signalised junction on `green`: flag if player enters the junction box (`pastStopLineM > 0`) while exit queue tail is `< 4.5 m` (`PROPOSED`) beyond the far stop line and player stops inside the junction for `> 3.0 s` (`PROPOSED`).
- **Base severity:** `Driving`
- **Escalates to:** `Serious` if the lights change and the player blocks cross-phase `TrafficAgent` (`ttc < 4.0 s`, `PROPOSED`).
- **Pass cases:** (1) Wait behind the white stop line on a green light because cars are queued right up to the far side of the junction. (2) Proceed across once a full car length (`>= 5.0 m`) opens beyond the exit.
- **Fail cases:** (1) Drive into a green-lit junction behind stopped traffic and get stranded in the middle when the lights turn red. (2) Block a cross-street bus after entering a full junction.

## 9. `GB.TL.FILTER_ARROW` — Green filter arrow applies only in its direction
- **Highway Code:** Rule 177 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`, checked 2026-11-28)
- **Rule:** A green arrow may be shown with a red light; you may proceed **only** in the direction shown by the arrow, giving way to any pedestrians crossing.
- **Game detection & thresholds:** At signalised junctions with `mainAspect == "red"` and `filterArrowDir != null`: allow movement only if `playerTurnDir == filterArrowDir`; flag if player crosses `stopLineM` intending any other direction (`playerTurnDir != filterArrowDir`).
- **Base severity:** `Serious`
- **Escalates to:** `Dangerous` if entering conflicting cross-traffic or crossing pedestrians (`ttc < 2.5 s`, `PROPOSED`).
- **Pass cases:** (1) Turn right on a green right-filter arrow while the main ahead signal is red. (2) Wait behind the stop line for straight-ahead while only the left-filter arrow is lit.
- **Fail cases:** (1) Drive straight ahead on a red main light because a left-filter arrow lit up. (2) Turn right on a green left-filter arrow.

## 10. `GB.RBT.CYCLISTS` — Give priority to cyclists on a roundabout
- **Highway Code:** Rules 186–187 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`, checked 2026-11-28)
- **Rule:** Watch out for cyclists on roundabouts and give them plenty of room; they may stay in the left-hand lane even when signalling or continuing right around the roundabout.
- **Game detection & thresholds:** Inside or entering `roundabouts[]` with a `CyclistAgent` on the ring or nearside lane: flag if player pulls in front of or overtakes/cuts across a cyclist (`ttc < 3.0 s` or lateral clearance `< 1.5 m`, `PROPOSED`).
- **Base severity:** `Serious`
- **Escalates to:** `Dangerous` if player forces a cyclist in the left lane to brake or swerve while exiting (`decel > 3.0 m/s²` or clearance `< 1.0 m`, `PROPOSED`).
- **Pass cases:** (1) Hold back behind a cyclist riding in the left lane of a roundabout even when they signal right past an exit. (2) Give way at the entry line to a cyclist circulating from the right.
- **Fail cases:** (1) Overtake a cyclist on a roundabout and cut across them to take the next exit. (2) Pull onto the roundabout closely in front of a circulating cyclist.
