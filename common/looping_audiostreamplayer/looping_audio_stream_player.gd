class_name LoopingAudioStreamPlayer extends AudioStreamPlayer

func _ready() -> void:
	connect("finished", _on_finished)

func _on_finished() -> void:
	play()
