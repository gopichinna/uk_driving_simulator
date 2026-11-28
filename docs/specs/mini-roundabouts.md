# Mini-Roundabouts Specification (`GB.RBT.MINI`)

**Checked against GOV.UK:** 2026-11-28 (`https://www.gov.uk/guidance/the-highway-code/using-the-road-159-to-203`, OGL v3.0).  
**Highway Code rules:**
- **Rule 188 (Mini-roundabouts):** Approach these in the same way as normal roundabouts. All vehicles **MUST** pass round the central markings except large vehicles which are physically incapable of doing so. Remember, there is less space to manoeuvre and less time to signal. Beware of vehicles making U-turns.
- **Rule 192:** On the approach to a roundabout, look well ahead and adjust your speed so you can stop safely if needed.

---

## Player requirements
1. **Approach slowly:** Reduce speed before the give-way line so you have time to observe and signal.
2. **Give way to the right:** Yield at the broken give-way line to any vehicle already on the mini-roundabout or approaching from your right.
3. **Signal as for any roundabout:** Signal left for a left turn, no approach signal for straight ahead, right for a right turn/U-turn, and left to exit where practical.
4. **Do not drive over the central marking:** Keep wheels off the painted white central disc (`radius = diameterM / 2`, default `1.5 m`, `PROPOSED`) unless driving a long vehicle physically incapable of clearing it.

---

## Detection & Thresholds (`GB.RBT.MINI`)
- **Geometry:** `mini_roundabouts.json` entry `{ nodeId, x, z, armLinkIds, diameterM }` (default `diameterM = 3.0`, `PROPOSED`, UK DMRB range 1.0–4.0 m).
- **Approach speed:** Within `15.0 m` (`PROPOSED`) before the give-way line, flag if `PlayerState.speedMph > 20.0` (`PROPOSED`) when another arm has traffic within `25.0 m` (`PROPOSED`).
- **Central disc overrun:** While traversing the mini-roundabout (`distToCentre < diameterM / 2 + 2.5`), flag if the car's inner wheel track (`bodyHalfWidth = 0.9 m`) overlaps the central disc (`distToCentre - 0.9 < diameterM / 2`, i.e., centre within `2.4 m` for `3.0 m` disc, `PROPOSED`).
- **Give way to right:** At entry (`distToStopLine <= 2.0 m`), flag if a `TrafficAgent` from the right has `ttc < 3.0 s` (`PROPOSED`) or must brake (`other_decel_req > 2.0 m/s²`, `PROPOSED`).
- **Base severity:** `Driving` (minor overrun of central disc edge `< 0.5 m` or slightly brisk `21–24 mph` approach on a clear junction).
- **Escalates to:** `Serious` if driving straight across the central disc (`distToCentre < 0.8 m`, `PROPOSED`) or failing to give way to traffic from the right (`other_decel_req > 2.5 m/s²`, `PROPOSED`).

---

## Replayable Fixture Cases (`content/fixtures/rules/GB.RBT.MINI.json`)
- **Pass 1 (`pass_slow_clean_arc`):** Approach at `12 mph` (`5.4 m/s`), signal right, steer around the `3.0 m` central disc (`distToCentre >= 2.6 m`), and exit cleanly.
- **Pass 2 (`pass_yield_to_right_then_go`):** Slow to `0.0 m/s` at the give-way line for a car approaching from the right, then proceed around the central disc once clear.
- **Minor (`minor_clip_disc_edge`):** Approach at `14 mph` (`6.3 m/s`) and clip the outer edge of the painted central disc (`distToCentre = 2.1 m`, `0.3 m` overlap).
- **Serious (`serious_cut_centre_and_fail_yield`):** Drive straight over the painted central disc (`distToCentre = 0.2 m`) at `24 mph` (`10.7 m/s`) without giving way to a car from the right.
