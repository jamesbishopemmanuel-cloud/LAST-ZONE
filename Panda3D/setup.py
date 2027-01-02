from setuptools import setup

# Android uses OpenGL ES renderers, not the desktop pandagl renderer.
PRC_DATA = """
load-display pandagles2
aux-display pandagles
notify-level info
"""

setup(
    name="last-zone-panda3d",
    version="0.1.0",
    description="LAST-ZONE 3D exploration prototype",
    options={
        "build_apps": {
            "gui_apps": {
                "LAST-ZONE": "main.py",
            },
            "application_id": "com.lastzone.panda3d",
            "android_version_code": 1,
            "platforms": ["android"],
            "android_abis": ["arm64-v8a"],
            "plugins": [
                "pandagles2",
                "pandagles",
                "p3openal_audio",
            ],
            "extra_prc_data": PRC_DATA,
        },
    },
    classifiers=["Topic :: Games/Entertainment"],
)
