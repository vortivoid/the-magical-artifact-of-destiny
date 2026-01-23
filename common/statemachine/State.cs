using Godot;

public abstract class State
{
    protected StateMachine stateMachine;
    
    public State(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() {}
    public virtual void Exit() {}
    public virtual void Update(double delta) {}
    public virtual void PhysicsUpdate(double delta) {}
    public virtual void HandleInput(InputEvent @event) {}
}
