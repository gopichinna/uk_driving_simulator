# Download & Build Size Breakdown (Android / Source Assets)

**Measured on:** 2026-12-05 across `content/` and `unity/Assets/` (read-only).

## 1. Real Asset & APK Numbers
- **Existing Android APK (`unity/Builds/Android/LToLocal.apk`, built 2026-11-27):** `53.49 MB` (`56,085,495` bytes).
- **Full-content APK projection (with all R38–R62 city packs, scenes, and audio):** **~99 MB** total APK:
  - **Sounds (Ogg Vorbis compressed):** ~11 MB (from `150.77 MB` across 478 files in `content/audio/`).
  - **Meshes / generated scenes:** ~80 MB uncompressed (`122.37 MB` across 12 `.unity` scenes + `159.97 MB` across 232 `.asset` mesh/line assets in `unity/Assets/`).
  - **Textures / UI / diagrams:** ~32 MB uncompressed across Unity textures/atlases (`0.63 MB` across 44 `.png` diagrams/badges in `unity/Assets/Resources/Content/`).
  - **City JSON packs:** `21.70 MB` uncompressed across 243 files in `content/cities/` (~5 MB ZIP-compressed inside the APK).

## 2. Five Biggest Assets per Category

### Sounds (`content/audio/`, 478 files, 150.77 MB raw WAV/MP3)
1. `content/audio/voice/en/lesson.gb-s8-19-mock-driving-test.learn.wav` — **1.90 MB**
2. `content/audio/voice/en/lesson.gb-s8-20-roads-near-test-centre.learn.wav` — **1.76 MB**
3. `content/audio/voice/en/lesson.gb-s6-38-motorway-safe-distance.learn.wav` — **1.37 MB**
4. `content/audio/voice/en/lesson.gb-s6-27-motorway-breakdowns.learn.wav` — **1.24 MB**
5. `content/audio/voice/en/lesson.gb-s4-28-school-zones.learn.wav` — **1.21 MB**

### Unity Scenes (`unity/Assets/Scenes/`, 12 files, 122.37 MB)
1. `unity/Assets/Scenes/Coventry.unity` — **33.49 MB**
2. `unity/Assets/Scenes/RingRoadPractice.unity` — **23.90 MB**
3. `unity/Assets/Scenes/WolverhamptonTestArea.unity` — **18.10 MB**
4. `unity/Assets/Scenes/Wolverhampton.unity` — **13.69 MB**
5. `unity/Assets/Scenes/SuburbPractice.unity` — **9.17 MB**

### Generated Mesh & Road Assets (`unity/Assets/Generated/`, 232 `.asset` files, 159.97 MB)
1. `unity/Assets/Generated/City_coventry_Roads.asset` — **22.06 MB**
2. `unity/Assets/Generated/City_ring_road_practice_Roads.asset` — **15.13 MB**
3. `unity/Assets/Generated/City_wolverhampton_test_area_Roads.asset` — **8.26 MB**
4. `unity/Assets/Generated/Wolv_Roads.asset` — **6.49 MB**
5. `unity/Assets/Generated/City_suburb_practice_Roads.asset` — **3.86 MB**

### City RoadPacks (`content/cities/`, 243 files, 21.70 MB)
1. `content/cities/birmingham-centre/roadpack.json` — **3.47 MB**
2. `content/cities/coventry/roadpack.json` — **3.00 MB**
3. `content/cities/ring_road_practice/roadpack.json` — **2.33 MB**
4. `content/cities/wolverhampton-test-area/roadpack.json` — **1.27 MB**
5. `content/cities/wolverhampton/roadpack.json` — **1.20 MB**

### PNG Diagrams & Textures (`unity/Assets/`, 44 PNGs, 0.63 MB)
1. `unity/Assets/Resources/Content/diagrams/gb-s5-17-dual-carriageway-lanes.png` — **0.02 MB**
2. `unity/Assets/Resources/Content/diagrams/gb-s5-40-dual-carriageways.png` — **0.02 MB**
3. `unity/Assets/Resources/Content/diagrams/gb-s5-18-two-second-rule-speed.png` — **0.02 MB**
4. `unity/Assets/Resources/Content/diagrams/gb-s4-32-coventry-ring-road.png` — **0.02 MB**
5. `unity/Assets/Resources/Content/diagrams/gb-s4-43-bus-and-cycle-lanes.png` — **0.02 MB**

## 3. Recommended Size Cuts & Splits

| Action | Target | Estimated APK Saving |
|---|---|---:|
| **Play Asset Delivery (on-demand packs)** | Move `coventry`, `birmingham-centre`, `ring_road_practice`, `m54-j2`, `queslett_roundabout` scenes + `.asset` meshes + Stage 4–8 voice clips out of base install (keep Stages 0–3 in base APK) | **~38–45 MB** |
| **Lower-detail road/building meshes** | Simplify spline subdivision & merge static building meshes (`City_*_Roads.asset`, `Coventry.unity`, `RingRoadPractice.unity`) + enable Mesh Compression = Medium | **~18–24 MB** |
| **Texture size caps & ASTC 6x6** | Cap max texture resolution at `512×512` (`256×256` for signs/UI) with ASTC 6x6 compression on Android | **~12–16 MB** |
| **Ogg Vorbis 64–70 kbps mono for voice** | Keep 44.1 kHz PCM source WAVs, import at 64–70 kbps Vorbis for speech | **~2–3 MB** |

Applying Play Asset Delivery plus mesh/texture caps brings the initial Play Store base download from **~99 MB** down to **~35–42 MB** while keeping the first 3 free lessons 100% offline.
