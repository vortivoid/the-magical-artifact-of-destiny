extends Node3D

@export var beric_to_watch: Beric

func _ready() -> void:
	beric_to_watch.connect("explode", _on_beric_explode)

func _on_animation_player_animation_finished(_anim_name: StringName) -> void:
	queue_free()

func _on_beric_explode() -> void:
	$AnimationPlayer.play("launch")
