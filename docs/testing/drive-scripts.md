# Scripted Tester Drives (3 per Pack)

Built from each pack's `lap.json` and `routes.json` (`2026-12-04`). Drive each script at or just below the signed speed limit.

---

## 1. `coventry`
1. **Zero-fault lap (`coventry-zero-fault-lap`, `lap.json`, start `l_132750868_0`, ~2.3 min):**
   - **Should NOT fault:** Staying in lane at 35–40 mph on Ringway Whitefriars, signalling early at exits, keeping left.
   - **Should fault:** Leaving an indicator on > 5 s after a turn (`GB.SIG.MISLEADING`) or exceeding 40 mph (`GB.SPD.OVER_LIMIT`).
2. **Coventry mock test (`coventry-mock-test`, `routes.json`, start `l_1001900702_0`, ~7.5 min):**
   - **Should NOT fault:** Giving way to the right at ring-road roundabouts and signalling left after the exit before yours.
   - **Should fault:** Entering a roundabout without giving way to circulating traffic from the right (`GB.RBT.GIVE_WAY_RIGHT`).
3. **Ring-road practice (Lesson 32 `s4_32_cov_rbt`, `start`):**
   - **Should NOT fault:** Clean approach signal, clockwise circulation, and left exit signal.
   - **Should fault:** Exiting without signalling left (`GB.RBT.SIGNAL_EXIT`) or circulating anti-clockwise (`GB.RBT.WRONG_WAY`).

## 2. `queslett_roundabout`
1. **Zero-fault lap (`queslett-roundabout-zero-fault-lap`, `lap.json`, start `l_790_2`, ~2.3 min):**
   - **Should NOT fault:** Driving A4041 Queslett Road East at 30–40 mph and circling cleanly.
   - **Should fault:** Exceeding the 30/40 mph limit (`GB.SPD.OVER_LIMIT`).
2. **Exit 1 Bakers Lane (`route-queslett-exit1-bakers`, `routes.json`, start `l_790_2`, ~1.0 min):**
   - **Should NOT fault:** Left lane approach, left signal on entry and exit; lane choice is **not** faulted on Queslett yet.
   - **Should fault:** Failing to give way to traffic from the right (`GB.RBT.GIVE_WAY_RIGHT`).
3. **Exit 3 Aldridge Road (`route-queslett-exit3-aldridge`, `routes.json`, start `l_790_2`, ~1.0 min):**
   - **Should NOT fault:** Right approach signal, clockwise around the island, left signal after Exit 2.
   - **Should fault:** Skipping the left exit signal (`GB.RBT.SIGNAL_EXIT`) or leaving the right signal on past the exit (`GB.SIG.MISLEADING`).

## 3. `ring_road_practice`
1. **Zero-fault lap (`ring-road-practice-zero-fault-lap`, `lap.json`, start `l_146803779_0`, ~2.3 min):**
   - **Should NOT fault:** Driving A4150 Ring Road St. Davids at 35–40 mph, signalling lane changes cleanly.
   - **Should fault:** Changing lanes without signalling (`GB.OBS.LANE_CHANGE` / `GB.SIG.TIMELY`).
2. **Ring-road multi-lane roundabout (`s4_ring_rbt_multilane`, `start`):**
   - **Should NOT fault:** Giving way to the right, signalling approach and exit cleanly.
   - **Should fault:** Going anti-clockwise (`GB.RBT.WRONG_WAY`) or cutting across traffic from the right.
3. **Ring-road lights (`s4_ring_lights`, `start`):**
   - **Should NOT fault:** Stopping behind white lines on amber/red (`GB.TL.RED`, `GB.TL.AMBER`).
   - **Should fault:** Crossing the white stop line on red (`GB.TL.RED`).

## 4. `rural_practice`
1. **Zero-fault lap (`rural-practice-zero-fault-lap`, `lap.json`, start `l_122683107_0`, ~2.4 min):**
   - **Should NOT fault:** Keeping left on two-way country lanes within the signed speed limit.
   - **Should fault:** Crossing onto the wrong side unnecessarily (`GB.POS.KEEP_LEFT`).
2. **Rural bends (`s5_36_rural_bends`, `start`):**
   - **Should NOT fault:** Passing pedestrians walking on a pavement/verge > 2 m away (`GB.VRU.PASS_PEDESTRIAN` should NOT false-fire).
   - **Should fault:** Passing pedestrians walking **in the road** at > 20 mph or < 2 m body clearance.
3. **Rural overtaking (`s5_34_overtake_cyclist`, `start`):**
   - **Should NOT fault:** Giving a cyclist >= 1.5 m room and cancelling your indicator afterwards.
   - **Should fault:** Passing a cyclist closer than 1.5 m (`GB.VRU.PASS_CYCLIST`).

## 5. `suburb_practice` (Tettenhall)
1. **Zero-fault lap (`suburb-practice-zero-fault-lap`, `lap.json`, start `l_101008255_0`, ~2.4 min):**
   - **Should NOT fault:** Passing pedestrians on pavements or crossing at side roads (`pedestrian_routes.json` fixed in R52).
   - **Should fault:** Rolling through a STOP sign without stopping (`GB.JCT.STOP_SIGN`).
2. **Suburb mock test (`suburb-mock-test`, `routes.json`, start `l_101008255_0`, ~6.6 min):**
   - **Should NOT fault:** Stopping completely behind the solid white line at STOP junctions (`n_19101408`) and giving way at broken lines.
   - **Should fault:** Failing to stop at the STOP line (`GB.JCT.STOP_SIGN`).
3. **Mini-roundabout approach (`mini_rbt_approach`, `start`):**
   - **Should NOT fault:** Slowing to 12–15 mph and steering around the painted central disc.
   - **Should fault:** Failing to give way to traffic from the right (`GB.RBT.GIVE_WAY_RIGHT`).

## 6. `wolverhampton`
1. **Zero-fault lap (`gb-wolverhampton-centre-zero-fault-lap`, `lap.json`, start `l_15132985_0`, ~2.3 min):**
   - **Should NOT fault:** Obeying 20/30 mph limits, keeping left, and stopping at red/zebra crossings.
   - **Should fault:** Exceeding 20 mph in a 20 mph zone (`GB.SPD.OVER_LIMIT`).
2. **Ring roundabout (`wolverhampton-ring-roundabout`, `routes.json`, start `l_15132985_0`, ~3.6 min):**
   - **Should NOT fault:** Giving way to the right, keeping in lane, and signalling left to exit.
   - **Should fault:** Skipping the left exit signal (`GB.RBT.SIGNAL_EXIT`).
3. **High Street zebra & signals (`wolverhampton-zebra-high-street`, `routes.json`, start `l_22757767_2`, ~3.6 min):**
   - **Should NOT fault:** Stopping behind zebra stripes when a pedestrian waits (`GB.XNG.ZEBRA`).
   - **Should fault:** Overtaking a moving car inside the zebra zig-zags (`GB.XNG.ZIGZAG_OVERTAKE`).

## 7. `wolverhampton-test-area`
1. **Zero-fault lap (`gb-wolverhampton-test-area-zero-fault-lap`, `lap.json`, start `l_106707297_0`, ~2.5 min):**
   - **Should NOT fault:** Holding <= 20 mph only within `zoneStartM` (`90 m`) / `zoneEndM` (`30 m`) of verified school signs (`<= 150 m` from a school).
   - **Should fault:** Speeding past a verified school warning sign (`GB.SCH.SLOW`).
2. **Test area practice 1 (`test-area-practice-1`, `routes.json`, start `l_106707297_0`, ~18 min):**
   - **Should NOT fault:** Driving at 30 mph on ordinary residential roads > 150 m from any school.
   - **Should fault:** Turning left or right without signalling >= 2 s early (`GB.JCT.TURN_NEAR`, `GB.SIG.TIMELY`).
3. **Test area practice 2 (`test-area-practice-2`, `routes.json`, start `l_106707297_0`, ~20 min):**
   - **Should NOT fault:** Waiting for a >= 3.5 s gap in oncoming traffic before turning right (`GB.JCT.TURN_FAR_GAP`).
   - **Should fault:** Turning right across close oncoming traffic (`< 3.5 s` TTC).
