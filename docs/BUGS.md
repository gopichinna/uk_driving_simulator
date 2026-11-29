# Known bugs (open)

## B1. "You passed someone in the road at N mph" fires with nobody there (Tettenhall / `suburb_practice`)
- **Seen:** owner video `Tet_bug.mp4` (2026-11-28) and again on the next build (2026-11-29): a Dangerous, then a Minor ("you passed someone in the road at 26 mph, slow down to 20") while driving at about 26 to 30 mph on the 30 mph main road. Nobody was visible. The school zone sign was about 500 m away at the time, so it is not the school rule.
- **Rule:** `GB.VRU.PASS_PEDESTRIAN` (`core/Rules.Core/PedestrianPassingRule.cs`), wired in `TownRules`.
- **Already tried:** a fix that ignores people crossing the road (commit `990a055`). The bug is still there.
- **Best lead (not yet checked):** the crossing filter compares the pedestrian's `Heading` with the road's heading, but `TownPedestrians` may never update `Pedestrian.Heading` (it stays 0, north), so every pedestrian on a north-south road looks like they are walking along it. Fix idea: derive the walking direction from the change in position between frames, or skip the rule unless the pedestrian is within 1 m of a lane centre for 2 s or more. Also check that pedestrians standing at pavement edges are not within 1.75 m of a lane centreline on narrow roads.
- **Cheap safety net:** switch the rule off until fixed (`TownRules.PedestrianPassing`), or only run it on rural packs.
- **Repro:** free drive on the Tettenhall map, stay on the 30 mph main road at 25 to 30 mph for a minute.
