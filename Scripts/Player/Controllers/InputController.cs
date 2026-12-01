using Godot;

namespace Demo.Scripts.Player.Controllers;

public partial class InputController : Controller
{
    // Movement
    public Vector2 MoveInput { get; private set; }
    public bool SprintHeld { get; private set; }

    // Look
    public Vector2 MouseLookDelta { get; private set; }
    public Vector2 GamepadLook { get; private set; }

    public void ConsumeMouseLookDelta() => MouseLookDelta = Vector2.Zero;

    // Transient input: read at call time (physics frame) to avoid missing brief presses
    public bool IsJumpJustPressed() => Input.IsActionJustPressed("jump");

    public override void _Ready()
    {
        base._Ready();
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
            MouseLookDelta += motion.Relative;

        if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
            Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public override void _Process(double delta)
    {
        MoveInput = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        SprintHeld = Input.IsActionPressed("running");
        GamepadLook = Input.GetVector("look_left", "look_right", "look_up", "look_down");
    }
}
