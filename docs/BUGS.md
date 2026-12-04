# Known bugs

## B1. "You passed someone in the road at N mph" fires with nobody there (Tettenhall / `suburb_practice`): FIXED 2026-12-05 (the real cause), needs a phone check
- **Seen:** owner video `Tet_bug.mp4` (2026-11-28) and again on the next build (2026-11-29): a Dangerous, then a Minor ("you passed someone in the road at 26 mph, slow down to 20") while driving at about 26 to 30 mph on the 30 mph main road. Nobody was visible. The school zone sign was about 500 m away at the time, so it is not the school rule.
- **Rule:** `GB.VRU.PASS_PEDESTRIAN` (`core/Rules.Core/PedestrianPassingRule.cs`), wired in `TownRules`.
- **Already tried:** a fix that ignores people crossing the road (commit `990a055`). The bug is still there.
- **Best lead (not yet checked):** the crossing filter compares the pedestrian's `Heading` with the road's heading, but `TownPedestrians` may never update `Pedestrian.Heading` (it stays 0, north), so every pedestrian on a north-south road looks like they are walking along it. Fix idea: derive the walking direction from the change in position between frames, or skip the rule unless the pedestrian is within 1 m of a lane centre for 2 s or more. Also check that pedestrians standing at pavement edges are not within 1.75 m of a lane centreline on narrow roads.
- **Cheap safety net:** switch the rule off until fixed (`TownRules.PedestrianPassing`), or only run it on rural packs.
- **Repro:** free drive on the Tettenhall map, stay on the 30 mph main road at 25 to 30 mph for a minute.

- **Root cause (found 2026-11-29):** the lead above was wrong: pedestrian direction is updated correctly. The real cause is data: on the Tettenhall pack about 27% of simulated pedestrian samples are people "Walking" inside the carriageway and along it, because their routes run over the lanes. The rule was judging them correctly for where the simulation puts them; they just should not be there.
- **Fix:** people on roads that have pavements (`sidewalk` not `none`) are never judged by `GB.VRU.PASS_PEDESTRIAN`; the rule still works on roads without pavements (rural lanes). Test: `PeopleOnRoadsWithPavementsAreNeverJudgedAsWalkingInTheRoad`.
- **Still to do (Hydrogen R52.1):** fix the pedestrian routes themselves so nobody is drawn walking along the carriageway.
- **Check on the phone:** Tettenhall free drive at 25 to 30 mph for a minute; no "passed someone in the road" fault expected.

## B2. Lane paths go straight through the middle of mini-roundabouts (open, blocks `GB.RBT.MINI`)
- **Found:** 2026-11-29. In Coventry, the ring road and Tettenhall, the connector paths at mini-roundabout nodes pass within 0.2 to 0.3 m of the centre (a mini-roundabout is a 3 m painted disc you should go round). Aim assist and AI cars follow them straight across.
- **Effect:** the rule in `docs/specs/mini-roundabouts.md` ("don't drive over the central disc") would fault a player who follows the guide line, so it is not implemented yet. Also the mini-roundabouts have no roundabout signalling or give-way-to-the-right judging.
- **Done meanwhile:** the ordinary left-turn and right-turn rules now skip mini-roundabout nodes (`TownRules` takes the centres from `mini_roundabouts.json`).
- **To do:** make `RoadPackGraph` build connectors that curve clockwise round the disc (radius about diameter/2 + 1.2 m) for nodes listed in `mini_roundabouts.json`, then implement `GB.RBT.MINI` (replay fixtures already exist) and a give-way-to-the-right check.

## Automatic careful-driver check (added 2026-12-05)
`core/Rules.Core.Tests/LapFalsePositiveTests.cs` drives every pack's zero-fault lap (`content/cities/<pack>/lap.json`, from Hydrogen R52.3) with an automatic careful driver (under the limit, nearside lane, signals 40 m before each turn and cancels 8 m after, no traffic, all lights green) through the real rules. It currently finds 0 false faults on 6 of 7 packs, 1 on `wolverhampton-test-area` (two turns within 8 m of each other, a limit of the simple driver). It caught one real rule flaw already: the left and right turn rules treated a road that bends through a junction as a turn (now they need the car to take a turning connector). The Wolverhampton lap only follows 11 of its 29 links because the lane graph breaks there; ask Hydrogen to check that lap. Roundabout signalling and STOP lines are not modelled by the driver.

- **The real cause (2026-12-05):** the rule only checked how far ahead or behind a person was, not how far to the side. Anyone standing in any road within 10 m along the car's direction of travel counted as someone passed, even on another street 50 m away. The 2026-11-29 pavement filter hid part of it. Found by the careful-driver lap check, which reproduced the fault on the Tettenhall lap with the map's own pedestrians. Fix: only people within 7 m to the side count (`PedestrianPassingRule.LateralM`); test `SomeoneOnAnotherStreetLevelWithTheCarIsNotPassed`; the Tettenhall lap now gets 0 faults.
