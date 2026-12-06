# Highway Code Summary Review (R86.2)

- **Scope:** All 307 rules (`1`–`307`) and 8 annexes (`annex-1`–`annex-8`) in `content/countries/gb/hc_rules.json`.
- **Reference:** Official GOV.UK Highway Code HTML pages cached locally and parsed rule-by-rule on `<h3 id="ruleN">Rule N</h3>`.
- **Method:** Automated extraction of all 307 rule texts, checking:
  1. Every numeric threshold, speed, weight, distance, and age in `summary` against the official GOV.UK text.
  2. Keyword/topic alignment between `summary` and the official rule body (detecting rule-number shifts).
  3. Statutory force (`must` / `must_not` vs `should` / `info`).

## Rules Corrected (30 rules fixed across Part 1 & Part 2)

### Pedestrians (Rules 1–35)
- **Rule 32:** Corrected from railway level crossing (which is Rule 34) to getting on and off buses safely and not crossing directly in front of or behind a bus.
- **Rule 34:** Corrected from blind/deaf pedestrians to railway level crossings (`MUST NOT` cross on red lights, alarms, or lowering barriers).
- **Rule 35:** Corrected from safe crossing places to street and pavement repairs.

### Powered Wheelchairs & Mobility Scooters (Rules 36–46)
- **Rule 36:** Clarified Class 1/2 (4 mph pavement) vs Class 3 (8 mph road) definitions.
- **Rule 37:** Corrected to obeying vehicle rules on the road and pedestrian rules on the pavement.
- **Rule 38:** Updated to using pavements when available and giving pedestrians priority.
- **Rule 39:** Updated to the `MUST NOT` 4 mph limit on pavements and pedestrian areas.
- **Rule 41:** Updated to taking care on the road at 8 mph where less visible.
- **Rule 42:** Updated to travelling in the direction of traffic on the road and using pavements for Class 2.
- **Rule 43:** Corrected to following vehicle rules for lights, indicators, and horns, and `MUST` use lights at night.
- **Rule 44:** Corrected from dual-carriageway beacons (Rule 46) to taking extra care at road junctions.
- **Rule 45:** Corrected to normal parking restrictions and not obstructing pedestrians.
- **Rule 46:** Corrected to motorway ban (`MUST NOT`) and flashing amber beacons on dual carriageways over 50 mph.

### Animals (Rules 47–58)
- **Rule 47:** Corrected from dogs in vehicles (Rule 57) to operating/maintaining horse-drawn vehicles to the DfT Code of Practice.
- **Rule 48:** Corrected from dogs on leads (Rule 56) to horse-drawn carriage reflectors and night lights (`MUST`).
- **Rule 51:** Corrected to riding horses at night (reflective gear, horse leg bands, lights).
- **Rule 56:** Corrected to keeping dogs on a short lead near traffic and not letting them out alone.
- **Rule 57:** Corrected to restraining dogs and other animals safely inside vehicles.

### General Rules & Vehicles (Rules 103–158)
- **Rule 133:** Corrected from queue discipline to changing lanes safely (mirrors, sideways glance, signal).
- **Rule 136:** Corrected from three-lane carriageways (Rule 135) to four-or-more-lane single carriageways.
- **Rule 157:** Corrected to unapproved motorised vehicles (mini motos, hoverboards, e-scooters) being illegal on roads/pavements.
- **Rule 158:** Corrected to off-road motorcycles and quad bikes (`MUST NOT` be used on roads/pavements).

### Vulnerable Road Users, Adverse Weather, Parking, Motorways & Tramways (Rules 204–307)
- **Rule 212:** Removed exact `1.5 m` / `30 mph` figures (which sit in Rule 163) and aligned to giving vulnerable road users at least as much room as a car.
- **Rule 236:** Removed unstated `100 metres` figure (which sits in Rule 226) and aligned to `MUST NOT` use fog lights unless visibility is seriously reduced and `MUST` switch off when it improves.
- **Rule 246:** Corrected from loading bays to goods vehicles over 7.5 tonnes (`MUST NOT` park on verges, pavements, or central reservations without police permission).
- **Rule 255:** Corrected from motorway speed limits (Rule 261) to hazard warning signs and signals.
- **Rule 261:** Corrected from lane limits (Rule 265) to `MUST NOT` exceed motorway/vehicle speed limits.
- **Rule 266:** Corrected to approaching a motorway junction and moving into the exit lane well ahead.
- **Rule 274:** Fixed speed illusion figures from `40 or 50 mph ... after 70 mph` to GOV.UK's `50 mph may feel like 30 mph`.
- **Rule 285:** Aligned to switching off engines, not smoking, keeping well away, and calling emergency services.
- **Rule 301:** Corrected to taking extra care where tram tracks cross the road or narrow near the kerb, and giving way to trams.

## Verification
- Re-ran `ltl_pipeline.hc_catalogue` to regenerate `content/countries/gb/hc_rules.json` (307 rules, 8 annexes).
- Verified 0 numeric errors across all 307 rules against the official GOV.UK text.
