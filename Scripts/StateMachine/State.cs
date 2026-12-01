using Godot;

[GlobalClass]
public partial class State : Node
{
	public virtual void Enter() { }
	public virtual void Exit() { }
	public virtual void Update() { }
	public virtual void PhysicsUpdate() { }
}
