# Store & App Art Brief (R76.4)

## 1. Brand & Game Palette (from `unity/Assets/Scripts/` & `docs/specs/colour-accessibility.md`)
- **Dark Slate Backdrop:** `#0D0F14` (`new Color(0.05f, 0.06f, 0.08f)`) — HUD overlays and menus.
- **L-to-Local Forest Green:** `#0B6E4F` (pass / primary brand accent, paired with `#138A63`).
- **Action Sky Blue:** `#73B3FF` / `#99D9FF` (steering buttons `<` `>` and info highlights).
- **Amber / Gold Accent:** `#FFD966` / `#F2C230` (category headers, minor fault badge, indicator glow).
- **Alert Red:** `#D4351C` / `#F26666` (brake pedal, serious fault, UK prohibition rings).
- **Road Asphalt & Crisp White:** `#3B3F46` asphalt, `#FFFFFF` road markings & text.
- **Colour-accessibility rule:** Never rely on red vs green alone (deuteranopia/protanopia); pair every status or lane cue with shape, icon, or high-contrast border.

## 2. Deliverables & Sizes

### A. App Icon
- **Android Adaptive Icon:** `1024 × 1024 px` PNG (foreground + background layers; keep key artwork inside the **66% safe zone** — central `676 × 676 px` circle — so circular/squircle/teardrop launcher masks never clip it).
- **iOS App Icon:** `1024 × 1024 px` PNG (opaque, no alpha channel, no rounded corners — Apple applies the squircle mask).
- **What to avoid:** No official Crown-copyright road sign copies as the primary app logo, no DVSA/GOV.UK lookalike badges, and no baked-in English words (except optionally a single stylised `L` motif that reads globally).

### B. Google Play Feature Graphic
- **Size:** `1024 × 500 px` PNG or JPEG (24-bit, no alpha).
- **Safe area:** Keep the central focal visual inside `824 × 380 px` so Store header crops never cut the car or tagline.
- **Content:** Low-poly left-hand UK roundabout/town junction in top-3/4 view + stylized green-and-gold "Keep Left" badge; avoid tiny UI text or untranslatable slogans.

### C. Splash Screen
- **Size:** `2048 × 2048 px` centred mark on `#0D0F14` dark slate background (fits both portrait and landscape phones without stretching).
- **Content:** Clean emblem only + optional subtle loading ring; zero legal clutter.

### D. Store Screenshot Frame Style (9 screens)
- **Sizes:** Android phone (`1080 × 1920` / `1920 × 1080`), iPhone 6.7" (`1290 × 2796` / `2796 × 1290`), iPad 12.9" (`2048 × 2732`).
- **Style:** `#0D0F14` top/bottom frame, `#FFD966` short 4–7 word headline (matching `docs/store/release-notes.md` & `listing-ios.md`), clean rounded-corner 3D gameplay capture with HUD visible (`<` `>`, pedals, sat-nav / coach card).

## 3. Three Visual Directions to Choose From
1. **Clean Geometric Highway (Recommended):** Flat `#0B6E4F` backdrop with a crisp white left-curving carriageway, yellow chevron accent, and stylised blue-and-white `L` car silhouette.
2. **Isometric Roundabout Tile:** Mini 3D low-poly clockwise roundabout island on `#0D0F14` slate with a green arrow loop and `#FFD966` highlight ring.
3. **Minimalist Left-Arrow Emblem:** Bold `#73B3FF` `<` chevron + road lane stripe inside a rounded dark square — matches the in-game steering buttons directly.
