# People and Cyclists 3D Asset Brief (R106.6)

## 1. Required Poses & Animations

| Role | Required Poses / Clips | Gameplay Use |
|---|---|---|
| Adult pedestrian | `idle_kerb`, `wait_to_cross`, `walk_cycle` | Pavement walkers, zebra & signalled crossings, hazard step-outs |
| Cyclist | `ride_pedal`, `ride_coast`, `wait_at_line`, `arm_signal_left/right` | Cycle lanes, roundabouts, overtaking clearance (`1.5 m`), hazard swerves |
| Child with ball | `stand_play`, `run_chase`, `stop_sudden` | School zones and residential hazard clips (`<= 3.5 m/s`) |
| Person with pushchair | `idle_kerb`, `walk_push` (linked pushchair prop) | Zebra/parallel crossings and narrowed pavements |
| School crossing patrol | `stand_ready`, `arm_stop_raised` (lollipop sign prop) | School patrol crossings (`GB.XNG.SCHOOL_PATROL`, Rule 210) |
| Road-works worker in hi-vis | `idle_cone`, `walk_hi_vis`, `stop_go_board` | Roadworks scenarios and temporary traffic-light queues |

## 2. Polygon & Performance Budget (Mid-Range Phones)

- **Triangle cap:** **Under 3,000 triangles** per character (target `800–2,200` triangles; cyclist + bicycle combined `<= 3,000` triangles).
- **Textures & materials:** Single shared palette/atlas texture (`<= 512x512` or vertex colours) and `1` material per character (`URP Lit` or `Simple Lit`) for SRP Batcher compatibility.
- **Rigging:** Standard Unity Humanoid rig (`<= 24` bones, no finger bones needed) so one shared `AnimatorController` drives all pedestrian variants.
- **Instancing / culling:** Disable shadow casting on distant pedestrians (`> 35 m`) and limit active animated skeletons in view to `<= 20`.

## 3. Licence Rules

- **Preferred:** **CC0 1.0 (Public Domain)** — no attribution required, safe for commercial Android/iOS builds.
- **Allowed with credit:** **CC BY 4.0** — only if the creator name, pack title, licence, and URL can be shown in `content/ATTRIBUTIONS.md`, `content/legal/en/credits.md`, and `content/countries/gb/strings/en/credits.json`.
- **Disallowed:** Non-commercial (`CC BY-NC`), ShareAlike (`CC BY-SA`), or Standard Store/Unity Asset Store EULA packs without redistribution clarity for open-content pipelines.

## 4. Shortlist of 5 Candidate Packs (Verified on Pack Pages)

| # | Pack | Format | Licence (Checked on Pack Page) | Fit & Notes |
|---|---|---|---|---|
| 1 | [Kenney — Blocky Characters](https://kenney.nl/assets/blocky-characters) | FBX / GLB | **CC0 1.0** (verified on `kenney.nl/assets/blocky-characters`) | 18 skins + rigged walk/idle/run animations; well under 3,000 tris; easy recolour for hi-vis & school patrol |
| 2 | [Kenney — Mini Characters](https://kenney.nl/assets/mini-characters) | FBX / GLB | **CC0 1.0** (verified on `kenney.nl/assets/mini-characters`) | Ultra-low-poly rigged pedestrians; ideal for dense town/zebra scenes on mid-range Android |
| 3 | [KayKit — Character Animations](https://kaylousberg.itch.io/kaykit-character-animations) | FBX / GLTF | **CC0 1.0** (verified on `kaylousberg.itch.io/kaykit-character-animations`) | Modular humanoid rig + clean animation library (idle, walk, run, wave/stop); requires combining with low-poly human mesh |
| 4 | [OpenGameArt — Animated Human Low Poly](https://opengameart.org/content/animated-human-low-poly) | Blend / FBX | **CC0** (verified on `opengameart.org/content/animated-human-low-poly`) | Proportioned low-poly human rig with walk/idle cycles; good match for realistic cyclist/pedestrian proportions |
| 5 | [Kenney — City Kit (Suburban)](https://kenney.nl/assets/city-kit-suburban) | FBX / GLB | **CC0 1.0** (verified on `kenney.nl/assets/city-kit-suburban`) | Low-poly suburban street props to pair with character packs for urban street dressing |
