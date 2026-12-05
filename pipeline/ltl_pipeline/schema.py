"""Schema validation helpers for RoadPack v0 and RulePack v0."""

from __future__ import annotations

import json
from pathlib import Path
from typing import Any

import jsonschema
import yaml

REPO_ROOT = Path(__file__).resolve().parents[2]
ROADPACK_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "roadpack.v0.schema.json"
RULEPACK_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "rulepack.v0.schema.json"
STRINGS_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "strings.v0.schema.json"
SIGNS_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "signs.v0.schema.json"
LESSON_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "lesson.v0.schema.json"
ROUTE_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "route.v0.schema.json"
TESTMARKING_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "testmarking.v0.schema.json"
RULEINDEX_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "ruleindex.v0.schema.json"
BUILDINGS_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "buildings.v0.schema.json"
SCENARIO_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "scenario.v0.schema.json"
QUIZ_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "quiz.v0.schema.json"
PROGRESSION_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "progression.v0.schema.json"
PEDROUTES_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "pedroutes.v0.schema.json"
POIS_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "pois.v0.schema.json"
SIGNS_PLACED_SCHEMA_PATH = REPO_ROOT / "content" / "schemas" / "signs-placed.v0.schema.json"
ROUNDABOUT_FURNITURE_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "roundabout-furniture.v0.schema.json"
)
ROUNDABOUTLANES_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "roundaboutlanes.v0.schema.json"
)
DUALCARRIAGEWAYS_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "dualcarriageways.v0.schema.json"
)
SLIPJOINS_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "slipjoins.v0.schema.json"
)
STREETLIGHTS_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "streetlights.v0.schema.json"
)
TREES_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "trees.v0.schema.json"
)
CROSSINGFURNITURE_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "crossingfurniture.v0.schema.json"
)
SMALLFURNITURE_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "smallfurniture.v0.schema.json"
)
GANTRY_MESSAGES_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "gantry-messages.v0.schema.json"
)
RULEFIXTURE_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "rulefixture.v0.schema.json"
)
LANECHANGES_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "lanechanges.v0.schema.json"
)
SIGNALLEDCROSSINGS_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "signalledcrossings.v0.schema.json"
)
ZEBRACROSSINGS_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "zebracrossings.v0.schema.json"
)
PARKINGRESTRICTIONS_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "parkingrestrictions.v0.schema.json"
)
CONDITIONS_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "conditions.v0.schema.json"
)
BUSLANES_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "buslanes.v0.schema.json"
)
CYCLELANES_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "cyclelanes.v0.schema.json"
)
SPEEDZONES_SCHEMA_PATH = (
    REPO_ROOT / "content" / "schemas" / "speedzones.v0.schema.json"
)


def load_schema(schema_path: Path) -> dict[str, Any]:
    """Load a JSON Schema file from disk."""
    with schema_path.open("r", encoding="utf-8") as f:
        return json.load(f)


def validate_roadpack(data: dict[str, Any], schema_path: Path = ROADPACK_SCHEMA_PATH) -> None:
    """Validate an in-memory RoadPack dict against roadpack.v0.schema.json."""
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())


def validate_roadpack_file(path: Path, schema_path: Path = ROADPACK_SCHEMA_PATH) -> dict[str, Any]:
    """Load a RoadPack JSON file and validate it against roadpack.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    validate_roadpack(data, schema_path=schema_path)
    return data


def validate_rulepack(data: dict[str, Any], schema_path: Path = RULEPACK_SCHEMA_PATH) -> None:
    """Validate an in-memory RulePack dict against rulepack.v0.schema.json."""
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())


def validate_rulepack_file(path: Path, schema_path: Path = RULEPACK_SCHEMA_PATH) -> dict[str, Any]:
    """Load a RulePack YAML file and validate it against rulepack.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = yaml.safe_load(f)
    validate_rulepack(data, schema_path=schema_path)
    return data


def validate_strings_file(path: Path, schema_path: Path = STRINGS_SCHEMA_PATH) -> dict[str, Any]:
    """Load a strings/glossary JSON file and validate it against strings.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_rulefixture_file(
    path: Path, schema_path: Path = RULEFIXTURE_SCHEMA_PATH
) -> dict[str, Any]:
    """Load a rule fixture JSON file and validate it against rulefixture.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_lanechanges_file(
    path: Path, schema_path: Path = LANECHANGES_SCHEMA_PATH
) -> dict[str, Any]:
    """Load a lane_changes.json file and validate it against lanechanges.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_roundaboutlanes_file(
    path: Path, schema_path: Path = ROUNDABOUTLANES_SCHEMA_PATH
) -> dict[str, Any]:
    """Load a roundabout_lanes.json file and validate it against roundaboutlanes.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_dualcarriageways_file(path: Path) -> dict[str, Any]:
    """Validate dual_carriageways.json against dualcarriageways.v0.schema.json."""
    return _validate_json_with_schema(path, DUALCARRIAGEWAYS_SCHEMA_PATH)


def validate_signalledcrossings_file(path: Path) -> dict[str, Any]:
    """Validate signalled_crossings.json against signalledcrossings.v0.schema.json."""
    return _validate_json_with_schema(path, SIGNALLEDCROSSINGS_SCHEMA_PATH)


def validate_zebracrossings_file(path: Path) -> dict[str, Any]:
    """Validate zebra_crossings.json against zebracrossings.v0.schema.json."""
    return _validate_json_with_schema(path, ZEBRACROSSINGS_SCHEMA_PATH)


def validate_parkingrestrictions_file(path: Path) -> dict[str, Any]:
    """Validate parking_restrictions.json against parkingrestrictions.v0.schema.json."""
    return _validate_json_with_schema(path, PARKINGRESTRICTIONS_SCHEMA_PATH)


def validate_conditions_file(path: Path) -> dict[str, Any]:
    """Validate conditions.json against conditions.v0.schema.json."""
    return _validate_json_with_schema(path, CONDITIONS_SCHEMA_PATH)


def validate_buslanes_file(path: Path) -> dict[str, Any]:
    """Validate bus_lanes.json against buslanes.v0.schema.json."""
    return _validate_json_with_schema(path, BUSLANES_SCHEMA_PATH)


def validate_cyclelanes_file(path: Path) -> dict[str, Any]:
    """Validate cycle_lanes.json against cyclelanes.v0.schema.json."""
    return _validate_json_with_schema(path, CYCLELANES_SCHEMA_PATH)


def validate_speedzones_file(path: Path) -> dict[str, Any]:
    """Validate speed_zones.json against speedzones.v0.schema.json."""
    return _validate_json_with_schema(path, SPEEDZONES_SCHEMA_PATH)


def validate_slipjoins_file(
    path: Path, schema_path: Path = SLIPJOINS_SCHEMA_PATH
) -> dict[str, Any]:
    """Load a slip_joins.json file and validate it against slipjoins.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def _validate_json_with_schema(path: Path, schema_path: Path) -> dict[str, Any]:
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_streetlights_file(path: Path) -> dict[str, Any]:
    """Validate street_lights.json against streetlights.v0.schema.json."""
    return _validate_json_with_schema(path, STREETLIGHTS_SCHEMA_PATH)


def validate_trees_file(path: Path) -> dict[str, Any]:
    """Validate trees.json against trees.v0.schema.json."""
    return _validate_json_with_schema(path, TREES_SCHEMA_PATH)


def validate_crossingfurniture_file(path: Path) -> dict[str, Any]:
    """Validate crossing_furniture.json against crossingfurniture.v0.schema.json."""
    return _validate_json_with_schema(path, CROSSINGFURNITURE_SCHEMA_PATH)


def validate_smallfurniture_file(path: Path) -> dict[str, Any]:
    """Validate small_furniture.json against smallfurniture.v0.schema.json."""
    return _validate_json_with_schema(path, SMALLFURNITURE_SCHEMA_PATH)


def validate_signs_file(path: Path, schema_path: Path = SIGNS_SCHEMA_PATH) -> dict[str, Any]:
    """Load a signs YAML file and validate it against signs.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = yaml.safe_load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_lesson_file(path: Path, schema_path: Path = LESSON_SCHEMA_PATH) -> dict[str, Any]:
    """Load a lesson JSON file and validate it against lesson.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_routes_file(path: Path, schema_path: Path = ROUTE_SCHEMA_PATH) -> dict[str, Any]:
    """Load a routes JSON file and validate it against route.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_testmarking_file(
    path: Path, schema_path: Path = TESTMARKING_SCHEMA_PATH
) -> dict[str, Any]:
    """Load a test_marking YAML file and validate it against testmarking.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = yaml.safe_load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_ruleindex_file(
    path: Path, schema_path: Path = RULEINDEX_SCHEMA_PATH
) -> dict[str, Any]:
    """Load rule_index.json and validate it against ruleindex.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_buildings_file(
    path: Path, schema_path: Path = BUILDINGS_SCHEMA_PATH
) -> dict[str, Any]:
    """Load buildings.json and validate it against buildings.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_scenario_file(
    path: Path, schema_path: Path = SCENARIO_SCHEMA_PATH
) -> dict[str, Any]:
    """Load a scenario JSON file and validate it against scenario.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_quiz_file(
    path: Path, schema_path: Path = QUIZ_SCHEMA_PATH
) -> dict[str, Any]:
    """Load a quiz JSON file and validate it against quiz.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_progression_file(
    path: Path, schema_path: Path = PROGRESSION_SCHEMA_PATH
) -> dict[str, Any]:
    """Load progression.json and validate it against progression.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_pedroutes_file(
    path: Path, schema_path: Path = PEDROUTES_SCHEMA_PATH
) -> dict[str, Any]:
    """Load pedestrians.json and validate it against pedroutes.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_pois_file(path: Path, schema_path: Path = POIS_SCHEMA_PATH) -> dict[str, Any]:
    """Load pois.json and validate it against pois.v0.schema.json."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_signs_placed_file(
    path: Path, schema_path: Path = SIGNS_PLACED_SCHEMA_PATH
) -> dict[str, Any]:
    """Load direction_signs.json or street_names.json and validate against signs-placed.v0."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_roundabout_furniture_file(
    path: Path, schema_path: Path = ROUNDABOUT_FURNITURE_SCHEMA_PATH
) -> dict[str, Any]:
    """Load roundabout_furniture.json and validate against roundabout-furniture.v0."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_gantry_messages_file(
    path: Path, schema_path: Path = GANTRY_MESSAGES_SCHEMA_PATH
) -> dict[str, Any]:
    """Load gantry_messages.json and validate against gantry-messages.v0."""
    with path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    schema = load_schema(schema_path)
    jsonschema.validate(instance=data, schema=schema, format_checker=jsonschema.FormatChecker())
    return data


def validate_all_content(content_dir: Path | None = None) -> list[Path]:
    """Validate all roadpack, rules, strings, signs, lesson, and route files under content/."""
    root = content_dir or (REPO_ROOT / "content")
    validated: list[Path] = []

    for pack_path in sorted(root.glob("samples/*roadpack*.json")):
        validate_roadpack_file(pack_path)
        validated.append(pack_path)

    for pack_path in sorted(root.glob("cities/*/roadpack.json")):
        validate_roadpack_file(pack_path)
        validated.append(pack_path)

    for bld_path in sorted(root.glob("cities/*/buildings.json")):
        validate_buildings_file(bld_path)
        validated.append(bld_path)

    for rules_path in sorted(root.glob("countries/*/rules.yaml")):
        validate_rulepack_file(rules_path)
        validated.append(rules_path)

    for strings_path in sorted(root.glob("countries/*/strings/*/*.json")):
        validate_strings_file(strings_path)
        validated.append(strings_path)

    for signs_path in sorted(root.glob("countries/*/signs.yaml")):
        validate_signs_file(signs_path)
        validated.append(signs_path)

    for lesson_path in sorted(root.glob("lessons/*/*.json")):
        if lesson_path.name == "rule_index.json":
            validate_ruleindex_file(lesson_path)
        elif lesson_path.name == "progression.json":
            validate_progression_file(lesson_path)
        else:
            validate_lesson_file(lesson_path)
        validated.append(lesson_path)

    for routes_path in sorted(root.glob("cities/*/routes.json")):
        validate_routes_file(routes_path)
        validated.append(routes_path)

    for ped_path in sorted(root.glob("cities/*/pedestrians.json")):
        validate_pedroutes_file(ped_path)
        validated.append(ped_path)

    for pois_path in sorted(root.glob("cities/*/pois.json")):
        validate_pois_file(pois_path)
        validated.append(pois_path)

    for sp_path in sorted(root.glob("cities/*/direction_signs.json")):
        validate_signs_placed_file(sp_path)
        validated.append(sp_path)

    for sp_path in sorted(root.glob("cities/*/street_names.json")):
        validate_signs_placed_file(sp_path)
        validated.append(sp_path)

    for fname in ("speed_signs.json", "bus_stops.json", "warning_signs.json"):
        for sp_path in sorted(root.glob(f"cities/*/{fname}")):
            validate_signs_placed_file(sp_path)
            validated.append(sp_path)

    for rf_path in sorted(root.glob("cities/*/roundabout_furniture.json")):
        validate_roundabout_furniture_file(rf_path)
        validated.append(rf_path)

    for ms_path in sorted(root.glob("cities/*/motorway_signs.json")):
        validate_signs_placed_file(ms_path)
        validated.append(ms_path)

    for gm_path in sorted(root.glob("cities/*/gantry_messages.json")):
        validate_gantry_messages_file(gm_path)
        validated.append(gm_path)

    for tm_path in sorted(root.glob("countries/*/test_marking.yaml")):
        validate_testmarking_file(tm_path)
        validated.append(tm_path)

    for sc_path in sorted(root.glob("scenarios/*/*.json")):
        validate_scenario_file(sc_path)
        validated.append(sc_path)

    for quiz_path in sorted(root.glob("lessons/*/quiz/*.json")):
        validate_quiz_file(quiz_path)
        validated.append(quiz_path)

    return validated
