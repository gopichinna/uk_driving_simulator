# DL25 Practical Driving Test Marking Categories (R82.4)

Compares `content/countries/gb/test_marking.yaml` against the official DVSA DL25 assessment areas on [GOV.UK: Understanding your driving test result — car driving test](https://www.gov.uk/guidance/understanding-your-driving-test-result/car-driving-test) (checked 2026-12-06).

## 1. Official DL25 Categories vs L to Local Rules

| Official DL25 Area (GOV.UK) | `test_marking.yaml` Category Key(s) | App Rules Mapped | Status |
|---|---|---|---|
| **Awareness and planning** | `awareness_planning` | `GB.SCH.SLOW` | Assessed |
| **Clearance to obstructions** | `clearance` | `GB.VRU.PASS_CYCLIST`, `GB.VRU.PASS_PEDESTRIAN` | Assessed |
| **Controlled stop (emergency stop)** | `control_footbrake` | `GB.TEST.EMERGENCY_STOP` | Assessed |
| **Following at a safe distance** | `following_distance` | `GB.GAP.TWO_SECOND`, `GB.WX.WET_GAP` | Assessed |
| **Junctions (including roundabouts)** | `junctions_observation`, `junctions_turning_left` | `GB.JCT.GIVE_WAY`, `GB.JCT.TURN_NEAR`, `GB.JCT.TURN_FAR_GAP`, `GB.RBT.GIVE_WAY_RIGHT` | Assessed |
| **Move off** | `move_off_safely` | `GB.OBS.MOVE_OFF_CHECKS` | Assessed |
| **Pedestrian crossing** | `pedestrian_crossings` | `GB.JCT.H2_PEDESTRIANS`, `GB.XNG.ZEBRA`, `GB.XNG.ZIGZAG_OVERTAKE`, `GB.XNG.LIGHT_CROSSINGS`, `GB.PARK.ZIGZAG` | Assessed |
| **Positioning** | `positioning_normal_driving`, `positioning_lane_discipline` | `GB.POS.KEEP_LEFT`, `GB.POS.DUAL_KEEP_LEFT`, `GB.RBT.APPROACH_LANE`, `GB.RBT.STAY_IN_LANE`, `GB.RBT.MINI`, `GB.VRU.CYCLE_LANE_BROKEN` | Assessed |
| **Response to signs and signals** | `response_to_signs`, `response_to_road_markings`, `response_to_traffic_lights` | `GB.SPD.ZONE_CHANGE`, `GB.JCT.STOP_SIGN`, `GB.JCT.BOX`, `GB.TL.RED`, `GB.TL.AMBER`, `GB.TL.RED_AMBER`, `GB.TL.ASL`, `GB.RBT.WRONG_WAY`, `GB.VRU.CYCLE_LANE_SOLID`, `GB.BUS.LANE_HOURS` | Assessed |
| **Signals** | `signals_timed`, `signals_necessary` | `GB.SIG.TIMELY`, `GB.SIG.MISLEADING`, `GB.RBT.SIGNAL_APPROACH`, `GB.RBT.SIGNAL_EXIT` | Assessed |
| **Use of mirrors** | `mirrors_change_direction` | `GB.OBS.LANE_CHANGE` | Assessed |
| **Use of speed** | `use_of_speed` | `GB.SPD.OVER_LIMIT` | Assessed |
| **Vehicle checks ('show me, tell me' questions)** | `vehicle_safety_questions` | `GB.TEST.SHOW_ME_TELL_ME` | Assessed (Tell Me in pre-test; Show Me planned v1.1) |

## 2. Official DL25 Categories Not Assessed in the Game

The following official DL25 areas have **no rule** in `test_marking.yaml` yet and are **not assessed in the game** in v1:

- **Ancillary controls** — not assessed in the game (demisters, wipers, heater controls; covered in `show_me_tell_me.json` cards).
- **Control (Accelerator, Clutch, Gears, Parking brake, Steering)** — not assessed in the game (mobile touch/tilt steering and automatic transmission; `control_footbrake` is used only for emergency stop).
- **Eyesight check** — not assessed in the game (20 m physical number plate check; covered in pre-test briefing & theory).
- **Forward park (drive forward into a parking bay)** — not assessed in the game (planned v1.1, see `docs/specs/manoeuvres-v1-1.md`).
- **Fuel-efficient driving (eco-driving)** — not assessed in the game (no gear/rev simulation in v1).
- **Judgement (overtaking, meeting, crossing)** — not assessed in the game as a standalone DL25 category (partly reflected in `GB.JCT.TURN_FAR_GAP`).
- **Position and normal stops** — not assessed in the game (pulling up at kerb under examiner instruction).
- **Precautions** — not assessed in the game (cockpit drill: doors, seat, mirrors, seatbelt before starting engine).
- **Progress** — not assessed in the game (`GB.SPD.PROGRESS` is not yet in `test_marking.yaml`).
- **Reverse park (parallel park or reverse into a parking bay)** — not assessed in the game (planned v1.1, see `docs/specs/manoeuvres-v1-1.md`).
- **Reverse / right (pull up on the right)** — not assessed in the game (planned v1.1, see `docs/specs/manoeuvres-v1-1.md`).
