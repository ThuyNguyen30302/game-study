using Godot;

public partial class Player : CharacterBody2D
{
	[Export]
	public float Speed = 200.0f;

	private AnimatedSprite2D _animatedSprite;

	private Vector2 _lastDirection = Vector2.Down;

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 direction = Input.GetVector(
			"move_left",
			"move_right",
			"move_up",
            "move_down"
		);

		Velocity = direction * Speed;

		UpdateAnimation(direction);

		MoveAndSlide();
	}

	private void UpdateAnimation(Vector2 direction)
	{
		if (direction != Vector2.Zero)
		{
			_lastDirection = direction;
		}

		if (direction == Vector2.Zero)
		{
			PlayIdleAnimation();
		}
		else
		{
			PlayWalkAnimation(direction);
		}
	}

	private void PlayIdleAnimation()
	{
		if (Mathf.Abs(_lastDirection.X) > Mathf.Abs(_lastDirection.Y))
		{
			_animatedSprite.Play("idle_side");

			_animatedSprite.FlipH = _lastDirection.X < 0;
		}
		else if (_lastDirection.Y < 0)
		{
			_animatedSprite.Play("idle_up");
			_animatedSprite.FlipH = false;
		}
		else
		{
			_animatedSprite.Play("idle_down");
			_animatedSprite.FlipH = false;
		}
	}

	private void PlayWalkAnimation(Vector2 direction)
	{
		if (Mathf.Abs(direction.X) > Mathf.Abs(direction.Y))
		{
			_animatedSprite.Play("walk_side");

			_animatedSprite.FlipH = direction.X < 0;
		}
		else if (direction.Y < 0)
		{
			_animatedSprite.Play("walk_up");
			_animatedSprite.FlipH = false;
		}
		else
		{
			_animatedSprite.Play("walk_down");
			_animatedSprite.FlipH = false;
		}
	}
}
