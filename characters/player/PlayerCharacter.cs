using System;
using Godot;

[GlobalClass]
public partial class PlayerCharacter : CharacterBody3D, IHealthInterface
{
    [ExportCategory("Default Health Parameters")]
    [Export] public int MaxHealth {get; private set;} = 100;
    [Export] public bool Invulnerable {get; private set;} = false;
    [ExportCategory("Default Movement Parameters")]
    [Export] public float DefaultWalkSpeed {get; private set;} = 4.0f;
    [Export] public float DefaultSprintSpeed {get; private set;} = 6.0f;
    [Export] public float DefaultJumpVelocity {get; private set;} = 3.5f;
    [Export] public float DefaultTraction {get; private set;} = 0.5f;
    [Export] public int DefaultMaxJumpCount {get; private set;} = 1;

    public float WalkSpeed {get; set;}
    public float JumpVelocity {get; set;}
    public float Traction {get; set;}
    public int MaxJumpCount {get; set;}

    public int CurrentHealth {get; private set;}

    public Action Healed;
    public Action Damaged;
    public Action Died;
    
    private PlayerStateMachine stateMachine;

    public override void _Ready()
    {
        base._Ready();
        stateMachine = new();
        AddChild(stateMachine);
        CurrentHealth = MaxHealth;
        WalkSpeed = DefaultWalkSpeed;
        JumpVelocity = DefaultJumpVelocity;
        Traction = DefaultTraction;
        MaxJumpCount = DefaultMaxJumpCount;
    }

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);
        if(@event.IsActionPressed("sprint"))
        {
            WalkSpeed = DefaultSprintSpeed;
        }
        if(@event.IsActionReleased("sprint"))
        {
            WalkSpeed = DefaultWalkSpeed;
        }
    }

    public void Heal(int amount)
    {
        if(amount <= 0 || CurrentHealth == 0 || CurrentHealth == MaxHealth)
        {
            return;
        }
        CurrentHealth = Math.Clamp(CurrentHealth + amount, 0, MaxHealth);
        Healed.Invoke();
    }

    public void Damage(int amount)
    {
        if(amount <= 0 || CurrentHealth == 0)
        {
            return;
        }
        CurrentHealth = Math.Clamp(CurrentHealth - amount, 0, MaxHealth);
        Damaged.Invoke();
        if(CurrentHealth == 0)
        {
            Died.Invoke();
        }
    }

    public void Kill()
    {
        if(CurrentHealth == 0)
        {
            return;
        }
        CurrentHealth = 0;
        Damaged.Invoke();
        Died.Invoke();
    }
}