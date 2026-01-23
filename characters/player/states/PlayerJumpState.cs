using Godot;

public class PlayerJumpState : PlayerState
{
    private bool canChangeState = false; // Used to prevent switching states before the player is even considered to be off the ground
    public PlayerJumpState(PlayerStateMachine playerStateMachine) : base(playerStateMachine)
    {}

    public override void Enter()
    {
        GD.Print("Entering Jump State");
        FPSMovementTools.SetVelocity(player, Vector3.Axis.Y, player.JumpVelocity);
    }

    public override void Exit()
    {
        base.Exit();
        GD.Print("Exiting Jump State");
        canChangeState = false; // State info stays in memory when state is next loaded, so this must be reset when exiting
    }

    public override void PhysicsUpdate(double delta)
    {
        base.PhysicsUpdate(delta);
        if(!canChangeState && !player.IsOnFloor())
        {
            canChangeState = true;
        }
        if(canChangeState)
        {
            if(player.Velocity.Y < 0.0f)
            {
                playerStateMachine.ChangeState(PlayerStateMachine.EStates.FALL);
            }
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
        }
        ApplyGravity(delta);
        player.MoveAndSlide();
    }
}