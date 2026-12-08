# Scenario Endings Audit (R99.4)

Audited all scenario files in `content/scenarios/gb/` against `core/Rules.Core/ScenarioDirector.cs`.

## Ending Rules

- **Drive-through scenarios** (where the learner must drive past a junction, roundabout exit, or road stretch): keep `finish_at` (or `take_exit` / `finish_after_s`).
- **Do-and-stop scenarios** (where the learner must stop at signals, a STOP sign, a crossing, give way, or pull up safely):
  - Must **not** have `finish_at` (so `ScenarioDirector` does not require driving past an anchor or end prematurely when `offsetM == 0`).
  - Must have `durationS <= 90` (and `finish_after_s <= 90` where present).

## Scenarios Updated

- **Removed `finish_at` (6 scenarios):**
  - `s2_07_signals_stop.json`, `s2_07_signals_stop_b.json`, `s2_07_signals_stop_c.json` (stop at red/amber traffic lights)
  - `s2_08_asl_stop.json` (stop behind the ASL at red/amber signals)
  - `s3_suburb_stop_pass.json`, `s3_suburb_stop_roll.json` (had `finish_at` with `offsetM: 0`, which ended at `t > 5 s`; now end cleanly on stop / duration `90 s`)
- **Capped `durationS` (and `finish_after_s`) to `90 s` (13 scenarios):**
  - `s2_45_cov_zebra_wait.json`, `s2_45_cov_zebra_wait_b.json`, `s2_45_cov_zebra_wait_c.json`, `s2_45_ring_zebra_queue.json`, `s2_45_wolv_zebra_cross.json`
  - `s3_11_wolverhampton_rbt_give_way.json`
  - `s3_42_cov_pelican_amber.json`, `s3_42_cov_puffin_stop.json`, `s3_42_cov_puffin_stop_b.json`, `s3_42_cov_puffin_stop_c.json`
  - `s4_32_cov_give_way.json`, `s4_51_bham_junction_stop.json`
  - `s6_38_mwy_stopping_gap.json`
