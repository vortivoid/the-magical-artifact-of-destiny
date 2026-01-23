using Godot;

public class PlayerFallState : PlayerState
{
    public PlayerFallState(PlayerStateMachine playerStateMachine) : base(playerStateMachine)
    {}

    public override void Enter()
    {
        base.Enter();
        GD.Print("Entering Fall State");
    }

    public override void Exit()
    {
        base.Exit();
        GD.Print("Exiting fall state");
    }

    public override void PhysicsUpdate(double delta)
    {
        base.PhysicsUpdate(delta);
        if(player.IsOnFloor())
        {
        if(IsPlayerWalkKeyPressed())
            {
                playerStateMachine.ChangeState(PlayerStateMachine.EStates.WALK);
            }
        else
            {
                playerStateMachine.ChangeState(PlayerStateMachine.EStates.IDLE);
            }
        }
        ApplyGravity(delta);
        player.MoveAndSlide();
    }
}