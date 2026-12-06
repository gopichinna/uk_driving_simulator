# Car Controls Panel Specification (R84.1)

Optional collapsible dashboard strip for **Show Me** practical checks (`content/virtual_test/show_me_tell_me.json`) and rule-relevant vehicle controls (`dipped_headlights`, `rear_fog`). Kept minimal and thumb-friendly for mobile phones.

## 1. Controls Table

| Control ID | Phone Label | What It Does in the Game | Show-Me Question | What the Game Checks | What the Learner Sees | Rule Links |
|---|---|---|---|---|---|---|
| `wash_wipe` | **Wash/Wipe** | Triggers a 2-second spray + 3 wiper sweeps on the windscreen | `smtm_13_show_wash_wipe` | Pressed within 6 s of prompt while keeping lane & speed safe | Subtle wiper sweep across top of windscreen + brief spray sound | Rule 97 |
| `front_demister` | **Front Demist** | Toggles front windscreen fan/demister ON/OFF | `smtm_12_show_front_demister` | Switched ON within 6 s of prompt without steering drift | Clear-glass badge + amber `FRONT` indicator on panel | Annex 6 |
| `rear_demister` | **Rear Demist** | Toggles heated rear window ON/OFF | `smtm_11_show_rear_demister` | Switched ON within 6 s of prompt without steering drift | Amber `REAR` indicator lit on panel | Annex 6 |
| `dipped_headlights` | **Dipped** | Toggles dipped-beam headlights ON/OFF | `smtm_14_show_dipped_headlights` | Switched ON within 6 s of prompt (and stays ON in dusk/night/rain) | Green dipped-beam lamp icon + road pool ahead | `GB.WX.LIGHTS_REDUCED_VIS` (Rules 113, 115, 226) |
| `main_beam` | **Main Beam** | Toggles full-beam headlights (auto-disabled if user chooses Dipped) | — (optional lighting control) | Must be dipped when meeting oncoming traffic or in lit streets | Blue main-beam lamp icon + brighter distance beam | Rule 114 |
| `rear_fog` | **Rear Fog** | Toggles rear fog light ON/OFF | `smtm_09_rear_fog_lights` (Tell Me) | Only ON when visibility < 100 m; switched OFF once visibility clears | Amber fog icon lit on panel | `GB.WX.FOG_LIGHTS_MISUSE` (Rule 236) |
| `hazard_lights` | **Hazards** | Flashes all 4 indicators together | `smtm_07_indicators_hazard` (Tell Me) | Only used when stopped/broken down or warning of sudden motorway queue | Red triangle icon pulses + indicator click | Rule 116 |
| `horn` | **Horn** | Plays a brief 0.4 s horn sound | `smtm_15_show_horn` | Pressed briefly when safe & legal (not stationary or 11.30 pm–7 am) | Horn icon highlights + horn SFX | Rule 112 |
| `handbrake` | **Handbrake** | Engages/releases parking brake when speed < 1 mph | — (post-stop / hill hold) | Applied after emergency stop or end-of-test pull-up | Red `(P)` indicator lit on panel | Rule 239, `GB.TEST.EMERGENCY_STOP` |

## 2. Mobile Ergonomics & Safety Rules
- **Collapsed by default:** A single `Controls` toggle chip sits beside the mirror/camera bar; tapping expands the 9-icon strip cleanly without covering pedals or steering buttons.
- **No busywork:** During normal lessons, `dipped_headlights` and `rear_fog` only trigger faults in weather/night scenarios (`GB.WX.*`). In Virtual Test mode, one **Show Me** prompt fires on a clear straight road segment.
- **Fault marking:** Missing or wrong control during a **Show Me** prompt records 1 driving fault under `GB.TEST.SHOW_ME_TELL_ME` (`vehicle_safety_questions`). Veering out of lane while tapping records a `Positioning` / `Control` fault.
