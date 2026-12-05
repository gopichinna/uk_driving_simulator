# Unlock & Progression Rules — L to Local ("Keep Left")

Defines how lesson stages unlock for players once the testing toggle (`setting_unlock_all`) is switched off for release.

---

## 1. Stage Progression (`content/lessons/gb/progression.json`)

Every stage unlocks in order based on stars earned in the previous stage:

| Stage | Title | Lessons | Unlock Rule (`unlockAfter`) |
|---|---|---|---|
| **0** | First steps | 3 (`01`–`03`, Free Tier) | Open from start (`null`) |
| **1** | Junctions and turns | 4 | **3 stars** in Stage 0 |
| **2** | Traffic lights and crossings | 5 | **4 stars** in Stage 1 |
| **3** | Roundabouts | 5 | **5 stars** in Stage 2 |
| **4** | Busy town | 9 | **5 stars** in Stage 3 |
| **5** | Faster roads | 8 | **3 stars** in Stage 4 |
| **6** | Motorways | 6 | **3 stars** in Stage 5 |
| **7** | Conditions | 3 | **5 stars** in Stage 6 |
| **8** | Mock driving test | 5 | **4 stars** in Stage 7 |

Optional practice packs (`rural_practice`, `ring_road_practice`) unlock after **5 stars in Stage 3**.

### How Stars Are Earned
- **1 star:** Finish all scenarios in the lesson.
- **2 stars:** Pass within UK test-marking limits (`maxDrivingFaults`, `failOnSerious`, `failOnDangerous`).
- **3 stars:** Zero faults and all quiz questions correct.

---

## 2. What the Player Sees When Locked

- Locked stages show `progress.stage_locked` (`"Stage locked"`) and `progress.unlock_hint` (`"Get {stars} stars in Stage {stage} to unlock."`) with a clear star counter (e.g., `2 / 3 stars in Stage 0`).
- If the stage requires the full pack and the user has not purchased yet, tapping it opens the unlock prompt (`docs/specs/purchase-flow.md`) instead of dead-ending.

---

## 3. Catch-Up Path for Struggling Learners

A learner should never get permanently stuck on one hard lesson:
- **1 star only requires finishing (Stages 0–6):** Because even a messy drive earns **1 star** on completion, finishing all lessons in Stages 0–6 already earns enough stars to meet each next stage's `minStars` threshold (3, 4, or 5 stars). For **Stage 8 (Mock driving test)**, Stage 7 has 3 lessons and requires **4 stars**, so the learner must pass at least one conditions lesson (2+ stars) before taking the mock test.
- **Steering assist:** Learners can keep `Assist: Full` or `Light` on in Settings while learning road rules, then turn it down later.
- **Spaced review (`1, 3, 7, 14` days, max 3/day):** Suggested reviews focus on weak rules without blocking forward progress.
- **Testing switch (`setting_unlock_all`):** Kept for internal QA and owner testing; must default to `0` (`false`) in release builds (`docs/TESTING.md`).
