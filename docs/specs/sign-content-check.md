# Sign Content Check (R87.5)

- **Scope:** All **307** signs in `content/countries/gb/signs.yaml`.
- **Checks Performed:**
  1. **Picture:** Every sign has an existing SVG/PNG file (`0` missing).
  2. **Meaning word count (`<= 25` words):** `0` failures.
  3. **Action (`whatToDo`) word count (`<= 20` words):** `0` failures.
  4. **Highway Code rule reference (`hcRule` in `hc_rules.json`):** Found **112** signs with generic string `hcRule: "Traffic signs"` instead of a numeric rule number; mapped each to its corresponding Highway Code rule (`109`, `124`, `127`, `129`, `140`, `141`, `143`, `146`, `154`, `195`, `208`, `238`, `256`, `266`, `288`, `291`).
  5. **Questions (`>= 2` per sign):** `614` questions across 30 `content/theory/signs_*.json` files (`2` per sign, `0` failures).
- **Automated Test:** `pipeline/tests/test_world_signs_r87.py`.
