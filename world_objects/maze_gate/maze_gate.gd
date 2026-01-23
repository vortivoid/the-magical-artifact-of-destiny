extends Node3D

func _on_beric_explode() -> void:
	$AnimationPlayer.play("explode")

func _on_animation_player_animation_finished(_anim_name: StringName) -> void:
	$"Sturdy Frame of Destiny3".queue_free()
	$"Sturdy Frame of Destiny4".queue_free()
	$"Sturdy Frame of Destiny5".queue_free()
