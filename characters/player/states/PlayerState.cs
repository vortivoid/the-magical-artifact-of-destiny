using Godot;

public class PlayerState : State
{
    protected PlayerStateMachine playerStateMachine;
    protected PlayerCharacter player;

    public PlayerState(PlayerStateMachine playerStateMachine) : base(playerStateMachine)
    {
        this.playerStateMachine = playerStateMachine;
        player = playerStateMachine.Player;
    }


    // Helper Methods //
    /// <summary>
    /// Helper method to apply gravity to the player when needed
    /// </summary>
    /// <param name="delta"></param>
    protected void ApplyGravity(double delta)
    {
        player.Velocity = player.Velocity with {Y = player.Velocity.Y + (player.GetGravity().Y * (float)delta)};
    }

    /// <summary>
    /// Helper method to quickly check whether or not any of the directional walking keys are being pressed
    /// </summary>
    /// <returns></returns>
    protected bool IsPlayerWalkKeyPressed()
    {
        return Input.IsActionPressed("move_forward") ||
                Input.IsActionPressed("move_right") ||
                Input.IsActionPressed("move_backward") ||
                Input.IsActionPressed("move_left");
    }
}