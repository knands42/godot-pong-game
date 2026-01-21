using System;
using Godot;
using MyGame.scripts;

public partial class Enemy : Area2D, IHasScore, IPlayer
{
    [Export] private Area2D ball;
    [Export] private float difficulty = 0.4f;
	private static readonly Vector2 StartingPoint = new() { X = 1200, Y = 360 };

    public int Score { get; set; }

    [Export] public Label ScoreDisplay { get; set; }

    public AudioStreamPlayer ScoreSound { get; set; }

    public override void _Ready()
    {
        ScoreSound = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
    }

    public override void _PhysicsProcess(double delta)
    {
        float speedFactor = (float)(difficulty / 10.0);
        Position = Position with
        {
            Y = Math.Clamp(Position.Lerp(ball.Position, speedFactor).Y, 16, GetViewportRect().Size.Y - 16)
        };
    }

    public void OnAreaEntered(Area2D area)
    {
        if (area is Ball ball)
        {
            var direction = new Vector2(Vector2.Left.X, (float)Random.Shared.NextDouble() * 2 - 1).Normalized();
            ball.Bounce(direction);
        }
    }
    
    public void ResetPosition()
    {
        Position = StartingPoint;
    }
}