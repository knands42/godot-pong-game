using Godot;
using MyGame.scripts;

public partial class Wall : Area2D
{
    [Export] public Vector2 BallResetDirection = Vector2.Left;

    [Export] public Node2D Scorer { get; set; }

    private IPlayer _player;
    private IPlayer _enemy;

    public override void _Ready()
    {
        _player = GetNode<Player>("/root/Pong/Player");
        _enemy = GetNode<Enemy>("/root/Pong/Enemy");
    }


    public void OnAreaEntered(Area2D area)
    {
        if (area is Ball ball)
        {
            ball.Reset(BallResetDirection);
            if (Scorer is IHasScore scoring)
            {
                scoring.IncrementScore();
            }

            ResetGamePositions();
        }
    }

    private void ResetGamePositions()
    {
        _player.ResetPosition();
        _enemy.ResetPosition();
    }
}