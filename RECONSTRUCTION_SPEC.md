# LAST-ZONE — Reconstruction Specification

## Target
- Engine: Unity 6 (6000.0.23f1)
- Primary platform: Android, landscape, ARM64
- Current branch: unity-migration

## Evidence and confidence
- User-specified (C): third-person survival arena game for Android; bots, vehicles, buildings, weather, touch controls and local multiplayer were requested in earlier project requirements.
- Direct source (A): Unity C# starter scripts and editor setup scripts committed in this branch.
- Unknown: reference screenshots/recordings, exact game rules, art direction, map dimensions, match lifecycle, multiplayer protocol and device performance target.
- Use original or properly licensed assets. No third-party proprietary source or assets are assumed available.

## Current prototype scope
1. Start in a small generated 3D arena.
2. Move a third-person player with keyboard input in the Editor and an on-screen joystick on mobile.\n3. Rotate the follow camera using touch drag on mobile.
3. Explore primitive cover structures and roaming placeholder bots.
4. Display a minimal status HUD.
5. Produce an Android ARM64 APK through Unity CI.

## Not implemented
- Full match lifecycle, lobby, scoring or progression.
- Touch joystick and touch camera controls.
- Navigation-mesh bot pathfinding.
- Vehicles, detailed buildings/interiors, weather, audio or final art.
- Wi-Fi/Bluetooth local multiplayer.
- Save data, settings, accessibility and target-device QA.

## Acceptance criteria
- Unity imports without C# compile errors.
- Editor build method generates and saves the starter scene.
- Android build produces an APK.
- APK launches in landscape on Android.
- Player movement, camera follow, arena collision and bot roaming work.
- Checks remain not run until actual Unity/Android evidence is captured.
