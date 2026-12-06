# Hazard Awareness Scoring Review (R81.5)

Compares `core/Rules.Core/HazardScoring.cs` against published DVSA guidance on [GOV.UK: Hazard perception test](https://www.gov.uk/theory-test/hazard-perception-test) and [Pass mark and test result](https://www.gov.uk/theory-test/pass-mark-and-result).

## 1. Side-by-Side Comparison

| Aspect | Real DVSA Test (GOV.UK) | Current `HazardScoring.cs` | Assessment |
|---|---|---|---|
| **Score per hazard** | Up to **5 points** (5 down to 1 inside the scoring window, 0 outside) | `MaxPoints = 5`; window split into 5 equal bands (`5, 4, 3, 2, 1`) | **Aligned** |
| **Pass mark** | **44 / 75** (`58.67%`) across 14 clips (15 hazards) | `PassFraction = 44.0 / 75.0`; `Math.Ceiling(possible * PassFraction)` | **Aligned** (for 75 possible, `Ceiling(44.0) == 44`) |
| **Wrong / extra taps** | "You do not lose points if you click and get it wrong" | Taps outside windows do not deduct points | **Aligned** |
| **Tap-spam / pattern rule** | "You will not score anything if you click continuously or in a pattern" (exact DVSA click limit and interval are `UNVERIFIED` / unpublished) | `MaxTapsPerClip = 6` across the whole clip; `PatternWithinS = 1.5` s for 3 taps (`sorted[i+2] - sorted[i] <= 1.5`) | **Too strict for double-hazard & false-alarm clips** (see below) |
| **Earliest tap wins** | Earliest valid click inside the window sets score; subsequent clicks in the same window do not downgrade it | `FirstOrDefault(t => t >= WindowStartS && t <= WindowEndS)` | **Aligned** |
| **Too-late feedback** | Not shown during real test; shown in official practice | Notes `"You saw it too late."` if tapped within `3 s` after `WindowEndS` | **Good for learning** |

## 2. Key Differences and Edge Cases Found

1. **`MaxTapsPerClip = 6` is too tight on double-hazard and long (40 s) clips.**
   A learner legitimately spotting 2–3 potential hazards early (e.g., parked car, cyclist, then the real developing hazard) plus 2 developing hazards in a double-hazard clip (`hz_14_double_hazard_town`, 40 s) can easily make 6–8 genuine clicks without spamming.
2. **`PatternWithinS = 1.5` s for 3 taps can trigger on rapid legitimate double-taps.**
   If a learner taps once when a car's indicator comes on, taps again 0.5 s later when brake lights appear, and taps 0.8 s later for a second nearby hazard, `1.3 s <= 1.5 s` zeroes the entire clip.
3. **No minimum inter-tap rhythm / periodic-click detector.**
   A user tapping every 4 seconds (`4, 8, 12, 16, 20, 24 s` = 6 taps) passes both checks today (`6 <= MaxTapsPerClip` and `8 s > 1.5 s`), even though steady rhythmic tapping is a classic pattern.

## 3. Recommended Numbers (for Claude, do not edit `core/` here)

- **`MaxTapsPerClip`: raise from `6` to `10` for 1-hazard clips, or `12` for 2-hazard clips** (or `10` globally across 30–45 s clips). This avoids punishing cautious learners who tap on 2–3 non-developing cues before the real hazard.
- **`PatternWithinS`: tighten from `1.5` s to `1.0` s** for 3 taps (`3` taps inside `1.0` s = >2 taps/sec rapid mashing), and optionally **require >= 4 taps within `1.5` s** or add a **regular-interval check** (e.g. 5+ taps with near-constant spacing `stddev < 0.35 s`) to catch metronome-style clicking.
- **Keep `MaxPoints = 5` and `PassFraction = 44.0 / 75.0` unchanged** — they match GOV.UK exactly.
