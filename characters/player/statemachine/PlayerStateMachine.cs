using System.Collections.Generic;
using System.Diagnostics;
using Godot;

public partial class PlayerStateMachine : StateMachine
{
    public enum EStates // If adding new states, make sure to add an enum here, AND an add statement in _ready()
    { 
        IDLE,
        WALK,
        JUMP,
        FALL,
    }

    public Dictionary<EStates, PlayerState> States {get; private set;} = new();
    public PlayerCharacter Player {get; private set;}

    public override void _Ready()
    {
        base._Ready();
        Player = (PlayerCharacter)GetParent();
        Debug.Assert(Player is PlayerCharacter, "Player was not assigned correctly! PlayerStateMachine must be a child of a PlayerCharacter.");
        States.Add(EStates.IDLE, new PlayerIdleState(this));
        States.Add(EStates.WALK, new PlayerWalkState(this));
        States.Add(EStates.JUMP, new PlayerJumpState(this));
        States.Add(EStates.FALL, new PlayerFallState(this));
        GD.Print("STATES: "+States);       
        CurrentState = States[EStates.IDLE];
    }

    private PlayerState GetMatchingState(EStates state)
    {
        if(States.ContainsKey(state))
        {
            return States[state];
        }
        return null;
    }

    public void ChangeState(EStates state)
    {
        PlayerState newState = GetMatchingState(state);
        if(newState == null)
        {
            return;
        }
        CurrentState.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}