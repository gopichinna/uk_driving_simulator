# ruff: noqa: E501
"""Compare rule constants in core/Rules.Core/*.cs against docs/specs/*.md & docs/adi-review/*.md (R76.2)."""

from __future__ import annotations

import re
from typing import Any

from ltl_pipeline.schema import REPO_ROOT

RULES_CORE_DIR = REPO_ROOT / "core" / "Rules.Core"
SPECS_DIR = REPO_ROOT / "docs" / "specs"
ADI_DIR = REPO_ROOT / "docs" / "adi-review"
OUT_MD = SPECS_DIR / "threshold-drift.md"

RULE_ID_RE = re.compile(r'"(GB\.[A-Z]+\.[A-Z0-9_]+)"')
CONST_FIELD_RE = re.compile(
    r"(?:public|private|internal)\s+(?:const\s+|static\s+|readonly\s+)*"
    r"(?:double|float|int)\s+([A-Za-z0-9_]+)\s*=\s*([0-9]+(?:\.[0-9]+)?)"
)
MULTI_FIELD_RE = re.compile(
    r"public\s+(?:double|float|int)\s+([^;]+);"
)
ASSIGN_PAIR_RE = re.compile(r"([A-Za-z0-9_]+)\s*=\s*([0-9]+(?:\.[0-9]+)?)")
DOC_NUM_RE = re.compile(r"\b([0-9]+(?:\.[0-9]+)?)\s*(?:s|sec|m|mph|m/s|deg|%)\b")


def scan_cs_thresholds() -> dict[str, dict[str, Any]]:
    """Extract {rule_id: {file, fields: {name: value}}} from core/Rules.Core/*.cs."""
    out: dict[str, dict[str, Any]] = {}
    for cs_path in sorted(RULES_CORE_DIR.glob("*.cs")):
        text = cs_path.read_text(encoding="utf-8")
        rids = sorted(set(RULE_ID_RE.findall(text)))
        if not rids:
            continue
        fields: dict[str, float] = {}
        for m in CONST_FIELD_RE.finditer(text):
            fields[m.group(1)] = float(m.group(2))
        for m in MULTI_FIELD_RE.finditer(text):
            for pm in ASSIGN_PAIR_RE.finditer(m.group(1)):
                fields[pm.group(1)] = float(pm.group(2))
        for rid in rids:
            out.setdefault(rid, {"files": set(), "fields": {}})
            out[rid]["files"].add(cs_path.name)
            out[rid]["fields"].update(fields)
    return out


def scan_doc_numbers() -> dict[str, set[str]]:
    """Collect numeric threshold tokens mentioned on lines referencing each rule_id in docs."""
    doc_vals: dict[str, set[str]] = {}
    doc_files = list(SPECS_DIR.glob("*.md")) + list(ADI_DIR.glob("*.md"))
    for p in sorted(doc_files):
        if p.name == "threshold-drift.md":
            continue
        for line in p.read_text(encoding="utf-8").splitlines():
            rids = re.findall(r"GB\.[A-Z]+\.[A-Z0-9_]+", line)
            if not rids:
                continue
            nums = set(DOC_NUM_RE.findall(line))
            if nums:
                for rid in rids:
                    doc_vals.setdefault(rid, set()).update(nums)
    return doc_vals


def build_drift_report() -> str:
    """Build markdown report comparing C# rule tuning fields against docs/specs & docs/adi-review."""
    code = scan_cs_thresholds()
    docs = scan_doc_numbers()
    lines = [
        "# Rule Threshold Drift Report (R76.2)",
        "",
        "Compares public tuning fields/constants in `core/Rules.Core/*.cs` against "
        "documented thresholds in `docs/specs/*.md` and `docs/adi-review/*.md`.",
        "",
        "| Rule ID | C# File(s) | C# Constants / Tuning Fields | Doc Numbers Found | Status |",
        "|---|---|---|---|---|",
    ]
    drift_count = 0
    for rid in sorted(code):
        info = code[rid]
        files_str = ", ".join(f"`{f}`" for f in sorted(info["files"]))
        fields = info["fields"]
        fields_str = ", ".join(f"`{k}={v:g}`" for k, v in sorted(fields.items())) or "—"
        dnums = sorted(docs.get(rid, set()), key=lambda x: (float(x), x))
        d_str = ", ".join(dnums) if dnums else "—"
        code_strs = {f"{v:g}" for v in fields.values()}
        missing_in_code = [n for n in dnums if n not in code_strs]
        if not fields and not dnums:
            status = "no numeric thresholds"
        elif not dnums:
            status = "undocumented in spec line"
        elif missing_in_code:
            status = f"check ({', '.join(missing_in_code)} in doc only)"
            drift_count += 1
        else:
            status = "aligned"
        lines.append(f"| `{rid}` | {files_str} | {fields_str} | {d_str} | {status} |")

    lines.extend(["", f"**Total rules scanned:** {len(code)} | **Potential doc/code diffs:** {drift_count}", ""])
    return "\n".join(lines)


def main() -> None:
    report = build_drift_report()
    OUT_MD.write_text(report, encoding="utf-8")
    print(f"Wrote {OUT_MD}")


if __name__ == "__main__":
    main()
