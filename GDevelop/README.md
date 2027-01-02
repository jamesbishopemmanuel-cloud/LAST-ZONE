# LAST-ZONE — GDevelop migration

This folder documents the GDevelop edition while the original Godot project remains intact.

## Engine target
- GDevelop 5 project format (JSON)
- 3D scene workflow
- JavaScript extensions only for features that cannot be expressed with GDevelop events
- Android touch-first controls
- A dedicated GitHub Actions workflow for Android APK builds

## Important migration note
Godot scenes and GDScript files are not directly importable as GDevelop scenes or events. Rebuild the project in GDevelop and migrate assets individually. Keep the existing Godot files at the repository root as a backup until the GDevelop version has been tested.

## Safe first playable milestone
Build a non-combat 3D island exploration and survival prototype:
1. Third-person player movement and camera.
2. Android on-screen movement joystick and action buttons.
3. Terrain, buildings, trees, roads, and simple collision.
4. Collectible supplies and an inventory.
5. A timed weather boundary that encourages exploration and safe navigation.
6. Friendly NPCs and non-combat obstacle-avoidance challenges.
7. Main menu, pause menu, settings, minimap, and results screen.
8. Local save data and performance settings for lower-end Android devices.

## Project layout
Create the GDevelop project in the GDevelop editor. For the automated APK workflow, manually export a **Cordova Android project** from GDevelop and put the complete exported project here:

```text
GDevelop/
  cordova/
    config.xml
    package.json
    www/
    ...
  README.md
```

Do not rename `project.godot` to a GDevelop JSON file; the formats are different.

## Build the Android APK with GitHub Actions
1. Open https://editor.gdevelop.io/ and create/rebuild the GDevelop project.
2. In GDevelop, choose the manual mobile export that produces a Cordova project.
3. Upload the complete Cordova export into `GDevelop/cordova/` (the folder must contain `config.xml` and `package.json`).
4. Push the changes to the `engine-experiments` branch.
5. Open the repository's **Actions** tab and run **GDevelop Android Build**.
6. Download the `LAST-ZONE-GDevelop-Android-debug` artifact from the completed run.

The workflow builds a **debug APK**. It does not create a signed Play Store release. The workflow will stop with a clear error until the exported Cordova project exists. GDevelop's one-click cloud packaging is a separate export route.

## Godot-to-GDevelop mapping

| Existing Godot item | GDevelop replacement |
| --- | --- |
| `project.godot` | GDevelop project JSON |
| `scenes/*.tscn` | GDevelop scenes and 3D objects |
| `scripts/*.gd` | GDevelop events; JavaScript extensions when needed |
| Godot input map | GDevelop input conditions and touch controls |
| CharacterBody3D movement | GDevelop 3D character movement/physics behavior |
| Godot UI nodes | GDevelop text, sprite, button, and panel objects |

## Current status
- [x] Preserve the existing Godot project.
- [x] Add the GDevelop migration scaffold.
- [x] Add a separate Android APK GitHub Actions workflow.
- [ ] Create the GDevelop project in the editor.
- [ ] Export the Cordova project into `GDevelop/cordova/`.
- [ ] Run and test the Android APK build.
