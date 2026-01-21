using System;
using Godot;
using MyGame.scripts;

public partial class Player : Area2D, IHasScore, IPlayer
{
    [Export] private int moveSpeed = 200;
    [Export] private Area2D ball;
	private static readonly Vector2 StartingPoint = new() { X = 80, Y = 360 };

    public int Score { get; set; }

    [Export] public Label ScoreDisplay { get; set; }

    public AudioStreamPlayer ScoreSound { get; set; }

    public override void _Ready()
    {
        ScoreSound = GetNode<AudioStreamPlayer>("AudioStreamPlayer");
    }

    public override void _PhysicsProcess(double delta)
    {
        var input = Input.GetActionStrength("ui_down") - Input.GetActionStrength("ui_up");
        var position = Position;
        position += new Vector2(0, (float)(input * moveSpeed * delta));
        position.Y = Mathf.Clamp(position.Y, 16, GetViewportRect().Size.Y - 16);
        Position = position;
    }

    public void OnAreaEntered(Area2D area)
    {
        if (area is Ball ball)
        {
            var direction = new Vector2(Vector2.Right.X, (float)Random.Shared.NextDouble() * 2 - 1).Normalized();
            ball.Bounce(direction);
        }
    }
    
    public void ResetPosition()
    {
        Position = StartingPoint;
    }
}