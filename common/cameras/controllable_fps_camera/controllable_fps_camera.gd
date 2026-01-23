@icon("res://editor/icons/IconGodotNode/node_3D/icon_camera_grid.png")
class_name ControllableFPSCamera
extends Camera3D

@export var mouse_sensitivity: float = 0.002
@export var max_upward_angle: int = 90
@export var max_downward_angle: int = 90

func _ready() -> void:
	assert(get_parent().is_class("Node3D"), "ControllableFPSCamera should be a child of a Node3D or a class that inherits Node3D.")

func _input(event: InputEvent) -> void:
	if event is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
		get_parent().rotate_y(-event.relative.x * mouse_sensitivity)
		rotate_x(-event.relative.y * mouse_sensitivity)
		rotation.x = clampf(rotation.x, -deg_to_rad(max_downward_angle), deg_to_rad(max_upward_angle))
