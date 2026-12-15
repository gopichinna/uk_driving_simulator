# Lesson Fail Rules by Stage (R118.2)

Should a serious or dangerous fault in a rule **not** in `rulesJudged` end a lesson drive immediately?

## Decision by Stage

| Stage | Lessons | Rule scope | End drive immediately on crash? | End drive on serious/dangerous in `rulesJudged`? | Fault in rule **NOT** in `rulesJudged` |
|---|---|---|---|---|---|
| **Stage 0** (First steps) | `00`–`03`, `53` | Speed only (`GB.SPD.OVER_LIMIT`) | Yes (`crash`) | Yes (`GB.SPD.OVER_LIMIT`) | Ignore (do not show in HUD or end drive). |
| **Stages 1–3** (Junctions, Lights, Roundabouts) | `04`–`14`, `29`, `39`, `42`, `45`, `54`–`56` | Focused skill (`rulesJudged`) | Yes (`crash`) | Yes | Record as **advisory / minor** in debrief; **do not end the drive** so unrelated faults (e.g. a red light/ASL during a turning or box-junction drill) do not kick the learner out before reaching the lesson objective. |
| **Stages 4–7** (Town, Dual, Motorway, Conditions) | `15`–`18`, `21`–`28`, `32`–`38`, `40`–`41`, `43`–`44`, `46`–`47`, `49`, `51`–`52`, `57`–`60` | Full driving | Yes (`crash`) | Yes | Yes — all Highway Code rules apply; any serious/dangerous fault ends the drive. |
| **Stage 8** (Mock driving tests) | `19`–`20`, `30`–`31`, `48`, `50` | DVSA test standard | Yes (`crash`) | Yes | Yes — any serious/dangerous fault fails and ends the mock test immediately. |

## `rulesJudged` Audit (Lessons 1–60)

- Stage 0 (`00`–`03`, `53`) `rulesJudged` aligned to `["GB.SPD.OVER_LIMIT"]` (R117.2).
- Stages 1–8 (`04`–`60`): every `rulesJudged` ID exists in `content/countries/gb/rules.yaml` and matches the lesson's `learnCard.ruleIds` / scenario events.
