# Theory: practice revision and mock tests (owner brief, 2026-12-14)

The owner compared our theory section with an existing UK theory app and found that "Practice test 1" and the mock test are the same thing (a 50-question set against the clock, answers only at the end). This spec splits them.

## What the owner asked for

1. **Practice (revision)** shows the answer straight after each answer, not at the end.
2. **Mock tests**: 20 of them. Each is a full test built from the practice questions, mixed, with proper weighting by category. Questions come from signs, Highway Code rules, hazards, and so on.
3. Take notes from the reference app (below) and build ours the same way.

## Notes from the reference app (4 screenshots)

- **Revision question screen:** "Question 1/10" with a progress bar; question text; optional picture or video; "Select one answer" and a "DVSA revision question" tag; four answers. After tapping, the right answer turns green with a tick (wrong turns red). Bottom bar: Previous, Flag, Reword, Hint, Next.
- **Category screen ("Practise Revision Questions"):** one row per category with a progress bar, "Answered / Correct / Total" and a tick to include it. "All categories" row at the top (785 questions in total). Categories (14, plus videos): Alertness, Attitude, Documents, Hazard awareness, Road and traffic signs, Incidents accidents and emergencies, Other types of vehicle, Vehicle handling, Motorway rules, Rules of the road, Safety margins, Safety and your vehicle, Vulnerable road users, Vehicle loading. "Select one or more categories", then CONTINUE.
- **Filters inside a category:** all questions, smart mode, previously answered incorrectly, questions not yet seen, flagged questions.
- **Info pop-ups the first time:** "Category selection" (how it works) with "Don't show again"; "Revision questions" (read carefully, use the hint button, the DVSA does not give out live test questions, our questions are phrased differently, study the Highway Code too) with an "I understand" tick.

## How ours will work

**Practice** (replaces "Practice test N")
- Pick one or more categories (our 14), each showing answered / correct / total.
- Filter: all, smart (wrong and unseen first), previously wrong, not yet seen, flagged.
- Sessions of 10 (the player can continue).
- Each question: answer, then immediately green or red, the explanation and the Highway Code rule number, then Next. Previous, Flag, Hint on every question.
- Progress is remembered per question: seen, correct, wrong, flagged.

**Mock test** (20 of them)
- 50 questions, 57 minutes, pass mark 43, no feedback until the end, then a review of wrong answers with explanations. Flag and go back while answering.
- Each mock test is built from the practice pool using a **category blueprint** (how many questions per category). The DVSA does not publish exact numbers, so the blueprint is a game assumption (proportional to the real topic mix, at least 2 per category) and must be marked UNVERIFIED.
- Mock tests 1 to 20 never repeat the same 50 questions, overlap between any two is kept low, and answers are balanced across A to D.

## Work split

- **Claude:** engine rules (`core/Rules.Core/TheoryPractice*.cs`: category progress, filters, smart mode, flags), the Unity screens (category picker, practice question screen, mock list 1 to 20).
- **Hydrogen (round R110):** tag every question with one of the categories, write a hint for each question, write the blueprint, build the 20 mock tests from the pool, `en-XA` copies, tests.

## Reference notes, batch 2 (owner screenshots: results, hazard hub, Highway Code hub)

**Results / celebration (reference: "Practise results")**
- Headline that depends on the score ("Top score, well done"), a card with "Your score 5/5", five stars, and a big donut showing the percentage.
- A "Share your success" strip with Rate and Share buttons.
- "What to do next" with two tabs: **Review** (explains why, button "Review clip", button "Back to clip library") and **Get help**.
- We use this on every finish: lesson done, practice summary, mock test result, hazard clip and hazard test result. Same layout, our colours and car/teal theme, a short celebration (stars pop in, donut fills) with sound if sound is on.

**Hazard hub (reference: "Hazard Perception")**
- Rows: Help videos, Practise video clips, Mock test, Progress monitor, Advice and information.
- A pop-up the first time you open the clips ("Hazard Perception clips": facts about the clips) with Continue and "Don't show again". Ours must say what is true for OUR clips (we make our own clips; they are not DVSA clips and the real test clips are not available outside test centres).

**Highway Code hub (reference)**
- Hub rows: Get started, Learn, Index, Bookmarks, Quiz, Progress monitor. We already have Learn, Index, Bookmarks, Quiz and Progress monitor.
- Learn list: a search box on top, then categories with a coloured dot (read or not) and a chevron. Index: A to Z with sub-entries and a Filter button.
- To add: a "Get started" row, the read/unread dot on each Learn row, sub-entries in the Index, and a Filter in the Index.
