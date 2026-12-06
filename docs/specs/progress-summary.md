# Instructor and Parent Progress Summary Specification (R85.4)

A one-page, offline-generated **"How I am doing"** summary that the learner can show on screen or share as plain text / PDF with their driving instructor or parent.

## 1. Layout and Exact Fields

| Section | Fields Shown | Source |
|---|---|---|
| **Header** | App name (`L to Local`), date generated, Great Britain pack, practice days / streak | Local clock + `PlayerPrefs` |
| **1. Driving Lessons** | Completed lessons (`X / Y`), 3-star count, current Stage unlocked (`0–8`), active Coach level (`Full`/`Light`/`Off`) | `lesson_progress`, `coach_level` |
| **2. Weakest Road Rules (Top 5)** | Top 5 rules with recent Minor / Serious / Dangerous counts + plain-English rule title | `fault_to_study.json` + local fault log |
| **3. Signs & Markings** | Signs `Known` (`X / 307`), `Learning` (`Y`), themed sign quizzes passed (`Z / 30`) | `sign_mastery_*`, `sign_groups.json` |
| **4. Theory & Hazard Awareness** | Mock theory tests passed (`>= 43/50`), best & average % across the 14 DVSA topics, due reviews remaining, best hazard score (`X / 75`) | `theory_best_*`, `theory_review`, `hazard_best_*` |
| **5. Virtual Driving Test** | Last 3 mock test verdicts (Pass/Fail, Driving faults `/15`, Serious/Dangerous count, DL25 categories flagged) + Tell-Me score | `ResultSheet` local history |

## 2. Privacy & Sharing Rules
- **100% on-device:** Generated locally from `PlayerPrefs`; **never** uploaded to any server or cloud account.
- **No personal identifiers:** Contains **no** name, email, address, phone number, or location/GPS data.
- **User-initiated share only:** Nothing is sent automatically; the learner chooses **Show on screen** or **Share summary** (system share sheet / copy text) when they want to show an instructor or parent.
