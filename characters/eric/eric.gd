extends Sprite3D

@onready var voicebox: AudioStreamPlayer3D = $AudioStreamPlayer3D

signal explode

func _on_area_3d_body_entered(body: Node3D) -> void:
	if not voicebox.playing and body is PlayerCharacter:
		voicebox.play()
		$talkingAnim.play("talking_animation")

func _input(event: InputEvent) -> void:
	if event.is_action_pressed("skip_dialogue"):
		Vanish()

func _on_audio_stream_player_3d_finished() -> void:
	Vanish()

func Vanish() -> void:
	var explosion = load("res://awesome_explosion/awesome_explosion.tscn").instantiate()
	add_sibling(explosion)
	explosion.global_position = global_position
	explode.emit()
	queue_free()
