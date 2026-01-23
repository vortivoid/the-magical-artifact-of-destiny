using System;
using Godot;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(PlayerStateMachine playerStateMachine) : base(playerStateMachine)
    {}

    public override void Enter()
    {
        GD.Print("Entering idle state.");
    }

    public override void Exit()
    {
        GD.Print("Exiting idle state.");
    }

    public override void PhysicsUpdate(double delta)
    {
        // Gradually slow to a halt if there's any remaining velocity from the previous state
        if(player.Velocity.X > 0.0f)
        {
            SetVelocity(player, Vector3.Axis.X, Math.Clamp(player.Velocity.X - player.Traction, 0.0F, float.PositiveInfinity));
        }
        else
        {
            SetVelocity(player, Vector3.Axis.X, Math.Clamp(player.Velocity.X + player.Traction, float.NegativeInfinity, 0.0F));
        }

        if(player.Velocity.Z > 0.0)
        {
            SetVelocity(player, Vector3.Axis.Z, Math.Clamp(player.Velocity.Z - player.Traction, 0.0F, float.PositiveInfinity));
        }
        else
        {
            SetVelocity(player, Vector3.Axis.Z, Math.Clamp(player.Velocity.Z + player.Traction, float.NegativeInfinity, 0.0F));
        }

        if(!player.IsOnFloor())
        {
            playerStateMachine.ChangeState(PlayerStateMachine.EStates.FALL);
        }
        player.MoveAndSlide();
    }

    public override void HandleInput(InputEvent @event)
    {
        if(IsPlayerWalkKeyPressed())
        {
            playerStateMachine.ChangeState(PlayerStateMachine.EStates.WALK);
        }
        else if(@event.IsActionPressed("jump"))
        {
            playerStateMachine.ChangeState(PlayerStateMachine.EStates.JUMP);
        }
    }

	private void SetVelocity(CharacterBody3D body, Vector3.Axis axis, float value)
	{
		switch(axis)
		{
			case Vector3.Axis.X:
			body.Velocity = body.Velocity with {X = value};
			break;

			case Vector3.Axis.Y:
			body.Velocity = body.Velocity with {Y = value};
			break;

			case Vector3.Axis.Z:
			body.Velocity = body.Velocity with {Z = value};
			break;

			default:
			GD.PushError("Invalid axis!");
			break;
		}
	}
}