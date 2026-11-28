# Rule Fixture Status (`KnownMismatches`)

**Source:** `KnownMismatches` in [`core/Rules.Core.Tests/RuleFixtureTests.cs`](../../core/Rules.Core.Tests/RuleFixtureTests.cs) (checked `2026-11-28`).  
Per contributor lane rules (`docs/08-parallel-work-plan.md`), Hydrogen fixes fixture data under `content/fixtures/rules/` and Claude updates `core/Rules.Core/**` and `KnownMismatches`.

| Rule | Drive | Status | Reason & Who Must Act |
|---|---|---|---|
| `GB.VRU.PASS_PEDESTRIAN` | `pass_15mph_22m_wide` | **Fixed in data (PR #49)** | Car centre offset updated to `x = 3.1 m` (`2.2 m + 0.9 m` half-width) and held steady across the `10 m` window. **Claude:** remove entry from `KnownMismatches`. |
| `GB.VRU.PASS_PEDESTRIAN` | `minor_22mph_21m_wide` | **Fixed in data (PR #49)** | Car centre offset updated to `x = 3.0 m` (`2.1 m + 0.9 m` half-width) and held steady across the `10 m` window. **Claude:** remove entry from `KnownMismatches`. |
| `GB.SIG.MISLEADING` | `serious_mislead_waiting_car` | **Data ready; awaits C# rule** | `content/fixtures/rules/GB.SIG.MISLEADING.json` already provides `environment.junctionCentres` (`[{"x": 0, "z": 20}]`). `SignalCancelRule.cs` does not yet evaluate waiting traffic pulling out at `junctionCentres`. **Claude:** implement `junctionCentres` check or keep in `KnownMismatches`. |
| `GB.JCT.STOP_SIGN` | `minor_slow_roll_04mps` | **Open ADI / spec decision** | Fixture tests a `0.4 m/s` (~1 mph) slow roll expecting `Driving` (minor), whereas `StopSignRule` (`TownRules.cs`) always emits `Serious` for `speed >= 0.2 m/s`. **ADI / Owner:** decide whether slow-roll has a minor tier, then **Claude** or **Hydrogen** aligns. |
| `GB.JCT.TURN_FAR_GAP` | `minor_tight_gap_38s` | **Open ADI / spec decision** | Fixture expects `Driving` (minor) at `3.8 s` TTC, whereas `RightTurnGapRule` (`TownRules.cs`) has no minor tier above `SeriousTtcS = 3.5 s`. **ADI / Owner:** decide whether `3.5–4.0 s` should be `Driving` or `pass`, then **Claude** or **Hydrogen** aligns. |
