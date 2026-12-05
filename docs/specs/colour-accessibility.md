# Colour-Blind Accessibility Check — L to Local ("Keep Left")

Audit of every colour pair in `unity/Assets/Scripts/` and `unity/Assets/Editor/` where red, amber, or green carries gameplay or debrief meaning.

**Method:** WCAG 2.1 relative-luminance contrast ratios calculated for normal vision and simulated **deuteranopia**, **protanopia**, and **tritanopia** (Viénot 1999 linear-RGB matrices). For readability of text on a background, WCAG AA requires **4.5:1** (3.0:1 for large text). For distinguishing two adjacent colours without labels, **3.0:1** is the minimum target.

---

## 1. Colour Inventory (Exact Unity Values)

| Element | Source | Unity `Color(r, g, b)` | Hex |
|---|---|---|---|
| Bus lane surface | `ProjectSetup.Wolverhampton.cs:853` | `(0.72, 0.25, 0.25)` | `#B84040` |
| Cycle lane surface | `ProjectSetup.Wolverhampton.cs:854` | `(0.30, 0.62, 0.38)` | `#4D9E61` |
| Road asphalt | `ProjectSetup.cs:352` | `(0.36, 0.37, 0.40)` | `#5C5E66` |
| Crossing light — Red | `CrossingLights.cs:33` | `(1.00, 0.15, 0.12)` | `#FF261F` |
| Crossing light — Amber | `CrossingLights.cs:34` | `(1.00, 0.70, 0.10)` | `#FFB31A` |
| Crossing light — Green | `CrossingLights.cs:35` | `(0.20, 0.95, 0.35)` | `#33F259` |
| Debrief — Pass text | `DriveGame.Debrief.cs:198` | `(0.50, 1.00, 0.60)` | `#80FF99` |
| Debrief — Fail text | `DriveGame.Debrief.cs:198` | `(1.00, 0.50, 0.45)` | `#FF8073` |
| Debrief — Minor (Driving) | `DriveGame.Debrief.cs:179` | `(1.00, 0.85, 0.40)` | `#FFD966` |
| Debrief — Serious | `DriveGame.Debrief.cs:180` | `(1.00, 0.55, 0.35)` | `#FF8C59` |
| Debrief — Dangerous | `DriveGame.Debrief.cs:181` | `(1.00, 0.35, 0.35)` | `#FF5959` |
| Debrief — Dark background | `DriveGame.Debrief.cs:193` | `(0.05, 0.06, 0.08)` | `#0D0F14` |

---

## 2. Pair-by-Pair Contrast & Meaning Survival

| Pair | Normal | Deuteranopia | Protanopia | Tritanopia | Meaning Survives? |
|---|---|---|---|---|---|
| **Bus lane vs Cycle lane** | **1.67:1** | **1.39:1** | **2.27:1** | **1.65:1** | **No (by colour alone).** Under deuteranopia and protanopia, both collapse into similar olive/yellow-brown hues. |
| Bus lane vs Road asphalt | **1.18:1** | **1.35:1** | **1.10:1** | **1.17:1** | **Low.** Nearly invisible by brightness alone; relies on white lane border and "BUS LANE" markings. |
| Cycle lane vs Road asphalt | **1.96:1** | **1.88:1** | **2.06:1** | **1.93:1** | **Low.** Relies on white lane border and cycle markings. |
| **Crossing Red vs Green** | **2.52:1** | **1.93:1** | **4.21:1** | **2.64:1** | **Yes (by position).** Top = Red, Middle = Amber, Bottom = Green (`CrossingLights.cs:49`), with dark off-lenses (`#141417`). |
| Crossing Red vs Amber | **2.10:1** | **1.84:1** | **2.86:1** | **2.00:1** | **Yes (by position).** |
| Crossing Amber vs Green | **1.20:1** | **1.05:1** | **1.47:1** | **1.32:1** | **Yes (by position only).** Under deuteranopia (`1.05:1`), Amber and Green are almost indistinguishable by brightness or hue. |
| **Debrief Pass vs Fail** | **1.95:1** | **1.66:1** | **2.54:1** | **2.16:1** | **Yes (by text label).** Explicitly reads `"Practice pass"` vs `"Practice fail"` (`DriveGame.Debrief.cs:199`). |
| Debrief Pass vs Dark bg | **15.20:1** | **14.50:1** | **16.10:1** | **14.99:1** | **Yes.** Exceeds WCAG AAA (7:1). |
| Debrief Fail vs Dark bg | **7.80:1** | **8.76:1** | **6.35:1** | **6.95:1** | **Yes.** Exceeds WCAG AA (4.5:1) across all types. |
| **Debrief Minor vs Serious** | **1.67:1** | **1.57:1** | **1.89:1** | **1.76:1** | **Yes (by text label).** Hue difference collapses for red-green CVD, so scanning depends on the `"Minor"` / `"Serious"` text. |
| **Debrief Serious vs Dangerous** | **1.34:1** | **1.27:1** | **1.50:1** | **1.40:1** | **Partial.** Very close in both brightness and red-orange hue; relies on the `"Serious"` / `"Dangerous"` word. |
| Debrief Minor vs Dark bg | **13.98:1** | **14.55:1** | **13.07:1** | **13.10:1** | **Yes.** Exceeds WCAG AAA. |
| Debrief Serious vs Dark bg | **8.35:1** | **9.29:1** | **6.91:1** | **7.43:1** | **Yes.** Exceeds WCAG AA. |
| Debrief Dangerous vs Dark bg | **6.23:1** | **7.31:1** | **4.60:1** | **5.31:1** | **Yes.** Meets WCAG AA (4.60:1 under protanopia). |

---

## 3. Proposed Fixes (For Unity Branch)

1. **Bus lanes vs Cycle lanes (High priority):**
   - **Shape & markings:** Ensure `"BUS LANE"` text / solid white line (`bus_lanes.json`) and bicycle symbols / dashed-or-solid border (`cycle_lanes.json`) are always rendered on the road surface so lane type never depends on red vs green paint.
   - **Hue / brightness:** Keep UK-realistic red for bus lanes, or shift cycle lane green slightly cooler/brighter (teal-tinted green, e.g. `#2EB88A`) and darken road asphalt slightly (`#4D5057`) to raise surface contrast above `2.5:1`.
2. **Crossing lights (Medium priority):**
   - **Position:** Keep strict top (Red) / middle (Amber) / bottom (Green) vertical layout and dark housing (`#141417`) so lit position is unmistakable even at `1.05:1` Amber/Green contrast.
   - **Shape / brightness:** Add a brighter emissive halo around the active lens, or a distinct inner shape / hood rim on the red lens (e.g., horizontal bar or larger stop-ring) for players with deuteranopia.
   - **Hue:** Shift Green slightly toward blue-green (`#00E699`) so it separates from Amber (`#FFB31A`) under deuteranopia and protanopia.
3. **Debrief Pass / Fail and Minor / Serious / Dangerous (Low–Medium priority):**
   - **Shape & prefix:** Add a clear symbol before each label: `✓` for Pass, `✕` for Fail, `●` (or `M`) for Minor, `▲` (or `S`) for Serious, and `◆` / `⚠` (or `D`) for Dangerous.
   - **Hue:** Keep Pass green-cyan (`#66FFB2`) vs Fail coral-red (`#FF7366`), and separate Serious (bright amber-orange `#FFA64D`) from Dangerous (brighter/distinct magenta-red `#FF5983` or outlined pill) so all three severities remain distinct without relying on red-green perception.
