extends AnimatedSprite3D

func _ready() -> void:
	play("default")

func _on_audio_stream_player_3d_finished() -> void:
	queue_free()
