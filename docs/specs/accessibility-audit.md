# Accessibility Text & Diagram Audit

**Checked:** 2026-12-05 across `content/countries/gb/strings/en/*.json`, `content/lessons/gb/*.json`, `content/lessons/gb/quiz/*.json`, `content/quizzes/gb/bank/*.json`, `content/lessons/gb/diagrams/*.svg`, `content/lessons/gb/badges/*.svg`, `content/ui/icons/`, and `unity/Assets/Scripts/DriveGame.*.cs` (read-only).

---

## 1. Plain-English & Readability Check
- **Readability linter (`python -m ltl_pipeline.readability`):** `0` errors across all `en/*.json` string tables, lessons, quizzes, theory sets, and quiz banks.
- **Jargon not in glossary:** `0` unglossed terms or non-glossary abbreviations.

## 2. Colour as the Only Signal
- **Learn-card diagrams (`diagrams.py`):**
  - Player vehicle (`PLAYER_BLUE`) and other vehicles (`OTHER_GREY`) are differentiated by both colour and directional arrow/path (`polyline_arrow`) showing intended movement.
  - Pedestrian crossings use high-contrast black/white zebra stripes and zig-zag lines, not colour alone.
  - Traffic-light diagrams use vertical 3-lens position (top red, middle amber, bottom green) in addition to lens colour.
- **Fault icons & lesson badges (`art_assets.py`):**
  - Each of the 9 rule-group icons and all lesson badges pair a distinct geometric UK road-sign shape/motif with colour.
- **Debrief & HUD (`ui.json`):**
  - Fault counts use explicit text labels (`driving fault`, `serious fault`, `dangerous fault`) alongside colour coding.

## 3. Screen-Reader (`a11y.*`) Coverage
- `content/countries/gb/strings/en/ui.json` (and `en-XA`) defines `a11y.icon.*`, `a11y.diagram.lesson`, `a11y.badge.lesson`, `a11y.hud.*`, and `a11y.screen.*` keys.
- **Gap in Unity IMGUI scripts:** The IMGUI screens in `unity/Assets/Scripts/DriveGame.*.cs` do not yet expose `a11y.*` keys to Android TalkBack or iOS VoiceOver.

## 4. Screen-by-Screen UI Audit (Added Since R37)

All screens below share `DriveGame.Debrief.cs` IMGUI styles: `fontSize = Mathf.RoundToInt(H * 0.03f)` (small), `H * 0.033f` (body), `H * 0.036f` (buttons), and `H * 0.055f` (headings), rendered on dark panels `new Color(0.05f, 0.06f, 0.08f, 0.95f)` (`#0D0F14`).

| Screen (`Scripts/*.cs`) | Text Size | Colour Contrast vs `#0D0F14` | Touch Target vs 48 dp | `a11y.*` Keys |
|---|---|---|---|---|
| **Rules list** (`DriveGame.Rules.cs`) | `0.033f–0.055f * H` (~24–40 px @720p, ~36–59 px @1080p) | White `#FFFFFF` (>17:1) & amber `#FFD966` (~13:1) | `Revise` button `headH * 0.92f`; rows `rowH` (~25–32 dp on 360 dp phones — **below 48 dp**) | None wired in script |
| **Rule card** (`DriveGame.Rules.cs`) | `0.033f * H` body, `0.036f * H` Back | White `#FFFFFF` (>17:1) | `Back` button `bhei` (~28–36 dp on 360 dp phones — **below 48 dp**) | None wired in script |
| **Revision page** (`DriveGame.TextPage.cs`) | `0.033f * H` body, `0.036f * H` Back | White `#FFFFFF` (>17:1) on `0.96f` dark panel | `Back` button `bth` (<48 dp on compact portrait phones) | None wired in script |
| **What's new page** (`DriveGame.TextPage.cs`) | `0.033f * H` body, `0.036f * H` Back | White `#FFFFFF` (>17:1) on `0.96f` dark panel | `Back` button `bth` (<48 dp on compact portrait phones) | None wired in script |
| **How to play** (`DriveGame.Help.cs`) | `0.033f * H` body, `0.036f * H` nav | White `#FFFFFF` (>17:1) on `0.96f` dark panel | `Previous` / `Next` / `Back` (`bth`, <48 dp on compact phones) | None wired in script |
| **Theory test: Quick 10 & Wrong-answer practice** (`DriveGame.Theory.cs`) | `0.033f * H` question, `0.036f * H` buttons | White `#FFFFFF`, sky `#8CCCFF` (~10:1), green `#80FF99` (~14:1), coral `#FF8073` (~7.5:1) | Exit `H * 0.07f`, answer rows `H * 0.09f` / `0.08f` (~25–32 dp on 360 dp phones — **below 48 dp**) | None wired in script |
| **Settings buttons** (`DriveGame.Debrief.cs`) | `0.03f–0.036f * H` (~22–39 px) | White `#FFFFFF` (>17:1), amber `#FFD966` (~13:1) | `Copy bug report`, `How to play`, `What's new`, `Credits`, `Show welcome`, `Close` (<48 dp on compact phones) | None wired in script |

## 5. Priority Fix List
1. **P1 — Enforce 48 dp minimum touch targets:** In `DriveGame.Rules.cs`, `DriveGame.TextPage.cs`, `DriveGame.Help.cs`, `DriveGame.Theory.cs`, and `DriveGame.Debrief.cs`, clamp button/row heights to `Mathf.Max(H * 0.08f, 48f * Screen.dpi / 160f)`.
2. **P2 — Wire `a11y.*` screen-reader labels:** IMGUI cannot natively expose TalkBack/VoiceOver semantics per button; either migrate menu/theory/rules UI to Unity UGUI/UI Toolkit with `a11y.*` labels or attach an accessibility bridge.
3. **P3 — Clamp minimum font size:** Ensure `Mathf.Max(Mathf.RoundToInt(H * 0.033f), 16 * Screen.dpi / 160f)` so body text stays >= 16 sp on compact phones.
