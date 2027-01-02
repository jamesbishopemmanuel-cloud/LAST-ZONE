# LAST-ZONE — GDevelop 5

This is the active engine migration target. The former Godot project has been removed from `main`.

## Required project export
Create the game in GDevelop 5, then export the Android/Cordova project into this directory:

```
GDevelop/
  cordova/
    config.xml
    package.json
    www/
      index.html
      ... exported game files ...
```

Do not place only the GDevelop editor project JSON here; the Android workflow requires the complete Cordova export.

## Android build
After committing the complete export to `main`, run **GDevelop Android APK** from GitHub Actions. The output artifact is `LAST-ZONE-GDevelop-Android-APK`.

This produces a debug APK for testing. It is not a Play Store release.

## Migration note
Godot scenes and GDScript are not directly compatible with GDevelop. Recreate the game logic using GDevelop scenes, objects, behaviors, and events. The APK workflow is ready, but it cannot build until the actual GDevelop export is added.
