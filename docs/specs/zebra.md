# Zebra Crossings & Zig-Zag Spec (`GB.XNG.ZEBRA` / `GB.XNG.ZIGZAG_OVERTAKE`)

## Highway Code Sources
- **Rule 195 (Zebra crossings):** Give way to anyone waiting to cross; you **MUST** give way once someone has moved onto the crossing. ([GOV.UK Rule 195](https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203#rule195))
- **Rule H2 (Pedestrians):** Give way to pedestrians waiting to cross or crossing. ([GOV.UK Rule H2](https://www.gov.uk/guidance/the-highway-code/introduction#ruleh2))
- **Rule 191 (Zig-zag areas):** You **MUST NOT** park on a crossing or in the area covered by the zig-zag lines, and **MUST NOT** overtake the moving vehicle nearest the crossing or the vehicle nearest the crossing that has stopped to give way. ([GOV.UK Rule 191](https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203#rule191))

## Implemented Rule Thresholds (`core/Rules.Core/TownRules.cs`, `PedestrianCrossingRule`)
- **Entering while pedestrian is on crossing (`PedState.Crossing`):**
  - Severity: **Serious** (`GB.XNG.ZEBRA`).
  - Trigger: `CarBody.Front` or `CarBody.Centre` enters the crossing polygon while any pedestrian assigned to the crossing is in `PedState.Crossing`.
- **Entering while pedestrian is waiting (`PedState.Waiting`):**
  - Severity: **Driving** (minor) (`GB.XNG.ZEBRA`).
  - Trigger: ego enters the crossing polygon at `SpeedMph > 5` while a pedestrian is waiting.
- **Close pass on crossing:**
  - Severity: **Dangerous** (`GB.XNG.ZEBRA`).
  - Trigger: ego is inside the crossing polygon with a crossing pedestrian at `CarBody.Clearance < 1.0` m and `SpeedMph > 10`.
- **Good practice praise:**
  - Trigger: ego is outside the crossing polygon, within `10` m of its centre, stopped (`SpeedMps < 0.5`), while a pedestrian is waiting or crossing.

## Data Pack Format (`zebra_crossings.json`)
Generated per city pack from `roadpack.json` entries where `type` is `"zebra"` or `"parallel"`:
- `crossingId`: crossing ID from `roadpack.json`.
- `kind`: `"zebra"` or `"parallel"`.
- `linkId`: parent link ID.
- `stopLine`: array of `{ direction, x, z, headingDeg }` (2.0 m before the crossing along each active travel direction).
- `beacons`: two Belisha beacon coordinates `[{ x, z }, { x, z }]` placed at kerbside lateral offset (`widthM * 0.5 + 0.6` m).
- `zigZagBeforeM` / `zigZagAfterM`: zig-zag controlled-area extent in metres before and after the crossing (UK standard 17.0 m, clamped to half the link length if shorter).
