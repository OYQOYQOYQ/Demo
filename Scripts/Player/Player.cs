using Godot;

namespace Demo.Scripts.Player;

public partial class Player : CharacterBody3D
{
	// 玩家基础参数
	[Export] public float MoveSpeed { get; set; } = 5.0f;
	[Export] public float RunSpeed { get; set; } = 10.0f;
	[Export] public float JumpHeight { get; set; } = 4.0f;

	[Export] public Camera3D camera3D { get; set; }

	[Export] public float CapsuleHalfHeight { get; set; } = 0.9f;
	[Export] public float GroundSnapMargin { get; set; } = 0.02f;


	// 鼠标灵敏度参数
	[Export] public float MouseSensitivity = 0.003f;
	[Export] public float MinPitchDeg = -80f;
	[Export] public float MaxPitchDeg = 80f;
	// 手柄灵敏度参数
	[Export] public float JoypadSensitivity = 8.0f;
	[Export] public float Deadzone = 0.12f;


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
			ApplyLook(motion.Relative.X * MouseSensitivity, motion.Relative.Y * MouseSensitivity);
		}

		if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
	}

    public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;

		Vector2 look = Input.GetVector("look_left", "look_right", "look_up", "look_down");
		if (look.Length() > Deadzone)
		{
			look = (look.Length() -Deadzone) / (1f - Deadzone) * look.Normalized();
			ApplyLook(look.X * JoypadSensitivity * dt, look.Y * JoypadSensitivity * dt);
		}

		// 出生贴地
		if (!_groundSnapped)
		{
			SnapToGround();
			_groundSnapped = true;
		}

		if (!IsOnFloor())
		{
			Velocity += GetGravity() * dt;
		}
		else if (Velocity.Y < 0f)
		{
			Velocity = new Vector3(Velocity.X, 0f, Velocity.Z);
		}
		else
		{
			if (Input.IsActionJustPressed("jump"))
			{
				Velocity = new Vector3(Velocity.X, JumpHeight, Velocity.Z);
			}
		}

		// 移动
		Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
		Vector3 direction = Transform.Basis * new Vector3(input.X, 0, input.Y);
		direction.Y = 0;
		if (direction.Length() > 0f)
		{
			direction = direction.Normalized();
		}
		float speed = IsOnFloor() && Input.IsActionPressed("running") ? RunSpeed : MoveSpeed;
		GD.Print(speed);
		Velocity = new Vector3(direction.X * speed, Velocity.Y, direction.Z * speed);
		MoveAndSlide();
	}

	private void ApplyLook(float yawDalta, float pitchDelta)
	{
		RotateY(-yawDalta);
		_pitch -= pitchDelta;
		_pitch = Mathf.Clamp(_pitch, Mathf.DegToRad(MinPitchDeg), Mathf.DegToRad(MaxPitchDeg));
		camera3D.Rotation = new Vector3(_pitch, 0, 0);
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
