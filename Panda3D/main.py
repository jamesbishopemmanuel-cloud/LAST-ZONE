"""Minimal LAST-ZONE Panda3D exploration prototype.

Controls:
    W / Up      Move forward
    S / Down    Move backward
    A / Left    Move left
    D / Right   Move right
    Escape      Quit

This is a non-combat movement and camera test.
"""

from direct.showbase.ShowBase import ShowBase
from direct.task import Task
from panda3d.core import AmbientLight, DirectionalLight, Vec4, Vec3
from panda3d.core import WindowProperties


class LastZonePrototype(ShowBase):
    def __init__(self):
        super().__init__()
        self.disableMouse()

        props = WindowProperties()
        props.setTitle("LAST-ZONE | Panda3D Exploration Prototype")
        self.win.requestProperties(props)

        self.keys = {
            "forward": False,
            "backward": False,
            "left": False,
            "right": False,
        }
        self.speed = 12.0
        self.player = None

        self._build_lighting()
        self._build_scene()
        self._bind_controls()
        self.taskMgr.add(self._update, "last-zone-update")

    def _build_lighting(self):
        ambient = AmbientLight("ambient")
        ambient.setColor(Vec4(0.48, 0.50, 0.58, 1))
        ambient_node = self.render.attachNewNode(ambient)
        self.render.setLight(ambient_node)

        sun = DirectionalLight("sun")
        sun.setColor(Vec4(0.95, 0.92, 0.82, 1))
        sun_node = self.render.attachNewNode(sun)
        sun_node.setHpr(-35, -55, 0)
        self.render.setLight(sun_node)

        self.setBackgroundColor(0.36, 0.58, 0.76, 1)

    def _build_scene(self):
        # Broad placeholder ground. Replace with original terrain later.
        ground = self.loader.loadModel("models/box")
        ground.reparentTo(self.render)
        ground.setScale(45, 45, 0.35)
        ground.setPos(0, 0, -0.55)
        ground.setColor(0.24, 0.43, 0.25, 1)

        # Simple placeholder player marker.
        self.player = self.loader.loadModel("models/box")
        self.player.reparentTo(self.render)
        self.player.setScale(0.55, 0.55, 1.0)
        self.player.setPos(0, 0, 1.0)
        self.player.setColor(0.18, 0.48, 0.88, 1)

        # A few non-interactive landmarks for scale and orientation.
        for x, y, scale in [
            (8, 10, 2.0),
            (-12, 7, 1.5),
            (10, -13, 2.5),
            (-15, -12, 1.8),
        ]:
            landmark = self.loader.loadModel("models/box")
            landmark.reparentTo(self.render)
            landmark.setScale(scale, scale, scale * 1.4)
            landmark.setPos(x, y, scale * 1.4)
            landmark.setColor(0.52, 0.42, 0.30, 1)

        self.camera.setPos(0, -18, 10)
        self.camera.lookAt(self.player)

    def _bind_controls(self):
        bindings = {
            "w": "forward",
            "arrow_up": "forward",
            "s": "backward",
            "arrow_down": "backward",
            "a": "left",
            "arrow_left": "left",
            "d": "right",
            "arrow_right": "right",
        }
        for key, action in bindings.items():
            self.accept(key, self._set_key, [action, True])
            self.accept(f"{key}-up", self._set_key, [action, False])

        self.accept("escape", self.userExit)

    def _set_key(self, action, pressed):
        self.keys[action] = pressed

    def _update(self, task):
        dt = min(globalClock.getDt(), 0.05)

        forward = float(self.keys["forward"]) - float(self.keys["backward"])
        sideways = float(self.keys["right"]) - float(self.keys["left"])

        movement = Vec3(sideways, forward, 0)
        if movement.lengthSquared() > 0:
            movement.normalize()
            self.player.setPos(
                self.player.getPos() + movement * self.speed * dt
            )

        # Smoothly keep the camera behind and above the player.
        target = self.player.getPos() + Vec3(0, -18, 10)
        self.camera.setPos(self.camera.getPos() + (target - self.camera.getPos()) * min(1, dt * 4))
        self.camera.lookAt(self.player)

        return Task.cont


if __name__ == "__main__":
    app = LastZonePrototype()
    app.run()
