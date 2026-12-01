using Godot;

namespace Demo.Scripts.Player.Controllers;

public partial class CameraController : Controller
{
    private InputController _input;

    [Export] public float MouseSensitivity = 0.003f;
    [Export] public float JoypadSensitivity = 8.0f;
    [Export] public float Deadzone = 0.12f;
    [Export] public float MinPitchDeg = -80f;
    [Export] public float MaxPitchDeg = 80f;
    [Export] public Camera3D _camera;

    private float _pitch = 0f;

    public override void _Ready()
    {
      _input = GetNodeOrNull<InputController>("../InputController");
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        Vector2 mouseDelta = _input.MouseLookDelta;
        if (mouseDelta != Vector2.Zero)
        {
            Player.RotateY(-mouseDelta.X * MouseSensitivity);
            _pitch -= mouseDelta.Y * MouseSensitivity;
            _pitch = Mathf.Clamp(_pitch, Mathf.DegToRad(MinPitchDeg), Mathf.DegToRad(MaxPitchDeg));
            _camera.Rotation = new Vector3(_pitch, 0, 0);
            _input.ConsumeMouseLookDelta();
        }

        Vector2 look = _input.GamepadLook;
        if (look.Length() > Deadzone)
        {
            look = (look.Length() - Deadzone) / (1f - Deadzone) * look.Normalized();
            Player.RotateY(-look.X * JoypadSensitivity * dt);
            _pitch -= look.Y * JoypadSensitivity * dt;
            _pitch = Mathf.Clamp(_pitch, Mathf.DegToRad(MinPitchDeg), Mathf.DegToRad(MaxPitchDeg));
            _camera.Rotation = new Vector3(_pitch, 0, 0);
        }
    }
}
