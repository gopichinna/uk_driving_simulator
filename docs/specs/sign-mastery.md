# Sign Mastery & Introduction Order Specification (R85.3)

## 1. Three Mastery States (`Signs` Screen)
Every sign in `content/countries/gb/signs.json` (307 signs) sits in one of three local states:

| State | Badge on Signs Screen | Rule |
|---|---|---|
| **`not_seen`** | Grey outline | Never viewed in the Signs screen or answered in a sign quiz. |
| **`learning`** | Amber dot | Viewed or answered right 1–2 times, or recently confused with a look-alike (`confusedWith`). |
| **`known`** | Green tick | Answered right in quizzes across **3 separate calendar days** (`distinctDays >= 3`) **and** zero confusion errors against its `confusedWith` look-alikes in the last 5 attempts. |

## 2. Look-Alike Confusion Tracking
- Each sign in `signs.json` lists `confusedWith` IDs (for example `no_entry` vs `no_vehicles`, or `steep_hill_downwards` vs `steep_hill_upwards`).
- When a learner picks a `confusedWith` option as a wrong answer in `picture_to_meaning` or `meaning_to_picture`:
  1. Increment `confusionCount[signId, pickedId]` in local storage.
  2. If the sign was `known`, demote it back to `learning` until answered right on 2 new days.
  3. Surface a side-by-side "Spot the difference" pair in the next `Today` plan (`docs/specs/daily-plan.md`).

## 3. Daily Introduction Pace
- **Default pace:** **8 new signs per day** (capped at **12** for 30-minute learners, or **5** for 5-minute learners).
- Introducing more than ~10–12 new signs per day causes look-alike interference before spaced recall consolidates them.
- Signs are introduced in the order of `content/countries/gb/sign_order.json` (most frequently tested in the GB theory & practical driving tests first).
