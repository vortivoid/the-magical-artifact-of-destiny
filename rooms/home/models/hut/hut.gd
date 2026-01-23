extends Node3D

func _on_eric_explode() -> void:
	$AnimationPlayer.play("launch")

func _on_animation_player_animation_finished(_anim_name: StringName) -> void:
	queue_free()
