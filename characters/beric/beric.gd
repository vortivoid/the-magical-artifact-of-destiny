extends Sprite3D

@export var skip_priority: int = 1
@export var voiceline: AudioStreamWAV
@onready var voicebox: AudioStreamPlayer3D = $AudioStreamPlayer3D

var _skip_level: int = 0

signal explode

func _input(event: InputEvent) -> void:
	if event.is_action_pressed("skip_dialogue"):
		_skip_level += 1
		if _skip_level >= skip_priority:
			Vanish()

func _on_area_3d_body_entered(body: Node3D) -> void:
	if not voicebox.playing and body is PlayerCharacter:
		voicebox.stream = voiceline
		voicebox.play()
		$talkingAnim.play("talking_animation")

func _on_audio_stream_player_3d_finished() -> void:
	Vanish()

func Vanish():
	var explosion = load("res://awesome_explosion/awesome_explosion.tscn").instantiate()
	add_sibling(explosion)
	explosion.global_position = global_position
	explode.emit()
	queue_free()
