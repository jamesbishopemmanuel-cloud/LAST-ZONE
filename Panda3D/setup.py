from setuptools import setup


setup(
    name="last-zone-panda3d",
    version="0.1.0",
    description="LAST-ZONE 3D exploration prototype",
    options={
        "build_apps": {
            "gui_apps": {
                "last-zone": "main.py",
            },
            "log_filename": "$USER_APPDATA/LAST-ZONE/output.log",
            "log_append": False,
            "plugins": [
                "pandagl",
                "p3openal_audio",
            ],
            "platforms": [
                "manylinux2014_x86_64",
            ],
        },
        "bdist_apps": {
            "installers": {
                "manylinux2014_x86_64": ["gztar"],
            },
        },
    },
)
