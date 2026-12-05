# Rule Coverage Gaps (`R65.1`)

Checked with `dotnet test --filter RuleCoverage --logger "console;verbosity=detailed"` on 2026-12-05.

## Fixed in Content
- Added explainer card for `GB.VRU.CYCLE_LANE_BROKEN` in `content/countries/gb/strings/en/explainers.json` (and `en-XA`).
- Voice lines (`.fault`, `.v2`, `.v3`, `.good`, `.v2`, `.v3`, `.tip`), `rule_topics.json` (`vulnerable_users`), `content/revision/vulnerable_users.md`, and practice drives (`43-bus-and-cycle-lanes.json`) are all present.

## Remaining Gaps
- **0 content gaps** across all 34 implemented rules (`0` without explainer card, `0` without topic, `0` without voice, `0` without tip, `0` without revision sheet, `0` without practice drive).
- **Non-content / engine items:** none blocking `RuleCoverageTests` (`EveryImplementedRuleHasACardAndATopic` and `VoiceLinesRevisionSheetsAndPracticeDrivesAreReportedAsWarnings` both pass).
