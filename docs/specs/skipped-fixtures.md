# Skipped Rule Fixtures Audit (R115.1)

Total skipped in `Rules.Core.Tests`: **145**

- **Already fixed in fixtures (un-skip in `RuleFixtureTests.cs` `KnownMismatches`):** 6
- **Expected behaviour disagrees with rule code (needs Claude/ADI decision):** 3
- **Rule not implemented yet (no runner in `RuleFixtureTests.cs`):** 135
- **Other test (`EveryImplementedRuleHasACardAndATopic`):** 1 (skipped when `rules.json` / topics check runs in non-unity mode)

| # | Test case | Classification | Reason |
|---:|---|---|---|
| 1 | `EveryImplementedRuleHasACardAndATopic` | other skipped test | Explicitly skipped in RuleCoverageTests / non-content context. |
| 2 | `GB.BUS.LANE_HOURS:minor_drive_bus_lane_5s` | fixture already fixed (un-skip in RuleFixtureTests.cs) | Fixture shortened to < 4 s / < 30 m in R64; remove from KnownMismatches. |
| 3 | `GB.BUS.PULLING_OUT:pass_yield_to_bus` | rule not implemented | `GB.BUS.PULLING_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 4 | `GB.BUS.PULLING_OUT:pass_hold_behind_bus` | rule not implemented | `GB.BUS.PULLING_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 5 | `GB.BUS.PULLING_OUT:minor_force_bus_wait` | rule not implemented | `GB.BUS.PULLING_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 6 | `GB.BUS.PULLING_OUT:serious_cut_across_moving_bus` | rule not implemented | `GB.BUS.PULLING_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 7 | `GB.EMG.LET_PASS:pass_pull_left_promptly` | rule not implemented | `GB.EMG.LET_PASS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 8 | `GB.EMG.LET_PASS:pass_wait_at_red_until_green` | rule not implemented | `GB.EMG.LET_PASS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 9 | `GB.EMG.LET_PASS:minor_slow_yield_6s` | rule not implemented | `GB.EMG.LET_PASS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 10 | `GB.EMG.LET_PASS:serious_block_emergency_10s` | rule not implemented | `GB.EMG.LET_PASS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 11 | `GB.GAP.CUT_IN:pass_ease_off_after_cut_in` | rule not implemented | `GB.GAP.CUT_IN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 12 | `GB.GAP.CUT_IN:pass_brake_gently_lorry_cut_in` | rule not implemented | `GB.GAP.CUT_IN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 13 | `GB.GAP.CUT_IN:minor_fail_to_drop_back` | rule not implemented | `GB.GAP.CUT_IN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 14 | `GB.GAP.CUT_IN:serious_tailgate_07s_after_cut_in` | rule not implemented | `GB.GAP.CUT_IN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 15 | `GB.HAZ.BUS_PULL_OUT:pass_yield_to_signalling_bus` | rule not implemented | `GB.HAZ.BUS_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 16 | `GB.HAZ.BUS_PULL_OUT:pass_already_alongside_bus_continue` | rule not implemented | `GB.HAZ.BUS_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 17 | `GB.HAZ.BUS_PULL_OUT:minor_late_brake_before_yielding_to_bus` | rule not implemented | `GB.HAZ.BUS_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 18 | `GB.HAZ.BUS_PULL_OUT:serious_accelerate_past_signalling_bus` | rule not implemented | `GB.HAZ.BUS_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 19 | `GB.HAZ.CAR_DOOR_OPENS:pass_wide_2m_door_clearance` | rule not implemented | `GB.HAZ.CAR_DOOR_OPENS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 20 | `GB.HAZ.CAR_DOOR_OPENS:pass_stop_before_open_door` | rule not implemented | `GB.HAZ.CAR_DOOR_OPENS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 21 | `GB.HAZ.CAR_DOOR_OPENS:minor_tight_0_8m_door_zone` | rule not implemented | `GB.HAZ.CAR_DOOR_OPENS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 22 | `GB.HAZ.CAR_DOOR_OPENS:serious_fast_close_pass_open_door` | rule not implemented | `GB.HAZ.CAR_DOOR_OPENS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 23 | `GB.HAZ.CYCLIST_PASS_PARKED:pass_hold_back_for_cyclist` | rule not implemented | `GB.HAZ.CYCLIST_PASS_PARKED` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 24 | `GB.HAZ.CYCLIST_PASS_PARKED:pass_overtake_wide_after_clear` | rule not implemented | `GB.HAZ.CYCLIST_PASS_PARKED` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 25 | `GB.HAZ.CYCLIST_PASS_PARKED:minor_close_gap_behind_cyclist` | rule not implemented | `GB.HAZ.CYCLIST_PASS_PARKED` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 26 | `GB.HAZ.CYCLIST_PASS_PARKED:serious_squeeze_past_cyclist_and_parked_car` | rule not implemented | `GB.HAZ.CYCLIST_PASS_PARKED` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 27 | `GB.HAZ.PEDESTRIAN_STEP_OUT:pass_slow_early_for_step_out` | rule not implemented | `GB.HAZ.PEDESTRIAN_STEP_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 28 | `GB.HAZ.PEDESTRIAN_STEP_OUT:pass_stop_for_pedestrian_crossing_from_parked` | rule not implemented | `GB.HAZ.PEDESTRIAN_STEP_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 29 | `GB.HAZ.PEDESTRIAN_STEP_OUT:minor_late_slow_18mph_past_step_out` | rule not implemented | `GB.HAZ.PEDESTRIAN_STEP_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 30 | `GB.HAZ.PEDESTRIAN_STEP_OUT:serious_pass_28mph_no_brake_step_out` | rule not implemented | `GB.HAZ.PEDESTRIAN_STEP_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 31 | `GB.HAZ.SIDE_ROAD_PULL_OUT:pass_brake_early_for_nosing_car` | rule not implemented | `GB.HAZ.SIDE_ROAD_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 32 | `GB.HAZ.SIDE_ROAD_PULL_OUT:pass_stop_when_side_car_enters_lane` | rule not implemented | `GB.HAZ.SIDE_ROAD_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 33 | `GB.HAZ.SIDE_ROAD_PULL_OUT:minor_late_brake_for_side_road_car` | rule not implemented | `GB.HAZ.SIDE_ROAD_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 34 | `GB.HAZ.SIDE_ROAD_PULL_OUT:serious_no_brake_for_side_road_pull_out` | rule not implemented | `GB.HAZ.SIDE_ROAD_PULL_OUT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 35 | `GB.JCT.DUAL_CROSS:pass_wait_both_clear` | rule not implemented | `GB.JCT.DUAL_CROSS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 36 | `GB.JCT.DUAL_CROSS:pass_pause_wide_reserve` | rule not implemented | `GB.JCT.DUAL_CROSS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 37 | `GB.JCT.DUAL_CROSS:minor_protrude_slow_lane` | rule not implemented | `GB.JCT.DUAL_CROSS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 38 | `GB.JCT.DUAL_CROSS:serious_minor_edge` | rule not implemented | `GB.JCT.DUAL_CROSS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 39 | `GB.JCT.H3_CYCLISTS:pass_wait_before_left_turn` | rule not implemented | `GB.JCT.H3_CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 40 | `GB.JCT.H3_CYCLISTS:pass_right_turn_yield_oncoming_cyclist` | rule not implemented | `GB.JCT.H3_CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 41 | `GB.JCT.H3_CYCLISTS:minor_tight_turn_across_cyclist` | rule not implemented | `GB.JCT.H3_CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 42 | `GB.JCT.H3_CYCLISTS:serious_cut_across_cyclist_left_turn` | rule not implemented | `GB.JCT.H3_CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 43 | `GB.JCT.STOP_SIGN:minor_slow_roll_04mps` | expected behaviour disagrees with rule code | StopSignRule emits Serious for any roll >= 0.2 m/s; ADI judgement call. |
| 44 | `GB.JCT.TURN_FAR_POSITION:pass_position_near_centre` | rule not implemented | `GB.JCT.TURN_FAR_POSITION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 45 | `GB.JCT.TURN_FAR_POSITION:pass_right_turn_pocket` | rule not implemented | `GB.JCT.TURN_FAR_POSITION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 46 | `GB.JCT.TURN_FAR_POSITION:minor_hug_left_kerb_turning_right` | rule not implemented | `GB.JCT.TURN_FAR_POSITION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 47 | `GB.JCT.TURN_FAR_POSITION:serious_nose_over_centre_line` | rule not implemented | `GB.JCT.TURN_FAR_POSITION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 48 | `GB.OVT.DOUBLE_WHITE:pass_hold_behind_25mph_tractor` | rule not implemented | `GB.OVT.DOUBLE_WHITE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 49 | `GB.OVT.DOUBLE_WHITE:pass_7mph_cyclist_safely` | rule not implemented | `GB.OVT.DOUBLE_WHITE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 50 | `GB.OVT.DOUBLE_WHITE:minor_clip_centreline_briefly` | rule not implemented | `GB.OVT.DOUBLE_WHITE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 51 | `GB.OVT.DOUBLE_WHITE:dangerous_overtake_25mph_van_oncoming` | rule not implemented | `GB.OVT.DOUBLE_WHITE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 52 | `GB.OVT.PARKED_GIVE_WAY:pass_wait_for_oncoming_then_pass_parked` | rule not implemented | `GB.OVT.PARKED_GIVE_WAY` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 53 | `GB.OVT.PARKED_GIVE_WAY:pass_clear_road_pass_parked_wide` | rule not implemented | `GB.OVT.PARKED_GIVE_WAY` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 54 | `GB.OVT.PARKED_GIVE_WAY:minor_pass_parked_slightly_tight_08m` | rule not implemented | `GB.OVT.PARKED_GIVE_WAY` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 55 | `GB.OVT.PARKED_GIVE_WAY:serious_force_oncoming_brake_past_parked` | rule not implemented | `GB.OVT.PARKED_GIVE_WAY` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 56 | `GB.OVT.UNSAFE_PLACE:pass_wait_before_blind_bend` | rule not implemented | `GB.OVT.UNSAFE_PLACE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 57 | `GB.OVT.UNSAFE_PLACE:pass_overtake_clear_straight` | rule not implemented | `GB.OVT.UNSAFE_PLACE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 58 | `GB.OVT.UNSAFE_PLACE:minor_brief_peep_near_junction` | rule not implemented | `GB.OVT.UNSAFE_PLACE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 59 | `GB.OVT.UNSAFE_PLACE:dangerous_overtake_brow_oncoming` | rule not implemented | `GB.OVT.UNSAFE_PLACE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 60 | `GB.PARK.DOUBLE_YELLOW:pass_drive_past_double_yellow` | rule not implemented | `GB.PARK.DOUBLE_YELLOW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 61 | `GB.PARK.DOUBLE_YELLOW:pass_wait_at_red_signal_by_double_yellow` | rule not implemented | `GB.PARK.DOUBLE_YELLOW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 62 | `GB.PARK.DOUBLE_YELLOW:minor_pause_3s_on_double_yellow` | rule not implemented | `GB.PARK.DOUBLE_YELLOW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 63 | `GB.PARK.DOUBLE_YELLOW:serious_park_6s_on_double_yellow` | rule not implemented | `GB.PARK.DOUBLE_YELLOW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 64 | `GB.PARK.JUNCTION_10M:pass_park_15m_from_junction` | rule not implemented | `GB.PARK.JUNCTION_10M` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 65 | `GB.PARK.JUNCTION_10M:pass_give_way_at_junction_then_turn` | rule not implemented | `GB.PARK.JUNCTION_10M` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 66 | `GB.PARK.JUNCTION_10M:minor_park_9m_from_junction` | rule not implemented | `GB.PARK.JUNCTION_10M` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 67 | `GB.PARK.JUNCTION_10M:serious_park_4m_from_junction` | rule not implemented | `GB.PARK.JUNCTION_10M` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 68 | `GB.PARK.PAVEMENT:pass_park_parallel_on_road` | rule not implemented | `GB.PARK.PAVEMENT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 69 | `GB.PARK.PAVEMENT:pass_keep_clear_of_kerb_driving` | rule not implemented | `GB.PARK.PAVEMENT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 70 | `GB.PARK.PAVEMENT:minor_clip_kerb_02m_briefly` | rule not implemented | `GB.PARK.PAVEMENT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 71 | `GB.PARK.PAVEMENT:serious_park_half_on_pavement` | rule not implemented | `GB.PARK.PAVEMENT` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 72 | `GB.POS.LANE_FOR_ROUTE:pass_early_right_lane` | rule not implemented | `GB.POS.LANE_FOR_ROUTE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 73 | `GB.POS.LANE_FOR_ROUTE:pass_ahead_in_ahead_lane` | rule not implemented | `GB.POS.LANE_FOR_ROUTE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 74 | `GB.POS.LANE_FOR_ROUTE:minor_wrong_lane_past_arrows` | rule not implemented | `GB.POS.LANE_FOR_ROUTE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 75 | `GB.POS.LANE_FOR_ROUTE:serious_late_swerve_across_car` | rule not implemented | `GB.POS.LANE_FOR_ROUTE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 76 | `GB.RBT.CYCLISTS:pass_hold_behind_roundabout_cyclist` | rule not implemented | `GB.RBT.CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 77 | `GB.RBT.CYCLISTS:pass_yield_at_entry_to_cyclist` | rule not implemented | `GB.RBT.CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 78 | `GB.RBT.CYCLISTS:minor_close_follow_roundabout_cyclist` | rule not implemented | `GB.RBT.CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 79 | `GB.RBT.CYCLISTS:serious_cut_across_cyclist_to_exit` | rule not implemented | `GB.RBT.CYCLISTS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 80 | `GB.RBT.DOUBLE_MINI:pass_yield_both_minis` | rule not implemented | `GB.RBT.DOUBLE_MINI` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 81 | `GB.RBT.DOUBLE_MINI:pass_clear_both_minis` | rule not implemented | `GB.RBT.DOUBLE_MINI` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 82 | `GB.RBT.DOUBLE_MINI:minor_tight_second_mini` | rule not implemented | `GB.RBT.DOUBLE_MINI` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 83 | `GB.RBT.DOUBLE_MINI:serious_cut_off_second_mini` | rule not implemented | `GB.RBT.DOUBLE_MINI` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 84 | `GB.RBT.MINI:pass_slow_clean_arc` | fixture already fixed (un-skip in RuleFixtureTests.cs) | Added 10-degree arc keyframes in R54; remove from KnownMismatches. |
| 85 | `GB.RBT.STAY_IN_LANE:pass_outer_ring_to_left_exit` | rule not implemented | `GB.RBT.STAY_IN_LANE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 86 | `GB.RBT.STAY_IN_LANE:pass_inner_ring_to_right_exit` | rule not implemented | `GB.RBT.STAY_IN_LANE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 87 | `GB.RBT.STAY_IN_LANE:minor_brief_lane_drift_empty_ring` | rule not implemented | `GB.RBT.STAY_IN_LANE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 88 | `GB.RBT.STAY_IN_LANE:serious_cut_across_outer_lane_traffic` | rule not implemented | `GB.RBT.STAY_IN_LANE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 89 | `GB.SIG.HORN:pass_brief_warn_moving` | rule not implemented | `GB.SIG.HORN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 90 | `GB.SIG.HORN:pass_patient_behind_cyclist` | rule not implemented | `GB.SIG.HORN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 91 | `GB.SIG.HORN:minor_stationary_queue_horn` | rule not implemented | `GB.SIG.HORN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 92 | `GB.SIG.HORN:serious_aggressive_pedestrian` | rule not implemented | `GB.SIG.HORN` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 93 | `GB.SIG.MISLEADING:serious_mislead_waiting_car` | expected behaviour disagrees with rule code | Fixture has junctionCentres; SignalCancelRule.cs does not check waiting traffic yet. |
| 94 | `GB.SPD.APPROPRIATE:pass_slow_for_sharp_bend` | rule not implemented | `GB.SPD.APPROPRIATE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 95 | `GB.SPD.APPROPRIATE:pass_slow_past_parked_cars` | rule not implemented | `GB.SPD.APPROPRIATE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 96 | `GB.SPD.APPROPRIATE:minor_brisk_into_bend` | rule not implemented | `GB.SPD.APPROPRIATE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 97 | `GB.SPD.APPROPRIATE:serious_too_fast_tight_bend` | rule not implemented | `GB.SPD.APPROPRIATE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 98 | `GB.SPD.PROGRESS:pass_hold_28_in_30` | rule not implemented | `GB.SPD.PROGRESS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 99 | `GB.SPD.PROGRESS:pass_prompt_roundabout_entry` | rule not implemented | `GB.SPD.PROGRESS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 100 | `GB.SPD.PROGRESS:minor_hesitate_empty_rbt_8s` | rule not implemented | `GB.SPD.PROGRESS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 101 | `GB.SPD.PROGRESS:serious_slow_dual_queue_20s` | rule not implemented | `GB.SPD.PROGRESS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 102 | `GB.SPD.STREET_LIGHTING:pass_29mph_streetlit` | rule not implemented | `GB.SPD.STREET_LIGHTING` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 103 | `GB.SPD.STREET_LIGHTING:pass_slow_before_streetlights` | rule not implemented | `GB.SPD.STREET_LIGHTING` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 104 | `GB.SPD.STREET_LIGHTING:minor_35mph_3s` | rule not implemented | `GB.SPD.STREET_LIGHTING` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 105 | `GB.SPD.STREET_LIGHTING:serious_42mph_sustained` | rule not implemented | `GB.SPD.STREET_LIGHTING` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 106 | `GB.SPD.VARIABLE:pass_49mph_under_50_gantry` | rule not implemented | `GB.SPD.VARIABLE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 107 | `GB.SPD.VARIABLE:pass_step_down_to_40` | rule not implemented | `GB.SPD.VARIABLE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 108 | `GB.SPD.VARIABLE:minor_54mph_brief_in_50` | rule not implemented | `GB.SPD.VARIABLE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 109 | `GB.SPD.VARIABLE:dangerous_68mph_50_gantry_queue` | rule not implemented | `GB.SPD.VARIABLE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 110 | `GB.SPD.WORKS_TEMP:pass_39mph_in_40_works` | rule not implemented | `GB.SPD.WORKS_TEMP` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 111 | `GB.SPD.WORKS_TEMP:pass_50mph_in_50_works` | rule not implemented | `GB.SPD.WORKS_TEMP` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 112 | `GB.SPD.WORKS_TEMP:minor_45mph_in_40_works` | rule not implemented | `GB.SPD.WORKS_TEMP` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 113 | `GB.SPD.WORKS_TEMP:serious_55mph_in_40_works` | rule not implemented | `GB.SPD.WORKS_TEMP` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 114 | `GB.TL.CLEAR_JUNCTION:pass_wait_when_exit_blocked` | rule not implemented | `GB.TL.CLEAR_JUNCTION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 115 | `GB.TL.CLEAR_JUNCTION:pass_cross_when_exit_clears` | rule not implemented | `GB.TL.CLEAR_JUNCTION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 116 | `GB.TL.CLEAR_JUNCTION:minor_pause_inside_junction_4s` | rule not implemented | `GB.TL.CLEAR_JUNCTION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 117 | `GB.TL.CLEAR_JUNCTION:serious_block_cross_traffic_on_red` | rule not implemented | `GB.TL.CLEAR_JUNCTION` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 118 | `GB.TL.FILTER_ARROW:pass_right_on_right_filter` | rule not implemented | `GB.TL.FILTER_ARROW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 119 | `GB.TL.FILTER_ARROW:pass_wait_ahead_during_left_filter` | rule not implemented | `GB.TL.FILTER_ARROW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 120 | `GB.TL.FILTER_ARROW:minor_creep_over_line_wrong_filter` | rule not implemented | `GB.TL.FILTER_ARROW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 121 | `GB.TL.FILTER_ARROW:serious_drive_straight_on_left_filter` | rule not implemented | `GB.TL.FILTER_ARROW` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 122 | `GB.VRU.PASS_HORSE:pass_8mph_25m_wide` | rule not implemented | `GB.VRU.PASS_HORSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 123 | `GB.VRU.PASS_HORSE:pass_wait_behind_horse` | rule not implemented | `GB.VRU.PASS_HORSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 124 | `GB.VRU.PASS_HORSE:minor_11mph_wide` | rule not implemented | `GB.VRU.PASS_HORSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 125 | `GB.VRU.PASS_HORSE:dangerous_25mph_close` | rule not implemented | `GB.VRU.PASS_HORSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 126 | `GB.VRU.PASS_PEDESTRIAN:pass_15mph_22m_wide` | fixture already fixed (un-skip in RuleFixtureTests.cs) | Lateral offset widened to 3.1 m in R58; remove from KnownMismatches. |
| 127 | `GB.VRU.PASS_PEDESTRIAN:minor_22mph_21m_wide` | fixture already fixed (un-skip in RuleFixtureTests.cs) | Lateral offset widened to 3.0 m in R58; remove from KnownMismatches. |
| 128 | `GB.WX.FOG_LIGHTS_MISUSE:pass_fog_lights_off_clear_road` | rule not implemented | `GB.WX.FOG_LIGHTS_MISUSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 129 | `GB.WX.FOG_LIGHTS_MISUSE:pass_fog_lights_on_dense_fog` | rule not implemented | `GB.WX.FOG_LIGHTS_MISUSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 130 | `GB.WX.FOG_LIGHTS_MISUSE:minor_fog_lights_on_12s_clear` | rule not implemented | `GB.WX.FOG_LIGHTS_MISUSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 131 | `GB.WX.FOG_LIGHTS_MISUSE:serious_fog_lights_on_25s_clear` | rule not implemented | `GB.WX.FOG_LIGHTS_MISUSE` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 132 | `GB.WX.LIGHTS_REDUCED_VIS:pass_dipped_on_at_night` | rule not implemented | `GB.WX.LIGHTS_REDUCED_VIS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 133 | `GB.WX.LIGHTS_REDUCED_VIS:pass_dipped_on_in_rain` | rule not implemented | `GB.WX.LIGHTS_REDUCED_VIS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 134 | `GB.WX.LIGHTS_REDUCED_VIS:minor_lights_off_in_dusk_rain` | rule not implemented | `GB.WX.LIGHTS_REDUCED_VIS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 135 | `GB.WX.LIGHTS_REDUCED_VIS:serious_lights_off_at_night` | rule not implemented | `GB.WX.LIGHTS_REDUCED_VIS` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 136 | `GB.XNG.PARALLEL:pass_stop_for_cyclist` | rule not implemented | `GB.XNG.PARALLEL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 137 | `GB.XNG.PARALLEL:pass_wait_both_clear` | rule not implemented | `GB.XNG.PARALLEL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 138 | `GB.XNG.PARALLEL:minor_creep_while_cyclist_waits` | rule not implemented | `GB.XNG.PARALLEL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 139 | `GB.XNG.PARALLEL:dangerous_pass_close_to_cyclist` | rule not implemented | `GB.XNG.PARALLEL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 140 | `GB.XNG.SCHOOL_PATROL:pass_stop_3m_before_patrol` | rule not implemented | `GB.XNG.SCHOOL_PATROL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 141 | `GB.XNG.SCHOOL_PATROL:pass_wait_until_children_clear` | rule not implemented | `GB.XNG.SCHOOL_PATROL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 142 | `GB.XNG.SCHOOL_PATROL:minor_edge_before_patrol_clears` | rule not implemented | `GB.XNG.SCHOOL_PATROL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 143 | `GB.XNG.SCHOOL_PATROL:serious_pass_raised_sign` | rule not implemented | `GB.XNG.SCHOOL_PATROL` has no runner registered in `RuleFixtureTests.cs` `Runners`. |
| 144 | `GB.XNG.ZEBRA:serious_fail_to_stop_person_on_zebra` | fixture already fixed (un-skip in RuleFixtureTests.cs) | Pedestrian is already >= 1.7 m from car body (x=-2.6); remove from KnownMismatches. |
| 145 | `GB.XNG.ZIGZAG_OVERTAKE:minor_overtake_moving_car_near_zigzag_entry` | expected behaviour disagrees with rule code | Rule has single Serious tier; fixture expects Driving. |
