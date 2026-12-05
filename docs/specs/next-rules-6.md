# Next Rules Batch 6 (`R64.3`): Parking and Stopping

Specs for `GB.PARK.DOUBLE_YELLOW`, `GB.PARK.ZIGZAG`, `GB.PARK.PAVEMENT`, and `GB.PARK.JUNCTION_10M`.

---

## 1. `GB.PARK.DOUBLE_YELLOW` — No waiting or parking on double yellow lines
- **Highway Code:** Rule 238 ([Waiting and parking (238 to 252)](https://www.gov.uk/guidance/the-highway-code/waiting-and-parking-238-to-252#rule238)).
- **Force:** `MUST NOT` (no waiting at any time unless seasonal signs indicate otherwise).
- **What pack data provides (`parking_restrictions.json`):** `linkId`, `side` (`left`, `right`, `both`), `kind` (`double_yellow`, `no_stopping`, `no_parking`, `conditional`), `source` (`osm_tag` or `inferred`).
- **What must be assumed (`ASSUMPTION`):**
  - Stopping is defined as speed `<= 0.3 m/s` for `>= 2.0 s` within `1.0 m` of the kerbside edge without traffic-signal/queue obstruction ahead.
  - Because OSM tags `parking:lane:*` / `parking:condition:*` on only a small fraction of UK streets, urban centre links without bays may also carry inferred kerbside restrictions (`UNVERIFIED` until manually tagged).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Keep moving (`> 0.3 m/s`) or stop only for active traffic/signals, or stop where `kind` permits.
  - **Minor (`Driving`):** Pause `2.0–4.0 s` beside a `double_yellow` kerb without leaving the car.
  - **Serious (`Serious`):** Stop/park `> 4.0 s` on `double_yellow` lines, or obstruct traffic flow behind.

---

## 2. `GB.PARK.ZIGZAG` — Never stop or park on crossing zig-zag lines
- **Highway Code:** Rule 191 ([Using the road (159 to 203)](https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203#rule191)) and Rule 243 ([Waiting and parking (238 to 252)](https://www.gov.uk/guidance/the-highway-code/waiting-and-parking-238-to-252#rule243)).
- **Force:** `MUST NOT` (never park on a crossing or inside its zig-zag area).
- **What pack data provides (`zebra_crossings.json`, `signalled_crossings.json`):** `crossingId`, `linkId`, `stopLine`, `zigZagBeforeM`, `zigZagAfterM`.
- **What must be assumed (`ASSUMPTION`):**
  - Default zig-zag zone `17.0 m` before and after the crossing (or clamped to link length) where not explicitly measured.
  - Stopping to yield to a pedestrian or red signal is **exempt**; stopping/parking with no crossing pedestrian or red signal for `>= 3.0 s` triggers a fault.
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Stop only behind the stop line for pedestrians or red/amber signals, never to drop off or park on zig-zags.
  - **Minor (`Driving`):** Brief unnecessary pause `2.0–3.0 s` on clear zig-zags when no signal/pedestrian requires stopping.
  - **Serious (`Serious`):** Stop/park `> 3.0 s` on clear zig-zag lines, blocking sightlines to the crossing.

---

## 3. `GB.PARK.PAVEMENT` — Do not drive or park on a pavement
- **Highway Code:** Rule 145 ([General rules (103 to 158)](https://www.gov.uk/guidance/the-highway-code/general-rules-techniques-and-advice-for-all-drivers-and-riders-103-to-158#rule145)) and Rule 244 ([Waiting and parking (238 to 252)](https://www.gov.uk/guidance/the-highway-code/waiting-and-parking-238-to-252#rule244)).
- **Force:** `MUST NOT` (drive over a pavement, Rule 145) / `MUST NOT` in London, `should not` elsewhere unless signs permit (Rule 244).
- **What pack data provides (`roadpack.json`):** link `widthM`, `sidewalkLeft` / `sidewalkRight` (kerb edge offset `±widthM * 0.5`).
- **What must be assumed (`ASSUMPTION`):**
  - Pavement begins outside `±(widthM * 0.5 + 0.1) m` from link centreline.
  - No lawful driveway-access exemption is active during standard lesson routes (`UNVERIFIED` for private access scenarios).
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Keep all four wheels inside the carriageway (`lateralOverlapM <= 0.0 m`).
  - **Minor (`Driving`):** Kerbside wheels mount pavement `0.05–0.35 m` for `< 2.0 s` while moving slowly (`<= 5 mph`).
  - **Serious (`Serious`):** Drive or stop/park with wheels `> 0.35 m` onto the pavement or for `>= 2.0 s` (`> 5 mph` or parked).

---

## 4. `GB.PARK.JUNCTION_10M` — Do not park within 10 metres of a junction
- **Highway Code:** Rule 243 ([Waiting and parking (238 to 252)](https://www.gov.uk/guidance/the-highway-code/waiting-and-parking-238-to-252#rule243)).
- **Force:** `should not` ("DO NOT stop or park ... opposite or within 10 metres (32 feet) of a junction, except in an authorised parking space").
- **What pack data provides (`roadpack.json`, `parking_restrictions.json`):** junction nodes (`degree >= 3` or `controlledBy != "uncontrolled"` / junction centres) and marked bays if tagged.
- **What must be assumed (`ASSUMPTION`):**
  - Authorised parking spaces are not tagged in OSM roadpacks unless `parking:lane:*` indicates a bay; stopping for `< 3.0 s` to give way at a junction is **exempt**.
  - Parking is detected when `speed <= 0.2 m/s` for `>= 4.0 s` within `10.0 m` of a junction node without an opposing give-way/signal hold.
- **Thresholds & Severities (`ASSUMPTION`):**
  - **Pass:** Park `> 10.0 m` clear of all junction mouths (or stop only while yielding to traffic/signals).
  - **Minor (`Driving`):** Stop/park `8.0–10.0 m` from a junction mouth for `>= 4.0 s`.
  - **Serious (`Serious`):** Park `< 8.0 m` from a junction mouth for `>= 4.0 s`, obstructing turning sightlines.
