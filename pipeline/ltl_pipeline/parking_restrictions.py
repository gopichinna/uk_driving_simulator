"""Extract parking_restrictions.json from OSM tags for every city pack."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.lane_changes import load_osm_way_tags
from ltl_pipeline.schema import REPO_ROOT, validate_parkingrestrictions_file

CITIES_DIR = REPO_ROOT / "content" / "cities"
FALLBACK_NOTE = (
    "OSM rarely tags kerbside yellow lines; where untagged, the game can assume no stopping"
    " within 10 m of junctions (Rule 243), on crossing zig-zags (Rule 191), and on red/clearway"
    " primary arteries."
)


def _classify_parking_tags(tags: dict[str, str]) -> list[tuple[str, str, str | None]]:
    """Return list of (side, kind, condition) from OSM way tags."""
    out: list[tuple[str, str, str | None]] = []
    for side_tag, side_name in (
        ("parking:both", "both"),
        ("parking:left", "left"),
        ("parking:right", "right"),
        ("parking:lane:both", "both"),
        ("parking:lane:left", "left"),
        ("parking:lane:right", "right"),
    ):
        val = tags.get(side_tag, "").lower()
        cond = (
            tags.get(f"parking:condition:{side_name}")
            or tags.get(f"parking:{side_name}:restriction")
            or tags.get("parking:condition")
        )
        if val in ("no_stopping", "no_standing"):
            out.append((side_name, "no_stopping", cond))
        elif val in ("no_parking", "no"):
            kind = "double_yellow" if (cond and "double_yellow" in cond.lower()) else "no_parking"
            out.append((side_name, kind, cond))
        elif cond and any(
            k in cond.lower() for k in ("no_stopping", "no_parking", "double_yellow")
        ):
            k_low = cond.lower()
            kind = (
                "double_yellow"
                if "double_yellow" in k_low
                else ("no_stopping" if "no_stopping" in k_low else "conditional")
            )
            out.append((side_name, kind, cond))
    if not out:
        restr = tags.get("restriction", "").lower()
        if restr in ("no_stopping", "no_parking"):
            out.append(("both", restr, None))
    return out


def build_parking_restrictions_for_pack(
    city_dir: Path, way_tags: dict[int, dict[str, str]]
) -> dict[str, Any]:
    """Build, validate, and write parking_restrictions.json for city_dir, updating QA.md."""
    rp = json.loads((city_dir / "roadpack.json").read_text(encoding="utf-8"))
    restrictions: list[dict[str, Any]] = []
    tagged_links = 0

    for lk in sorted(rp["links"], key=lambda x: x["id"]):
        osm_id = lk.get("osmWayId")
        tags = way_tags.get(int(osm_id), {}) if osm_id else {}
        found = _classify_parking_tags(tags)
        if found:
            tagged_links += 1
            for side, kind, cond in found:
                restrictions.append(
                    {
                        "linkId": lk["id"],
                        "side": side,
                        "kind": kind,
                        "condition": cond,
                        "source": "osm_tag",
                    }
                )

    total_links = len(rp["links"])
    pct = round((100.0 * tagged_links / total_links), 2) if total_links else 0.0
    doc = {
        "parkingRestrictionsFormatVersion": "0.1",
        "packId": rp["packId"],
        "coverage": {
            "totalLinks": total_links,
            "taggedLinks": tagged_links,
            "coveragePct": pct,
            "note": FALLBACK_NOTE,
        },
        "restrictions": restrictions,
    }
    out_path = city_dir / "parking_restrictions.json"
    out_path.write_text(json.dumps(doc, indent=2) + "\n", encoding="utf-8")
    validate_parkingrestrictions_file(out_path)

    qa_path = city_dir / "QA.md"
    if qa_path.is_file():
        qa_text = qa_path.read_text(encoding="utf-8")
        marker = "## Parking Restrictions (R64.4)"
        section = (
            f"\n{marker}\n"
            f"- Tagged links: {tagged_links} / {total_links} ({pct}%)\n"
            f"- Restriction entries: {len(restrictions)}\n"
            f"- Coverage note: {FALLBACK_NOTE}\n"
        )
        if marker in qa_text:
            qa_text = qa_text.split(marker)[0].rstrip() + "\n" + section
        else:
            qa_text = qa_text.rstrip() + "\n" + section
        qa_path.write_text(qa_text, encoding="utf-8")

    return doc


def main() -> None:
    city_dirs = sorted(p for p in CITIES_DIR.iterdir() if p.is_dir())
    way_ids: set[int] = set()
    for cdir in city_dirs:
        rp = json.loads((cdir / "roadpack.json").read_text(encoding="utf-8"))
        for lk in rp["links"]:
            if lk.get("osmWayId"):
                way_ids.add(int(lk["osmWayId"]))
    way_tags = load_osm_way_tags(way_ids)
    for cdir in city_dirs:
        doc = build_parking_restrictions_for_pack(cdir, way_tags)
        cov = doc["coverage"]
        print(
            f"{cdir.name}: {cov['taggedLinks']}/{cov['totalLinks']}"
            f" ({cov['coveragePct']}%) links, {len(doc['restrictions'])} entries"
        )


if __name__ == "__main__":
    main()
