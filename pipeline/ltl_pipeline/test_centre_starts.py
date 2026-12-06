# ruff: noqa: E501
"""Generate test centre opening sequences tied to the first links of each virtual test route (R84.5)."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

from ltl_pipeline.pseudolocale import pseudolocalise
from ltl_pipeline.schema import REPO_ROOT
from ltl_pipeline.virtual_routes import MOCK_TEST_PACKS, ROUTES_DIR

EXAMINER_PATH = REPO_ROOT / "content" / "virtual_test" / "examiner.json"
EXAMINER_XA_PATH = REPO_ROOT / "content" / "virtual_test" / "en-XA" / "examiner.json"
OUT_PATH = REPO_ROOT / "content" / "virtual_test" / "test_centre_starts.json"


def build_test_centre_starts() -> dict[str, Any]:
    """Generate opening 3-instruction sequences for all 18 virtual test routes."""
    ex_doc = json.loads(EXAMINER_PATH.read_text(encoding="utf-8"))
    ex_keys = set(ex_doc["entries"].keys())

    # Keep en-XA/examiner.json in sync
    EXAMINER_XA_PATH.parent.mkdir(parents=True, exist_ok=True)
    xa_ex = {
        **ex_doc,
        "language": "en-XA",
        "entries": {k: pseudolocalise(v) for k, v in ex_doc["entries"].items()},
    }
    EXAMINER_XA_PATH.write_text(
        json.dumps(xa_ex, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    routes_out: dict[str, Any] = {}
    for pack in MOCK_TEST_PACKS:
        for n in (1, 2, 3):
            rid = f"{pack}_{n}"
            vr = json.loads((ROUTES_DIR / f"{rid}.json").read_text(encoding="utf-8"))
            first_links = [s["linkId"] for s in vr["links"][:3]]
            first_inst = (
                vr["instructions"][0]["lineId"]
                if vr["instructions"]
                else "examiner.inst.follow_ahead"
            )
            if not first_inst.startswith("examiner."):
                first_inst = "examiner.inst.follow_ahead"

            seq = [
                {
                    "stepIndex": 0,
                    "linkId": first_links[0],
                    "lineId": "examiner.start.leave_centre",
                },
                {
                    "stepIndex": 1 if len(first_links) > 1 else 0,
                    "linkId": first_links[min(1, len(first_links) - 1)],
                    "lineId": "examiner.start.join_road",
                },
                {
                    "stepIndex": 2 if len(first_links) > 2 else 0,
                    "linkId": first_links[min(2, len(first_links) - 1)],
                    "lineId": first_inst,
                },
            ]
            for item in seq:
                assert item["lineId"] in ex_keys, f"Missing examiner line {item['lineId']}"
            routes_out[rid] = {
                "pack": pack,
                "startLinkId": first_links[0],
                "sequence": seq,
            }

    return {
        "testCentreStartsFormatVersion": "0.1",
        "country": "GB",
        "routes": routes_out,
    }


def write_test_centre_starts(path: Path = OUT_PATH) -> dict[str, Any]:
    data = build_test_centre_starts()
    path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    return data


def main() -> None:
    data = write_test_centre_starts()
    print(f"Wrote {OUT_PATH} for {len(data['routes'])} routes.")


if __name__ == "__main__":
    main()
