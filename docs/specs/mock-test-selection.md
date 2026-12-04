# Mock Test Selection (Stage 8)

## Available Full Mock Tests
1. **Mock Test A (`gb-s8-19-mock-driving-test`):** Wolverhampton independent drive (`wolverhampton`), mixing sat nav and road signs.
2. **Mock Test B (`gb-s8-48-mock-test-b`):** Ring-road and city lap (`ring_road_practice` + `wolverhampton` `lap.json` routes), giving retakes a distinct route and junction mix.
3. **Optional Stage 8 Mocks:** `gb-s8-30-mock-test-suburb-rural` and `gb-s8-31-mock-test-coventry` remain selectable directly from the Stage 8 list.

## Marking Rules (`content/countries/gb/test_marking.yaml`)
All Stage 8 mock tests use the same marking rules:
- `maxDrivingFaults: 15`
- `failOnSerious: true`
- `failOnDangerous: true`

## How the Game Chooses Between Mock Test A and Mock Test B
- **First mock attempt:** launch `gb-s8-19-mock-driving-test` (Mock Test A).
- **Retake after any completed mock attempt:** alternate automatically (`lastMockId == "gb-s8-19-mock-driving-test"` -> select `gb-s8-48-mock-test-b`; `lastMockId == "gb-s8-48-mock-test-b"` -> select `gb-s8-19-mock-driving-test`) so the learner does not repeat the exact same drive back-to-back.
- **Manual pick:** players can still choose any unlocked Stage 8 mock lesson from the Stage 8 menu.
