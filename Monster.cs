using Godot;

public partial class Monster : CharacterBody2D
{
    public float Speed = 100;
    public float Schwerkraft = 1000;
    public float Laufweite = 150;
    public int Schaden = 10;

    private float startX;
    private int richtung = 1;
    private double angriffPause = 0;
    private Area2D trefferzone;

    public override void _Ready()
    {
        startX = Position.X;
        trefferzone = GetNode<Area2D>("Trefferzone");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Schwerkraft
        if (!IsOnFloor())
        {
            velocity.Y += Schwerkraft * (float)delta;
        }

        // Hin und her laufen: am Rand umdrehen
        if (Position.X > startX + Laufweite)
        {
            richtung = -1;
        }
        else if (Position.X < startX - Laufweite)
        {
            richtung = 1;
        }

        velocity.X = richtung * Speed;
        Velocity = velocity;
        MoveAndSlide();

        // Spieler berührt? Dann Schaden, höchstens 1x pro Sekunde
        angriffPause -= delta;
        foreach (Node2D body in trefferzone.GetOverlappingBodies())
        {
            if (body is Spieler spieler && angriffPause <= 0)
            {
                spieler.SchadenNehmen(Schaden);
                angriffPause = 1.0;
            }
        }
    }
}
