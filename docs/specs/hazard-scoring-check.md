# Hazard Scoring Check (R93.4)

Comparison of `core/Rules.Core/HazardScoring.cs` against the DVSA hazard perception scoring scheme and `docs/specs/hazard-awareness.md`.

## 1. Matches

| Aspect | DVSA Scheme | `HazardScoring.cs` | Status |
|---|---|---|---|
| Score range | 5 down to 1 across 5 equal slices | `MaxPoints = 5`, `fraction = (tap - start) / (end - start)` | Match |
| Early / late taps | 0 before `WindowStartS` or after `WindowEndS` | `t >= h.WindowStartS && t <= h.WindowEndS`, else `0` | Match |
| Pass mark | 44 / 75 (58.7%) | `PassFraction = 44.0 / 75.0`, `Ceiling(possible * PassFraction)` | Match |
| Double-hazard clip | 13 single + 1 double = 15 hazards (75 pts) | Iterates all `hazards` in clip (`Total(results)`) | Match |

## 2. Differences & Recommendations

1. **Window length:** Real DVSA windows are ~5 s (sometimes up to 6–7 s). Our clips use 7–8 s windows (`windowStartS`..`windowEndS`); keeping 5 equal slices works identically, though tightening single-hazard windows to 5–6 s is closer to the real test pace.
2. **`MaxTapsPerClip = 6`:** A cautious learner tapping twice on 1 hazard plus 2 false alarms can exceed 6 taps on a 2-hazard clip. **Recommendation:** raise `MaxTapsPerClip` to `10` (or `12` on 2-hazard clips) as noted in `docs/specs/hazard-scoring-review.md` (R81.5).
3. **`PatternWithinS = 1.5` (3 taps):** Three quick taps in `1.5 s` zeroes the whole clip. **Recommendation:** tighten to `1.0 s` or require `4` taps inside `1.5 s` so an accidental double-tap + correction is not penalised as spam.
4. **Test vectors:** Six deterministic vectors are stored in `content/hazard/vectors/scoring_vectors.json` (placed in `vectors/` so `HazardClipTests.cs`'s top-level `*.json` glob does not treat it as a clip).
