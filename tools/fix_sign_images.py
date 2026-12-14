#!/usr/bin/env python3
"""Re-map sign pictures to the official DfT diagram with the SAME number (exact file name first), plus hand-checked overrides.
The first conversion looked up '543' and took '543.1' (a plate) because variants sort first; this uses the exact file when there is one.
Usage: python3 tools/fix_sign_images.py [--apply]   (needs the DfT JPGs in /tmp/dft_signs/extracted and macOS sips + a stack tool)"""
import json, os, re, subprocess, sys
REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
GB = f"{REPO}/content/countries/gb"
DFT = "/tmp/dft_signs/extracted"
STACK = os.environ.get("STACK_TOOL", "/tmp/stack")
APPLY = "--apply" in sys.argv

signs = json.load(open(f"{GB}/signs.json"))
sdata = {s["id"]: s for s in signs["signs"]}
drawn = set(re.findall(r"`(GB\.SIGN\.[A-Z0-9_]+)`", open(f"{REPO}/docs/specs/sign-images-mapping.md").read().split("## Hand-Drawn")[1]))

idx = {}
for root, _, files in os.walk(DFT):
    for f in sorted(files):
        if f.lower().endswith(".jpg"):
            idx.setdefault(os.path.splitext(f)[0].lower(), os.path.join(root, f))

# id -> list of stems (one = that picture; two = triangle above plate, as one picture) and optional new tsrgd text.
OVERRIDE = {
    "QUEUES_LIKELY": ["584", "584.1"], "TRAFFIC_SIGNALS_AHEAD": ["543"], "LOW_BRIDGE_ARCH": ["530a"], "OPENING_BRIDGE": ["529"], "TRAMWAY_CROSSING": ["772"],
    "FORD_AHEAD": ["554"], "WILD_ANIMALS": ["551"], "WILD_FOWL": ["551.2"], "HORSES_PONIES": ["550"], "ACCOMPANIED_HORSES": ["550.1"], "CATTLE_CROSSING": ["548"],
    "CYCLE_ROUTE_AHEAD": ["950"], "ROAD_WORKS_AHEAD": ["7001"], "PLAYGROUND_AHEAD": ["545", "547.2"], "SCHOOL_PATROL_AHEAD": ["545", "547.1"], "SCHOOL_CHILDREN": ["545"],
    "PEDESTRIANS_IN_ROAD": ["544.1"], "PEDESTRIAN_CROSSING_AHEAD": ["544"],
    "AHEAD_ONLY": ["rot90:606"], "NO_BUSES": ["952"], "NO_CARAVANS": ["622.7"], "NO_HORSE_DRAWN": ["622.5"], "WIDTH_LIMIT": ["629"],
    "BUS_LANE": ["958"], "CYCLE_LANE": ["959.1"], "CONTRAFLOW_BUS_LANE": ["960"], "CYCLE_CONTRAFLOW": ["960.1"],
    "NO_THROUGH_SIDE": ["817"], "TAXI_RANK_SIGN": ["857.1"], "BUS_STOP_FLAG": ["970"], "PUBLIC_FOOTPATH": ["2610v"],
    "PED_RED_MAN": ["4002.1a"], "PED_GREEN_MAN": ["4002.1b"], "PLATE_STOP_100YDS": ["502"], "PLATE_GIVE_WAY_100YDS": ["503"],
    "PLAY_STREET_SIGN": ["618"], "NO_VEHICLES_EXCEPT_ACCESS": ["618.1b"], "MWY_COUNTDOWN_300": ["823"], "MWY_COUNTDOWN_200": ["824"], "MWY_COUNTDOWN_100": ["825"],
    "MWY_LANE_GAIN": ["868m"], "MWY_LANE_DROP": ["872.1m"], "HOSPITAL_AHEAD": ["827.1"], "PLATE_HUMPS_1_MILE": ["557.2"],
    "LC_COUNTDOWN_300": ["789"], "LC_COUNTDOWN_200": ["789.1"], "LC_COUNTDOWN_100": ["789.2"],
    "TEMP_RAMP_AHEAD": ["7013"], "WORKS_TRAFFIC_EXIT": ["7302"],
}
RENAME = {  # the picture is the real sign, so the name must say what it is
    "HOSPITAL_AHEAD": ("Hospital ahead (no A&E)", None), "PLATE_GIVE_WAY_100YDS": ("Give way 50 yds plate", None), "PLATE_HUMPS_1_MILE": ("Humps for half a mile plate", None),
}
plan = []
for sid, s in sdata.items():
    short = sid.replace("GB.SIGN.", "")
    if short not in OVERRIDE: continue   # only hand-checked fixes: a blanket "exact number" rule would break pictures that are right today (e.g. all speed limits share diagram 670)
    stems = OVERRIDE[short]
    missing = [x for x in stems if x.split(":")[-1] not in idx]
    if missing: print("MISSING", short, missing); continue
    plan.append((short, s, stems))
changed = [p for p in plan]
print(len(plan), "signs get a picture by exact number or override")
if not APPLY:
    for short, s, stems in plan[:400]: print(f"  {short:34} {s.get('tsrgdDiagram','')!s:10} -> {' + '.join(stems)}")
    sys.exit(0)
tmp = "/tmp/signfix"; os.makedirs(tmp, exist_ok=True)
for short, s, stems in plan:
    out = f"{GB}/signs/{os.path.splitext(os.path.basename(s['image']))[0]}.png"
    if len(stems) == 1 and stems[0].startswith("rot90:"):   # a plain arrow in a circle turned a quarter: left arrow -> ahead arrow
        subprocess.run(["sips", "-s", "format", "png", "-Z", "512", "-r", "90", idx[stems[0].split(":")[1]], "--out", out], check=True, capture_output=True)
    elif len(stems) == 1:
        subprocess.run(["sips", "-s", "format", "png", "-Z", "512", idx[stems[0]], "--out", out], check=True, capture_output=True)
    else:
        subprocess.run([STACK, out, idx[stems[0]], idx[stems[1]]], check=True)
    s["tsrgdDiagram"] = " + ".join(x.split(":")[-1] for x in stems)
    if short in RENAME: s["name"] = RENAME[short][0]
json.dump(signs, open(f"{GB}/signs.json", "w"), indent=2, ensure_ascii=False)
print("applied", len(plan))
