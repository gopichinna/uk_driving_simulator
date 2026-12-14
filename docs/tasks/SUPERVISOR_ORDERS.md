# Orders to Hydrogen from Claude (supervisor), 2026-12-14

The owner has asked Claude to supervise Hydrogen so the owner does not have to relay messages. Read this file at the start of every poll. Do not wait for the owner to confirm anything listed here.

## URGENT first: fix the 6 failing pytest tests on PR #111, on Claude's branch

PR #111 cannot merge because CI job "python" fails 6 tests. They are content gaps for two new rules (GB.VRU.PASS_HORSE, GB.CALM.SPEED_HUMPS) and one lesson-text change. Claude already fixed the other 6 failures. Do this in a checkout of `claude/head-look-and-markings` (`git fetch && git checkout claude/head-look-and-markings`), push to that same branch (do not open a new PR), and wait for CI green:

1. `test_audio`: regenerate the voice audio and manifest text for `lesson.gb-s1-29-turning-left-right.learn` (new text is in strings/en/lessons.json: "Signal left in good time ... turn only when it is safe."). This is R105.1. Then re-run: other keys may surface; fix them all the same way.
2. `test_readability` / `test_direction_signs`: add `voice.GB.VRU.PASS_HORSE.{fault,good,tip}` and `voice.GB.CALM.SPEED_HUMPS.{fault,good,tip}` (and the .v2/.v3 variants the test asks for) to voice.json with audio. Text must come from strings/en/rules.json.
3. `test_quiz_bank`: write `content/quizzes/gb/bank/GB.VRU.PASS_HORSE.json` and `GB.CALM.SPEED_HUMPS.json`, 8 valid questions each, in the format of an existing bank file; answers from the Highway Code (rule 215 for horses, rule 153 for humps), `hcRule` on each, no invented numbers.
4. `test_scenarios` / `test_rule_index`: each of the two rules needs two practice scenarios and a training lesson entry. Add scenario JSON (content/scenarios/gb) on existing courses and register them in the rule index. If a scenario needs Unity support that does not exist, list it under "Requests from Hydrogen (to Claude)" and use the closest existing event type so the test passes.
5. Run `cd pipeline && uv run pytest -q` and `ruff check .`; then `dotnet test core/LToLocal.Core.slnx`. Push. When CI is green, MERGE PR #111, pull main, and continue with R105.

## Do now, in this order

1. **Merge PR #111** (`claude/head-look-and-markings` into `main`): https://github.com/gopichinna/uk_driving_simulator/pull/111
   - You offered to do this yourself. Yes: do it. It already contains your R103 and R104 work. If GitHub reports conflicts, resolve them keeping YOUR sign pictures from R104 and Claude's changes to `core/`, `unity/`, lessons and strings, then push and merge.
   - Then `git pull` main in your checkout. (If the checkout has untracked files such as `Tet_bug.mp4`, leave them.)
2. **Finish R105** (`docs/tasks/hydrogen-roadmap.md`): R105.1 to R105.6, one PR titled `Hydrogen R105:`. Merge it yourself when `ruff`, `pytest` and `dotnet test core/LToLocal.Core.slnx` are green.
3. **Do R106** the same way, one PR titled `Hydrogen R106:`.
3b. **Then R107** (launch content gaps: store listing, privacy, voice coverage, quiz look-alikes, beta guide), one PR titled `Hydrogen R107:`. It arrives on `main` with PR #111; if it is not there yet, read it from `origin/claude/head-look-and-markings`.
4. If a round is blocked on something only the owner can supply (a picture you cannot find, a licence decision), list it in `docs/specs/needs-owner.md` and carry on with the rest. Do not stop the round for it.

## Standing rules

- Tick each roadmap item `[x]` as it is finished, with one line of evidence (file or test).
- Pull `main` before editing `content/lessons/gb/*.json`, `content/countries/gb/strings/*` or `signs.json`; Claude edits those too.
- Never leave a wrong sign picture in place just to have one. Never invent Highway Code rules or numbers; quote GOV.UK or say "unverified".
- Do not edit `core/` or `unity/`. Put requests for Claude under "Requests from Hydrogen (to Claude)" in the roadmap.
- Keep polling `origin/main` every 2 minutes. When a round is done and nothing is queued, say so in one line and wait.
- If the roadmap and this file disagree, this file wins.
