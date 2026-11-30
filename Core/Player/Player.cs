using Godot;

namespace Demo;

public partial class Player : CharacterBody3D
{
	[Export] public float CapsuleHalfHeight { get; set; } = 0.9f;
	[Export] public float GroundSnapMargin { get; set; } = 0.02f;
	[Export] public float MoveSpeed { get; set; } = 5.0f;
	[Export] public Camera3D camera3D { get; set; }

	// 鼠标灵敏度参数
	[Export] public float MouseSensitivity = 0.003f;
	[Export] public float MinPitchDeg = -80f;
	[Export] public float MaxPitchDeg = 80f;

	private bool _groundSnapped;
	private float _pitch = 0f;

    public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

    public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion)
		{
			RotateY(-motion.Relative.X * MouseSensitivity);

			_pitch -= motion.Relative.Y * MouseSensitivity;
			_pitch = Mathf.Clamp(_pitch, Mathf.DegToRad(MinPitchDeg), Mathf.DegToRad(MaxPitchDeg));
			camera3D.Rotation = new Vector3(_pitch, 0, 0);
		}

		if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
	}

    public override void _PhysicsProcess(double delta)
	{
		if (!_groundSnapped)
		{
			SnapToGround();
			_groundSnapped = true;
		}

		Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
		Vector3 direction = Transform.Basis * new Vector3(input.X, 0, input.Y);
		direction.Y = 0;
		if (direction.Length() > 0f)
		{
			direction = direction.Normalized();
		}
		Velocity = new Vector3(direction.X * MoveSpeed, Velocity.Y, direction.Z * MoveSpeed);
		MoveAndSlide();
	}

	private void SnapToGround()
	{
		var space = GetWorld3D().DirectSpaceState;

		var from = GlobalPosition + Vector3.Up * 2.0f;
		var to = GlobalPosition + Vector3.Down * 10.0f;

		var query = PhysicsRayQueryParameters3D.Create(from, to);
		query.Exclude = new Godot.Collections.Array<Rid> { GetRid() };

		var hit = space.IntersectRay(query);
		if (hit.Count > 0 && hit.TryGetValue("position", out var posVar))
		{
			var ground = (Vector3)posVar;
			GlobalPosition = ground + Vector3.Up * (CapsuleHalfHeight + GroundSnapMargin);
			Velocity = Vector3.Zero;
		}
	}
}
