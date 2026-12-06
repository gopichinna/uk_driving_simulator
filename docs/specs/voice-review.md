# Coach Voice Review 2 (`R73.4`)

Audit of all **374** entries in `content/countries/gb/strings/en/voice.json` (including all `.fault`, `.v2`, `.v3`, `.good`, and `.tip` lines added since R59).

---

## 1. Automated Checks

- **Total entries:** `374`
- **Over 12 words:** `0` (all lines are `<= 12` words for crisp spoken delivery).
- **Readability / jargon:** `0` banned phrases or unglossed jargon terms (`ltl_pipeline.readability`).
- **Consistent UK terminology:** Uses `left lane`, `give way`, `zebra crossing`, `zig-zag lines`, `dipped headlights`, and `double yellow lines` consistently.
- **Duplicates found and fixed (2):**
  1. `voice.GB.WX.WET_GAP.fault.v2`: duplicated `voice.GB.GAP.WET_ICY.fault` (`"Double your following gap on wet roads."`). **Fixed:** `"Leave four seconds behind the car ahead in rain."` (9 words) and regenerated WAV.
  2. `voice.GB.PARK.ZIGZAG.tip`: duplicated `voice.GB.PARK.ZIGZAG.fault` (`"Never stop or park on crossing zig-zag lines."`). **Fixed:** `"Keep crossing zig-zags clear unless stopping for pedestrians."` (8 words) and regenerated WAV.
