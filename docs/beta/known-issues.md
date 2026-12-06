# Known Issues for Beta Testers (R89.2)

Plain-English summary of known rough edges from `docs/BUGS.md` and `docs/OWNER_TEST_LIST.md` so beta testers know what is already tracked and what feedback helps most.

## 1. Known Issues (Do Not Re-Report Unless Worse)
- **Mini-roundabout guide lines (`B2`):** On Coventry, Ring Road, and Tettenhall, AI cars and lane guides currently cut too close to the painted centre disc.
- **Emergency stop & manoeuvres:** Reversing, parallel parking, and bay parking are **not** in v1 (planned for v1.1). Emergency stop (`GB.TEST.EMERGENCY_STOP`) is wired for mock tests pending instructor sign-off.
- **Crossing zig-zags on one side:** On some Coventry zebra crossings, white zig-zag lines stop slightly short on one kerb due to short OSM road segments.
- **Heaviest city maps:** Coventry and the Ring Road have dense buildings and traffic; if you see stutter, toggle **Settings > Mirrors: Off** and paste **Settings > Copy bug report**.
- **Leeds & Birmingham maps:** Removed from the v1 app build to keep download size and focus tight (lessons 49–51 now run on Coventry).
- **Stage tests & route events:** Eight end-of-stage check drives and map-wide virtual test route events are queued for final Unity integration.

## 2. Rules to Challenge / Give Feedback On
Please tell us if any of these feel too strict, too lenient, or trigger at the wrong time:
- **Dual carriageway keep-left (`GB.POS.DUAL_KEEP_LEFT`):** Triggers minor after 6 s in the right lane with nothing to overtake, serious if faster traffic is behind for 3 s.
- **Rain following gap (`GB.WX.WET_GAP`):** Requires a 4-second gap in rain (minor under 4 s for 3 s, serious under 2.5 s).
- **Speed limit drops (`GB.SPD.ZONE_CHANGE`):** Requires slowing down *before* passing the lower speed sign.
- **Stopping on zig-zags (`GB.PARK.ZIGZAG`):** Minor after 2 s, serious after 3 s when nobody is crossing.

## 3. `ASSUMPTION` Thresholds Pending ADI Review
Severity timings (`2 s` / `3 s` / `6 s` grace windows and `3.5 s` / `3.8 s` junction gap thresholds) are marked `ASSUMPTION` in `docs/02-rules-catalogue.md` and `docs/adi-review/review-sheet.md` until a UK Approved Driving Instructor signs them off.
