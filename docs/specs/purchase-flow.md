# Purchase Flow Spec — One-Off £14.99 Unlock (RevenueCat)

Specification for the single non-consumable purchase (`£14.99`, no subscription) unlocking all Great Britain lessons, road packs, and mock tests.

---

## 1. What Is Free vs Paid

- **Free forever (no account needed):**
  - **Stage 0 lessons (3 lessons):** `gb-s0-01-keep-left-controls`, `gb-s0-02-moving-off-msm`, `gb-s0-03-speed-limits` (`progression.json` `freeTier`).
  - **Rules browser & revision sheets:** All Highway Code rule cards and revision topics remain readable so learners can always check rules.
  - **Theory practice:** Set 1 (`set-01.json`) and topic previews; remaining sets unlock with the full pack (or keep Set 1 free to sample).
- **Paid (`gb_full_unlock`, £14.99 one-off non-consumable):**
  - Stages 1–8 (all 45 remaining lessons), optional practice areas (`rural_practice`, `ring_road_practice`), all theory test sets, and all mock driving tests.
- **Saved progress:** All stars, review schedules, and theory best scores earned on free lessons (or during beta) stay intact when unlocking, restoring, or even if a purchase is refunded.

---

## 2. Purchase States & `ui.json` Keys

| State | Trigger | Screen / Behaviour | `ui.json` Keys Used |
|---|---|---|---|
| **Not purchased** | Player taps any Stage 1–8 lesson or locked feature | Show unlock modal with price, benefits, Buy, Restore, and Not now buttons. | `unlock.title`, `unlock.body`, `unlock.price_note`, `unlock.btn_buy`, `unlock.btn_restore`, `unlock.btn_later` |
| **Purchasing** | Player taps `unlock.btn_buy` | Disable buttons, show spinner/status while RevenueCat / Store sheet is open. | `unlock.purchasing` |
| **Purchased** | Store confirms non-consumable entitlement `gb_full` | Save local entitlement cache, unlock Stages 1–8 immediately, show confirmation. | `unlock.purchased` |
| **Restored** | Player taps `unlock.btn_restore` (Settings or unlock modal) | Query RevenueCat `restorePurchases()`. Show checking, then success or none found. | `unlock.restore.checking`, `unlock.restore.success`, `unlock.restore.none` |
| **Failed / Cancelled** | Payment declined, cancelled by user, or store error | Keep free tier working, preserve all progress, show non-blocking error. | `unlock.failed`, `unlock.restore.error` |
| **Offline** | No network when tapping Buy or Restore | Do not crash; show offline message. Note: already-purchased entitlement works **offline** via cached RevenueCat receipt. | `unlock.offline` |
| **Refunded** | Store revokes entitlement on next online receipt check | Revert Stages 1–8 to locked; keep free Stage 0 open and keep saved stars/progress. | `unlock.refunded` |

---

## 3. Store Test Plan (Before Release)

1. **Sandbox purchase (Google Play Licence Testing + Apple Sandbox):**
   - Complete Stage 0 -> tap Stage 1 -> verify unlock modal appears -> buy with test card -> verify `unlock.purchased` and Stage 1 opens immediately.
2. **Cancel mid-flow:**
   - Tap `unlock.btn_buy` -> cancel Google/Apple sheet -> verify `unlock.failed` (or quiet return) and no crash.
3. **Offline launch after purchase:**
   - Turn on Airplane Mode -> force-close and reopen app -> verify Stages 1–8 remain unlocked from cached entitlement.
4. **Restore on fresh install:**
   - Uninstall and reinstall app -> open Settings -> tap **Restore purchase** -> verify `unlock.restore.checking` -> `unlock.restore.success`.
5. **Restore with no prior purchase:**
   - Use a fresh test account with no purchase -> tap **Restore purchase** -> verify `unlock.restore.none`.
6. **Refund revocation:**
   - Refund test order in Play Console / App Store Server Notifications -> reopen app online -> verify `unlock.refunded`, Stage 0 still playable, and saved stars preserved.
