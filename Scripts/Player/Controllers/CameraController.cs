using Godot;

namespace Demo.Scripts.Player.Controllers;

public partial class CameraController : Controller
{
    [Export] public float MouseSensitivity { get; private set; } = 0.003f;  // 鼠标灵敏度
    [Export] public float JoypadSensitivity { get; private set;} = 8.0f;  // 手柄灵敏度
    [Export] public float Deadzone { get; private set; } = 0.12f;
    [Export] public float MinPitchDeg { get; private set; } = -80f;
    [Export] public float MaxPitchDeg { get; private set; } = 80f;
    [Export] public Camera3D _camera;

    private float _pitch = 0f;

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        Vector2 mouseDelta = InputController.MouseLookDelta;
        if (mouseDelta != Vector2.Zero)
        {
            Player.RotateY(-mouseDelta.X * MouseSensitivity);
            _pitch -= mouseDelta.Y * MouseSensitivity;
            _pitch = Mathf.Clamp(_pitch, Mathf.DegToRad(MinPitchDeg), Mathf.DegToRad(MaxPitchDeg));
            _camera.Rotation = new Vector3(_pitch, 0, 0);
            InputController.ConsumeMouseLookDelta();
        }

        Vector2 look = InputController.GamepadLook;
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
