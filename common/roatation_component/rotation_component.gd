class_name RotationComponent extends Node

@export var x_rotation_speed: float
@export var y_rotation_speed: float
@export var z_rotation_speed: float

func _process(delta: float) -> void:
	get_parent().rotation.x += x_rotation_speed * delta
	get_parent().rotation.y += y_rotation_speed * delta
	get_parent().rotation.z += z_rotation_speed * delta
