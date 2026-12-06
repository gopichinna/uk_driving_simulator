# Mobile Performance Budget & Pack Thinning (`R74.4`)

Measured scene complexity across all **10** city packs and optional pipeline thinning flags (`pipeline/ltl_pipeline/thinning.py`, default off) to stay at **>= 30 fps p95** (`<= 33 ms` frame time, `<= 11 ms` on OnePlus 12) on a mid-range 2021–22 Android phone.

---

## 1. Current Pack Counts

| Pack | Links | Lanes | Buildings | Building Verts | Trees | Lamps | Signs | Parked Vehicles |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| `birmingham-centre` | 2,979 | 5,237 | 1,868 | 12,318 | 1,200 | 60 | 506 | 3,537 |
| `coventry` | 2,639 | 4,874 | 4,496 | 24,666 | 227 | 48 | 465 | 3,579 |
| `leeds-centre` | 4,031 | 7,185 | 1,686 | 13,030 | 0 | 0 | 600 | 3,190 |
| `m54-j2` | 411 | 835 | 0 | 0 | 1,200 | 140 | 0 | 1,440 |
| `queslett_roundabout` | 116 | 224 | 447 | 2,112 | 109 | 169 | 36 | 520 |
| `ring_road_practice` | 2,006 | 3,783 | 1,192 | 8,463 | 387 | 532 | 214 | 2,794 |
| `rural_practice` | 347 | 669 | 472 | 2,954 | 202 | 35 | 21 | 1,372 |
| `suburb_practice` | 563 | 1,113 | 2,397 | 13,328 | 13 | 0 | 50 | 3,134 |
| `wolverhampton` | 1,001 | 1,877 | 568 | 4,406 | 212 | 355 | 129 | 1,098 |
| `wolverhampton-test-area` | 1,134 | 2,202 | 3,233 | 14,740 | 40 | 128 | 124 | 3,596 |

*(Active AI traffic cap in `Sim.Core`: `<= 25` spawned cars and `<= 20` active pedestrians within `120 m` of ego.)*

---

## 2. Proposed Mid-Range Phone Caps & Reasoning

| Asset Category | Mid-Range Cap | Reasoning |
|---|---:|---|
| **Building footprint vertices** | `<= 15,000` (merged mesh) | Extruded building walls + roofs scale linearly with footprint vertices (`coventry` is `24,666`, 64% over cap). |
| **Trees (`trees.json`)** | `<= 400` per pack | `birmingham-centre` and `m54-j2` hit `1,200` trees; beyond `45 m` from roads they add draw/overdraw cost with zero gameplay value. |
| **Street lamps (`street_lights.json`)** | `<= 400` active / culled | Instanced or frustum-culled at `120 m` in Unity (`ring_road_practice` has `532`). |
| **Parked vehicles (`parked_vehicles.json`)** | `<= 30` active nearby | Streamed from `parked_vehicles.json` within `90 m` of ego; full pack list (`520`–`3,596`) is data-only. |

---

## 3. Pipeline Thinning Flags & Measured Before/After Counts (`ltl_pipeline.thinning --write`)

Applied `--thin-trees` (`<= 45 m` from road, cap `400`), `--drop-far-buildings` (`<= 65 m`), and `--simplify-buildings` (`1.2 m` Douglas-Peucker tolerance):

| Pack | Buildings (Before -> After) | Building Verts (Before -> After) | Trees (Before -> After) |
|---|---:|---:|---:|
| `birmingham-centre` | `1,868 -> 1,867` | `12,318 -> 11,424` | `1,200 -> 400` |
| `coventry` | `4,496 -> 4,489` | `24,666 -> 22,812` | `227 -> 206` |
| `leeds-centre` | `1,686 -> 1,660` | `13,030 -> 11,733` | `0 -> 0` |
| `m54-j2` | `0 -> 0` | `0 -> 0` | `1,200 -> 7` |
| `queslett_roundabout` | `447 -> 447` | `2,112 -> 1,945` | `109 -> 109` |
| `ring_road_practice` | `1,192 -> 1,192` | `8,463 -> 7,696` | `387 -> 371` |
| `rural_practice` | `472 -> 459` | `2,954 -> 2,684` | `202 -> 33` |
| `suburb_practice` | `2,397 -> 2,396` | `13,328 -> 12,841` | `13 -> 13` |
| `wolverhampton` | `568 -> 568` | `4,406 -> 3,897` | `212 -> 212` |
| `wolverhampton-test-area` | `3,233 -> 3,230` | `14,740 -> 14,437` | `40 -> 40` |
