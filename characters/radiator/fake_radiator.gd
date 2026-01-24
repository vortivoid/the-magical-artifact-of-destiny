extends Node3D

@onready var raycast: RayCast3D = $RayCast3D
var player: PlayerCharacter
var scanning: bool = true

func _ready() -> void:
	player = get_tree().get_first_node_in_group("player")

func _physics_process(_delta: float) -> void:
	if scanning:
		raycast.global_position = global_position
		var dir_to_target_local = raycast.to_local(player.global_position)
		raycast.target_position = dir_to_target_local
		if $RayCast3D.get_collider() is PlayerCharacter and $VisibleOnScreenNotifier3D.is_on_screen():
			scanning = false
			await get_tree().create_timer(0.3).timeout
			visible = false
			$AudioStreamPlayer3D.play()
			await $AudioStreamPlayer3D.finished
			queue_free()
