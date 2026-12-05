# Next Rules Batch 7: Weather & Light Rules (`R72.1`)

Specifications for three weather and lighting rules ready for `core/Rules.Core`.

---

## 1. `GB.WX.LIGHTS_REDUCED_VIS` — Dipped headlights in reduced visibility
- **Highway Code:**
  - Rule 113 ([General rules (103 to 158)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158#rule113)): You **MUST** ensure all sidelights and rear registration plate lights are lit between sunset and sunrise, and use headlights at night except on lit roads.
  - Rule 226 ([Driving in adverse weather conditions (226 to 237)](https://www.gov.uk/guidance/the-highway-code/driving-in-adverse-weather-conditions-226-to-237#rule226)): You **MUST** use headlights when visibility is seriously reduced, generally when you cannot see for more than `100 m`. Also use dipped headlights in daytime rain/spray or dusk so others can see you (`should`).
- **Force:** `MUST` (night / visibility `< 100 m`) / `should` (dusk / daytime rain).
- **Game State Required:** `env.timeOfDay` (`"day" | "dusk" | "night"`), `env.weather` (`"dry" | "rain" | "fog"`), `env.visibilityM`, `player.headlights` (`"off" | "dipped" | "main"`).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** `player.headlights == "dipped"` (or `"main"` on unlit road with no oncoming/lead car) within `5.0 s` of entering `dusk`, `night`, `rain`, or `fog`.
  - **Minor (`Driving`):** Headlights `"off"` for `5.0–10.0 s` in `dusk` or `rain` (`visibilityM >= 100 m`).
  - **Serious (`Serious`):** Headlights `"off"` for `> 10.0 s` in `night` or `fog` (`visibilityM < 100 m`), or `> 20.0 s` in `dusk`/`rain`.

---

## 2. `GB.WX.WET_GAP` — At least a 4-second following gap in wet weather
- **Highway Code:** Rule 126 ([General rules (103 to 158)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158#rule126)): Leave at least a two-second gap in dry conditions; in **wet weather**, **double** that gap to at least **4 seconds**.
- **Force:** `should` (stopping-distance safety rule).
- **Alignment with `GB.GAP.TWO_SECOND`:**
  - `GB.GAP.TWO_SECOND` runs when `env.weather == "dry"` (2.0 s minimum).
  - When `env.weather == "rain"` (wet road), `GB.WX.WET_GAP` replaces the 2.0 s threshold with **4.0 s** (`speed >= 15 mph`, lead vehicle ahead in same lane), so the player never receives duplicate faults from both rules for the same tailgating moment.
- **Game State Required:** `env.weather`, `player.speedMps`, `leadVehicle.timeGapS`.
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** `timeGapS >= 4.0 s` when following at `>= 15 mph` (`6.7 m/s`) in `rain`.
  - **Minor (`Driving`):** `2.5 s <= timeGapS < 4.0 s` sustained for `> 3.0 s`.
  - **Serious (`Serious`):** `timeGapS < 2.5 s` sustained for `> 2.5 s` in wet weather (or `< 1.5 s` at `>= 40 mph`).

---

## 3. `GB.WX.FOG_LIGHTS_MISUSE` — Fog lights on when visibility is not reduced
- **Highway Code:** Rule 236 ([Driving in adverse weather conditions (226 to 237)](https://www.gov.uk/guidance/the-highway-code/driving-in-adverse-weather-conditions-226-to-237#rule236)): You **MUST NOT** use front or rear fog lights unless visibility is seriously reduced (generally `< 100 m`), as they can dazzle other road users and mask brake lights.
- **Force:** `MUST NOT`.
- **Relation to `GB.WX.FOG_LIGHTS`:** Same Highway Code Rule 236; `GB.WX.FOG_LIGHTS_MISUSE` provides the explicit fixture-tested rule ID and player-facing debrief card for leaving fog lights on when `visibilityM >= 100 m`.
- **Game State Required:** `env.visibilityM`, `player.fogLights` (`bool`).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** `player.fogLights == false` whenever `visibilityM >= 100 m` (or switched off within `10.0 s` after fog clears).
  - **Minor (`Driving`):** `player.fogLights == true` with `visibilityM >= 100 m` for `10.0–20.0 s`.
  - **Serious (`Serious`):** `player.fogLights == true` with `visibilityM >= 100 m` for `> 20.0 s`.
