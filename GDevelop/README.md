# LAST-ZONE — GDevelop migration

This folder documents the GDevelop edition while the original Godot project remains intact.

## Engine target
- GDevelop 5 project format (JSON)
- 3D scene workflow
- JavaScript extensions only for features that cannot be expressed with GDevelop events
- Android touch-first controls
- GitHub Actions for storing/exporting project artifacts

## Important migration note
Godot scenes and GDScript files are not directly importable as GDevelop scenes or events. Rebuild the project in GDevelop and migrate assets individually. Keep the existing Godot files at the repository root as a backup until the GDevelop version has been tested.

## Safe first playable milestone
Build a non-combat 3D island exploration and survival prototype:
1. Third-person player movement and camera.
2. Android on-screen movement joystick and action buttons.
3. Terrain, buildings, trees, roads, and simple collision.
4. Collectible supplies and an inventory.
5. A timed shrinking hazard/weather boundary that encourages exploration and safe navigation.
6. Friendly NPCs and non-combat obstacle-avoidance challenges.
7. Main menu, pause menu, settings, minimap, and match-results screen.
8. Local save data and performance settings for lower-end Android devices.

This migration scaffold intentionally excludes firearm, weapon, shooting, and combat implementation.

## Recommended project layout
Create/export the GDevelop project from the GDevelop editor and place its single project JSON here:

```text
GDevelop/
  LAST-ZONE-GDevelop.json
  assets/
    characters/
    environment/
    interface/
    audio/
  README.md
```

Do not create the JSON file by renaming `project.godot`; the formats are different.

## Android workflow
1. Open GDevelop on Android or in a mobile browser: https://editor.gdevelop.io/
2. Create a new 3D project using an official 3D starter/template.
3. Save/export the project JSON into this folder.
4. Import or recreate assets from the existing project, checking each asset's license and mobile performance.
5. Test touch controls and scene performance on the target Android device.
6. Export an Android build using GDevelop's supported export workflow.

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
- [ ] Create and commit the GDevelop project JSON from the editor.
- [ ] Rebuild the first 3D exploration scene.
- [ ] Recreate touch controls and HUD.
- [ ] Test Android export and performance.
