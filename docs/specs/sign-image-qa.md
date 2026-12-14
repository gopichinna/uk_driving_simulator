# Sign Image QA Report (R104.3 & R104.4)

- **Signs checked:** `307` PNGs (`5.85 MB` total, `0` duplicate PNG hashes verified by `tests/test_sign_unique_images_r104.py`).
- **Contact sheets generated & visually inspected (`tools/sign-contact-sheet.swift`):**
  - `docs/reports/sign-contact-sheets/r104_fixed_1.png` (20 signs)
  - `docs/reports/sign-contact-sheets/r104_fixed_2.png` (20 signs)
  - `docs/reports/sign-contact-sheets/r104_fixed_3.png` (20 signs)
  - `docs/reports/sign-contact-sheets/r104_fixed_4.png` (19 signs)

## Visual Inspection Findings

- **Fixed & Verified (79 signs across `r104_fixed_1.png`..`r104_fixed_4.png`):**
  - All Section B wrong-sign / plate-only pictures (`QUEUES_LIKELY`, `TRAFFIC_SIGNALS_AHEAD`, `LOW_BRIDGE_ARCH`, `OPENING_BRIDGE`, `TRAMWAY_CROSSING`, `FORD_AHEAD`, `WILD_ANIMALS`, `WILD_FOWL`, `HORSES_PONIES`, `CATTLE_CROSSING`, `CYCLE_ROUTE_AHEAD`, `ROAD_WORKS_AHEAD`, `ROAD_CLOSED_AHEAD`, `TEMP_UNEVEN_SURFACE`, `WORKS_TRAFFIC_EXIT`, `TEMP_RAMP_AHEAD`, `LC_COUNTDOWN_300/200/100`, `PLAYGROUND_AHEAD`, `SCHOOL_PATROL_AHEAD`, `AHEAD_ONLY`, `END_NO_OVERTAKING`, `NO_BUSES`, `NO_CARAVANS`, `NO_HORSE_DRAWN`, `BUS_LANE`, `CONTRAFLOW_BUS_LANE`, `NO_MOTORCYCLES_BUS_LANE`, `WIDTH_LIMIT`, `HOSPITAL_AHEAD`, `NO_THROUGH_SIDE`, `NO_THROUGH_FOR_HGV`, `TAXI_RANK_SIGN`, `BUS_STOP_FLAG`, `EV_CHARGING_SIGN`, `PUBLIC_FOOTPATH`, `SPEED_10`, `MWY_COUNTDOWN_300/200/100`, `MWY_LANE_GAIN`, `MWY_LANE_DROP`, `PED_RED_MAN`, `PED_GREEN_MAN`, `PLATE_DISTANCE_200YDS`, `PLATE_HUMPS_1_MILE`, `PLATE_STOP_100YDS`, `PLAY_STREET_SIGN`, `NO_VEHICLES_EXCEPT_ACCESS`, `HARD_SHOULDER_NO_STOP`, `CYCLE_ROUTE_NUMBER`, `HOME_ZONE_END`) now render their exact sign / plate artwork and match their labels.
  - All 34 Section A duplicate-PNG groups were disambiguated (`0` byte-identical PNGs remain across all 307 signs).
- **Remaining 228 signs (`needsOwnerReview`):**
  - Status: `needsOwnerReview` — DfT pack signs and earlier R99 vector signs not included in `r104_fixed_1..4.png` should still be spot-checked by the owner on a full-set PNG contact-sheet pass.

## R105.2 & R105.3 Audit (28 Redrawn Signs + Catalogue Leftovers)

- **Contact sheets inspected:** `docs/reports/sign-contact-sheets/r105_28_signs_1.png` and `docs/reports/sign-contact-sheets/r105_28_signs_2.png` (`/tmp/dft_signs/extracted` contained `0` JPG files on disk, so DfT pack replacement could not be automated locally).
- **Fixed in R105:**
  - `GB.SIGN.POLICE_STOP_FRONT` (`police_stop_front.svg` + `police_stop_front.png` + Unity copy): redrawn with the officer's arm raised **straight up** per Highway Code Rule 106 (previously horizontal to the side).
  - Byte-identical pictures (`22` / `34` groups): already resolved in R104 (`0` duplicate PNG hashes remain across all 307 signs).
  - Level-crossing countdown markers (`LC_COUNTDOWN_300/200/100`) & `MERGE_INTO_MAIN` (`509.1`): verified crisp red-bar countdowns and `509.1` merge triangle.
- **Needs Owner Review / DfT Pack (`needsOwnerReview`):**
  - `GB.SIGN.UNEVEN_ROAD` (`556`): current PNG shows a car tilting off a soft verge (`556.1`) instead of two humps (`556`).
  - `GB.SIGN.PICNIC_AREA` (`2301`): current PNG shows a tent + caravan (`2302`) instead of a picnic table (`2301`).
  - `GB.SIGN.NO_CARS_MOTORCYCLES` (`619.1`): currently shows only a motorcycle (`619.2`) with an invented description ("Cars and motorcycles must not enter, though buses or goods vehicles may"); recommend retiring in favour of `NO_MOTOR_VEHICLES` (`619`) / `NO_MOTORCYCLES` (`619.2`), or replacing with `619.1` car-only.
  - `GB.SIGN.PASSING_PLACE_AHEAD` (`821` vs `822`): currently shows the blue "Single track road with passing places" sign (`821`); white `PASSING PLACE` plate is `822`.
  - `GB.SIGN.LANE_CLOSED_T_BAR` (`7202`): currently shows a standalone white `T` on red ("No through road") rather than a multi-lane `7202` works lane-closure board.
  - Remaining redrawn signs from R105.2 (`WEIGHT_LIMIT`, `TRAMS_ONLY`, `LOW_FLYING_AIRCRAFT`, `MWY_AMBER_FLASH`, `MWY_MATRIX_CHANGE_LANE`, `RAISED_RIB_EDGE`, `UNSUITABLE_FOR_HGV`, `QUIET_LANE_SIGN`, `PRIMARY_ADVANCE_MAP`, `DIVERSION_SYMBOL`, `AIRPORT_SIGN`, `PLATE_ICE_SNOWFLAKE`, `SCHOOL_STREET_SIGN`, `JUNCTION_ON_BEND`, `ZONE_20`, `CPZ_ENTRY`) are visually legible on `r105_28_signs_1..2.png` and marked `needsOwnerReview` until checked against official DfT JPGs.
