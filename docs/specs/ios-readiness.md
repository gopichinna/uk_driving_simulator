# iOS & App Store Readiness — L to Local ("Keep Left") (`R75.2`)

Audit of `unity/Assets/Scripts/` and `unity/Assets/Editor/` for shipping on iOS / TestFlight.

---

## 1. Current Unity Project Findings

- **Bundle ID (`ProjectSetup.cs:270`):** `com.ltolocal.app` is already configured for `NamedBuildTarget.iOS`.
- **Scripting Backend & Graphics:** iOS in Unity 6 uses **IL2CPP** (ARM64) and **Metal** exclusively (no Mono, no OpenGL ES). All `core/` C# code is `.NET Standard 2.1` with no dynamic codegen (`System.Reflection.Emit`), so IL2CPP stripping only needs `link.xml` protection if JSON reflection types are added.
- **Safe Areas & Notch (`Screen.safeArea`):** **0** references in `unity/Assets/Scripts/`. All IMGUI screens (`DriveGame.*.cs`, `TouchControls.cs`) use raw `Screen.width` / `Screen.height`, so the iPhone Dynamic Island / notch and home indicator bar will overlap edge buttons unless padded by `Screen.safeArea`.
- **Touch & IMGUI:** Multi-touch (`Input.touches` / `TouchControls.cs`) works on both Android and iOS, but IMGUI layout scales from `Screen.height` (`H`) and should clamp touch targets to `>= 44 pt` (Apple HIG) / `48 dp` (`docs/specs/accessibility-audit.md`).
- **`PlayerPrefs`:** Backed by `NSUserDefaults` on iOS; persists across app updates and is deleted on uninstall.
- **Audio Formats:** Raw `content/audio/` WAVs (~118 MB) must be compressed in Unity import settings (`Vorbis` quality `0.6`, or `AAC` / `ADPCM` on iOS). Total IPA stays well below Apple's **200 MB** cellular download limit (`docs/specs/download-size.md`).
- **Privacy Manifest (`PrivacyInfo.xcprivacy`) & ATT:**
  - Apple requires `PrivacyInfo.xcprivacy` declaring `NSPrivacyAccessedAPICategoryUserDefaults` with reason **`CA92.1`** for `PlayerPrefs`.
  - Under `docs/specs/telemetry.md` (random install ID only, no IDFA, no cross-app tracking), **no App Tracking Transparency (ATT) prompt** is needed.

---

## 2. Effort-Ordered Checklist

| # | Item | Owner | Notes |
|---|---|---|---|
| 1 | **Add `Screen.safeArea` padding** to `DriveGame.*.cs` and `TouchControls.cs` | **Claude** | Prevents notch/home-bar clipping on iPhone 13–16. |
| 2 | **Add `PrivacyInfo.xcprivacy`** (`CA92.1` for `PlayerPrefs`) | **Claude** | Required by App Store Connect upload validation. |
| 3 | **Verify Unity iOS audio compression** (`Vorbis` 0.6 / `AAC`) | **Claude / Owner** | Keeps IPA well under 200 MB cellular cap. |
| 4 | **`OWNER:` Enrol in Apple Developer Program (£79/yr)** | **Owner** | Required for signing and TestFlight. |
| 5 | **`OWNER:` Create App ID, Distribution Cert & Provisioning Profile** for `com.ltolocal.app` | **Owner** | Managed via Xcode automatic signing on MacBook Air. |
| 6 | **`OWNER:` Build Xcode archive & upload to TestFlight** | **Owner** | Run on macOS with Unity 6 iOS Build Support + Xcode. |
| 7 | **`OWNER:` Complete App Store Connect Privacy Labels & `17+` Age Rating** | **Owner** | Matches `docs/store/data-safety.md` and `listing-ios.md`. |
