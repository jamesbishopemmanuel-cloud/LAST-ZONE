# LAST-ZONE — Unity Edition

This branch contains the Unity 6 Android version of LAST-ZONE. The original Godot project remains on `main`.

## Requirements
- Unity 6.0.23f1
- Android Build Support (SDK, NDK and OpenJDK) through Unity Hub
- Android device for touch and performance testing

## Run in Unity
1. Open this repository folder in Unity Hub using Unity 6.0.23f1.
2. Wait for package import and script compilation.
3. Select **LAST-ZONE > Build Starter Arena Scene** to create the scene in the Editor.
4. Open `Assets/Scenes/LastZoneArena.unity` and press Play.

## Current prototype
- Procedurally generated arena with placeholder cover.
- Third-person player and follow camera.
- Keyboard movement for Editor testing.
- Android touch joystick, camera-drag area and jump button.
- Eight roaming placeholder bots and a basic HUD.

## Android APK workflow
The GitHub Actions workflow is `.github/workflows/unity-android.yml`. It runs source checks on pushes to `unity-migration`, then builds an ARM64 APK when a valid `UNITY_LICENSE` repository Actions secret is configured. The APK is uploaded as the `LAST-ZONE-Android-APK` workflow artifact.

## Gemini + Claude workflow
Run `Gemini and Claude Rebuild` from the GitHub Actions tab with the `unity-migration` branch selected. It requires:
- `GEMINI_API_KEY` — Google AI Studio API key; the workflow uses `gemini-helium` at HIGH thinking.
- `ANTHROPIC_API_KEY` — Anthropic API key for Claude Code.

AI API usage may incur charges; only configure credentials when the account owner has approved their use. The agents are limited to a scoped implementation task; review all changes before release.

## Not finished yet
This is still an early prototype. The generated scene, scripts and touch input have not been compiled or tested in Unity on a device. Match rules, navigation-based bots, original art, vehicles, weather, audio, save data, local multiplayer, accessibility and performance tuning remain outstanding.
