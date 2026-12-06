#!/bin/bash
# The automatic checks to run before building an APK. Stops at the first failing step and says which.
# Usage: tools/prebuild-check.sh [--quick]     (--quick skips the Unity steps: engine and pipeline tests only)
set -u
cd "$(dirname "$0")/.."
ROOT="$PWD"
UNITY="${UNITY:-/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity}"
LOGDIR="${TMPDIR:-/tmp}/ltl-prebuild"; mkdir -p "$LOGDIR"
QUICK=0; [ "${1:-}" = "--quick" ] && QUICK=1
START=$(date +%s)
PASS=(); FAIL=""

step() {   # step "name" command...
  local name="$1"; shift
  printf '\n=== %s\n' "$name"
  if "$@"; then PASS+=("$name"); else FAIL="$name"; return 1; fi
}

engine()   { (cd core && dotnet test LToLocal.Core.slnx 2>&1 | tee "$LOGDIR/core.log" | grep -E "Passed!|Failed!|error " ; ! grep -qE "Failed!|error CS" "$LOGDIR/core.log"); }
pipeline() { (cd pipeline && uv run pytest -q 2>&1 | tee "$LOGDIR/pytest.log" | tail -3; grep -qE "passed" "$LOGDIR/pytest.log" && ! grep -qE "failed|error" "$LOGDIR/pytest.log"); }
lint()     { (cd pipeline && uv run ruff check . 2>&1 | tail -2; uv run ruff check . >/dev/null 2>&1); }
compile()  { "$UNITY" -batchmode -nographics -projectPath "$ROOT/unity" -quit -logFile "$LOGDIR/compile.log" >/dev/null 2>&1; local rc=$?; grep -E "error CS" "$LOGDIR/compile.log" | sed 's/.*Assets/Assets/' | sort -u | head -10; [ $rc -eq 0 ] && ! grep -q "error CS" "$LOGDIR/compile.log"; }
scenes()   { "$UNITY" -batchmode -nographics -projectPath "$ROOT/unity" -executeMethod LToLocal.EditorTools.ProjectSetup.BuildPackScenes -quit -logFile "$LOGDIR/scenes.log" >/dev/null 2>&1; local rc=$?; tail -3 "$LOGDIR/scenes.log" | cut -c1-160; [ $rc -eq 0 ]; }
register() { "$UNITY" -batchmode -nographics -projectPath "$ROOT/unity" -executeMethod LToLocal.EditorTools.SmokeTestSetup.RegisterAllScenes -quit -logFile "$LOGDIR/register.log" >/dev/null 2>&1; }
smoke()    {   # Unity only draws IMGUI in a real editor window, so this opens Unity (not batch mode), waits for the results, then closes it
  rm -f "$LOGDIR/smoke.xml"
  "$UNITY" -projectPath "$ROOT/unity" -runTests -testPlatform PlayMode -testResults "$LOGDIR/smoke.xml" -logFile "$LOGDIR/smoke.log" >/dev/null 2>&1 &
  local waited=0
  while [ ! -f "$LOGDIR/smoke.xml" ] && [ $waited -lt 1500 ]; do sleep 5; waited=$((waited+5)); done
  sleep 3; pkill -f "Unity.app/Contents/MacOS/Unity.*-runTests" 2>/dev/null; sleep 3
  [ -f "$LOGDIR/smoke.xml" ] || { echo "no test results after ${waited}s (see $LOGDIR/smoke.log)"; tail -15 "$LOGDIR/smoke.log" | cut -c1-200; return 1; }
  python3 -I - "$LOGDIR/smoke.xml" <<'PY'
import sys, xml.etree.ElementTree as ET
r = ET.parse(sys.argv[1]).getroot()
total, failed = int(r.get("total", 0)), int(r.get("failed", 0))
print(f"screen smoke tests: {total - failed} of {total} passed")
for case in r.iter("test-case"):
    if case.get("result") != "Passed":
        msg = case.find(".//message"); print("  FAILED:", case.get("name"), "\n   ", (msg.text or "").strip()[:700] if msg is not None else "")
sys.exit(1 if failed or total == 0 else 0)
PY
}
content()  { python3 -I - <<'PY'
import json, glob, os, sys
bad = []
def need(cond, msg):
    if not cond: bad.append(msg)
need(len(glob.glob("content/hazard/hz_*.json")) >= 14, "fewer than 14 hazard clips")
need(len(glob.glob("content/virtual_test/routes/*.json")) >= 18, "fewer than 18 routes")
need(len(glob.glob("content/quizzes/gb/tests/set-*.json")) >= 20, "fewer than 20 theory sets")
need(len(json.load(open("content/countries/gb/signs.json"))["signs"]) == 307, "signs.json is not 307 signs")
need(len(json.load(open("content/countries/gb/hc_rules.json"))["rules"]) == 307, "hc_rules.json is not 307 rules")
need(len(json.load(open("content/progress/achievements.json"))["achievements"]) == 30, "achievements.json is not 30")
# every sign group lists signs that exist
ids = {s["id"] for s in json.load(open("content/countries/gb/signs.json"))["signs"]}
for g in json.load(open("content/countries/gb/sign_groups.json"))["groups"]:
    for sid in g.get("signs") or g.get("signIds") or []:
        need(sid in ids, f"group {g['id']}: unknown sign {sid}")
print("content sanity:", "ok" if not bad else "; ".join(bad))
sys.exit(1 if bad else 0)
PY
}
apk_size() { local f="unity/Builds/Android/LToLocal.apk"; [ -f "$f" ] || { echo "no APK built yet (fine before the first build)"; return 0; }; local mb=$(( $(stat -f%z "$f" 2>/dev/null || stat -c%s "$f") / 1048576 )); echo "last APK: ${mb} MB"; [ "$mb" -lt 250 ]; }

step "Engine tests (core, C#)" engine && \
step "Pipeline tests (Python)" pipeline && \
step "Pipeline lint (ruff)" lint && \
step "Content sanity" content && {
  if [ $QUICK -eq 0 ]; then
    step "Unity compiles" compile && \
    step "Scenes build" scenes && \
    step "Register scenes for the smoke test" register && \
    step "Screen smoke tests (opens Unity for a few minutes; do not touch the window)" smoke
  fi
} && step "APK size check" apk_size

END=$(date +%s)
printf '\n==============================\n'
if [ -z "$FAIL" ]; then printf 'ALL CHECKS PASSED (%d steps, %ds). Safe to build an APK.\n' "${#PASS[@]}" $((END-START)); exit 0
else printf 'STOPPED: "%s" failed after %ds. Passed so far: %s\nLogs: %s\n' "$FAIL" $((END-START)) "${PASS[*]:-none}" "$LOGDIR"; exit 1; fi
