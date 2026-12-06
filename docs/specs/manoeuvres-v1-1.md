# Manoeuvres Specification for v1.1 (R79.8)

**Status:** Specification only (no build in v1; see `docs/specs/product-focus-plan.md` M5).

## 1. Real Practical Test Exercises
1. **Parallel park at the kerb** (reverse behind a parked car within 2 car lengths).
2. **Bay park** (drive in forward and reverse out, or reverse into a marked bay and drive out).
3. **Pull up on the right-hand side of the road**, reverse for about 2 car lengths, and rejoin traffic.

## 2. What v1.1 Needs

| Piece | What Must Be Built | Effort | Recommended Order |
|---|---|---|---|
| **1. Vehicle model** | Reverse gear (`R`) toggle, handbrake state, low-speed steering geometry (rear-axle pivot / Ackermann at 1–5 mph), reverse light & reversing camera/mirror view. | High (3–4 weeks) | 1st |
| **2. Camera & free-look** | Rear-window look / swipe-behind preset + reversing mirror angles so player can check blind spots all round before and during reversing. | Medium (1–2 weeks) | 2nd |
| **3. Environment & bay data** | Do **not** rely on sparse OSM `amenity=parking` / `parking_space` tags alone; build a dedicated **Practice Yard** scene + curated bay/kerb slots in `suburb_practice` (`parked_vehicles.json` already gives kerbside cars for parallel park). | Medium (1–2 weeks) | 3rd |
| **4. Marking rules (`core/Rules.Core/`)** | New rules for: control (smooth low speed, no stall/surge), accuracy (inside bay lines / within ~0.3 m of kerb, not touching kerb or cones), and observation (no moving when pedestrians/cars pass within safety bubble). | Medium (2 weeks) | 4th |
| **5. Fixtures & lessons** | 4 replayable fixtures per rule (2 pass, 1 minor, 1 serious), explainer cards, voice lines, and 3 Stage 4/5 lessons. | Small (1 week) | 5th |

## 3. Marking Criteria Summary
- **Driving fault (minor):** One tidy shunt/correction to straighten up, slightly wide from kerb (~0.4–0.5 m) without mounting it.
- **Serious fault:** Mounting the kerb, ending outside bay markings, finishing > 0.6 m from kerb, or failing to stop for approaching traffic/pedestrians.
- **Dangerous fault:** Reversing into a parked car, kerb-side pedestrian, or passing vehicle.
