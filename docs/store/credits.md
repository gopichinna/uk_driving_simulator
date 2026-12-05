# Credits & Licences — L to Local ("Keep Left")

L to Local uses open map data, UK public sector information, open-source software, and CC0 / CC BY 4.0 audio.

## Maps
- **OpenStreetMap:** Map data © OpenStreetMap contributors, licensed under the **Open Database Licence (ODbL-1.0)** — https://opendatacommons.org/licenses/odbl/1-0/
- **Derived Road Packs:** All city packs under `content/cities/` are Derivative Databases available under ODbL-1.0 (`docs/store/odbl-notice.md`).
- **Copyright notice:** https://www.openstreetmap.org/copyright

## Road Rules & Traffic Signs
- **The Highway Code (Great Britain):** GOV.UK — https://www.gov.uk/guidance/the-highway-code — **Open Government Licence v3.0** (OGL v3.0) — https://www.nationalarchives.gov.uk/doc/open-government-licence/version/3/
- **Traffic Sign Images (DfT / TSRGD):** GOV.UK — https://www.gov.uk/guidance/traffic-sign-images — **Open Government Licence v3.0** (© Crown copyright).
- **Disclaimer:** L to Local is an independent learning game. It is not endorsed by or affiliated with the DVSA or DfT.

## Coach Voice
- **Piper TTS Engine (`piper-tts`):** **MIT Licence** — https://github.com/rhasspy/piper
- **Voice Model (`en_GB-cori-medium`):** **CC BY 4.0** — https://huggingface.co/rhasspy/piper-voices/tree/main/en/en_GB/cori/medium
- **Training Dataset:** Hi-Fi Multi-Speaker English TTS Dataset (NVIDIA, OpenSLR 109) — **CC BY 4.0** — https://www.openslr.org/109/
- **Underlying Voice Recordings:** Cori Samuel LibriVox recordings — **Public Domain**.

## Sound Effects & Loops (`content/audio/LICENCES.md`)
- **Recorded Car & Street Sounds:** **CC0 1.0 Universal** (https://creativecommons.org/publicdomain/zero/1.0/) from Freesound:
  - `seth-m` (2002 Mini Cooper engine loops `engine_low.wav`, `engine_high.wav`): https://freesound.org/people/seth-m/sounds/269771/
  - `GiocoSound` (`engine_start.wav`): https://freesound.org/people/GiocoSound/sounds/401558/
  - `j1987` (`indicator_on.wav`, `indicator_off.wav`): https://freesound.org/people/j1987/sounds/94999/
  - `boedie` (`horn.wav`, `horn_short.wav`): https://freesound.org/people/boedie/sounds/457425/
  - `audible-edge` (`tyre_squeal.wav`): https://freesound.org/people/audible-edge/sounds/71736/
  - `roisin.gleeson` (`crossing_beep.wav`): https://freesound.org/people/roisin.gleeson/sounds/699144/
  - `szegvari` (`ambience_town.wav`, `road_noise_town.wav`): https://freesound.org/people/szegvari/sounds/608158/
  - `hargissssound` (`rain_loop.wav`): https://freesound.org/people/hargissssound/sounds/321647/
  - `Breviceps` (`wipers.wav`): https://freesound.org/people/Breviceps/sounds/573586/
  - `cognito perceptu` (`gravel_verge.wav`): https://freesound.org/people/cognito%20perceptu/sounds/97605/
  - `evsecrets` (`footsteps_pedestrian.wav`): https://freesound.org/people/evsecrets/sounds/334457/
- **Menu Clicks & Chimes (`ui_click.wav`, `chime_success.wav`, `chime_fault.wav`):** Synthesised for L to Local — **CC0 1.0 Universal**.
- **Owner-Supplied Engine Loops (`engine_idle.mp3`, `engine_mid.mp3`):** **owner-supplied, no licence required** (owner decision 2026-11-27).

## Fonts & Engine
- **UI Font:** Built-in Unity default UI font (Liberation Sans — **SIL Open Font Licence 1.1**, https://scripts.sil.org/OFL).
- **Game Engine:** Built with **Unity 6** — https://unity.com/

## Content & Build Tools
- **Python Content Pipeline (`pipeline/uv.lock`):** `osmium` (**BSD-2-Clause**), `shapely` (**BSD-3-Clause**), `numpy` (**BSD-3-Clause**), `pyproj` (**MIT**), `jsonschema` (**MIT**), `PyYAML` (**MIT**), `pytest` (**MIT**), `ruff` (**MIT**), `requests` (**Apache-2.0**).
- **Audio Normalisation:** `ffmpeg` — https://ffmpeg.org/
