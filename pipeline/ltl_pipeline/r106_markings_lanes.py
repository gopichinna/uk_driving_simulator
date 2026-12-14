"""R106.1 & R106.2: Export markings.json and lanes.json per map from OSM + roadpack data."""

from __future__ import annotations

import json
import math
from pathlib import Path
from typing import Any

import osmium

from ltl_pipeline.schema import REPO_ROOT

PBF_PATH = REPO_ROOT / "pipeline" / "cache" / "west-midlands-latest.osm.pbf"
CITIES_DIR = REPO_ROOT / "content" / "cities"
TARGET_CITIES = (
    "wolverhampton",
    "coventry",
    "ring_road_practice",
    "m54-j2",
    "queslett_roundabout",
)

ODBL_SOURCE = {
    "attribution": "© OpenStreetMap contributors",
    "odblLicence": "ODbL 1.0 (https://opendatacommons.org/licenses/odbl/)",
}


class _OsmCollector(osmium.SimpleHandler):
    def __init__(self, target_ways: set[int], target_nodes: set[int]) -> None:
        super().__init__()
        self.target_ways = target_ways
        self.target_nodes = target_nodes
        self.way_tags: dict[int, dict[str, str]] = {}
        self.node_tags: dict[int, dict[str, str]] = {}

    def node(self, n: osmium.osm.Node) -> None:
        if n.id in self.target_nodes and len(n.tags) > 0:
            self.node_tags[n.id] = {t.k: t.v for t in n.tags}

    def way(self, w: osmium.osm.Way) -> None:
        if w.id in self.target_ways:
            self.way_tags[w.id] = {t.k: t.v for t in w.tags}


def _parse_turn_lanes(raw: str) -> list[dict[str, Any]]:
    lanes: list[dict[str, Any]] = []
    for idx, token in enumerate(raw.split("|")):
        parts = [p.strip() for p in token.split(";") if p.strip()]
        if not parts:
            parts = ["none"]
        lanes.append({"laneIndex": idx, "allowedTurns": parts})
    return lanes


def _heading_deg(geom: list[list[float]], at_end: bool = True) -> float:
    if len(geom) < 2:
        return 0.0
    a, b = (geom[-2], geom[-1]) if at_end else (geom[0], geom[1])
    return round(math.degrees(math.atan2(b[0] - a[0], b[1] - a[1])) % 360.0, 2)


def _extract_yellow_lines(tags: dict[str, str]) -> list[tuple[str, str, dict[str, str]]]:
    out: list[tuple[str, str, dict[str, str]]] = []
    for side in ("left", "right", "both"):
        cond = tags.get(f"parking:condition:{side}", "") or tags.get(f"parking:{side}", "")
        restr = tags.get(f"parking:{side}:restriction", "")
        if "no_stopping" in cond or "no_stopping" in restr:
            out.append(("no_stopping", side, {k: v for k, v in tags.items() if "parking" in k}))
        elif "no_parking" in cond or "no_waiting" in cond or "no_parking" in restr:
            is_dbl = "double" in str(tags) or "no_waiting" in cond
            kind = "double_yellow" if is_dbl else "single_yellow"
            out.append((kind, side, {k: v for k, v in tags.items() if "parking" in k}))
    return out


def build_markings_and_lanes(
    cities: tuple[str, ...] = TARGET_CITIES,
    pbf_path: Path = PBF_PATH,
) -> dict[str, dict[str, int]]:
    """Build markings.json and lanes.json for each target city."""
    roadpacks: dict[str, dict[str, Any]] = {}
    target_ways: set[int] = set()
    target_nodes: set[int] = set()

    for c in cities:
        rp = json.loads((CITIES_DIR / c / "roadpack.json").read_text(encoding="utf-8"))
        roadpacks[c] = rp
        for lk in rp["links"]:
            if lk.get("osmWayId"):
                target_ways.add(int(lk["osmWayId"]))
        for nd in rp.get("nodes", []):
            if nd.get("osmId"):
                target_nodes.add(int(nd["osmId"]))

    collector = _OsmCollector(target_ways, target_nodes)
    if pbf_path.is_file():
        collector.apply_file(str(pbf_path))

    summary: dict[str, dict[str, int]] = {}
    for c in cities:
        cdir = CITIES_DIR / c
        rp = roadpacks[c]
        nodes_by_id = {n["id"]: n for n in rp.get("nodes", [])}
        links_by_id = {lk["id"]: lk for lk in rp["links"]}

        box_junctions: list[dict[str, Any]] = []
        double_whites: list[dict[str, Any]] = []
        yellow_lines: list[dict[str, Any]] = []
        bus_lanes: list[dict[str, Any]] = []
        cycle_lanes: list[dict[str, Any]] = []
        hatched_islands: list[dict[str, Any]] = []
        stop_gw_lines: list[dict[str, Any]] = []

        # 1. Bus lanes & cycle lanes from existing OSM-derived files
        if (cdir / "bus_lanes.json").is_file():
            bl_data = json.loads((cdir / "bus_lanes.json").read_text(encoding="utf-8"))
            for item in bl_data.get("lanes", []):
                lid = item.get("linkId", "")
                lk = links_by_id.get(lid)
                if not lk or len(lk.get("geometry", [])) < 2:
                    continue
                bus_lanes.append(
                    {
                        "linkId": lid,
                        "wayId": int(lk.get("osmWayId", 0)),
                        "side": item.get("side", "left"),
                        "hours": item.get("hours") or "all",
                        "geometry": lk["geometry"],
                        "source": "osm",
                    }
                )

        if (cdir / "cycle_lanes.json").is_file():
            cl_data = json.loads((cdir / "cycle_lanes.json").read_text(encoding="utf-8"))
            for item in cl_data.get("lanes", []):
                lid = item.get("linkId", "")
                lk = links_by_id.get(lid)
                if not lk or len(lk.get("geometry", [])) < 2:
                    continue
                cycle_lanes.append(
                    {
                        "linkId": lid,
                        "wayId": int(lk.get("osmWayId", 0)),
                        "kind": "solid" if item.get("mandatory") else "broken",
                        "side": item.get("side", "left"),
                        "geometry": lk["geometry"],
                        "source": "osm",
                    }
                )

        # 2. Parking / yellow lines from OSM tags & parking_restrictions.json
        seen_yellow: set[tuple[str, str]] = set()
        if (cdir / "parking_restrictions.json").is_file():
            pr_data = json.loads((cdir / "parking_restrictions.json").read_text(encoding="utf-8"))
            for item in pr_data.get("restrictions", []):
                lid = item.get("linkId", "")
                lk = links_by_id.get(lid)
                if not lk or len(lk.get("geometry", [])) < 2:
                    continue
                kind = item.get("kind", "double_yellow")
                if kind not in ("double_yellow", "single_yellow", "no_stopping"):
                    kind = "double_yellow"
                side = item.get("side", "left")
                if side not in ("left", "right", "both"):
                    side = "left"
                seen_yellow.add((lid, side))
                yellow_lines.append(
                    {
                        "linkId": lid,
                        "wayId": int(lk.get("osmWayId", 0)),
                        "kind": kind,
                        "side": side,
                        "geometry": lk["geometry"],
                        "source": "osm",
                    }
                )

        # 3. Link-level OSM tags (parking, overtaking=no -> double white, turn:lanes)
        approaches: list[dict[str, Any]] = []
        approaches_without: list[str] = []
        for lk in rp["links"]:
            wid = int(lk.get("osmWayId", 0))
            tags = collector.way_tags.get(wid, {})
            geom = lk.get("geometry", [])
            if len(geom) >= 2:
                for kind, side, ptags in _extract_yellow_lines(tags):
                    if (lk["id"], side) not in seen_yellow:
                        seen_yellow.add((lk["id"], side))
                        yellow_lines.append(
                            {
                                "linkId": lk["id"],
                                "wayId": wid,
                                "kind": kind,
                                "side": side,
                                "geometry": geom,
                                "source": "osm",
                                "osmTags": ptags,
                            }
                        )
                if tags.get("overtaking") == "no" and not lk.get("oneway"):
                    double_whites.append(
                        {
                            "linkId": lk["id"],
                            "wayId": wid,
                            "geometry": geom,
                            "source": "osm",
                            "osmTags": {"overtaking": "no"},
                        }
                    )

            # Turn:lanes export (R106.2)
            fwd_tl = (
                tags.get("turn:lanes:forward")
                or tags.get("turn:lanes")
                or lk.get("turnLanesForward")
            )
            bwd_tl = tags.get("turn:lanes:backward")
            if fwd_tl:
                approaches.append(
                    {
                        "linkId": lk["id"],
                        "wayId": wid,
                        "direction": "forward",
                        "turnLanesRaw": str(fwd_tl),
                        "lanes": _parse_turn_lanes(str(fwd_tl)),
                        "source": "osm",
                    }
                )
            if bwd_tl:
                approaches.append(
                    {
                        "linkId": lk["id"],
                        "wayId": wid,
                        "direction": "backward",
                        "turnLanesRaw": str(bwd_tl),
                        "lanes": _parse_turn_lanes(str(bwd_tl)),
                        "source": "osm",
                    }
                )
            if not fwd_tl and not bwd_tl and lk.get("inMainNetwork"):
                approaches_without.append(lk["id"])

        # 4. Box junctions at signalised nodes (OSM junction=yes vs inferred)
        for idx, sp in enumerate(rp.get("signalPlans", [])):
            nid = sp.get("nodeId", "")
            nd = nodes_by_id.get(nid)
            if not nd:
                continue
            ntags = collector.node_tags.get(int(nd.get("osmId", 0)), {})
            is_osm = ntags.get("junction") == "yes"
            box_junctions.append(
                {
                    "id": f"box_{idx}_{nid}",
                    "nodeId": nid,
                    "x": round(float(nd["x"]), 3),
                    "z": round(float(nd["z"]), 3),
                    "halfExtentM": 6.5,
                    "source": "osm" if is_osm else "inferred",
                    "note": (
                        "OSM junction=yes + traffic_signals"
                        if is_osm
                        else "Signalised junction candidate (not tagged yellow_box in OSM)"
                    ),
                }
            )

        # 5. Stop / give-way lines from OSM highway=stop/give_way nodes and junctionPriority
        seen_sgw: set[str] = set()
        for nd in rp.get("nodes", []):
            ntags = collector.node_tags.get(int(nd.get("osmId", 0)), {})
            hw = ntags.get("highway", "")
            if hw in ("stop", "give_way"):
                kind = hw
                for lk in rp["links"]:
                    if lk.get("to") == nd["id"] and len(lk.get("geometry", [])) >= 2:
                        seen_sgw.add(f"{nd['id']}_{lk['id']}")
                        stop_gw_lines.append(
                            {
                                "id": f"sgw_{nd['id']}_{lk['id']}",
                                "nodeId": nd["id"],
                                "linkId": lk["id"],
                                "kind": kind,
                                "x": round(float(nd["x"]), 3),
                                "z": round(float(nd["z"]), 3),
                                "headingDeg": _heading_deg(lk["geometry"], at_end=True),
                                "source": "osm",
                            }
                        )

        for jp in rp.get("junctionPriority", []):
            nid = jp.get("nodeId", "")
            nd = nodes_by_id.get(nid)
            if not nd or jp.get("controlledBy") != "uncontrolled":
                continue
            majors = set(jp.get("majorLinks", []))
            for lk in rp["links"]:
                if lk.get("to") != nid or lk["id"] in majors or len(lk.get("geometry", [])) < 2:
                    continue
                key = f"{nid}_{lk['id']}"
                if key in seen_sgw:
                    continue
                seen_sgw.add(key)
                stop_gw_lines.append(
                    {
                        "id": f"sgw_{key}",
                        "nodeId": nid,
                        "linkId": lk["id"],
                        "kind": "give_way",
                        "x": round(float(nd["x"]), 3),
                        "z": round(float(nd["z"]), 3),
                        "headingDeg": _heading_deg(lk["geometry"], at_end=True),
                        "source": "inferred",
                    }
                )

        # 6. Hatched / mini-roundabout islands
        if (cdir / "mini_roundabouts.json").is_file():
            mr_data = json.loads((cdir / "mini_roundabouts.json").read_text(encoding="utf-8"))
            for idx, mr in enumerate(mr_data.get("miniRoundabouts", [])):
                hatched_islands.append(
                    {
                        "id": f"mini_{idx}_{mr.get('nodeId', idx)}",
                        "nodeId": str(mr.get("nodeId", "")),
                        "x": round(float(mr.get("x", 0.0)), 3),
                        "z": round(float(mr.get("z", 0.0)), 3),
                        "radiusM": round(float(mr.get("radiusM", 2.5)), 2),
                        "source": "osm",
                        "note": "OSM highway=mini_roundabout",
                    }
                )

        all_items = (
            box_junctions
            + double_whites
            + yellow_lines
            + bus_lanes
            + cycle_lanes
            + hatched_islands
            + stop_gw_lines
        )
        osm_cnt = sum(1 for it in all_items if it["source"] == "osm")
        inf_cnt = sum(1 for it in all_items if it["source"] == "inferred")

        markings_doc = {
            "markingsFormatVersion": "0.1",
            "cityId": c,
            "source": ODBL_SOURCE,
            "boxJunctions": box_junctions,
            "doubleWhiteLines": double_whites,
            "yellowLines": yellow_lines,
            "busLanes": bus_lanes,
            "cycleLanes": cycle_lanes,
            "hatchedIslands": hatched_islands,
            "stopGiveWayLines": stop_gw_lines,
            "summary": {"osmDerivedCount": osm_cnt, "inferredCount": inf_cnt},
        }
        (cdir / "markings.json").write_text(
            json.dumps(markings_doc, indent=2) + "\n", encoding="utf-8"
        )

        lanes_doc = {
            "lanesFormatVersion": "0.1",
            "cityId": c,
            "source": ODBL_SOURCE,
            "approaches": approaches,
            "approachesWithoutTurnLanes": approaches_without,
        }
        (cdir / "lanes.json").write_text(
            json.dumps(lanes_doc, indent=2) + "\n", encoding="utf-8"
        )

        summary[c] = {
            "osm": osm_cnt,
            "inferred": inf_cnt,
            "turn_lane_approaches": len(approaches),
            "no_turn_lanes": len(approaches_without),
        }
    return summary


if __name__ == "__main__":
    res = build_markings_and_lanes()
    for city, st in res.items():
        print(f"{city}: {st}")
