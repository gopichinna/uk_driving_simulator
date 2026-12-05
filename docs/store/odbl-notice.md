# OpenStreetMap & ODbL Licence Notice — L to Local ("Keep Left")

Plain-English summary of our obligations under the **Open Database Licence v1.0 (ODbL-1.0)** (https://opendatacommons.org/licenses/odbl/1-0/) for shipping road packs derived from OpenStreetMap.

---

## 1. Attribution (Required)

- **Required text:** `© OpenStreetMap contributors` (with a link to https://www.openstreetmap.org/copyright where clickable, and mention of ODbL-1.0).
- **Where we show it:**
  1. **First-run screen:** `DriveGame.FirstRun.cs:72` (`firstrun.map_data_openstreetmap_contribut`: `"Map data © OpenStreetMap contributors"`).
  2. **In-app Credits page:** `DriveGame.Credits.cs:11`, `content/countries/gb/strings/en/credits.json`, and `docs/store/credits.md`.
  3. **Store listing & legal docs:** `docs/store/listing.md`, `content/store/listing/en.md`, `docs/store/privacy-policy.md`, `docs/store/terms-of-use.md`, and `content/ATTRIBUTIONS.md`.
  4. **Every city pack:** `content/cities/*/SOURCE.md`.

---

## 2. Share-Alike for the Derived Database (Required)

- **What is a Derivative Database under ODbL:** Our generated city packs (`content/cities/*/roadpack.json`, `buildings.json`, `pois.json`, and overlay JSONs built by `pipeline/ltl_pipeline/`) are derived from OpenStreetMap data.
- **What we must do:** Under ODbL Section 4.4 / 4.6, anyone who receives the app is entitled to the **Derivative Database** (or the alterations / pipeline used to produce it) under **ODbL-1.0** in a machine-readable format.
- **How we meet this:** Our open repository publishes both the `pipeline/ltl_pipeline/` extraction scripts and the generated `content/cities/*/` JSON packs, and `docs/store/credits.md` / `content/legal/en/credits.md` state how users can obtain them.
- `OWNER: <lawyer check: confirm the public repo URL or download link listed in the store/support page before shipping a closed-source binary>`

---

## 3. Produced Works — What Can Stay Proprietary

- Under ODbL Section 4.3, a **Produced Work** (such as 3D rendered scenes, gameplay screenshots, C# simulation & rules code in `core/`, Unity UI scripts, coach voice WAVs, and paid app binaries) **does not** have to be open-sourced or licensed under ODbL, as long as the required `© OpenStreetMap contributors` attribution is displayed and the underlying Derivative Database remains available under ODbL.
- `OWNER: <lawyer check: confirm no non-OSM proprietary map layers are mixed into the same Derivative Database>`
