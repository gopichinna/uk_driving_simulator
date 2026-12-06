# Mock Test & Virtual Route Check (R94.2)

Audit of all 18 routes in `content/virtual_test/routes/*.json` used by `30-mock-test-suburb-rural`, `31-mock-test-coventry`, `48-mock-test-b`, `19-mock-driving-test`, ring-road, and M54 mock tests.

| Route | Pack | Steps | Non-Main Links | Est. Time (min) | Sat-Nav (min) | Emergency Stop >= 30 m | Status |
|---|---|---:|---:|---:|---:|---|---|
| `wolverhampton_1` | `wolverhampton` | 116 | 0 | 9.1 | 3.7 | Yes | PASS |
| `wolverhampton_2` | `wolverhampton` | 128 | 0 | 9.3 | 3.4 | Yes | PASS |
| `wolverhampton_3` | `wolverhampton` | 120 | 0 | 9.0 | 0.0 (examiner) | Yes | PASS |
| `coventry_1` | `coventry` | 108 | 0 | 9.1 | 2.5 | Yes | PASS |
| `coventry_2` | `coventry` | 90 | 0 | 9.0 | 4.5 | Yes | PASS |
| `coventry_3` | `coventry` | 180 | 0 | 9.0 | 0.0 (examiner) | Yes | PASS |
| `suburb_practice_1` | `suburb_practice` | 61 | 0 | 9.1 | 2.7 | Yes | PASS |
| `suburb_practice_2` | `suburb_practice` | 46 | 0 | 9.0 | 3.6 | Yes | PASS |
| `suburb_practice_3` | `suburb_practice` | 79 | 0 | 9.2 | 0.0 (examiner) | Yes | PASS |
| `rural_practice_1` | `rural_practice` | 82 | 0 | 9.1 | 2.9 | Yes | PASS |
| `rural_practice_2` | `rural_practice` | 76 | 0 | 9.0 | 2.7 | Yes | PASS |
| `rural_practice_3` | `rural_practice` | 87 | 0 | 9.0 | 0.0 (examiner) | Yes | PASS |
| `ring_road_practice_1` | `ring_road_practice` | 144 | 0 | 9.0 | 3.3 | Yes | PASS |
| `ring_road_practice_2` | `ring_road_practice` | 128 | 0 | 9.0 | 3.3 | Yes | PASS |
| `ring_road_practice_3` | `ring_road_practice` | 136 | 0 | 9.1 | 0.0 (examiner) | Yes | PASS |
| `m54-j2_1` | `m54-j2` | 99 | 0 | 8.2 | 3.7 | Yes | PASS |
| `m54-j2_2` | `m54-j2` | 99 | 0 | 8.2 | 3.7 | Yes | PASS |
| `m54-j2_3` | `m54-j2` | 94 | 0 | 8.2 | 0.0 (examiner) | Yes | PASS |

All 18 routes stay on `inMainNetwork` links, estimate 8.2–9.3 minutes, include >= 2.5 minutes of sat-nav driving on mixed routes, and place emergency stops on >= 30 m links. Verified end-to-end in `VirtualRouteTests`.
