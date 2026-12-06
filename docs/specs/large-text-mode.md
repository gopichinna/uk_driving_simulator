# Large Text Mode Specification (R92.3)

## 1. Settings & Scaling (`unity/Assets/Scripts/UiScale.cs`)
- **Setting:** `PlayerPrefs` key `"text_size"` (`0` = Normal `1.0x`, `1` = Large `1.25x`, `2` = Extra large `1.5x`).
- **Minimums:**
  - **Touch target height:** `UiScale.Touch(wanted)` enforces `>= 48 dp` (`dp * dpi / 160`).
  - **Body text floor:** `UiScale.Font(screenHeight, fraction)` clamps to `>= 11 sp` minimum (target `>= 16 sp` for body copy in Large mode).

## 2. Affected Screens & Controls
Every IMGUI screen reading `UiScale.Font` and `UiScale.Touch`:
- `DriveGame.Lessons.cs` (stage headers, lesson cards, summary blurb, bottom navigation tabs)
- `DriveGame.Rules.cs`, `DriveGame.HighwayCode.cs`, `DriveGame.Signs.cs`, `DriveGame.Flash.cs` (rule rows, search bar, card bodies)
- `DriveGame.Theory.cs`, `DriveGame.Hazard.cs`, `DriveGame.PreTest.cs` (4-option buttons, timer, intro/explanation banners)
- `DriveGame.Debrief.cs`, `DriveGame.ResultSheet.cs`, `DriveGame.PracticeNext.cs` (fault rows, DL25 categories, settings toggles)
- `DriveGame.Help.cs`, `DriveGame.Tutorial.cs` (onboarding cards and buttons)

## 3. Overflow Risks at `1.25x` / `1.5x` (5.5" Portrait & Landscape)
Because `UiScale.Font` scales proportionally to `screenHeight * fraction * Steps[Level]`:
1. **Bottom nav / top bar buttons (`DriveGame.Lessons.cs`, `DriveGame.Debrief.cs`):** Fixed-width horizontal row buttons (`Signs`, `Hazard practice`, `Mock driving test`) can clip horizontally at `1.5x` on narrow `1080px` portrait phones unless wrapped or given `GUILayout.ExpandWidth(true)` + word-wrap.
2. **4-option theory buttons (`DriveGame.Theory.cs`):** Long answers (> 12 words) inside fixed-height `Touch(48)` boxes can clip vertically at `1.5x`; height must grow with `GUIStyle.CalcHeight`.
3. **DL25 Result Sheet table (`DriveGame.Debrief.cs`):** Multi-column fault counts alongside category labels need `GUILayout.MinWidth` for numbers so category text wraps cleanly instead of overlapping.

## 4. Test Plan
- Verify on `1080x1920` (5.5" portrait) and `1920x1080` (landscape) at `Normal`, `Large`, and `Extra large`:
  1. No clipped button labels or overlapping columns on Lessons, Theory, Signs, Highway Code, Hazard, Debrief, and Settings.
  2. Every interactive button measures `>= 48 dp` tall.
  3. Restarting the app preserves `"text_size"` in `PlayerPrefs`.
