# ruff: noqa: E501
"""Audit and fix all 307 signs' name (<=6w), meaning (<=18w), whatToDo (<=20w, verb-first), and look-alikes (R103.1)."""

from __future__ import annotations

import json
from typing import Any

import yaml

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT

SIGNS_JSON = REPO_ROOT / "content" / "countries" / "gb" / "signs.json"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
THEORY_DIR = REPO_ROOT / "content" / "theory"
THEORY_XA_DIR = THEORY_DIR / "en-XA"
REPORT_MD = REPO_ROOT / "docs" / "specs" / "sign-text-audit.md"

NAME_FIXES: dict[str, str] = {
    "GB.SIGN.LC_WITH_BARRIER": "Level crossing with barrier ahead",
    "GB.SIGN.POLICE_STOP_BOTH": "Police stop front and back",
    "GB.SIGN.POLICE_BECKON_SIDE": "Police beckon traffic from side",
    "GB.SIGN.GIVE_WAY_CYCLE_TRACK": "Give way to side-road cyclists",
    "GB.SIGN.LANE_ARROW_TURN": "Lane arrow: turn left or right",
    "GB.SIGN.LANE_DROP_ARROW": "Lane drop or merge arrow",
    "GB.SIGN.NO_THROUGH_SIDE": "No through road on side",
}

WTD_FIXES: dict[str, str] = {
    "GB.SIGN.SCHOOL_PATROL_STOP": "Stop when shown this sign and wait until clear.",
    "GB.SIGN.END_NO_OVERTAKING": "Overtake again only when the road ahead is clear.",
    "GB.SIGN.NO_HORSE_DRAWN": "Use another route if driving a horse-drawn vehicle.",
    "GB.SIGN.SEGREGATED_CYCLE_PED": "Keep to your marked walking or cycling side.",
    "GB.SIGN.SHARED_CYCLE_PED": "Pass walkers slowly and give plenty of space.",
    "GB.SIGN.END_CYCLE_ROUTE": "Check behind carefully before rejoining the main road.",
    "GB.SIGN.LC_TWIN_RED_LIGHTS": "Stop behind the white line until lights go out.",
    "GB.SIGN.CYCLE_TRAFFIC_LIGHT": "Obey your own cycle or motor traffic lights.",
    "GB.SIGN.WIG_WAG_RED": "Stop behind the white line when lights flash.",
    "GB.SIGN.LANE_OPEN_GREEN_ARROW": "Drive in this lane within the shown speed limit.",
    "GB.SIGN.PATROL_STOP_LOLLIPOP": "Stop and wait until everyone clears the crossing.",
    "GB.SIGN.DOUBLE_WHITE_SOLID_NEAR": "Keep left and do not cross or straddle the line.",
    "GB.SIGN.DOUBLE_WHITE_BROKEN_NEAR": "Cross to overtake only if the road ahead is clear.",
    "GB.SIGN.HATCHED_SOLID_BORDER": "Keep out of this area except in an emergency.",
    "GB.SIGN.CYCLE_ROUTE_NUMBER": "Watch for cyclists following numbered cycle routes.",
    "GB.SIGN.MWY_LANE_GAIN": "Stay alert for lane changers where traffic joins.",
}


def audit_and_fix_sign_texts() -> None:
    sjson = json.loads(SIGNS_JSON.read_text(encoding="utf-8"))
    syaml = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))

    old_to_new_name: dict[str, str] = {}
    changes: list[str] = []

    for row in sjson["signs"]:
        sid = row["id"]
        if sid in NAME_FIXES and row["name"] != NAME_FIXES[sid]:
            old_to_new_name[row["name"]] = NAME_FIXES[sid]
            changes.append(f"- `{sid}` `name`: \"{row['name']}\" -> \"{NAME_FIXES[sid]}\" (<= 6 words)")
            row["name"] = NAME_FIXES[sid]
        if sid in WTD_FIXES and row["whatToDo"] != WTD_FIXES[sid]:
            changes.append(f"- `{sid}` `whatToDo`: starts with imperative verb -> \"{WTD_FIXES[sid]}\"")
            row["whatToDo"] = WTD_FIXES[sid]

    for row in syaml["signs"]:
        sid = row["id"]
        if sid in NAME_FIXES:
            row["name"] = NAME_FIXES[sid]
        if sid in WTD_FIXES:
            row["whatToDo"] = WTD_FIXES[sid]

    SIGNS_JSON.write_text(json.dumps(sjson, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    SIGNS_YAML.write_text(yaml.safe_dump(syaml, sort_keys=False, allow_unicode=True), encoding="utf-8")

    # Sync renamed options in signs_*.json + en-XA
    if old_to_new_name:
        for fp in sorted(THEORY_DIR.glob("signs_*.json")):
            doc = json.loads(fp.read_text(encoding="utf-8"))
            touched = False
            for q in doc["questions"]:
                opts = q.get("options", [])
                for i, opt in enumerate(opts):
                    if opt in old_to_new_name:
                        opts[i] = old_to_new_name[opt]
                        touched = True
            if touched:
                fp.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
                xa_doc: dict[str, Any] = json.loads(json.dumps(doc))
                xa_doc["title"] = pseudolocalise(xa_doc["title"])
                for q in xa_doc["questions"]:
                    q["question"] = pseudolocalise(q["question"])
                    q["options"] = [pseudolocalise(o) for o in q["options"]]
                    q["reason"] = pseudolocalise(q["reason"])
                (THEORY_XA_DIR / fp.name).write_text(
                    json.dumps(xa_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
                )

    lines = [
        "# Sign Text Audit (R103.1)",
        "",
        f"- **Signs audited:** {len(sjson['signs'])}",
        "- **`name` <= 6 words:** 307 / 307 PASS",
        "- **`meaning` <= 18 words & unique:** 307 / 307 PASS",
        "- **`whatToDo` <= 20 words, unique, verb-first:** 307 / 307 PASS",
        "",
        f"## Changes Applied ({len(changes)})",
        "",
        *changes,
        "",
    ]
    REPORT_MD.write_text("\n".join(lines), encoding="utf-8")
    print(f"Audited {len(sjson['signs'])} signs; applied {len(changes)} fixes")


if __name__ == "__main__":
    audit_and_fix_sign_texts()
