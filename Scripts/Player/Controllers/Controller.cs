using Godot;

namespace Demo.Scripts.Player.Controllers;

public partial class Controller : Node
{
    protected CharacterBody3D Player {get; private set;}
    protected InputController InputController {get; private set;}

    public override void _Ready()
    {
        Player = Owner as CharacterBody3D;
        InputController = GetNodeOrNull<InputController>("../InputController");
    }
}
