# LAST-ZONE — Panda3D prototype

This folder is a separate **Panda3D/Python prototype** alongside the existing Godot project and the GDevelop migration notes. It does not replace or automatically convert either project.

## What is included

- A small third-person-style 3D exploration test scene.
- Keyboard movement and a follow camera.
- A simple ground and placeholder player shape made from Panda3D's built-in box model.
- No weapon, firearm, shooting, or combat systems.

## Run on a computer first

1. Install Python 3.10+.
2. Install Panda3D:

   ```bash
   python -m pip install -r requirements.txt
   ```

3. Run:

   ```bash
   python main.py
   ```

The first run requires a working Panda3D installation and its bundled model assets.

## Android note

Panda3D is primarily a desktop Python/C++ engine. Writing Python files on Android is possible with a suitable editor, but installing the runtime and packaging a reliable Android APK is not a simple, officially supported phone-only workflow. This scaffold is **not an Android APK** and does not claim Android export is configured.

## Next development stages

1. Verify the prototype on a supported desktop environment.
2. Replace placeholder geometry with original island, building, and character assets.
3. Add touch controls only after choosing and validating an Android packaging route.
4. Profile performance on the target device before adding large environments.

Keep this prototype separate until its controls, assets, and target-platform build are validated.
