# Tether Sample — Minimal Android Build

Smallest Unity project that builds an Android APK with Tether stamping.

## Requirements
- Unity 2022 LTS (2022.3.x) or Unity 6 LTS (6000.0.x)
- Android Build Support module installed
- `com.tether.cockpit` resolved (see root `samples/README.md`)

## Open in Editor
1. Unity Hub → Open → select this folder.
2. Window → Tether → Cockpit opens automatically.

## Build via batchmode
```bash
Unity -batchmode -quit \
  -projectPath . \
  -buildTarget Android \
  -executeMethod TetherSample.Build.BuildAndroid \
  -logFile /tmp/unity-minimal.log
```
Output: `Output/Android/TetherSampleMinimal.apk`

## Expected Tether behavior
After build:
1. `ApkPostprocessHook` fires at callbackOrder 1000.
2. `BuildManifest` is written as `Output/Android/TetherSampleMinimal.tether.json`.
3. Manifest embedded at `assets/StreamingAssets/tether.json` inside the APK.
4. Session lifecycle advances from `Created` → `Built`.
5. Session folder appears at `TetherSessions/<ulid>/`.
