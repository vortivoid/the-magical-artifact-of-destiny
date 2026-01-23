extends Node3D

@export var level_to_switch_to: PackedScene



func _on_area_3d_body_entered(body: Node3D) -> void:
	if body is PlayerCharacter:
		get_tree().change_scene_to_packed(level_to_switch_to)
