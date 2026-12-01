using Godot;

namespace Demo.Scripts.Player.Controllers;

public partial class MoveController : Controller
{
    private InputController _input;

    [Export] public float MoveSpeed { get; set; } = 5.0f;
    [Export] public float RunSpeed { get; set; } = 10.0f;
    [Export] public float JumpHeight { get; set; } = 4.0f;
    [Export] public float CapsuleHalfHeight { get; set; } = 0.9f;
    [Export] public float GroundSnapMargin { get; set; } = 0.02f;

    private bool _groundSnapped;

    public override void _Ready()
    {
        _input = GetNodeOrNull<InputController>("../InputController");
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        if (!_groundSnapped)
        {
            SnapToGround();
            _groundSnapped = true;
        }

        if (!Player.IsOnFloor())
            Player.Velocity += Player.GetGravity() * dt;
        else if (Player.Velocity.Y < 0f)
            Player.Velocity = new Vector3(Player.Velocity.X, 0f, Player.Velocity.Z);

        if (_input.IsJumpJustPressed() && Player.IsOnFloor())
            Player.Velocity = new Vector3(Player.Velocity.X, JumpHeight, Player.Velocity.Z);

        float speed = _input.SprintHeld ? RunSpeed : MoveSpeed;

        Vector3 direction = Player.Transform.Basis * new Vector3(_input.MoveInput.X, 0, _input.MoveInput.Y);
        direction.Y = 0;
        if (direction.Length() > 0f)
            direction = direction.Normalized();

        Player.Velocity = new Vector3(direction.X * speed, Player.Velocity.Y, direction.Z * speed);
        Player.MoveAndSlide();
    }

    private void SnapToGround()
    {
        var space = Player.GetWorld3D().DirectSpaceState;
        var from = Player.GlobalPosition + Vector3.Up * 2.0f;
        var to = Player.GlobalPosition + Vector3.Down * 10.0f;

        var query = PhysicsRayQueryParameters3D.Create(from, to);
        query.Exclude = new Godot.Collections.Array<Rid> { Player.GetRid() };

        var hit = space.IntersectRay(query);
        if (hit.Count > 0 && hit.TryGetValue("position", out var posVar))
        {
            var ground = (Vector3)posVar;
            Player.GlobalPosition = ground + Vector3.Up * (CapsuleHalfHeight + GroundSnapMargin);
            Player.Velocity = Vector3.Zero;
        }
    }
}
