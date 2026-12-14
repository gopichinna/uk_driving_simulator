# Highway Code Coverage Map (R80.2)

Maps all 307 numbered Highway Code rules (`content/countries/gb/hc_rules.json`) and 8 annexes to lessons, scenarios, cards, signs, and theory questions.

## Summary by section

| Section | Rules | Driven | Taught | Theory only | None | Cards | Signs | Theory Qs (Before -> After R80.3) | Priority |
|---|---:|---:|---:|---:|---:|---:|---:|---|---|
| Rules for pedestrians (1 to 35) | 35 | 0 | 15 | 4 | 16 | 9 | 3 | 80 -> 90 | low |
| Rules for users of powered wheelchairs and mobility scooters (36 to 46) | 11 | 0 | 0 | 2 | 9 | 0 | 0 | 0 -> 4 | low |
| Rules about animals (47 to 58) | 12 | 0 | 1 | 3 | 8 | 1 | 0 | 2 -> 6 | low |
| Rules for cyclists (59 to 82) | 24 | 0 | 0 | 12 | 12 | 0 | 0 | 5 -> 19 | low |
| Rules for motorcyclists (83 to 88) | 6 | 0 | 1 | 0 | 5 | 1 | 0 | 1 -> 1 | low |
| Rules for drivers and motorcyclists (89 to 102) | 14 | 0 | 10 | 4 | 0 | 7 | 1 | 2 -> 36 | high |
| General rules, techniques and advice for all drivers and riders (103 to 158) | 56 | 8 | 23 | 25 | 0 | 12 | 15 | 563 -> 639 | high |
| Using the road (159 to 203) | 45 | 18 | 19 | 8 | 0 | 19 | 18 | 470 -> 510 | high |
| Road users requiring extra care (204 to 225) | 22 | 2 | 13 | 7 | 0 | 5 | 11 | 106 -> 122 | high |
| Driving in adverse weather conditions (226 to 237) | 12 | 0 | 11 | 1 | 0 | 5 | 5 | 45 -> 51 | high |
| Waiting and parking (238 to 252) | 15 | 1 | 6 | 8 | 0 | 6 | 3 | 58 -> 90 | low |
| Motorways (253 to 274) | 22 | 0 | 15 | 7 | 0 | 0 | 7 | 107 -> 129 | high |
| Breakdowns and incidents (275 to 287) | 13 | 0 | 8 | 5 | 0 | 5 | 1 | 10 -> 34 | high |
| Road works, level crossings and tramways (288 to 307) | 20 | 0 | 10 | 10 | 0 | 5 | 6 | 85 -> 109 | high |
| **Total** | **307** | **29** | **132** | **96** | **50** | **75** | **70** | **1534 -> 1840** | — |

## Rules that cannot be taught by driving in this game

The 3D driving simulator judges live road-craft (speed, lane choice, signals, following gaps, junctions, crossings, roundabouts, motorways, parked hazards). The following areas cannot be judged inside a driving scene and must be taught through knowledge cards (`knowledge_cards.json`), revision sheets (`content/revision/`), and theory questions:

- **Documents, licensing, and penalties** (Rules 97–98, Annexes 2–5 & 8): licence validity, insurance, MOT, learner supervision, penalty points, and new-driver 6-point revocation.
- **Vehicle condition, loading, and towing** (Rules 89–96, 98–102, Annex 6): 1.6 mm tyre tread, 20 m eyesight, medical fitness, alcohol/drugs, child seat airbag rule, towing weights.
- **First aid, collisions, and breakdowns** (Rules 275–287, Annex 7): warning triangles (45 m on ordinary roads, never on motorways), motorway SOS phones, helmet rule, 24-hour police reporting, dangerous-goods orange plates.
- **Level crossings and tramways** (Rules 291–307): railway crossing telephones, user-operated gates, overhead 5.8 m tram wires, wet tram rail slip angles.
- **Animals and severe weather beyond game physics** (Rules 47–58, 214–215, 228–237): restraining pets in cars, passing horses (10 mph / 2 m), snow/ice 10x gap, high-wind lorry turbulence, deep flood water.
- **Detailed parking bays and kerb blips** (Rules 241–252): Blue Badge / EV / loading bays, CPZ hours, kerb loading blips, London pavement parking ban, night parking direction & lights, hill wheel angles.
- **In-cab driver conduct** (Rules 122–123, 148–150): handheld mobile phone ban, setting sat-nav before moving, no coasting, switching off engine when parked.

## Per-rule coverage

| # | Status | Topic | App Rules | Lessons | Scenarios | Cards | Signs | Theory Qs (Before -> After) |
|---:|---|---|---|---|---|---|---|---:|
| 1 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_1 | — | 1 -> 1 |
| 2 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_2 | — | 1 -> 1 |
| 3 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_3 | — | 1 -> 1 |
| 4 | taught | vulnerable_road_users | GB.PRK.SCOTLAND_PAVEMENT | — | — | — | — | 0 -> 4 |
| 5 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 6 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 7 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_7 | — | 1 -> 1 |
| 8 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_8 | — | 1 -> 1 |
| 9 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 10 | taught | vulnerable_road_users | GB.BUS.ONLY_ROADS, GB.PRK.SCOTLAND_PAVEMENT | — | — | — | — | 31 -> 35 |
| 11 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 12 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_12 | — | 1 -> 1 |
| 13 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_13 | — | 1 -> 1 |
| 14 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 15 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 16 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 17 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 18 | taught | vulnerable_road_users | — | — | — | — | GB.SIGN.PED_RED_MAN | 2 -> 2 |
| 19 | taught | vulnerable_road_users | — | — | — | — | GB.SIGN.PED_GREEN_MAN | 2 -> 2 |
| 20 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 21 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_21 | — | 1 -> 1 |
| 22 | taught | vulnerable_road_users | GB.BUS.ONLY_ROADS | — | — | — | — | 31 -> 31 |
| 23 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 24 | taught | vulnerable_road_users | — | — | — | — | GB.SIGN.PUFFIN_WAIT_BOX | 2 -> 2 |
| 25 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_25 | — | 1 -> 1 |
| 26 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 27 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 28 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 29 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 30 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 31 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 32 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 33 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 34 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 35 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 36 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 37 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 38 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 39 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 40 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 41 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 42 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 43 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 44 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 45 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 46 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 47 | taught | other_types_of_vehicle | — | — | — | kc_load_animals_in_car | — | 0 -> 2 |
| 48 | none | other_types_of_vehicle | — | — | — | — | — | 0 -> 0 |
| 49 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 50 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 51 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 52 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 53 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 54 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 55 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 56 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 57 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 58 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 59 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 60 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 61 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 62 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 63 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 64 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 65 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 66 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 67 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 68 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 69 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 70 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 71 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 72 | theory_only | vulnerable_road_users | — | — | — | — | — | 1 -> 1 |
| 73 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 74 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 75 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 76 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 77 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 78 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 79 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 80 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 81 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 82 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 83 | taught | vulnerable_road_users | — | — | — | kc_r100_rule_83 | — | 1 -> 1 |
| 84 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 85 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 86 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 87 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 88 | none | vulnerable_road_users | — | — | — | — | — | 0 -> 0 |
| 89 | taught | safety_and_your_vehicle | — | — | — | kc_veh_tyres_tread | — | 0 -> 2 |
| 90 | taught | alertness | — | — | — | kc_veh_fitness_dvla | — | 0 -> 2 |
| 91 | taught | alertness | GB.DRV.FATIGUE | — | — | — | GB.SIGN.MWY_SERVICES_AHEAD | 2 -> 2 |
| 92 | taught | alertness | — | — | — | kc_veh_eyesight_20m | — | 0 -> 2 |
| 93 | theory_only | alertness | — | — | — | — | — | 0 -> 2 |
| 94 | theory_only | alertness | — | — | — | — | — | 0 -> 2 |
| 95 | taught | attitude | GB.DRV.DRINK_DRUGS | — | — | kc_veh_alcohol_drugs | — | 0 -> 4 |
| 96 | taught | attitude | GB.DRV.DRINK_DRUGS | — | — | — | — | 0 -> 4 |
| 97 | taught | documents | — | — | — | kc_doc_licence_insurance_mot | — | 0 -> 2 |
| 98 | taught | vehicle_loading | — | — | — | kc_load_towing_limits | — | 0 -> 2 |
| 99 | taught | safety_and_your_vehicle | GB.DRV.SEATBELT | — | — | kc_veh_seatbelts_children | — | 0 -> 4 |
| 100 | taught | safety_and_your_vehicle | GB.DRV.SEATBELT | — | — | — | — | 0 -> 4 |
| 101 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 102 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 103 | driven | rules_of_the_road | GB.SIG.MISLEADING, GB.SIG.TIMELY | — | — | GB.SIG.TIMELY, GB.SIG.MISLEADING | GB.SIGN.NO_ENTRY | 16 -> 16 |
| 104 | theory_only | alertness | — | — | — | — | — | 0 -> 2 |
| 105 | taught | rules_of_the_road | GB.XNG.SCHOOL_PATROL | — | — | — | — | 8 -> 8 |
| 106 | taught | rules_of_the_road | — | — | — | — | GB.SIGN.POLICE_BECKON_FRONT, GB.SIGN.POLICE_BECKON_SIDE, GB.SIGN.POLICE_STOP_BOTH... | 12 -> 12 |
| 107 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 108 | taught | rules_of_the_road | — | — | — | — | GB.SIGN.TRAFFIC_OFFICER_STOP | 2 -> 2 |
| 109 | theory_only | road_and_traffic_signs | — | — | — | — | — | 0 -> 2 |
| 110 | taught | attitude | GB.SIG.HEADLIGHT_FLASH | — | — | — | — | 1 -> 4 |
| 111 | taught | alertness | GB.SIG.HEADLIGHT_FLASH | — | — | — | — | 0 -> 3 |
| 112 | taught | attitude | GB.SIG.HORN | — | — | — | — | 0 -> 2 |
| 113 | taught | safety_and_your_vehicle | GB.WX.HEADLIGHTS_NIGHT, GB.WX.LIGHTS_REDUCED_VIS | — | — | GB.WX.LIGHTS_REDUCED_VIS | — | 7 -> 7 |
| 114 | taught | attitude | GB.WX.NO_DAZZLE | — | — | — | — | 2 -> 2 |
| 115 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 116 | theory_only | incidents_accidents_emergencies | — | — | — | — | — | 0 -> 2 |
| 117 | theory_only | vehicle_handling | — | — | — | — | — | 0 -> 2 |
| 118 | theory_only | vehicle_handling | — | — | — | — | — | 0 -> 2 |
| 119 | theory_only | vehicle_handling | — | — | — | — | — | 0 -> 2 |
| 120 | theory_only | vehicle_handling | — | — | — | — | — | 0 -> 2 |
| 121 | theory_only | vehicle_handling | — | — | — | — | — | 0 -> 2 |
| 122 | taught | vehicle_handling | — | — | — | kc_cond_coasting_idling | — | 0 -> 2 |
| 123 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 124 | driven | rules_of_the_road | GB.SPD.BUILT_UP, GB.SPD.NATIONAL_LIMIT, GB.SPD.OVER_LIMIT, GB.SPD.STREET_LIGHTING, GB.SPD.ZONE_CHANGE | — | — | GB.SPD.OVER_LIMIT, GB.SPD.ZONE_CHANGE | GB.SIGN.NATIONAL_SPEED_LIMIT, GB.SIGN.ROAD_SPEED_ROUNDEL, GB.SIGN.SPEED_10... | 53 -> 53 |
| 125 | taught | safety_margins | GB.SPD.APPROPRIATE | — | — | — | — | 62 -> 62 |
| 126 | driven | safety_margins | GB.GAP.STOPPING_TABLE, GB.GAP.TWO_SECOND, GB.GAP.WET_ICY, GB.TEST.EMERGENCY_STOP, GB.WX.WET_GAP | — | — | GB.GAP.TWO_SECOND, GB.WX.WET_GAP, GB.TEST.EMERGENCY_STOP | — | 34 -> 34 |
| 127 | taught | road_and_traffic_signs | — | — | — | — | GB.SIGN.CENTRE_LINE_BROKEN, GB.SIGN.HAZARD_WARNING_LINE | 5 -> 5 |
| 128 | theory_only | road_and_traffic_signs | — | — | — | — | — | 0 -> 2 |
| 129 | taught | road_and_traffic_signs | GB.OVT.DOUBLE_WHITE | — | — | — | GB.SIGN.DOUBLE_WHITE_BOTH_SOLID, GB.SIGN.DOUBLE_WHITE_BROKEN_NEAR, GB.SIGN.DOUBLE_WHITE_SOLID_NEAR | 11 -> 11 |
| 130 | taught | road_and_traffic_signs | — | — | — | — | GB.SIGN.CHEVRON_MARKINGS, GB.SIGN.EDGE_LINE_SOLID, GB.SIGN.HATCHED_BROKEN_BORDER... | 10 -> 10 |
| 131 | theory_only | road_and_traffic_signs | — | — | — | — | — | 0 -> 2 |
| 132 | theory_only | road_and_traffic_signs | — | — | — | — | — | 0 -> 2 |
| 133 | driven | rules_of_the_road | GB.OBS.LANE_CHANGE, GB.POS.LANE_FOR_ROUTE | — | — | GB.OBS.LANE_CHANGE | GB.SIGN.LANE_ARROW_AHEAD, GB.SIGN.LANE_ARROW_TURN, GB.SIGN.LANE_DROP_ARROW... | 112 -> 112 |
| 134 | taught | rules_of_the_road | GB.POS.LANE_FOR_ROUTE, GB.WRK.MERGE_IN_TURN | — | — | — | GB.SIGN.TEMP_LANE_CLOSURE | 103 -> 103 |
| 135 | taught | rules_of_the_road | GB.POS.THREE_LANE_SINGLE | — | — | — | — | 0 -> 4 |
| 136 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 137 | driven | rules_of_the_road | GB.POS.DUAL_KEEP_LEFT | — | — | GB.POS.DUAL_KEEP_LEFT | GB.SIGN.END_DUAL_CARRIAGEWAY_ORDER | 12 -> 12 |
| 138 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 139 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 140 | driven | rules_of_the_road | GB.VRU.CYCLE_LANE_BROKEN, GB.VRU.CYCLE_LANE_SOLID | — | — | GB.VRU.CYCLE_LANE_SOLID, GB.VRU.CYCLE_LANE_BROKEN | GB.SIGN.CYCLE_CONTRAFLOW, GB.SIGN.CYCLE_LANE, GB.SIGN.CYCLE_LANE_BROKEN_LINE... | 17 -> 17 |
| 141 | driven | rules_of_the_road | GB.BUS.LANE_HOURS | — | — | GB.BUS.LANE_HOURS | GB.SIGN.BUSES_CYCLES_ONLY, GB.SIGN.BUS_LANE, GB.SIGN.BUS_LANE_SOLID_LINE... | 24 -> 24 |
| 142 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 143 | taught | rules_of_the_road | — | — | — | — | GB.SIGN.ONE_WAY | 2 -> 2 |
| 144 | theory_only | attitude | — | — | — | — | — | 0 -> 2 |
| 145 | taught | rules_of_the_road | GB.PARK.PAVEMENT | — | — | GB.PARK.PAVEMENT | — | 0 -> 4 |
| 146 | taught | hazard_awareness | GB.HAZ.BUS_PULL_OUT, GB.HAZ.PEDESTRIAN_STEP_OUT, GB.HAZ.SIDE_ROAD_PULL_OUT | — | — | GB.HAZ.PEDESTRIAN_STEP_OUT, GB.HAZ.SIDE_ROAD_PULL_OUT, GB.HAZ.BUS_PULL_OUT | — | 14 -> 16 |
| 147 | theory_only | attitude | — | — | — | — | — | 0 -> 2 |
| 148 | theory_only | alertness | — | — | — | — | — | 0 -> 2 |
| 149 | taught | alertness | GB.DRV.PHONE | — | — | kc_cond_phones_and_focus | — | 0 -> 2 |
| 150 | taught | safety_and_your_vehicle | GB.DRV.ASSIST_SYSTEMS | — | — | — | — | 0 -> 2 |
| 151 | theory_only | hazard_awareness | — | — | — | — | — | 0 -> 2 |
| 152 | theory_only | hazard_awareness | — | — | — | — | — | 0 -> 2 |
| 153 | driven | hazard_awareness | GB.CALM.SPEED_HUMPS | — | — | — | — | 0 -> 2 |
| 154 | taught | hazard_awareness | GB.RUR.COUNTRY_BENDS | — | — | — | — | 18 -> 18 |
| 155 | taught | rules_of_the_road | GB.RUR.SINGLE_TRACK | — | — | — | GB.SIGN.STEEP_HILL_DOWN, GB.SIGN.STEEP_HILL_UP | 21 -> 21 |
| 156 | taught | rules_of_the_road | GB.RUR.SINGLE_TRACK | — | — | — | GB.SIGN.PASSING_PLACE_AHEAD, GB.SIGN.PASSING_PLACE_WHITE, GB.SIGN.SINGLE_TRACK_ROAD | 17 -> 17 |
| 157 | theory_only | other_types_of_vehicle | — | — | — | — | — | 0 -> 2 |
| 158 | theory_only | other_types_of_vehicle | — | — | — | — | — | 0 -> 2 |
| 159 | taught | alertness | GB.OBS.MOVE_OFF_CHECKS | — | — | — | — | 0 -> 2 |
| 160 | driven | rules_of_the_road | GB.POS.AFTER_TURN, GB.POS.KEEP_LEFT | — | — | GB.POS.KEEP_LEFT | GB.SIGN.KEEP_LEFT | 28 -> 28 |
| 161 | taught | alertness | GB.OBS.MSM | — | — | — | — | 0 -> 2 |
| 162 | taught | hazard_awareness | GB.OVT.PARKED_GIVE_WAY | — | — | GB.OVT.PARKED_GIVE_WAY | — | 0 -> 2 |
| 163 | driven | hazard_awareness | GB.HAZ.CAR_DOOR_OPENS, GB.HAZ.CYCLIST_PASS_PARKED, GB.OVT.PARKED_GIVE_WAY, GB.VRU.PASS_CYCLIST, GB.VRU.PASS_HORSE, GB.VRU.PASS_PEDESTRIAN | — | — | GB.VRU.PASS_CYCLIST, GB.VRU.PASS_PEDESTRIAN, GB.OVT.PARKED_GIVE_WAY... | GB.SIGN.GIVE_WAY_ONCOMING | 58 -> 62 |
| 164 | theory_only | hazard_awareness | — | — | — | — | — | 0 -> 2 |
| 165 | taught | hazard_awareness | GB.OVT.DOUBLE_WHITE, GB.OVT.INTO_LANE, GB.OVT.NO_OVERTAKING | — | — | — | — | 19 -> 19 |
| 166 | taught | hazard_awareness | GB.OVT.UNSAFE_PLACE | — | — | — | — | 15 -> 15 |
| 167 | taught | hazard_awareness | GB.OVT.UNSAFE_PLACE | — | — | — | GB.SIGN.NO_OVERTAKING | 18 -> 18 |
| 168 | taught | attitude | GB.GAP.CUT_IN | — | — | — | — | 0 -> 2 |
| 169 | theory_only | attitude | — | — | — | — | — | 0 -> 2 |
| 170 | driven | vulnerable_road_users | GB.JCT.EMERGE_LOOK, GB.JCT.H2_PEDESTRIANS | — | — | GB.JCT.H2_PEDESTRIANS | GB.SIGN.CROSSROADS_AHEAD, GB.SIGN.JUNCTION_ON_BEND, GB.SIGN.SIDE_ROAD_LEFT... | 21 -> 21 |
| 171 | driven | rules_of_the_road | GB.JCT.STOP_SIGN | — | — | GB.JCT.STOP_SIGN | GB.SIGN.PLATE_STOP_100YDS, GB.SIGN.STOP, GB.SIGN.STOP_LINE_SOLID... | 14 -> 14 |
| 172 | driven | rules_of_the_road | GB.HAZ.SIDE_ROAD_PULL_OUT, GB.JCT.GIVE_WAY, GB.RBT.GIVE_WAY_RIGHT | — | — | GB.RBT.GIVE_WAY_RIGHT, GB.JCT.GIVE_WAY, GB.HAZ.SIDE_ROAD_PULL_OUT | GB.SIGN.GIVE_WAY, GB.SIGN.GIVE_WAY_LINE_BROKEN, GB.SIGN.GIVE_WAY_TRIANGLE_MARKING... | 46 -> 46 |
| 173 | taught | rules_of_the_road | GB.JCT.DUAL_CROSS | — | — | — | — | 0 -> 2 |
| 174 | driven | rules_of_the_road | GB.JCT.BOX | — | — | GB.JCT.BOX | GB.SIGN.BOX_JUNCTION_YELLOW, GB.SIGN.KEEP_CLEAR_WHITE | 10 -> 10 |
| 175 | driven | road_and_traffic_signs | GB.TL.AMBER, GB.TL.RED | — | — | GB.TL.RED, GB.TL.AMBER | GB.SIGN.CYCLE_TRAFFIC_LIGHT, GB.SIGN.LIGHT_AMBER, GB.SIGN.LIGHT_GREEN... | 34 -> 34 |
| 176 | driven | road_and_traffic_signs | GB.JCT.UNMARKED, GB.TL.CLEAR_JUNCTION, GB.TL.NO_TURN_ON_RED, GB.TL.RED | — | — | GB.TL.RED | GB.SIGN.SIGNALS_NOT_IN_USE | 34 -> 34 |
| 177 | taught | road_and_traffic_signs | GB.TL.FILTER_ARROW | — | — | — | GB.SIGN.LIGHT_GREEN_ARROW | 2 -> 2 |
| 178 | driven | vulnerable_road_users | GB.TL.ASL | — | — | GB.TL.ASL | GB.SIGN.ASL_CYCLE_BOX | 9 -> 9 |
| 179 | taught | rules_of_the_road | GB.JCT.TURN_FAR_POSITION | — | — | — | — | 7 -> 7 |
| 180 | driven | rules_of_the_road | GB.JCT.TURN_FAR_GAP, GB.JCT.TURN_FAR_POSITION | — | — | GB.JCT.TURN_FAR_GAP | — | 8 -> 8 |
| 181 | taught | rules_of_the_road | GB.JCT.OPPOSITE_RIGHT | — | — | — | — | 0 -> 2 |
| 182 | driven | rules_of_the_road | GB.JCT.TURN_NEAR | — | — | GB.JCT.TURN_NEAR | — | 10 -> 10 |
| 183 | driven | rules_of_the_road | GB.JCT.TURN_NEAR | — | — | GB.JCT.TURN_NEAR | — | 9 -> 9 |
| 184 | taught | rules_of_the_road | — | — | — | — | GB.SIGN.ROUNDABOUT_AHEAD | 4 -> 4 |
| 185 | driven | rules_of_the_road | GB.RBT.GIVE_WAY, GB.RBT.GIVE_WAY_RIGHT, GB.RBT.WRONG_WAY | — | — | GB.RBT.GIVE_WAY_RIGHT, GB.RBT.WRONG_WAY | — | 22 -> 22 |
| 186 | driven | rules_of_the_road | GB.RBT.APPROACH_LANE, GB.RBT.CYCLISTS, GB.RBT.SIGNAL_APPROACH, GB.RBT.SIGNAL_EXIT, GB.RBT.STAY_IN_LANE, GB.RBT.WRONG_WAY | — | — | GB.RBT.APPROACH_LANE, GB.RBT.STAY_IN_LANE, GB.RBT.SIGNAL_APPROACH... | GB.SIGN.ROUNDABOUT_MAP_GREEN, GB.SIGN.ROUNDABOUT_MAP_WHITE | 25 -> 25 |
| 187 | taught | vulnerable_road_users | GB.RBT.CYCLISTS, GB.RBT.LONG_VEHICLES | — | — | — | — | 4 -> 4 |
| 188 | driven | rules_of_the_road | GB.RBT.MINI | — | — | GB.RBT.MINI | GB.SIGN.MINI_ROUNDABOUT_MARKING, GB.SIGN.MINI_ROUNDABOUT_ORDER, GB.SIGN.MINI_ROUNDABOUT_WARNING | 17 -> 17 |
| 189 | taught | rules_of_the_road | GB.RBT.DOUBLE_MINI | — | — | — | — | 0 -> 4 |
| 190 | taught | rules_of_the_road | GB.RBT.DOUBLE_MINI | — | — | — | — | 0 -> 4 |
| 191 | driven | rules_of_the_road | GB.PARK.ZIGZAG, GB.XNG.ZIGZAG_OVERTAKE | — | — | GB.XNG.ZIGZAG_OVERTAKE, GB.PARK.ZIGZAG | GB.SIGN.PED_CROSSING_ZIGZAG | 5 -> 5 |
| 192 | taught | rules_of_the_road | GB.XNG.KEEP_CLEAR | — | — | — | — | 2 -> 2 |
| 193 | theory_only | hazard_awareness | — | — | — | — | — | 0 -> 2 |
| 194 | theory_only | attitude | — | — | — | — | — | 0 -> 2 |
| 195 | driven | vulnerable_road_users | GB.XNG.PARALLEL, GB.XNG.ZEBRA | — | — | GB.XNG.ZEBRA | GB.SIGN.PEDESTRIAN_CROSSING_AHEAD, GB.SIGN.ZEBRA_STRIPES | 13 -> 13 |
| 196 | taught | vulnerable_road_users | GB.XNG.PELICAN_AMBER | — | — | — | — | 6 -> 6 |
| 197 | taught | vulnerable_road_users | GB.XNG.PELICAN_ISLAND | — | — | — | GB.SIGN.PUFFIN_CROSSING_SIGN | 4 -> 4 |
| 198 | taught | vulnerable_road_users | — | — | — | — | GB.SIGN.PEGASUS_CROSSING_SIGN, GB.SIGN.TOUCAN_CROSSING_SIGN | 5 -> 5 |
| 199 | driven | vulnerable_road_users | GB.XNG.LIGHT_CROSSINGS | — | — | GB.XNG.LIGHT_CROSSINGS | — | 21 -> 21 |
| 200 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 201 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 202 | theory_only | alertness | — | — | — | — | — | 0 -> 2 |
| 203 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 204 | taught | vulnerable_road_users | GB.VRU.CHILDREN | — | — | — | — | 6 -> 6 |
| 205 | taught | vulnerable_road_users | GB.HAZ.PEDESTRIAN_STEP_OUT | — | — | GB.HAZ.PEDESTRIAN_STEP_OUT | — | 0 -> 2 |
| 206 | taught | vulnerable_road_users | GB.SCH.CHILD_STEPS_OUT | — | — | — | GB.SIGN.DISABLED_PEDESTRIANS, GB.SIGN.ELDERLY_PEDESTRIANS, GB.SIGN.HOME_ZONE_ENTRY... | 19 -> 19 |
| 207 | taught | vulnerable_road_users | GB.SCH.CHILD_STEPS_OUT, GB.VRU.CHILDREN | — | — | — | — | 10 -> 10 |
| 208 | driven | vulnerable_road_users | GB.SCH.SLOW | — | — | GB.SCH.SLOW | GB.SIGN.PLAYGROUND_AHEAD, GB.SIGN.SCHOOL_CHILDREN, GB.SIGN.SCHOOL_STREET_SIGN | 21 -> 21 |
| 209 | taught | vulnerable_road_users | GB.SCH.SCHOOL_BUS | — | — | — | GB.SIGN.SCHOOL_BUS_PLATE | 2 -> 2 |
| 210 | taught | vulnerable_road_users | GB.XNG.SCHOOL_PATROL | — | — | — | GB.SIGN.PATROL_STOP_LOLLIPOP, GB.SIGN.SCHOOL_PATROL_AHEAD, GB.SIGN.SCHOOL_PATROL_STOP | 8 -> 8 |
| 211 | theory_only | vulnerable_road_users | — | — | — | — | — | 2 -> 2 |
| 212 | taught | vulnerable_road_users | — | — | — | — | GB.SIGN.CYCLE_ROUTE_AHEAD | 2 -> 2 |
| 213 | taught | vulnerable_road_users | GB.HAZ.CYCLIST_PASS_PARKED | — | — | GB.HAZ.CYCLIST_PASS_PARKED | — | 0 -> 2 |
| 214 | taught | vulnerable_road_users | — | — | — | — | GB.SIGN.CATTLE_CROSSING, GB.SIGN.HORSES_PONIES, GB.SIGN.SHEEP_CROSSING... | 9 -> 9 |
| 215 | driven | vulnerable_road_users | GB.VRU.PASS_HORSE | — | — | kc_ani_passing_horses | GB.SIGN.ACCOMPANIED_HORSES | 12 -> 12 |
| 216 | theory_only | attitude | — | — | — | — | — | 0 -> 2 |
| 217 | theory_only | attitude | — | — | — | — | — | 0 -> 2 |
| 218 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 219 | taught | incidents_accidents_emergencies | GB.EMG.AMBER_BEACON, GB.EMG.LET_PASS | — | — | — | GB.SIGN.BEACON_BLUE, GB.SIGN.BEACON_GREEN | 8 -> 8 |
| 220 | taught | vulnerable_road_users | — | — | — | — | GB.SIGN.BEACON_AMBER | 2 -> 2 |
| 221 | theory_only | other_types_of_vehicle | — | — | — | — | — | 0 -> 2 |
| 222 | theory_only | other_types_of_vehicle | — | — | — | — | — | 0 -> 2 |
| 223 | taught | other_types_of_vehicle | GB.BUS.PULLING_OUT, GB.HAZ.BUS_PULL_OUT | — | — | GB.HAZ.BUS_PULL_OUT | GB.SIGN.BUS_STOP_FLAG | 2 -> 2 |
| 224 | theory_only | other_types_of_vehicle | — | — | — | — | — | 0 -> 2 |
| 225 | taught | other_types_of_vehicle | — | — | — | — | GB.SIGN.TUNNEL_AHEAD | 3 -> 3 |
| 226 | taught | safety_margins | GB.WX.LIGHTS_REDUCED_VIS, GB.WX.LOW_VISIBILITY | — | — | GB.WX.LIGHTS_REDUCED_VIS | — | 11 -> 11 |
| 227 | taught | safety_margins | GB.GAP.WET_ICY | — | — | — | GB.SIGN.SLIPPERY_ROAD | 10 -> 10 |
| 228 | taught | vehicle_handling | — | — | — | — | GB.SIGN.ICE_SNOWDRIFT, GB.SIGN.PLATE_ICE_SNOWFLAKE | 4 -> 4 |
| 229 | taught | safety_and_your_vehicle | — | — | — | kc_veh_snow_ice_clear | — | 0 -> 2 |
| 230 | taught | vehicle_handling | GB.GAP.WET_ICY | — | — | kc_wx_snow_ice_control | — | 10 -> 10 |
| 231 | theory_only | vehicle_handling | — | — | — | — | — | 0 -> 2 |
| 232 | taught | vehicle_handling | — | — | — | — | GB.SIGN.SIDE_WINDS | 2 -> 2 |
| 233 | taught | vehicle_handling | — | — | — | kc_wx_high_winds_floods | — | 0 -> 2 |
| 234 | taught | hazard_awareness | — | — | — | — | GB.SIGN.MWY_FOG_ICE_MATRIX | 2 -> 2 |
| 235 | taught | safety_margins | GB.WX.FOG_STOPPING | — | — | — | — | 2 -> 2 |
| 236 | taught | safety_and_your_vehicle | GB.WX.FOG_LIGHTS, GB.WX.FOG_LIGHTS_MISUSE | — | — | GB.WX.FOG_LIGHTS_MISUSE, kc_veh_lights_fog | — | 2 -> 2 |
| 237 | taught | vehicle_handling | — | — | — | — | GB.SIGN.FORD_AHEAD | 2 -> 2 |
| 238 | taught | rules_of_the_road | GB.PARK.DOUBLE_YELLOW, GB.PRK.YELLOW_LINES, GB.SCH.KEEP_CLEAR | — | — | GB.PARK.DOUBLE_YELLOW | GB.SIGN.CPZ_ENTRY, GB.SIGN.DOUBLE_KERB_BLIPS, GB.SIGN.DOUBLE_YELLOW_LINES... | 27 -> 27 |
| 239 | taught | rules_of_the_road | GB.HAZ.CAR_DOOR_OPENS, GB.VRU.DUTCH_REACH | — | — | GB.HAZ.CAR_DOOR_OPENS | GB.SIGN.DISABLED_BAY_MARKING, GB.SIGN.DISABLED_BAY_SIGN, GB.SIGN.EV_CHARGING_BAY... | 14 -> 14 |
| 240 | taught | motorway_rules | GB.PRK.CLEARWAY, GB.PRK.RED_ROUTE | — | — | — | GB.SIGN.DOUBLE_RED_LINES, GB.SIGN.NO_STOPPING_CLEARWAY, GB.SIGN.RED_ROUTE_NO_STOPPING... | 11 -> 11 |
| 241 | taught | rules_of_the_road | — | — | — | kc_park_bays_and_blips | — | 0 -> 2 |
| 242 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 243 | driven | rules_of_the_road | GB.PARK.JUNCTION_10M, GB.PARK.ZIGZAG, GB.PRK.JUNCTION_10M, GB.PRK.SCOTLAND_PAVEMENT, GB.SCH.ENTRANCE_PARK | — | — | GB.PARK.ZIGZAG, GB.PARK.JUNCTION_10M | — | 6 -> 10 |
| 244 | taught | rules_of_the_road | GB.PARK.PAVEMENT, GB.PRK.SCOTLAND_PAVEMENT | — | — | GB.PARK.PAVEMENT, kc_park_pavements_and_hills | — | 0 -> 6 |
| 245 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 246 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 247 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 4 |
| 248 | taught | safety_and_your_vehicle | GB.PRK.NIGHT_FACING | — | — | kc_park_night_lights | — | 0 -> 2 |
| 249 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 250 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 251 | theory_only | safety_and_your_vehicle | — | — | — | — | — | 0 -> 2 |
| 252 | theory_only | vehicle_handling | — | — | — | — | — | 0 -> 2 |
| 253 | taught | motorway_rules | GB.MWY.LEARNERS | — | — | — | GB.SIGN.MOTORWAY_START | 6 -> 6 |
| 254 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 255 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 256 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 257 | taught | motorway_rules | GB.MWY.AMBER_FLASH | — | — | — | GB.SIGN.MWY_AMBER_FLASH, GB.SIGN.MWY_MATRIX_CHANGE_LANE, GB.SIGN.MWY_MATRIX_END... | 11 -> 11 |
| 258 | taught | motorway_rules | GB.MWY.RED_X, GB.MWY.SMART_TYPES | — | — | — | GB.SIGN.LANE_MOVE_WHITE_DIAGONAL, GB.SIGN.LANE_OPEN_GREEN_ARROW, GB.SIGN.MWY_RED_X | 12 -> 12 |
| 259 | taught | motorway_rules | GB.MWY.JOIN | — | — | — | GB.SIGN.MERGE_FROM_LEFT, GB.SIGN.MERGE_INTO_MAIN, GB.SIGN.MWY_LANE_GAIN... | 11 -> 11 |
| 260 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 261 | taught | motorway_rules | GB.MWY.SMART_TYPES, GB.SPD.VARIABLE | — | — | — | GB.SIGN.SMART_MWY_VARIABLE | 7 -> 9 |
| 262 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 263 | taught | motorway_rules | GB.MWY.NO_REVERSE | — | — | — | — | 0 -> 2 |
| 264 | taught | motorway_rules | GB.MWY.KEEP_LEFT | — | — | — | — | 7 -> 7 |
| 265 | taught | motorway_rules | GB.MWY.RIGHT_LANE_LIMITS | — | — | — | — | 4 -> 4 |
| 266 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 267 | taught | motorway_rules | GB.MWY.OVERTAKE_RIGHT | — | — | — | — | 0 -> 2 |
| 268 | taught | motorway_rules | GB.MWY.NO_UNDERTAKE | — | — | — | — | 0 -> 2 |
| 269 | taught | motorway_rules | GB.MWY.HARD_SHOULDER, GB.MWY.SMART_TYPES | — | — | — | — | 7 -> 7 |
| 270 | taught | motorway_rules | GB.MWY.EMERGENCY_AREA, GB.MWY.SMART_TYPES | — | — | — | GB.SIGN.EMERGENCY_REFUGE_AREA, GB.SIGN.HARD_SHOULDER_NO_STOP | 4 -> 4 |
| 271 | taught | motorway_rules | GB.MWY.EMERGENCY_AREA, GB.MWY.NO_STOP | — | — | — | — | 4 -> 4 |
| 272 | theory_only | motorway_rules | — | — | — | — | — | 0 -> 2 |
| 273 | taught | motorway_rules | GB.MWY.LEAVE | — | — | — | GB.SIGN.MOTORWAY_ADVANCE_BLUE, GB.SIGN.MOTORWAY_END, GB.SIGN.MOTORWAY_EXIT_BLUE... | 18 -> 18 |
| 274 | taught | motorway_rules | GB.MWY.LEAVE | — | — | — | — | 16 -> 16 |
| 275 | taught | incidents_accidents_emergencies | GB.BRK.SAFE_PLACE | — | — | — | GB.SIGN.EMERGENCY_PHONE_SIGN | 8 -> 8 |
| 276 | taught | incidents_accidents_emergencies | GB.BRK.NO_TRIANGLE_MWY | — | — | kc_brk_ordinary_triangle | — | 0 -> 2 |
| 277 | taught | incidents_accidents_emergencies | GB.BRK.GO_LEFT, GB.BRK.NO_TRIANGLE_MWY | — | — | kc_brk_motorway_sos | — | 2 -> 4 |
| 278 | taught | incidents_accidents_emergencies | GB.BRK.REJOIN | — | — | — | — | 0 -> 2 |
| 279 | theory_only | incidents_accidents_emergencies | — | — | — | — | — | 0 -> 2 |
| 280 | taught | incidents_accidents_emergencies | GB.BRK.NO_OBSTRUCTION | — | — | — | — | 0 -> 2 |
| 281 | theory_only | incidents_accidents_emergencies | — | — | — | — | — | 0 -> 2 |
| 282 | theory_only | incidents_accidents_emergencies | — | — | — | — | — | 0 -> 2 |
| 283 | taught | incidents_accidents_emergencies | — | — | — | kc_aid_crash_first_steps | — | 0 -> 2 |
| 284 | theory_only | incidents_accidents_emergencies | — | — | — | — | — | 0 -> 2 |
| 285 | taught | incidents_accidents_emergencies | — | — | — | kc_brk_dangerous_goods | — | 0 -> 2 |
| 286 | taught | incidents_accidents_emergencies | — | — | — | kc_brk_report_collision | — | 0 -> 2 |
| 287 | theory_only | incidents_accidents_emergencies | — | — | — | — | — | 0 -> 2 |
| 288 | taught | road_and_traffic_signs | GB.SPD.WORKS_TEMP, GB.WRK.NO_LANE_JUMP | — | — | — | GB.SIGN.CONTRAFLOW_AHEAD, GB.SIGN.CONVOY_NO_OVERTAKING, GB.SIGN.LANE_CLOSED_T_BAR... | 25 -> 25 |
| 289 | taught | road_and_traffic_signs | GB.WRK.WORKS_VEHICLE | — | — | — | — | 7 -> 7 |
| 290 | taught | hazard_awareness | GB.WRK.CONTRAFLOW | — | — | — | — | 2 -> 2 |
| 291 | taught | rules_of_the_road | GB.RUR.LEVEL_CROSSING | — | — | — | GB.SIGN.LC_OPEN_CROSS, GB.SIGN.LC_WITHOUT_BARRIER, GB.SIGN.LC_WITH_BARRIER | 22 -> 22 |
| 292 | taught | rules_of_the_road | — | — | — | — | GB.SIGN.LC_KEEP_CLEAR_BOX | 2 -> 2 |
| 293 | taught | road_and_traffic_signs | GB.RUR.LEVEL_CROSSING | — | — | kc_lx_controlled_lights | GB.SIGN.LC_TWIN_RED_LIGHTS | 22 -> 22 |
| 294 | taught | other_types_of_vehicle | — | — | — | kc_lx_phones_and_gates | — | 0 -> 2 |
| 295 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 296 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 297 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 298 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 299 | taught | incidents_accidents_emergencies | GB.RUR.LC_BREAKDOWN | — | — | kc_lx_breakdown_on_track | GB.SIGN.OVERHEAD_CABLE_PLATE | 2 -> 2 |
| 300 | taught | rules_of_the_road | — | — | — | kc_tram_lanes_and_stops | GB.SIGN.TRAMWAY_CROSSING | 3 -> 3 |
| 301 | taught | hazard_awareness | — | — | — | kc_tram_tracks_and_wires | — | 0 -> 2 |
| 302 | theory_only | rules_of_the_road | — | — | — | — | — | 0 -> 2 |
| 303 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 304 | theory_only | vulnerable_road_users | — | — | — | — | — | 0 -> 2 |
| 305 | theory_only | other_types_of_vehicle | — | — | — | — | — | 0 -> 2 |
| 306 | theory_only | hazard_awareness | — | — | — | — | — | 0 -> 2 |
| 307 | theory_only | other_types_of_vehicle | — | — | — | — | — | 0 -> 2 |

- **R114.1 keyword index:** `content/countries/gb/hc_hub.json` (+ `en-XA`) `indexSubEntries` covers **42** A–Z topics.
