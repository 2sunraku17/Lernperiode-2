using Godot;

public partial class Spieler : CharacterBody2D
{
    // Bewegung
    public float Speed = 250;
    public float Sprungkraft = -550;
    public float Schwerkraft = 1000;

    // Leben
    public int Leben = 100;
    private Label lebenLabel;

    // Wird einmal am Anfang aufgerufen
    public override void _Ready()
    {
        lebenLabel = GetNode<Label>("../UI/LebenLabel");
        AnzeigeAktualisieren();
    }

    // Wird etwa 60 Mal pro Sekunde aufgerufen
    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Schwerkraft: fallen, wenn man nicht auf dem Boden steht
        if (!IsOnFloor())
        {
            velocity.Y += Schwerkraft * (float)delta;
        }

        // Springen mit der Leertaste
        if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
        {
            velocity.Y = Sprungkraft;
        }

        // Links und rechts laufen mit den Pfeiltasten
        float richtung = Input.GetAxis("ui_left", "ui_right");
        velocity.X = richtung * Speed;

        Velocity = velocity;
        MoveAndSlide();
    }

    // Wird vom Monster aufgerufen, wenn es den Spieler berührt
    public void SchadenNehmen(int schaden)
    {
        Leben -= schaden;
        if (Leben < 0)
        {
            Leben = 0;
        }

        AnzeigeAktualisieren();

        // Game Over: Level neu starten
        if (Leben == 0)
        {
            GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
        }
    }

    private void AnzeigeAktualisieren()
    {
        lebenLabel.Text = $"Leben: {Leben} / 100";
    }
}
