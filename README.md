# LAST-ZONE

LAST-ZONE is being rebuilt with **GDevelop 5** as the only active game engine on the `main` branch. Godot project files and the Godot Android workflow have been removed.

## Engine and target
- Engine: GDevelop 5
- Target: Android
- Packaging: GDevelop Cordova Android export, built by GitHub Actions
- Package ID: `com.lastzone.game`

## Project status
The repository is now cleared of the previous Godot project. The GDevelop editor project and its game scenes/events still need to be created/exported; deleting Godot files does not automatically convert Godot scenes or GDScript into GDevelop.

## Create and export the GDevelop project
1. Open the [GDevelop web editor](https://editor.gdevelop.io/).
2. Create or import the LAST-ZONE project and build its scenes, objects, behaviors, and events in GDevelop.
3. Set the Android package identifier to `com.lastzone.game`.
4. Use GDevelop's manual Android/Cordova export option.
5. Commit the complete exported Cordova project into `GDevelop/cordova/`. It must include `config.xml`, `package.json`, and the `www/` game files.

## Build an Android APK
1. Push the complete `GDevelop/cordova/` export to the `main` branch.
2. Open the repository's **Actions** tab.
3. Run **GDevelop Android APK**.
4. When the workflow succeeds, download the `LAST-ZONE-GDevelop-Android-APK` artifact.

The workflow produces a debug/test APK. It does not sign a Play Store release. It will stop with a clear validation error until a complete Cordova export has been committed.

## Important
This is an engine migration, not an automatic conversion. The old Godot project was removed; its gameplay must be recreated in GDevelop. The repository does not yet contain a finished GDevelop game or a verified APK.
