# Sat-Nav Voice Keys (`R66.4`)

Voice assets for `core/Sim.Core/SatNav.cs` (`strings/en/satnav.json`, `en-XA/satnav.json`, and 44.1 kHz mono WAVs in `content/audio/voice/en/`).

| Key | Spoken Line | Trigger (`SatNav.cs`) |
|---|---|---|
| `satnav.turn_left.now` | Now, turn left. | `Manoeuvre.TurnLeft`, `distanceM < 30` |
| `satnav.turn_left.50` | In 50 metres, turn left. | `Manoeuvre.TurnLeft`, `30 <= distanceM < 75` |
| `satnav.turn_left.100` | In 100 metres, turn left. | `Manoeuvre.TurnLeft`, `75 <= distanceM < 150` |
| `satnav.turn_left.200` | In 200 metres, turn left. | `Manoeuvre.TurnLeft`, `150 <= distanceM < 250` |
| `satnav.turn_left.300` | In 300 metres, turn left. | `Manoeuvre.TurnLeft`, `distanceM >= 250` |
| `satnav.turn_right.now` | Now, turn right. | `Manoeuvre.TurnRight`, `distanceM < 30` |
| `satnav.turn_right.50` | In 50 metres, turn right. | `Manoeuvre.TurnRight`, `30 <= distanceM < 75` |
| `satnav.turn_right.100` | In 100 metres, turn right. | `Manoeuvre.TurnRight`, `75 <= distanceM < 150` |
| `satnav.turn_right.200` | In 200 metres, turn right. | `Manoeuvre.TurnRight`, `150 <= distanceM < 250` |
| `satnav.turn_right.300` | In 300 metres, turn right. | `Manoeuvre.TurnRight`, `distanceM >= 250` |
| `satnav.straight_on.now` | Now, go straight on. | `Manoeuvre.StraightOn`, `distanceM < 30` |
| `satnav.straight_on.100` | In 100 metres, go straight on. | `Manoeuvre.StraightOn`, `75 <= distanceM < 150` |
| `satnav.straight_on.200` | In 200 metres, go straight on. | `Manoeuvre.StraightOn`, `distanceM >= 150` |
| `satnav.roundabout.exit_1` | Take the first exit at the roundabout. | Roundabout exit 1 |
| `satnav.roundabout.exit_2` | Take the second exit at the roundabout. | Roundabout exit 2 |
| `satnav.roundabout.exit_3` | Take the third exit at the roundabout. | Roundabout exit 3 |
| `satnav.roundabout.exit_4` | Take the fourth exit at the roundabout. | Roundabout exit 4 |
| `satnav.keep_left` | Keep left. | Left-lane keep prompt |
| `satnav.keep_right` | Keep right. | Right-lane keep prompt |
| `satnav.follow_road.100` | Follow the road for 100 metres. | `Manoeuvre.Arrive`, `30 <= distanceM < 150` |
| `satnav.follow_road.200` | Follow the road for 200 metres. | `Manoeuvre.Arrive`, `150 <= distanceM < 250` |
| `satnav.follow_road.300` | Follow the road for 300 metres. | `Manoeuvre.Arrive`, `distanceM >= 250` |
| `satnav.replanning` | Recalculating your route. | `Replans` increments |
| `satnav.arrived` | You have arrived. | `Arrived == true` (`distanceM < 30`) |
