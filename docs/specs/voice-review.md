# Coach Voice Review (`2026-12-04`)

Audited all **248** entries in `content/countries/gb/strings/en/voice.json` (base `fault`/`good`, `.v2`, `.v3`, `.tip`, and UI lines):

| Check | Before | Fixed | After |
|---|---:|---:|---:|
| Lines over 12 words | 0 | 0 | 0 |
| Banned jargon (`jargon_phrases.txt`) | 0 | 0 | 0 |
| Inconsistent terms (`yield` -> `give way`) | 1 (`voice.GB.XNG.ZEBRA.good.v2`) | 1 | 0 |
| Repeated 2-word openings across base/`.v2`/`.v3` | 1 (`voice.GB.OBS.LANE_CHANGE.fault.v3`) | 1 | 0 |

Regenerated only the 2 changed WAVs (`voice.GB.XNG.ZEBRA.good.v2.wav`, `voice.GB.OBS.LANE_CHANGE.fault.v3.wav`), updated `manifest.json`, and refreshed `en-XA/voice.json`.
