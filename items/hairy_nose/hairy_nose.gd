extends Node3D

@export var beric_to_trigger: Beric

func _ready() -> void:
	beric_to_trigger.visible = false

func _process(delta: float) -> void:
	rotation_degrees.y += 30 * delta

signal collected

func _on_area_3d_body_entered(body: Node3D) -> void:
	if body is PlayerCharacter:
		collected.emit()
		beric_to_trigger.visible = true
		beric_to_trigger.StartTalking()
		queue_free()
