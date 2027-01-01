extends Node3D
const PLAYER_SCRIPT = preload("res://scripts/player_controller.gd")
const BOT_SCRIPT = preload("res://scripts/bot_controller.gd")
const BOT_COUNT := 8
func _ready() -> void:
	_setup_input()
	_build_environment()
	_build_arena()
	_spawn_player()
	_spawn_bots()
	_build_hud()
func _setup_input() -> void:
	_add_key_action("move_forward", KEY_W)
	_add_key_action("move_back", KEY_S)
	_add_key_action("move_left", KEY_A)
	_add_key_action("move_right", KEY_D)
	_add_key_action("jump", KEY_SPACE)
func _add_key_action(action: String, keycode: Key) -> void:
	if not InputMap.has_action(action):
		InputMap.add_action(action)
	var event := InputEventKey.new()
	event.physical_keycode = keycode
	InputMap.action_add_event(action, event)
func _build_environment() -> void:
	var world := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	var sky := Sky.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.12, 0.32, 0.55)
	sky_material.sky_horizon_color = Color(0.65, 0.78, 0.85)
	sky.sky_material = sky_material
	environment.sky = sky
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color(0.65, 0.72, 0.82)
	environment.ambient_light_energy = 0.8
	world.environment = environment
	add_child(world)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.light_energy = 1.15
	add_child(sun)
func _build_arena() -> void:
	var ground := StaticBody3D.new()
	ground.name = "ArenaGround"
	var mesh_instance := MeshInstance3D.new()
	var plane := BoxMesh.new()
	plane.size = Vector3(80, 1, 80)
	mesh_instance.mesh = plane
	var ground_material := StandardMaterial3D.new()
	ground_material.albedo_color = Color(0.18, 0.38, 0.24)
	mesh_instance.material_override = ground_material
	mesh_instance.position.y = -0.5
	ground.add_child(mesh_instance)
	var collision := CollisionShape3D.new()
	var box := BoxShape3D.new()
	box.size = Vector3(80, 1, 80)
	collision.shape = box
	collision.position.y = -0.5
	ground.add_child(collision)
	add_child(ground)
	for i in range(24):
		var angle := TAU * float(i) / 24.0
		var radius := randf_range(17.0, 34.0)
		_create_cover(Vector3(cos(angle) * radius, 0, sin(angle) * radius))
func _create_cover(position: Vector3) -> void:
	var body := StaticBody3D.new()
	body.position = position
	var mesh_instance := MeshInstance3D.new()
	var box_mesh := BoxMesh.new()
	box_mesh.size = Vector3(randf_range(2.0, 4.0), randf_range(1.5, 3.0), randf_range(2.0, 4.0))
	mesh_instance.mesh = box_mesh
	mesh_instance.position.y = box_mesh.size.y / 2.0
	var material := StandardMaterial3D.new()
	material.albedo_color = Color(0.35, 0.39, 0.34)
	mesh_instance.material_override = material
	body.add_child(mesh_instance)
	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = box_mesh.size
	collision.shape = shape
	collision.position.y = box_mesh.size.y / 2.0
	body.add_child(collision)
	add_child(body)
func _spawn_player() -> void:
	var player := CharacterBody3D.new()
	player.set_script(PLAYER_SCRIPT)
	player.position = Vector3(0, 0.1, 0)
	add_child(player)
func _spawn_bots() -> void:
	for i in range(BOT_COUNT):
		var bot := CharacterBody3D.new()
		bot.set_script(BOT_SCRIPT)
		var angle := TAU * float(i) / float(BOT_COUNT)
		bot.position = Vector3(cos(angle) * 12.0, 0.1, sin(angle) * 12.0)
		add_child(bot)
func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var panel := PanelContainer.new()
	panel.position = Vector2(18, 18)
	panel.custom_minimum_size = Vector2(250, 76)
	layer.add_child(panel)
	var column := VBoxContainer.new()
	panel.add_child(column)
	var title := Label.new()
	title.text = "LAST-ZONE  |  SURVIVAL ARENA"
	title.add_theme_font_size_override("font_size", 18)
	column.add_child(title)
	var status := Label.new()
	status.text = "Explore the arena • Opponents: %d" % BOT_COUNT
	column.add_child(status)
	var help := Label.new()
	help.text = "WASD: Move   SPACE: Jump   Mouse: Look"
	column.add_child(help)
