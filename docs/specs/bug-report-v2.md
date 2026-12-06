# Bug Report v2 Spec (`R75.4`)

Extends `unity/Assets/Scripts/DriveGame.BugReport.cs` so a pasted bug report gives Claude and Hydrogen enough context to diagnose a bug without needing a screen recording.

---

## 1. Required Fields (Added to `CopyBugReport()`)

| Field | Format / Example | Purpose |
|---|---|---|
| **App & Build** | `App: 0.9.0, Unity 6000.6.10f1, development` | Identify exact build & IL2CPP/editor target. |
| **Scene & Course** | `Scene: Birmingham, Course: birmingham-centre` | Separate scene-loading bugs from pack bugs. |
| **Map & Position** | `Pos: x 142.3, z -88.1, hdg 92°, speed 28.4 mph (limit 30)` | Pinpoint exact road link / sign / crossing. |
| **Controls & Look** | `Controls: buttons, Assist: Full, Sens: 0.60, FreeLook: yes` | Diagnose steering/camera issues after R74 controls change. |
| **Frame Rate** | `FPS: avg 58.2, worst frame 41.3 ms` | Spot frame spikes on mid-range phones (`performance-budget.md`). |
| **Free Memory** | `RAM: system 8192 MB, managed 142 MB, reserved 410 MB` | Catch OOM / GC pressure on heavy packs. |
| **Last 10 Errors** | Up to 10 `LogType.Error`/`Exception` lines (message + first stack frame) | Catch silent exceptions without ADB logcat. |
| **Last 25 Drive Events** | Existing `_driveEvents` fault/good log | Diagnose false faults or missing rule triggers. |

---

## 2. Privacy & Size Limits

- **Never include:** Player name, email address, phone number, IP address, IDFA/GAID, device serial, or `persistentDataPath` usernames.
- **Size limit:** **<= 4,096 bytes (4 KB)** total output. Truncate oldest drive events or long stack lines first so the report always fits cleanly in email or chat clipboards.
