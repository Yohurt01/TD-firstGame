using Godot;
using System;

public partial class Player : CharacterBody2D
{
	private AnimatedSprite2D _animPlayer;
	private string _lastDirection = "down";
	public override void _Ready()
	{
		_animPlayer = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}
	
	[Export]
	public float Speed = 150.0f;
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_up", "move_down");

		if (inputDir != Vector2.Zero)
		{
			velocity.X = inputDir.X * Speed;
			velocity.Y = inputDir.Y * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(inputDir.X, 0.0f, Speed);
			velocity.Y = Mathf.MoveToward(0.0f, inputDir.Y, Speed);
		}
		Velocity = velocity;
		MoveAndSlide();
		UpdateAnimation(inputDir);
	}

	private void UpdateAnimation(Vector2 direction)
	{
		if (direction == Vector2.Zero)
		{
			_animPlayer.Play($"idle_{_lastDirection}");
			return;
		}

		if (Math.Abs(direction.X) > Math.Abs(direction.Y))
		{
			_lastDirection = "side";
			_animPlayer.FlipH = direction.X < 0;
		}
		else
		{
			_lastDirection = direction.Y < 0 ? "up" : "down";
			_animPlayer.FlipH = false;
		}
		
		_animPlayer.Play($"run_{_lastDirection}");
	}
}
