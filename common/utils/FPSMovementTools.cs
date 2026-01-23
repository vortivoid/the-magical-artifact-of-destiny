using Godot;

public static class FPSMovementTools 
{
	public static void SetVelocity(CharacterBody3D _body, Vector3.Axis _axis, float _value)
	{
		switch(_axis)
		{
			case Vector3.Axis.X:
			_body.Velocity = _body.Velocity with {X = _value};
			break;

			case Vector3.Axis.Y:
			_body.Velocity = _body.Velocity with {Y = _value};
			break;

			case Vector3.Axis.Z:
			_body.Velocity = _body.Velocity with {Z = _value};
			break;

			default:
			GD.PushError("Invalid axis!");
			break;
		}
	}
}
