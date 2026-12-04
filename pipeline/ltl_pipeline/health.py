"""Generate docs/CONTENT_HEALTH.md summarising content coverage, gaps, and asset health."""

from __future__ import annotations

import json
from collections import defaultdict
from pathlib import Path
from typing import Any

import yaml

from ltl_pipeline.readability import lint_all_strings
from ltl_pipeline.schema import REPO_ROOT

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
QUIZZES_DIR = REPO_ROOT / "content" / "quizzes" / "gb"
RULES_YAML = REPO_ROOT / "content" / "countries" / "gb" / "rules.yaml"
STRINGS_EN = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en"
STRINGS_XA = REPO_ROOT / "content" / "countries" / "gb" / "strings" / "en-XA"
AUDIO_DIR = REPO_ROOT / "content" / "audio"
OUT_PATH = REPO_ROOT / "docs" / "CONTENT_HEALTH.md"


def _flatten_keys(obj: Any, prefix: str = "") -> set[str]:
    keys: set[str] = set()
    if isinstance(obj, dict):
        for k, v in obj.items():
            full = f"{prefix}.{k}" if prefix else str(k)
            if isinstance(v, (dict, list)):
                keys.update(_flatten_keys(v, full))
            else:
                keys.add(full)
    elif isinstance(obj, list):
        for idx, v in enumerate(obj):
            keys.update(_flatten_keys(v, f"{prefix}[{idx}]"))
    return keys


def generate_health_report(repo_root: Path = REPO_ROOT) -> str:
    """Build the Markdown content health report."""
    lessons_dir = repo_root / "content" / "lessons" / "gb"
    quizzes_dir = lessons_dir / "quiz"
    bank_dir = repo_root / "content" / "quizzes" / "gb" / "bank"
    rules_yaml = repo_root / "content" / "countries" / "gb" / "rules.yaml"
    strings_en = repo_root / "content" / "countries" / "gb" / "strings" / "en"
    strings_xa = repo_root / "content" / "countries" / "gb" / "strings" / "en-XA"
    audio_dir = repo_root / "content" / "audio"

    stage_stats: dict[int, dict[str, int]] = defaultdict(
        lambda: {
            "lessons": 0,
            "scenarios": 0,
            "lesson_quiz": 0,
            "bank_questions": 0,
            "voice_lines": 0,
            "badges": 0,
        }
    )
    rule_practice_counts: dict[str, int] = defaultdict(int)
    referenced_rel_paths: set[str] = set()
    stage_rules: dict[int, set[str]] = defaultdict(set)
    lesson_stage: dict[str, int] = {}
    scenario_stage: dict[str, int] = {}

    for lf in sorted(lessons_dir.glob("[0-9][0-9]-*.json")):
        lesson = json.loads(lf.read_text(encoding="utf-8"))
        st = int(lesson["stage"])
        lesson_stage[lesson["id"]] = st
        stage_stats[st]["lessons"] += 1
        stage_stats[st]["scenarios"] += len(lesson["scenarios"])
        badge_png = lessons_dir / "badges" / f"{lesson['id']}.png"
        if badge_png.is_file():
            stage_stats[st]["badges"] += 1
            referenced_rel_paths.add(f"content/lessons/gb/badges/{lesson['id']}.png")
            referenced_rel_paths.add(f"content/lessons/gb/badges/{lesson['id']}.svg")
        diag = lesson["learnCard"].get("diagram")
        if diag:
            referenced_rel_paths.add(diag)
            referenced_rel_paths.add(str(Path(diag).with_suffix(".svg")))
        for sc in lesson["scenarios"]:
            scenario_stage[sc["id"]] = st
            for rid in sc["rulesJudged"]:
                stage_rules[st].add(rid)
                if lesson["id"] != "gb-s8-19-mock-driving-test":
                    rule_practice_counts[rid] += 1

    for qf in sorted(quizzes_dir.glob("gb-*.json")):
        quiz = json.loads(qf.read_text(encoding="utf-8"))
        lid = quiz.get("lessonId", "")
        st = lesson_stage.get(lid, int(quiz.get("stage", 0)))
        stage_stats[st]["lesson_quiz"] += len(quiz.get("questions", []))

    bank_counts: dict[str, int] = {}
    for bf in sorted(bank_dir.glob("GB.*.json")):
        bank_counts[bf.stem] = len(json.loads(bf.read_text(encoding="utf-8")))
    for st, rids in stage_rules.items():
        stage_stats[st]["bank_questions"] = sum(bank_counts.get(r, 0) for r in rids)

    voice_manifest = json.loads(
        (audio_dir / "voice" / "en" / "manifest.json").read_text(encoding="utf-8")
    )
    voice_json = json.loads((strings_en / "voice.json").read_text(encoding="utf-8"))
    for entry in voice_manifest["entries"]:
        referenced_rel_paths.add(f"content/audio/voice/en/{entry['file']}")
    sfx_manifest = json.loads((audio_dir / "sfx" / "manifest.json").read_text(encoding="utf-8"))
    for entry in sfx_manifest["entries"]:
        referenced_rel_paths.add(f"content/audio/sfx/{entry['file']}")

    rules_data = yaml.safe_load(rules_yaml.read_text(encoding="utf-8"))["rules"]
    implemented_rules = [
        r["id"] for r in rules_data if r.get("implementation", {}).get("status") == "implemented"
    ]
    for key in voice_manifest["entries"]:
        k = key["key"]
        if k.startswith("lesson.") and k.endswith(".learn"):
            lid = k[len("lesson.") : -len(".learn")]
            if lid in lesson_stage:
                stage_stats[lesson_stage[lid]]["voice_lines"] += 1
        elif k.startswith("scenario.") and k.endswith(".brief"):
            sid = k[len("scenario.") : -len(".brief")]
            if sid in scenario_stage:
                stage_stats[scenario_stage[sid]]["voice_lines"] += 1
    for key in voice_json["entries"]:
        parts = key.split(".")
        if parts[-1] in ("v2", "v3"):
            parts = parts[:-1]
        if len(parts) >= 4 and parts[0] == "voice":
            rid = ".".join(parts[1:-1])
            matched = [st for st, rids in stage_rules.items() if rid in rids]
            for st in matched or [0]:
                stage_stats[st]["voice_lines"] += 1

    # Rules with < 2 practice drives
    under_practised = [
        (rid, rule_practice_counts.get(rid, 0))
        for rid in implemented_rules
        if rule_practice_counts.get(rid, 0) < 2
    ]

    # Readability errors
    readability_errors = lint_all_strings()

    # Unreferenced sounds or images
    unreferenced: list[str] = []
    for folder in (
        audio_dir / "voice" / "en",
        audio_dir / "sfx",
        lessons_dir / "diagrams",
        lessons_dir / "badges",
    ):
        if not folder.exists():
            continue
        for p in sorted(folder.rglob("*")):
            if not p.is_file() or p.suffix not in (".wav", ".png", ".svg"):
                continue
            if p.name == "contact-sheet.png":
                continue
            rel = p.relative_to(repo_root).as_posix()
            if rel not in referenced_rel_paths:
                unreferenced.append(rel)

    # Strings in en missing in en-XA
    missing_xa: list[str] = []
    for en_file in sorted(strings_en.glob("*.json")):
        xa_file = strings_xa / en_file.name
        if not xa_file.is_file():
            missing_xa.append(f"Missing file: en-XA/{en_file.name}")
            continue
        en_keys = _flatten_keys(json.loads(en_file.read_text(encoding="utf-8")))
        xa_keys = _flatten_keys(json.loads(xa_file.read_text(encoding="utf-8")))
        for k in sorted(en_keys - xa_keys):
            missing_xa.append(f"{en_file.name}: {k}")

    # Files over 5 MB
    large_files: list[tuple[str, float]] = []
    for p in sorted((repo_root / "content").rglob("*")):
        if p.is_file():
            mb = p.stat().st_size / (1024 * 1024)
            if mb > 5.0:
                large_files.append((p.relative_to(repo_root).as_posix(), round(mb, 2)))

    # Per-stage implemented vs planned rules
    implemented_set = set(implemented_rules)
    stage_rule_summary = ", ".join(
        f"S{st}: {len(rids & implemented_set)}/{len(rids)}"
        for st, rids in sorted(stage_rules.items())
    )

    lines = [
        "# Content Health Report",
        "",
        "Generated by `python -m ltl_pipeline.health`.",
        "",
        "## Per-Stage Summary",
        "",
        "| Stage | Lessons | Scenarios | Lesson Quiz | Bank | Voice Lines | Badges |",
        "|---|---|---|---|---|---|---|",
    ]
    for st in sorted(stage_stats):
        row = stage_stats[st]
        lines.append(
            f"| {st} | {row['lessons']} | {row['scenarios']} | "
            f"{row['lesson_quiz']} | {row['bank_questions']} | "
            f"{row['voice_lines']} | {row['badges']} |"
        )

    lines.extend(
        [
            "",
            "## Implemented Rules with Fewer Than 2 Practice Drives",
            "",
            *(
                [f"- `{rid}`: {cnt} practice drive(s)" for rid, cnt in under_practised]
                or ["- None (all implemented rules have >= 2 practice drives)."]
            ),
            "",
            "## Readability Issues",
            "",
            *([f"- {err}" for err in readability_errors] or ["- None (0 readability errors)."]),
            "",
            "## Unreferenced Sounds or Images",
            "",
            *([f"- `{rel}`" for rel in unreferenced[:30]] or ["- None."]),
            "",
            "## Strings in `en` Missing in `en-XA`",
            "",
            *([f"- `{item}`" for item in missing_xa[:30]] or ["- None."]),
            "",
            "## Files Over 5 MB",
            "",
            *(
                [f"- `{rel}` ({mb} MB)" for rel, mb in large_files]
                or ["- None (all files under `content/` are <= 5 MB)."]
            ),
            "",
            "## Top 10 Gaps (Priority Order)",
            "",
            (
                "1. **Implemented vs planned rules by stage:**"
                f" {len(implemented_rules)}/{len(rules_data)}"
                f" implemented overall ({stage_rule_summary})."
            ),
            f"2. **Implemented rules < 2 practice drives:** {len(under_practised)} rule(s).",
            f"3. **Readability linter errors:** {len(readability_errors)} issue(s).",
            f"4. **Missing `en-XA` strings:** {len(missing_xa)} key(s).",
            f"5. **Unreferenced audio/image assets:** {len(unreferenced)} file(s).",
            f"6. **Oversized content files (> 5 MB):** {len(large_files)} file(s).",
            (
                "7. **Stage 6 & 7 quiz banks:** theory-bank questions currently cover"
                " implemented rules only."
            ),
            (
                "8. **Store screenshots & feature graphic:** capture final 16:9 / 9:16"
                " shots from Unity."
            ),
            (
                "9. **Owner compliance placeholders:** fill the owner legal or trading name"
                " and the privacy policy URL before Play upload (the contact email is set)."
            ),
            (
                "10. **Non-English localisations:** v1 ships English (`en`) +"
                " pseudo-locale (`en-XA`) only."
            ),
            "",
            (
                "See also: [Rule status table](specs/rule-status.md)"
                " (`python -m ltl_pipeline.rule_status`) and"
                " [City pack dashboard](PACK_STATUS.md)"
                " (`python -m ltl_pipeline.pack_status`)."
            ),
            "",
        ]
    )
    return "\n".join(lines) + "\n" + "\n".join(_collect_pack_and_lesson_health(repo_root))


def _collect_pack_and_lesson_health(repo_root: Path) -> list[str]:
    """Build per-pack and per-lesson coverage sections sorted by most-blocking gaps."""
    pack_checks = [
        "roadpack.json",
        "QA.md",
        "SOURCE.md",
        "buildings.json",
        "roundabout_lanes.json",
        "dual_carriageways.json",
        "slip_joins.json",
        "signalled_crossings.json",
        "zebra_crossings.json",
        "bus_lanes.json",
        "cycle_lanes.json",
        "speed_zones.json",
    ]
    cities_dir = repo_root / "content" / "cities"
    pack_rows: list[tuple[str, int, list[str]]] = []
    if cities_dir.is_dir():
        for pdir in sorted(p for p in cities_dir.iterdir() if p.is_dir()):
            missing = [f for f in pack_checks if not (pdir / f).is_file()]
            pack_rows.append((pdir.name, len(pack_checks) - len(missing), missing))
    pack_rows.sort(key=lambda r: (-len(r[2]), r[0]))

    lessons_dir = repo_root / "content" / "lessons" / "gb"
    voice_manifest = json.loads(
        (repo_root / "content" / "audio" / "voice" / "en" / "manifest.json").read_text(
            encoding="utf-8"
        )
    )
    voice_keys = {e.get("key", "") for e in voice_manifest.get("entries", [])}
    rules_en = json.loads(
        (repo_root / "content" / "countries" / "gb" / "strings" / "en" / "rules.json").read_text(
            encoding="utf-8"
        )
    ).get("rules", {})
    theory_rules: set[str] = set()
    theory_dir = repo_root / "content" / "theory"
    if theory_dir.is_dir():
        for tp in theory_dir.glob("*.json"):
            td = json.loads(tp.read_text(encoding="utf-8"))
            for q in td.get("questions", []):
                theory_rules.update(q.get("ruleIds", []))

    checks = (
        "voice",
        ".tip",
        "diagram",
        "badge",
        "quiz",
        "variants",
        "summary",
        "revision",
        "theory",
    )
    gap_counts: dict[str, int] = {k: 0 for k in checks}
    lesson_rows: list[tuple[str, list[str], dict[str, bool]]] = []
    for lf in sorted(lessons_dir.glob("[0-9][0-9]-*.json")):
        d = json.loads(lf.read_text(encoding="utf-8"))
        lid = d["id"]
        rids = set(d["learnCard"].get("ruleIds", []))
        for sc in d["scenarios"]:
            rids.update(sc.get("rulesJudged", []))
        diag = d["learnCard"].get("diagram")
        status = {
            "voice": f"lesson.{lid}.learn" in voice_keys,
            ".tip": bool(rids) and all(bool(rules_en.get(r, {}).get("tip")) for r in rids),
            "diagram": bool(diag and (repo_root / diag).is_file()),
            "badge": (lessons_dir / "badges" / f"{lid}.png").is_file(),
            "quiz": (lessons_dir / "quiz" / f"{lid}.json").is_file(),
            "variants": any(bool(sc.get("variations")) for sc in d["scenarios"]),
            "summary": bool(d.get("summary")),
            "revision": bool(d.get("recap")),
            "theory": bool(rids & theory_rules),
        }
        missing = [k for k in checks if not status[k]]
        for k in missing:
            gap_counts[k] += 1
        lesson_rows.append((lid, missing, status))

    sorted_gaps = sorted(gap_counts.items(), key=lambda kv: (-kv[1], kv[0]))
    lesson_rows.sort(key=lambda r: (-len(r[1]), r[0]))

    out = [
        "",
        "## Per-Pack Coverage (Sorted by Missing Items)",
        "",
        "| Pack | Present | Missing |",
        "|---|---|---|",
    ]
    for name, present, missing in pack_rows:
        miss_str = ", ".join(f"`{m}`" for m in missing) if missing else "None"
        out.append(f"| `{name}` | {present}/{len(pack_checks)} | {miss_str} |")

    out.extend(
        [
            "",
            "## Lesson Asset Gaps (Sorted by Lessons Blocked)",
            "",
            "| Asset | Lessons Missing |",
            "|---|---|",
        ]
    )
    for key, cnt in sorted_gaps:
        out.append(f"| `{key}` | {cnt}/{len(lesson_rows)} |")

    out.extend(
        [
            "",
            "## Per-Lesson Asset Matrix (Sorted by Most Missing)",
            "",
            "| Lesson | voice | .tip | diagram | badge | quiz | variants | summary | revision |"
            " theory | Missing |",
            "|---|---|---|---|---|---|---|---|---|---|---|",
        ]
    )
    for lid, missing, st in lesson_rows:
        marks = " | ".join("ok" if st[k] else "MISSING" for k in checks)
        out.append(f"| `{lid}` | {marks} | {len(missing)} |")
    out.append("")
    return out


def write_health_report(out_path: Path = OUT_PATH) -> Path:
    """Write docs/CONTENT_HEALTH.md."""
    repo_root = out_path.parents[1]
    out_path.write_text(generate_health_report(repo_root), encoding="utf-8")
    return out_path


if __name__ == "__main__":
    written = write_health_report()
    print(f"Wrote {written}")
