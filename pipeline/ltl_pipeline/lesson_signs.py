"""Populate signsYouWillMeet on every lesson in content/lessons/gb (R87.4)."""

from __future__ import annotations

import json
import math
from typing import Any

from ltl_pipeline.schema import REPO_ROOT, validate_lesson_file
from ltl_pipeline.sign_drives import _load_pack_signs

LESSONS_DIR = REPO_ROOT / "content" / "lessons" / "gb"
CITIES_DIR = REPO_ROOT / "content" / "cities"

COURSE_TO_PACK = {
    "town": "wolverhampton",
    "roundabout": "queslett_roundabout",
    "two_lane_roundabout": "queslett_roundabout",
    "dual_carriageway": "ring_road_practice",
    "motorway": "m54-j2",
}


def _anchor_xy(
    pack: str,
    anchor: str,
    anchors_cache: dict[str, dict[str, tuple[float, float]]],
) -> tuple[float, float] | None:
    if pack not in anchors_cache:
        apath = CITIES_DIR / pack / "anchors.json"
        amap: dict[str, tuple[float, float]] = {}
        if apath.is_file():
            adoc = json.loads(apath.read_text(encoding="utf-8"))
            if isinstance(adoc, dict):
                for k, v in adoc.items():
                    if isinstance(v, dict) and "x" in v and "z" in v:
                        amap[k] = (float(v["x"]), float(v["z"]))
        anchors_cache[pack] = amap
    amap = anchors_cache[pack]
    if anchor in amap:
        return amap[anchor]
    if amap:
        return next(iter(amap.values()))
    return None


def populate_lesson_signs() -> int:
    signs_cache: dict[str, list[dict[str, Any]]] = {}
    anchors_cache: dict[str, dict[str, tuple[float, float]]] = {}
    updated = 0

    for fp in sorted(LESSONS_DIR.glob("*.json")):
        if fp.name in ("lessons.json", "progression.json"):
            continue
        doc = json.loads(fp.read_text(encoding="utf-8"))
        if "lessonFormatVersion" not in doc:
            continue
        found: list[str] = []
        seen: set[str] = set()
        for sc in doc.get("scenarios", []):
            pack = COURSE_TO_PACK.get(sc["course"], sc["course"])
            if not (CITIES_DIR / pack).is_dir():
                continue
            if pack not in signs_cache:
                signs_cache[pack] = _load_pack_signs(pack)
            pt = _anchor_xy(pack, sc["anchor"], anchors_cache)
            nearby: list[tuple[float, str]] = []
            for s in signs_cache[pack]:
                d = math.hypot(s["x"] - pt[0], s["z"] - pt[1]) if pt else 0.0
                if pt is None or d <= 250.0:
                    nearby.append((d, s["signId"]))
            nearby.sort(key=lambda item: item[0])
            for _, sid in nearby:
                if sid not in seen:
                    seen.add(sid)
                    found.append(sid)
                    if len(found) >= 12:
                        break
            if len(found) >= 12:
                break

        doc["signsYouWillMeet"] = found
        fp.write_text(json.dumps(doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
        validate_lesson_file(fp)
        updated += 1

    return updated


def main() -> None:
    n = populate_lesson_signs()
    print(f"Updated signsYouWillMeet on {n} lessons.")


if __name__ == "__main__":
    main()
