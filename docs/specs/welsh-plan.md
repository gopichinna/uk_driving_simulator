# Welsh Language Plan (`cy`) — L to Local ("Keep Left")

Plan for adding Welsh (`cy`) support for learners in Wales, including scope, checks, effort, and launch timing.

---

## 1. What Supporting Welsh Would Need

1. **UI, Lesson, Rule, Quiz & Theory Strings (`content/countries/gb/strings/cy/`):**
   - Translate all 11 JSON string files (`ui.json`, `rules.json`, `explainers.json`, `glossary.json`, `help.json`, `judging.json`, `lessons.json`, `rule_topics.json`, `voice.json`, `satnav.json`, `credits.json`), plus the 10 theory sets (`content/theory/`), 8 revision sheets (`content/revision/`), and quiz bank (`content/quizzes/gb/bank/`).
2. **Coach & Sat-Nav Voice (`content/audio/voice/cy/`):**
   - Check Piper (`rhasspy/piper-voices`) for a `cy_GB` Welsh voice model with commercial-safe licence (`CC BY 4.0` or `MIT`), or record native Welsh voice lines.
   - Generate ~270+ WAV files (coach lines, `.v2`/`.v3`, `.tip`, learn-card narrations, scenario briefings, and 24 sat-nav cues).
3. **Bilingual Road Signs & City Packs (`name:cy`):**
   - In Wales (e.g., a future Cardiff or Swansea pack), OSM tags carry `name:cy` and `name:en`, and UK bilingual direction signs show Welsh first or English first depending on the council area (Traffic Signs Regulations and General Directions 2016).
   - Current GB packs (Wolverhampton, Coventry, Birmingham, M54) are in England and do not require `name:cy` on road signs.
4. **Highway Code in Welsh (GOV.UK):**
   - Official Welsh Highway Code (*Cod y Ffordd Fawr*) on GOV.UK under Open Government Licence v3.0. All rule citations and terminology (e.g. *cylchfan* for roundabout, *llinellau gwyn dwbl*) must match official Welsh terminology rather than literal machine translation.

---

## 2. What Is Machine-Checkable vs Human Review

- **Machine-checkable (`ltl_pipeline`):**
  - `ltl_pipeline.l10n`: 100% key parity between `strings/en/` and `strings/cy/`, placeholder preservation (`{count}`, `{stage}`), and no untranslated English strings.
  - `ltl_pipeline.audio`: 100% WAV parity (`manifest.json` vs `voice.json`), 44.1 kHz 16-bit mono PCM format.
  - `ltl_pipeline.schema`: JSON schema validation for all `cy` files.
- **Human review required:**
  - A **fluent Welsh speaker** (ideally a Welsh-speaking ADI or bilingual road-safety reviewer) must review all rule explanations, quiz answers, and Highway Code terms for natural Welsh and legal accuracy.

---

## 3. Cost in App Size and Effort

- **Download / App Size (`docs/specs/download-size.md`):**
  - JSON text strings: `< 0.5 MB` (negligible).
  - Voice WAVs (~270+ clips at 44.1 kHz PCM): ~35–45 MB raw, or **~4–6 MB** in Unity Ogg Vorbis (`quality = 0.6`). Best shipped as an **on-demand Play Asset Delivery / Addressables pack** so English-only players do not download extra audio.
- **Effort Estimate:**
  - ~2–3 weeks of translation + native Welsh review + voice generation + QA, plus building at least one Welsh city pack (e.g. Cardiff) for bilingual `name:cy` signs to feel authentic.

---

## 4. Recommendation

**Do it AFTER launch (v1.1 / post-launch update), not before v1.**
Shipping Great Britain v1 in English first keeps the initial download small, lets us validate rule fairness and store conversion in closed beta and soft launch, and avoids delaying launch for Welsh ADI review and a Wales road pack. Once v1 is live and stable, Welsh (`cy`) + a Cardiff/Swansea pack makes a high-impact v1.1 milestone.
