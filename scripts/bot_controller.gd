extends CharacterBody3D
@export var move_speed: float = 3.2
var target_position := Vector3.ZERO
var think_timer := 0.0
var gravity: float = ProjectSettings.get_setting("physics/3d/default_gravity")
func _ready() -> void:
	var collision := CollisionShape3D.new()
	var capsule := CapsuleShape3D.new()
	capsule.radius = 0.4
	capsule.height = 1.7
	collision.shape = capsule
	collision.position.y = 0.85
	add_child(collision)
	var visual := MeshInstance3D.new()
	var mesh := CapsuleMesh.new()
	mesh.radius = 0.4
	mesh.height = 1.7
	visual.mesh = mesh
	visual.position.y = 0.85
	var material := StandardMaterial3D.new()
	material.albedo_color = Color(0.95, 0.48, 0.12)
	visual.material_override = material
	add_child(visual)
	_pick_target()
func _physics_process(delta: float) -> void:
	think_timer -= delta
	if think_timer <= 0.0 or global_position.distance_to(target_position) < 1.5:
		_pick_target()
	var direction := target_position - global_position
	direction.y = 0
	direction = direction.normalized()
	velocity.x = direction.x * move_speed
	velocity.z = direction.z * move_speed
	if not is_on_floor():
		velocity.y -= gravity * delta
	move_and_slide()
	if direction.length() > 0.1:
		rotation.y = lerp_angle(rotation.y, atan2(direction.x, direction.z), 0.08)
func _pick_target() -> void:
	target_position = Vector3(randf_range(-32, 32), 0, randf_range(-32, 32))
	think_timer = randf_range(2.0, 5.0)
