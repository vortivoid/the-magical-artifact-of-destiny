using Godot;

public abstract partial class StateMachine : Node
{
    public State CurrentState {get; protected set;}


    public override void _Ready()
    {
        base._Ready();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        CurrentState.Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        CurrentState.PhysicsUpdate(delta);
    }

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);
        CurrentState.HandleInput(@event);
    }
}