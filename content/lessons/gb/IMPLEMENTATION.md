# Lesson Rule Implementation Report

Generated from `content/lessons/gb/*.json` and `content/countries/gb/rules.yaml`.
- ✅ = implemented in `core/Rules.Core`
- ⏳ = planned (not yet implemented in `core/Rules.Core`)

| Order | Lesson | Rule ID | Status |
|---|---|---|---|
| 1 | Keeping left and the controls | `GB.POS.KEEP_LEFT` | ✅ |
| 1 | Keeping left and the controls | `GB.SPD.OVER_LIMIT` | ✅ |
| 1 | Keeping left and the controls | `GB.POS.DUAL_KEEP_LEFT` | ⏳ |
| 2 | Pulling away and MSM | `GB.OBS.MOVE_OFF_CHECKS` | ⏳ |
| 2 | Pulling away and MSM | `GB.SIG.TIMELY` | ✅ |
| 2 | Pulling away and MSM | `GB.OBS.MSM` | ⏳ |
| 3 | Speed limits | `GB.SPD.OVER_LIMIT` | ✅ |
| 3 | Speed limits | `GB.SPD.APPROPRIATE` | ⏳ |
| 3 | Speed limits | `GB.SCH.SLOW` | ✅ |
| 3 | Speed limits | `GB.GAP.TWO_SECOND` | ✅ |
| 4 | Give way at T-junctions | `GB.JCT.GIVE_WAY` | ✅ |
| 4 | Give way at T-junctions | `GB.JCT.STOP_SIGN` | ✅ |
| 4 | Give way at T-junctions | `GB.JCT.EMERGE_LOOK` | ⏳ |
| 4 | Give way at T-junctions | `GB.JCT.TURN_FAR_GAP` | ✅ |
| 5 | Pedestrians at junctions (H2) | `GB.JCT.H2_PEDESTRIANS` | ✅ |
| 5 | Pedestrians at junctions (H2) | `GB.SIG.TIMELY` | ✅ |
| 5 | Pedestrians at junctions (H2) | `GB.JCT.GIVE_WAY` | ✅ |
| 6 | Road position after turning | `GB.POS.AFTER_TURN` | ⏳ |
| 6 | Road position after turning | `GB.POS.KEEP_LEFT` | ✅ |
| 6 | Road position after turning | `GB.JCT.TURN_NEAR` | ✅ |
| 6 | Road position after turning | `GB.JCT.TURN_FAR_POSITION` | ⏳ |
| 6 | Road position after turning | `GB.JCT.TURN_FAR_GAP` | ✅ |
| 7 | Traffic lights and amber | `GB.TL.RED` | ✅ |
| 7 | Traffic lights and amber | `GB.TL.AMBER` | ✅ |
| 7 | Traffic lights and amber | `GB.TL.RED_AMBER` | ✅ |
| 7 | Traffic lights and amber | `GB.TL.NO_TURN_ON_RED` | ⏳ |
| 7 | Traffic lights and amber | `GB.SIG.TIMELY` | ✅ |
| 8 | Advanced stop lines | `GB.TL.ASL` | ✅ |
| 8 | Advanced stop lines | `GB.TL.RED` | ✅ |
| 8 | Advanced stop lines | `GB.TL.AMBER` | ✅ |
| 8 | Advanced stop lines | `GB.TL.RED_AMBER` | ✅ |
| 8 | Advanced stop lines | `GB.VRU.PASS_CYCLIST` | ✅ |
| 8 | Advanced stop lines | `GB.JCT.H3_CYCLISTS` | ⏳ |
| 9 | Zebra crossings and zig-zags | `GB.XNG.ZEBRA` | ✅ |
| 9 | Zebra crossings and zig-zags | `GB.XNG.KEEP_CLEAR` | ⏳ |
| 9 | Zebra crossings and zig-zags | `GB.XNG.ZIGZAG_OVERTAKE` | ✅ |
| 10 | Box junctions | `GB.JCT.BOX` | ✅ |
| 10 | Box junctions | `GB.TL.CLEAR_JUNCTION` | ⏳ |
| 10 | Box junctions | `GB.JCT.TURN_FAR_GAP` | ✅ |
| 11 | Roundabout priority | `GB.RBT.GIVE_WAY_RIGHT` | ✅ |
| 11 | Roundabout priority | `GB.RBT.WRONG_WAY` | ✅ |
| 12 | Roundabout lanes and signals | `GB.RBT.APPROACH_LANE` | ✅ |
| 12 | Roundabout lanes and signals | `GB.RBT.SIGNAL_APPROACH` | ✅ |
| 12 | Roundabout lanes and signals | `GB.RBT.SIGNAL_EXIT` | ✅ |
| 13 | Staying in lane on roundabouts | `GB.RBT.STAY_IN_LANE` | ✅ |
| 13 | Staying in lane on roundabouts | `GB.RBT.SIGNAL_EXIT` | ✅ |
| 13 | Staying in lane on roundabouts | `GB.OBS.LANE_CHANGE` | ✅ |
| 13 | Staying in lane on roundabouts | `GB.RBT.GIVE_WAY_RIGHT` | ✅ |
| 14 | Cyclists on roundabouts | `GB.RBT.CYCLISTS` | ⏳ |
| 14 | Cyclists on roundabouts | `GB.RBT.GIVE_WAY_RIGHT` | ✅ |
| 14 | Cyclists on roundabouts | `GB.VRU.PASS_CYCLIST` | ✅ |
| 15 | Overtaking cyclists | `GB.VRU.PASS_CYCLIST` | ✅ |
| 15 | Overtaking cyclists | `GB.POS.KEEP_LEFT` | ✅ |
| 15 | Overtaking cyclists | `GB.OBS.LANE_CHANGE` | ✅ |
| 15 | Overtaking cyclists | `GB.SIG.TIMELY` | ✅ |
| 16 | Following distance in town | `GB.GAP.TWO_SECOND` | ✅ |
| 16 | Following distance in town | `GB.SPD.OVER_LIMIT` | ✅ |
| 16 | Following distance in town | `GB.TL.RED` | ✅ |
| 17 | Dual carriageway lane discipline | `GB.POS.DUAL_KEEP_LEFT` | ⏳ |
| 17 | Dual carriageway lane discipline | `GB.OBS.LANE_CHANGE` | ✅ |
| 17 | Dual carriageway lane discipline | `GB.SIG.TIMELY` | ✅ |
| 17 | Dual carriageway lane discipline | `GB.SPD.OVER_LIMIT` | ✅ |
| 18 | The two-second rule at speed | `GB.GAP.TWO_SECOND` | ✅ |
| 18 | The two-second rule at speed | `GB.SPD.OVER_LIMIT` | ✅ |
| 18 | The two-second rule at speed | `GB.POS.DUAL_KEEP_LEFT` | ⏳ |
| 19 | Mock driving test | `GB.POS.KEEP_LEFT` | ✅ |
| 19 | Mock driving test | `GB.POS.LANE_FOR_ROUTE` | ⏳ |
| 19 | Mock driving test | `GB.SIG.TIMELY` | ✅ |
| 19 | Mock driving test | `GB.SPD.OVER_LIMIT` | ✅ |
| 19 | Mock driving test | `GB.GAP.TWO_SECOND` | ✅ |
| 20 | Roads near the test centre | `GB.POS.KEEP_LEFT` | ✅ |
| 20 | Roads near the test centre | `GB.POS.LANE_FOR_ROUTE` | ⏳ |
| 20 | Roads near the test centre | `GB.SIG.TIMELY` | ✅ |
| 20 | Roads near the test centre | `GB.SPD.OVER_LIMIT` | ✅ |
| 20 | Roads near the test centre | `GB.GAP.TWO_SECOND` | ✅ |
| 20 | Roads near the test centre | `GB.SCH.SLOW` | ✅ |
| 20 | Roads near the test centre | `GB.JCT.STOP_SIGN` | ✅ |
| 21 | Night driving and headlights | `GB.WX.HEADLIGHTS_NIGHT` | ⏳ |
| 21 | Night driving and headlights | `GB.WX.NO_DAZZLE` | ⏳ |
| 21 | Night driving and headlights | `GB.SPD.OVER_LIMIT` | ✅ |
| 21 | Night driving and headlights | `GB.OBS.LANE_CHANGE` | ✅ |
| 21 | Night driving and headlights | `GB.POS.DUAL_KEEP_LEFT` | ⏳ |
| 22 | Rain and stopping distances | `GB.GAP.WET_ICY` | ⏳ |
| 22 | Rain and stopping distances | `GB.GAP.TWO_SECOND` | ✅ |
| 22 | Rain and stopping distances | `GB.SPD.OVER_LIMIT` | ✅ |
| 22 | Rain and stopping distances | `GB.POS.DUAL_KEEP_LEFT` | ⏳ |
| 23 | Fog and low visibility | `GB.WX.LOW_VISIBILITY` | ⏳ |
| 23 | Fog and low visibility | `GB.WX.FOG_LIGHTS` | ⏳ |
| 23 | Fog and low visibility | `GB.WX.FOG_STOPPING` | ⏳ |
| 24 | Joining and leaving motorways | `GB.MWY.JOIN` | ⏳ |
| 24 | Joining and leaving motorways | `GB.OBS.LANE_CHANGE` | ✅ |
| 24 | Joining and leaving motorways | `GB.SIG.TIMELY` | ✅ |
| 24 | Joining and leaving motorways | `GB.MWY.LEAVE` | ⏳ |
| 25 | Motorway lane discipline | `GB.MWY.KEEP_LEFT` | ⏳ |
| 25 | Motorway lane discipline | `GB.GAP.TWO_SECOND` | ✅ |
| 25 | Motorway lane discipline | `GB.MWY.OVERTAKE_RIGHT` | ⏳ |
| 25 | Motorway lane discipline | `GB.MWY.NO_UNDERTAKE` | ⏳ |
| 25 | Motorway lane discipline | `GB.OBS.LANE_CHANGE` | ✅ |
| 26 | Red X and variable limits | `GB.MWY.RED_X` | ⏳ |
| 26 | Red X and variable limits | `GB.OBS.LANE_CHANGE` | ✅ |
| 26 | Red X and variable limits | `GB.SIG.TIMELY` | ✅ |
| 26 | Red X and variable limits | `GB.MWY.AMBER_FLASH` | ⏳ |
| 26 | Red X and variable limits | `GB.SPD.OVER_LIMIT` | ✅ |
| 26 | Red X and variable limits | `GB.GAP.TWO_SECOND` | ✅ |
| 27 | Breakdowns and emergency areas | `GB.MWY.HARD_SHOULDER` | ⏳ |
| 27 | Breakdowns and emergency areas | `GB.MWY.NO_STOP` | ⏳ |
| 27 | Breakdowns and emergency areas | `GB.MWY.KEEP_LEFT` | ⏳ |
| 27 | Breakdowns and emergency areas | `GB.MWY.EMERGENCY_AREA` | ⏳ |
| 27 | Breakdowns and emergency areas | `GB.BRK.NO_TRIANGLE_MWY` | ⏳ |
| 28 | School zones | `GB.SCH.SLOW` | ✅ |
| 28 | School zones | `GB.SPD.OVER_LIMIT` | ✅ |
| 28 | School zones | `GB.SPD.APPROPRIATE` | ⏳ |
| 29 | Turning left and right at junctions | `GB.JCT.TURN_NEAR` | ✅ |
| 29 | Turning left and right at junctions | `GB.POS.AFTER_TURN` | ⏳ |
| 29 | Turning left and right at junctions | `GB.SIG.MISLEADING` | ✅ |
| 29 | Turning left and right at junctions | `GB.SIG.TIMELY` | ✅ |
| 29 | Turning left and right at junctions | `GB.JCT.TURN_FAR_GAP` | ✅ |
| 29 | Turning left and right at junctions | `GB.JCT.TURN_FAR_POSITION` | ⏳ |
| 29 | Turning left and right at junctions | `GB.JCT.GIVE_WAY` | ✅ |
| 30 | Mock test: suburbs and rural lanes | `GB.JCT.STOP_SIGN` | ✅ |
| 30 | Mock test: suburbs and rural lanes | `GB.POS.KEEP_LEFT` | ✅ |
| 30 | Mock test: suburbs and rural lanes | `GB.SPD.OVER_LIMIT` | ✅ |
| 30 | Mock test: suburbs and rural lanes | `GB.SIG.TIMELY` | ✅ |
| 30 | Mock test: suburbs and rural lanes | `GB.GAP.TWO_SECOND` | ✅ |
| 31 | Mock test: Coventry ring road | `GB.POS.KEEP_LEFT` | ✅ |
| 31 | Mock test: Coventry ring road | `GB.TL.RED` | ✅ |
| 31 | Mock test: Coventry ring road | `GB.SPD.OVER_LIMIT` | ✅ |
| 31 | Mock test: Coventry ring road | `GB.GAP.TWO_SECOND` | ✅ |
| 31 | Mock test: Coventry ring road | `GB.POS.LANE_FOR_ROUTE` | ⏳ |
| 31 | Mock test: Coventry ring road | `GB.SIG.TIMELY` | ✅ |
| 32 | The ring road | `GB.POS.KEEP_LEFT` | ✅ |
| 32 | The ring road | `GB.SIG.TIMELY` | ✅ |
| 32 | The ring road | `GB.OBS.LANE_CHANGE` | ✅ |
| 32 | The ring road | `GB.RBT.GIVE_WAY_RIGHT` | ✅ |
| 32 | The ring road | `GB.RBT.APPROACH_LANE` | ✅ |
| 32 | The ring road | `GB.RBT.STAY_IN_LANE` | ✅ |
| 32 | The ring road | `GB.TL.RED` | ✅ |
| 32 | The ring road | `GB.TL.AMBER` | ✅ |
| 32 | The ring road | `GB.JCT.BOX` | ✅ |
| 32 | The ring road | `GB.XNG.ZEBRA` | ✅ |
| 32 | The ring road | `GB.JCT.H2_PEDESTRIANS` | ✅ |
| 32 | The ring road | `GB.XNG.ZIGZAG_OVERTAKE` | ✅ |
| 32 | The ring road | `GB.SPD.OVER_LIMIT` | ✅ |
| 32 | The ring road | `GB.GAP.TWO_SECOND` | ✅ |
| 32 | The ring road | `GB.JCT.GIVE_WAY` | ✅ |
| 32 | The ring road | `GB.JCT.TURN_NEAR` | ✅ |
| 32 | The ring road | `GB.SIG.MISLEADING` | ✅ |
| 33 | A big four-way roundabout | `GB.RBT.GIVE_WAY_RIGHT` | ✅ |
| 33 | A big four-way roundabout | `GB.RBT.SIGNAL_EXIT` | ✅ |
| 33 | A big four-way roundabout | `GB.SIG.TIMELY` | ✅ |
| 33 | A big four-way roundabout | `GB.RBT.STAY_IN_LANE` | ✅ |
| 33 | A big four-way roundabout | `GB.RBT.SIGNAL_APPROACH` | ✅ |
| 34 | Overtaking on two-way roads | `GB.GAP.TWO_SECOND` | ✅ |
| 34 | Overtaking on two-way roads | `GB.OBS.LANE_CHANGE` | ✅ |
| 34 | Overtaking on two-way roads | `GB.SIG.TIMELY` | ✅ |
| 35 | National speed limit signs | `GB.SPD.OVER_LIMIT` | ✅ |
| 35 | National speed limit signs | `GB.POS.KEEP_LEFT` | ✅ |
| 35 | National speed limit signs | `GB.GAP.TWO_SECOND` | ✅ |
| 36 | Rural roads at 50 to 60 mph | `GB.SPD.OVER_LIMIT` | ✅ |
| 36 | Rural roads at 50 to 60 mph | `GB.POS.KEEP_LEFT` | ✅ |
| 36 | Rural roads at 50 to 60 mph | `GB.VRU.PASS_PEDESTRIAN` | ✅ |
| 36 | Rural roads at 50 to 60 mph | `GB.GAP.TWO_SECOND` | ✅ |
| 36 | Rural roads at 50 to 60 mph | `GB.VRU.PASS_CYCLIST` | ✅ |
| 37 | Leaving a motorway | `GB.OBS.LANE_CHANGE` | ✅ |
| 37 | Leaving a motorway | `GB.SIG.TIMELY` | ✅ |
| 37 | Leaving a motorway | `GB.SPD.OVER_LIMIT` | ✅ |
| 38 | Safe distance on a motorway | `GB.GAP.TWO_SECOND` | ✅ |
| 38 | Safe distance on a motorway | `GB.SPD.OVER_LIMIT` | ✅ |
| 38 | Safe distance on a motorway | `GB.OBS.LANE_CHANGE` | ✅ |

## Implemented Rule Practice Coverage (excluding mock test)

| Rule ID | Practice Scenarios | Status |
|---|---|---|
| `GB.GAP.TWO_SECOND` | 20 | ✅ >= 2 |
| `GB.JCT.BOX` | 3 | ✅ >= 2 |
| `GB.JCT.GIVE_WAY` | 5 | ✅ >= 2 |
| `GB.JCT.H2_PEDESTRIANS` | 3 | ✅ >= 2 |
| `GB.JCT.STOP_SIGN` | 3 | ✅ >= 2 |
| `GB.JCT.TURN_FAR_GAP` | 5 | ✅ >= 2 |
| `GB.JCT.TURN_NEAR` | 5 | ✅ >= 2 |
| `GB.OBS.LANE_CHANGE` | 18 | ✅ >= 2 |
| `GB.POS.KEEP_LEFT` | 16 | ✅ >= 2 |
| `GB.RBT.APPROACH_LANE` | 4 | ✅ >= 2 |
| `GB.RBT.GIVE_WAY_RIGHT` | 9 | ✅ >= 2 |
| `GB.RBT.SIGNAL_APPROACH` | 4 | ✅ >= 2 |
| `GB.RBT.SIGNAL_EXIT` | 8 | ✅ >= 2 |
| `GB.RBT.STAY_IN_LANE` | 6 | ✅ >= 2 |
| `GB.RBT.WRONG_WAY` | 3 | ✅ >= 2 |
| `GB.SCH.SLOW` | 5 | ✅ >= 2 |
| `GB.SIG.MISLEADING` | 2 | ✅ >= 2 |
| `GB.SIG.TIMELY` | 23 | ✅ >= 2 |
| `GB.SPD.OVER_LIMIT` | 30 | ✅ >= 2 |
| `GB.TL.AMBER` | 3 | ✅ >= 2 |
| `GB.TL.ASL` | 2 | ✅ >= 2 |
| `GB.TL.RED` | 7 | ✅ >= 2 |
| `GB.TL.RED_AMBER` | 2 | ✅ >= 2 |
| `GB.VRU.PASS_CYCLIST` | 6 | ✅ >= 2 |
| `GB.VRU.PASS_PEDESTRIAN` | 2 | ✅ >= 2 |
| `GB.XNG.ZEBRA` | 3 | ✅ >= 2 |
| `GB.XNG.ZIGZAG_OVERTAKE` | 3 | ✅ >= 2 |
