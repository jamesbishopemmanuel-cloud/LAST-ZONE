# LAST-ZONE — Unity Edition

This branch starts a Unity 6 project alongside the original Godot prototype on main.

## Requirements
- Unity 6 editor (6000.0 series)
- Android Build Support, Android SDK & NDK tools, and OpenJDK modules in Unity Hub
- Android device for device testing

## Create the starter scene
1. Open this repository folder as a Unity project.
2. Allow Unity to import the C# scripts.
3. Select **LAST-ZONE > Build Starter Arena Scene** from the Unity menu.
4. Open Assets/Scenes/LastZoneArena.unity and press Play.

## Prototype contents
- Procedural primitive arena and cover objects.
- Third-person player movement and follow camera.
- Eight roaming bot placeholders.
- Basic HUD.

## Current limitations
This is a starter prototype, not a finished battle royale. Touchscreen joystick and camera gestures, full match rules, navigation-based AI, online multiplayer, original character/environment assets, audio, menus, save data and Android device QA still need implementation. The current input scripts use Unity's legacy Input Manager defaults; configure Active Input Handling to Input Manager (Old) or Both in Player Settings.

## Android
Install Android Build Support through Unity Hub. In Unity, select File > Build Profiles > Android, switch to Android, set landscape orientation, and build an APK. This repository has not yet been built or tested with the Unity editor.
