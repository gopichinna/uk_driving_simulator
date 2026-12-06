# Sound Audit (R77.1)

Audited `unity/Assets/Scripts/DriveGame.Audio.cs` (read-only) and `content/audio/sfx/` against a complete UK driving simulator sound palette.

## 1. What Unity Plays Today (`DriveGame.Audio.cs`)
- `indicator_on.wav` / `indicator_off.wav` (blinker ticks)
- `chime_fault.wav` / `chime_success.wav` (rule outcome chimes)
- `engine_idle.mp3`, `engine_low.wav`, `engine_mid.mp3`, `engine_high.wav` (speed-blended engine)
- `rain_loop.wav` & `wipers.wav` (weather loops)
- `ambience_town.wav` (town traffic loop)
- Coach/sat-nav/examiner voice WAVs (`content/audio/voice/en/`)

## 2. Sound Inventory & Gaps

| Sound | In `content/audio/sfx/`? | Wired in Unity? | Source / Licence |
|---|---|---|---|
| **Indicator ticks** | `indicator_on.wav`, `indicator_off.wav` | Yes | Freesound `94999` (CC0) |
| **Wipers** | `wipers.wav` | Yes | Freesound `573586` (CC0) |
| **Rain on roof** | `rain_loop.wav` | Yes | Freesound `321647` (CC0) |
| **Horn** | `horn.wav`, `horn_short.wav` | Not yet wired | Freesound `457425` (CC0) |
| **Gravel verge** | `gravel_verge.wav` | Not yet wired | Freesound `97605` (CC0) |
| **Brake / tyre squeal** | `tyre_squeal.wav` | Not yet wired | Freesound `71736` (CC0) |
| **Tyre noise (town)** | `road_noise_town.wav` | Not yet wired | Freesound `608158` (CC0) |
| **Crossing beep (pelican)** | `crossing_beep.wav` | Not yet wired | Freesound `699144` (CC0) |
| **Car door** | `door_close.wav` *(added R77.1)* | Not yet wired | Procedural CC0 (`audio.py`) |
| **Handbrake** | `handbrake.wav` *(added R77.1)* | Not yet wired | Procedural CC0 (`audio.py`) |
| **ABS pulse** | `abs_pulse.wav` *(added R77.1)* | Not yet wired | Procedural CC0 (`audio.py`) |
| **Tyre noise (rural)** | `tyre_noise_rural.wav` *(added R77.1)* | Not yet wired | Procedural CC0 (`audio.py`) |
| **Crossing beep (puffin/toucan)** | `crossing_beep_toucan.wav` *(added R77.1)* | Not yet wired | Procedural CC0 (`audio.py`) |
| **Bus doors** | `bus_doors.wav` *(added R77.1)* | Not yet wired | Procedural CC0 (`audio.py`) |
