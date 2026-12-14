# Release build (Play Store)

The phone-test build (`LToLocal.apk`) is a *development* build. The Play Store needs a different file: a signed `.aab`.

## One-time: make your signing key
This key proves updates come from you. **Back it up (two places). If you lose it you cannot update the app.**
```
keytool -genkeypair -v -keystore ~/ltolocal-release.keystore -alias ltolocal -keyalg RSA -keysize 2048 -validity 10000
```
Never put the key or passwords inside the project or in git.

## Each release
```
export LTL_KEYSTORE=~/ltolocal-release.keystore
export LTL_KEYSTORE_PASS=...      # the password you chose
export LTL_KEY_ALIAS=ltolocal
export LTL_KEY_PASS=...
export LTL_VERSION=1.0.0          # shown to players
export LTL_VERSION_CODE=1         # must go up by at least 1 for every upload to the store
Unity -batchmode -projectPath unity -buildTarget Android -executeMethod LToLocal.EditorTools.ProjectSetup.BuildAndroidRelease -quit
```
Output: `unity/Builds/Android/LToLocal.aab`. Without the key set, the build stops with a clear message (it never makes an unsigned release by mistake).

## Still needed from the owner before upload
- Google Play developer account ($25 one-off), and the app listing (name, description, screenshots, privacy policy link).
- The in-app purchase product `full_licence` (£14.99) created in Play Console; then RevenueCat keys (the app currently uses a local stand-in).
- Final app icon (1024x1024) and feature graphic.
