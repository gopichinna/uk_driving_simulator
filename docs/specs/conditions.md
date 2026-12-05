# Lesson Variant Conditions (`R66.3`)

How the game should apply `content/conditions.json` when launching a lesson variant by its `label`:

## 1. Lighting & Headlights (`timeOfDay`, `weather`)
- **`dusk` or `night`:** Switch on dipped headlights automatically (and test `GB.WX.LIGHTS_REDUCED_VIS` if the player turns them off). Lower ambient sky light and enable street-light halos.
- **`rain` or `fog`:** Enable dipped headlights and wipers (`rain`). Fog reduces visibility distance below `100 m` (enabling `GB.WX.FOG_LIGHTS_MISUSE` / `GB.WX.FOG_STOPPING`).

## 2. Road Grip & Braking (`weather`)
- **`dry`:** Standard grip (`1.0x`), 2-second following gap (`GB.GAP.TWO_SECOND`), `4.5 m/s²` amber stopping assumption.
- **`rain`:** Wet grip (`0.65x` max braking deceleration, ~`1.5–2.0x` stopping distance) and **4-second** recommended following gap (Highway Code Rule 126).
- **`fog`:** Reduced sight distance (`< 100 m`) and **4-second** following gap.

## 3. Traffic & Pedestrian Multipliers (`trafficDensity`, `pedestrianDensity`)
- Multiply the scenario's base AI vehicle and pedestrian spawn rates by `trafficDensity` and `pedestrianDensity` (`0.5` to `2.0`).

## 4. Fault Limit Override (`maxMinor`)
- When `maxMinor` is non-null, use `min(variant.passCriteria.maxMinor, condition.maxMinor)` so harder variants enforce tighter minor-fault limits.
