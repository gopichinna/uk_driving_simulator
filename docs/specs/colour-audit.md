# Colour-Blind & Contrast Audit (R103.3)

Audited `new Color(` literals across `unity/Assets/Scripts/*.cs` (read-only) against WCAG 2.1 AA (`4.5:1` normal text, `3.0:1` large UI) and deuteranopia/protanopia red-green distinction.

## 1. Colour-Only Meaning Pairs & Second-Cue Fixes

| Screen / Script | Current Colours | Risk | Fix (Second Cue / Replacement Colour) |
|---|---|---|---|
| **Pass / Not yet** (`DriveGame.Debrief.cs:223`) | Pass `(0.4f, 1f, 0.7f)` vs Fail `(1f, 0.45f, 0.4f)` | Red/green pair | Keep explicit `"PASS"` / `"NOT YET"` words and prefix `✓` / `!` |
| **Severity labels** (`DriveGame.Debrief.cs:204-206`, `FeedbackView.cs:45-48`) | Driving `(1f, 0.85f, 0.4f)`, Serious `(1f, 0.65f, 0.30f)`, Dangerous `(1f, 0.35f, 0.5f)` | Amber vs orange can blend | Always prefix `[Minor]`, `[Serious]`, `[Dangerous]` text tags |
| **Hazard replay ring** (`DriveGame.Hazard.cs`) | Coloured ring around hazard actor | Thin red/orange ring hard to spot | Pair with `"HAZARD"` caption tag and double/high-contrast yellow-white ring `(1f, 0.92f, 0.2f)` |
| **Dashboard control switches** (`DriveGame.Dash.cs:148`) | Lit `(0.5f, 1f, 0.6f)` vs Unlit `Color.white` | Pale green vs white subtle on small screens | Add `"ON"` suffix or solid cyan-blue tint `(0.25f, 0.75f, 1f)` + `2 px` border |
| **Pedals** (`TouchControls.cs`) | Equal-size brake & gas buttons | Relying on pedal tint | Keep bold `"BRAKE"` / `"GAS"` labels with `>= 7:1` contrast |
| **Sign mastery badges** (`DriveGame.Signs.cs`) | Grey ring / amber dot / green tick | Amber dot vs green tick colour closeness | Distinct glyph shapes (`○` unseen, `●` learning, `✓` known) + accessible `N of M known` label |
| **Achievements** (`DriveGame.Achievements.cs:112-113`) | Locked `alpha = 0.45f` vs Unlocked `(0.1f, 0.22f, 0.13f)` | `0.45f` white on dark card is ~`3.1:1` (`< 4.5:1`) | Raise locked text alpha to `0.72f` (`>= 4.8:1`) and show `"Locked"` / `"Unlocked"` text |
| **Quiz correct / wrong** (`DriveGame.Theory.cs`) | Green vs red highlight | Red/green confusion | Prefix `[Correct]` (`✓`) and `[Wrong]` (`✗`) on answer rows |

## 2. Text / Background Contrast Check (`< 4.5:1` Fixes)

- **Locked achievement cards (`DriveGame.Achievements.cs:112`):** `new Color(1f, 1f, 1f, 0.45f)` over `(0.12f, 0.13f, 0.16f)` yields ~`3.1:1` (< `4.5:1`). **Fix:** `new Color(1f, 1f, 1f, 0.72f)` (~`6.8:1`).
- **Dark-amber Driving banner (`FeedbackView.cs`):** Ensure dark text `(0.05f, 0.06f, 0.08f)` on bright amber `(1f, 0.85f, 0.4f)` (`~11.8:1`), or white text only on dark slate `(0.18f, 0.20f, 0.26f)` (`> 11:1`).
- **Secondary small hints (`_smallStyle`):** Keep `alpha >= 0.78f` on `#0D0F14` (`> 8.0:1`).
