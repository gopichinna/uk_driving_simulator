# Theory Answer Audit (R86.3)

- **Scope:** Full automated audit of all **1,021** English theory questions across every topic and `hc_*.json` / `signs_*.json` set in `content/theory/*.json` (exceeding the `>= 300` sample target), including all **71** numeric-rule assertions checked against the cached GOV.UK Highway Code text.
- **Structural Checks:**
  - Unique question `id` across all 1,021 questions: **0 duplicates**.
  - Unique `question` text across all 1,021 questions: **0 duplicates**.
  - Valid 4 unique options and `answer` index `0..3`: **100% pass**.
  - `hcRule` vs `reason` rule-number consistency: **100% pass**.

## Fixes Applied
- `content/theory/hc_motorways.json` (`hc_motorways_q03`, `hc_motorways_q04`): Updated `hcRule`, `ruleIds`, and `reason` prefix from `Rule 255` to `Rule 261` (motorway speed limits).
- `content/theory/hc_vulnerable_and_cyclists.json`:
  - `hc_vulnerable_and_cyclists_q05`, `q06`: Updated from `Rule 41` to `Rule 46` (mobility scooters banned on motorways).
  - `hc_vulnerable_and_cyclists_q07`, `q08`: Updated from `Rule 47` to `Rule 57` (restraining dogs/animals inside vehicles).
- `content/theory/hc_waiting_and_parking.json` (`hc_waiting_and_parking_q09`, `q10`): Updated from `Rule 246` to `Rule 247` (loading bays and loading/unloading).
- `content/theory/hc_braking_and_lanes.json` (`hc_braking_and_lanes_q23`, `q24`): Updated from `Rule 136` to `Rule 135` (three-lane single carriageway centre lane).

## Automated Linter
- Added `pipeline/ltl_pipeline/theory_lint.py` and `pipeline/tests/test_theory_lint_r86.py`.
