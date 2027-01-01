# LAST-ZONE Unity Architecture

- `LastZoneBootstrap`: creates arena, lighting, player, bots and HUD.
- `LastZonePlayerController`: local movement and jump through CharacterController.
- `LastZoneCamera`: follows player and handles mouse-look and touch-drag input.\n- `LastZoneTouchControls`: builds a mobile joystick, camera-look area and jump button; exposes virtual input to gameplay scripts.
- `LastZoneBotController`: simple roaming placeholder; not navigation-mesh based.
- `LastZoneSceneBuilder`: creates the initial scene and registers it in Build Settings.
- `LastZoneAndroidBuild`: editor build entry point for an ARM64 Android APK.

No network, backend, authentication, payment or persistent player data exists yet. Geometry and characters are temporary primitives.

Next: split bootstrap responsibilities, add touch input abstraction, implement testable match state, add obstacle-aware bot navigation, then evaluate local multiplayer after the local gameplay loop is verified.
