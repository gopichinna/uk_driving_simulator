# Who Goes First? Puzzle Format (`R90.3`)

Engine-free JSON format (`content/puzzles/who_goes_first.json` and `en-XA/who_goes_first.json`) so Unity can draw each junction with simple boxes and arrows.

## Layout Types
- `crossroads`
- `t_junction`
- `roundabout`
- `mini_roundabout`
- `narrow_road_parked_cars`
- `zebra`
- `side_road`
- `lights_out_of_order`

## Puzzle Object Fields
- `id`: unique puzzle id (`wgf_01`..`wgf_20`)
- `layout`: one of the 8 layout types above
- `prompt`: short plain-English description of the scene
- `actors`: array of `{ "id", "type" ("car"|"cyclist"|"bus"|"lorry"|"pedestrian"|"ambulance"), "arm" ("south"|"north"|"east"|"west"), "lane" ("left"|"right"|"centre"|"pavement"), "travel" ("ahead"|"left"|"right"|"cross"), "signal" ("none"|"left"|"right"|"blue_lights") }`
- `question`: `"Who goes first?"`
- `options`: 3 or 4 short choices
- `answerIndex`: 0-based index of the correct option
- `hcRule`: Highway Code rule number (e.g. `"H2"`, `"172"`, `"185"`, `"219"`)
- `reason`: one-line plain-English explanation
