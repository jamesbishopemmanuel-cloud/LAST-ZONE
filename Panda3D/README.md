# LAST-ZONE — Panda3D prototype

This folder is a separate **Panda3D/Python prototype** alongside the existing Godot project and GDevelop edition. It does not replace or automatically convert either project.

## Included
- A small 3D exploration test scene.
- Keyboard movement and a follow camera.
- A simple ground and placeholder player shape made from Panda3D's built-in box model.
- A setuptools packaging configuration for a standalone Linux build.

## Run locally
1. Install Python 3.10+.
2. Install dependencies:

   ```bash
   python -m pip install -r requirements.txt
   ```

3. Run:

   ```bash
   python main.py
   ```

## Build with GitHub Actions
1. Push changes to the `engine-experiments` branch.
2. Open the repository's **Actions** tab.
3. Run **Panda3D Desktop Build**.
4. Download the `LAST-ZONE-Panda3D-Linux` artifact.

The workflow packages a **Linux desktop build**, not an Android APK. Panda3D's build tooling supports standalone desktop packaging; Android packaging is not configured by this workflow. This prototype is not yet a complete mobile game.

## Next development stages
1. Verify the packaged build on a Linux desktop.
2. Replace placeholder geometry with original island, building, and character assets.
3. Add mobile input only after a supported Android deployment route is established.
4. Profile performance on the target device before adding large environments.

Keep this prototype separate until its controls, assets, and target-platform build are validated.
