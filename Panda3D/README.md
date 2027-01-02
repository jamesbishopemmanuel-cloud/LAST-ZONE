# LAST-ZONE — Panda3D prototype

This folder is a separate **Panda3D/Python prototype** alongside the existing Godot project and GDevelop edition. It does not replace or automatically convert either project.

## Included
- A small 3D exploration test scene.
- Keyboard movement and a follow camera.
- A simple ground and placeholder player shape made from Panda3D's built-in box model.
- Android ARM64 packaging configuration.

## Build an Android APK with GitHub Actions
1. Open the repository's **Actions** tab.
2. Select **Panda3D Android APK**.
3. Choose **Run workflow** on the `engine-experiments` branch.
4. Wait for the workflow to finish successfully.
5. Open the completed run and download the artifact named **LAST-ZONE-Panda3D-Android-ARM64-APK**.
6. Extract the ZIP and install `LAST-ZONE-Panda3D-ARM64.apk` on an ARM64 Android device.

The workflow builds an Android App Bundle with Panda3D 1.11 and converts it into a universal installable APK. The APK is a debug/test build signed with a temporary CI key, not a Play Store release key.

## Run locally
1. Install Python 3.13 and Panda3D 1.11.
2. Install the Android SDK and configure `ANDROID_SDK_ROOT`.
3. Run `python setup.py bdist_apps` from this folder.

## Current prototype limitations
This is an early 3D exploration and camera test, not a finished mobile game. The current movement controls are keyboard-based; on-screen touch controls and device testing still need to be added. The build targets ARM64 Android devices.
