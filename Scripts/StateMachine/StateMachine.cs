using Godot;

namespace Demo.Scripts.StateMachine;

public partial class StateMachine : Node
{
	[Export] public State InitialState {get; set;}

    public override void _Ready()
	{
	}
}
