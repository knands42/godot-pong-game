using Godot;
using System;

public partial class Rail : Area2D
{
	[Export] public Vector2 BallResetDirection = Vector2.Left;
	
	public void OnAreaEntered(Area2D area)
	{
		if (area is Ball ball)
		{
			var direction = (ball.Direction * new Vector2(BallResetDirection.X, BallResetDirection.Y)).Normalized();
			ball.Bounce(direction);
		}
	}
}
