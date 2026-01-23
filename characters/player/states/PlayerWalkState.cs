using Godot;

public class PlayerWalkState : PlayerState
{

	public PlayerWalkState(PlayerStateMachine playerStateMachine) : base(playerStateMachine)
    {}

    public override void Enter()
    {
		base.Enter();
        GD.Print("Entering Walk State");
    }


    public override void PhysicsUpdate(double delta)
    {
		base.PhysicsUpdate(delta);
        Vector2 InputDirection = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        Vector3 MoveDirection = (player.GlobalTransform.Basis * new Vector3(InputDirection.X, 0.0F, InputDirection.Y)).Normalized();
		if(!MoveDirection.IsZeroApprox())
		{
			player.Velocity = player.Velocity with {X = MoveDirection.X * player.WalkSpeed};
			player.Velocity = player.Velocity with {Z = MoveDirection.Z * player.WalkSpeed};
		}
        else
		{
            playerStateMachine.ChangeState(PlayerStateMachine.EStates.IDLE);
		}
        if(!player.IsOnFloor())
        {
            playerStateMachine.ChangeState(PlayerStateMachine.EStates.FALL);
        }
        player.MoveAndSlide();
    }


    public override void HandleInput(InputEvent @event)
    {
		base.HandleInput(@event);
        if(@event.IsActionPressed("jump"))
        {
            playerStateMachine.ChangeState(PlayerStateMachine.EStates.JUMP);
        }
    }
}
