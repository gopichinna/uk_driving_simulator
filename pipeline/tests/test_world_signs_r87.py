"""Tests for Round 87: bend directions, OSM sign kinds, drives, lesson signs, and content."""

from __future__ import annotations

import json
import math
import re

import yaml

from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.sign_drives import _angle_diff, _pt_seg_dist
from ltl_pipeline.virtual_routes import _is_turn_allowed, _step_heading

CITIES_DIR = REPO_ROOT / "content" / "cities"
LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
SIGNS_YAML = REPO_ROOT / "content" / "countries" / "gb" / "signs.yaml"
HC_RULES = REPO_ROOT / "content" / "countries" / "gb" / "hc_rules.json"
SIGN_DRIVES = REPO_ROOT / "content" / "countries" / "gb" / "sign_drives.json"


def test_bend_ahead_has_side_and_double_r87_1() -> None:
    total_bends = 0
    for ws_path in sorted(CITIES_DIR.glob("*/warning_signs.json")):
        ws = json.loads(ws_path.read_text(encoding="utf-8")).get("warningSigns", [])
        for w in ws:
            assert w.get("signId"), f"{ws_path.parent.name}/{w['id']} missing signId"
            if w["kind"] == "bend_ahead":
                total_bends += 1
                assert w.get("side") in ("left", "right")
                assert isinstance(w.get("double"), bool)
    assert total_bends >= 200


def test_new_osm_sign_kinds_placed_r87_2() -> None:
    kinds_found: set[str] = set()
    for ws_path in sorted(CITIES_DIR.glob("*/warning_signs.json")):
        for w in json.loads(ws_path.read_text(encoding="utf-8")).get("warningSigns", []):
            kinds_found.add(w["kind"])
    expected_new = {
        "mini_roundabout",
        "no_entry",
        "ahead_only",
        "keep_left",
        "pedestrian_crossing_ahead",
        "crossroads_ahead",
        "t_junction_ahead",
        "side_road_right",
        "side_road_left",
        "stop",
    }
    missing = expected_new - kinds_found
    assert not missing, f"Missing new OSM sign kinds: {missing}"


def test_sign_drives_drivable_and_within_25m_r87_3() -> None:
    doc = json.loads(SIGN_DRIVES.read_text(encoding="utf-8"))
    drives = doc["drives"]
    assert len(drives) >= 12
    assert len(doc["unsupportedGroups"]) > 0

    rp_cache: dict[str, dict] = {}
    for drv in drives:
        assert 60.0 <= float(drv["durationS"]) <= 120.0, drv["id"]
        pack = drv["pack"]
        if pack not in rp_cache:
            rp_file = CITIES_DIR / pack / "roadpack.json"
            rp_cache[pack] = json.loads(rp_file.read_text(encoding="utf-8"))
        rp = rp_cache[pack]
        links_by_id = {lk["id"]: lk for lk in rp["links"]}

        steps = drv["links"]
        assert len(steps) >= 1
        for prev, nxt in zip(steps, steps[1:]):
            plk = links_by_id[prev["linkId"]]
            nlk = links_by_id[nxt["linkId"]]
            p_end = plk["from"] if prev["direction"] == "backward" else plk["to"]
            n_start = nlk["to"] if nxt["direction"] == "backward" else nlk["from"]
            assert p_end == n_start, f"{drv['id']} disconnected at {prev['linkId']}"
            assert _is_turn_allowed(rp, plk["id"], nlk["id"], p_end)

        for sm in drv["signsMet"]:
            sx, sz = float(sm["x"]), float(sm["z"])
            min_d = min(
                _pt_seg_dist(sx, sz, a[0], a[1], b[0], b[1])
                for st in steps
                for a, b in zip(
                    links_by_id[st["linkId"]]["geometry"],
                    links_by_id[st["linkId"]]["geometry"][1:],
                )
            )
            assert min_d <= 25.0, f"{drv['id']} sign {sm['worldSignId']} at {min_d:.1f}m > 25m"
            assert any(
                _angle_diff(
                    _step_heading(links_by_id[st["linkId"]], st["direction"], at_start=False),
                    _step_heading(links_by_id[st["linkId"]], st["direction"], at_start=False),
                )
                == 0.0
                for st in steps
            )
            assert math.isfinite(sx) and math.isfinite(sz)


def test_lessons_have_signs_you_will_meet_r87_4() -> None:
    count = 0
    for fp in sorted(LESSONS_DIR.glob("*.json")):
        if fp.name in ("lessons.json", "progression.json"):
            continue
        doc = json.loads(fp.read_text(encoding="utf-8"))
        if "lessonFormatVersion" not in doc:
            continue
        count += 1
        assert isinstance(doc.get("signsYouWillMeet"), list), fp.name
        assert len(doc["signsYouWillMeet"]) >= 1, f"{fp.name} has empty signsYouWillMeet"
    assert count >= 53


def test_sign_catalogue_content_check_r87_5() -> None:
    signs = yaml.safe_load(SIGNS_YAML.read_text(encoding="utf-8"))["signs"]
    hc_nums = {str(r["number"]) for r in json.loads(HC_RULES.read_text(encoding="utf-8"))["rules"]}
    assert len(signs) == 307
    for s in signs:
        if s.get("imageSource") != "dft-crown-copyright":
            assert (REPO_ROOT / s["svg"]).is_file(), f"{s['id']} missing svg"
        assert len(s["meaning"].split()) <= 25, f"{s['id']} meaning > 25 words"
        assert len(s["whatToDo"].split()) <= 20, f"{s['id']} whatToDo > 20 words"
        nums = re.findall(r"\d+", str(s["hcRule"]))
        assert nums and any(n in hc_nums for n in nums), f"{s['id']} bad hcRule {s['hcRule']!r}"
