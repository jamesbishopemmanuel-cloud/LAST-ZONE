# LAST-ZONE — GDevelop 5

GDevelop 5 is the active game engine. The editable project is `game.json`.

## Build an Android APK
The GitHub Actions workflow automatically exports the GDevelop project to Cordova using the pinned `gdcore-tools` package, then compiles a debug APK with Cordova Android 15.

1. Open the repository Actions tab.
2. Run **GDevelop Android APK** on `main`.
3. Download `LAST-ZONE-GDevelop-Android-APK` from a successful run.

No manually committed Cordova export or API key is required.

## Open the project
Open GDevelop 5 and import `GDevelop/game.json`.

## Current status
The committed project is a minimal starter scene containing the LAST-ZONE title and status text. It verifies the GDevelop project/export pipeline; it is not yet the completed 3D exploration game. Gameplay, assets, touch controls, and device performance testing remain to be developed.
