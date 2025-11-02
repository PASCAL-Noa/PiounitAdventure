namespace PiounitAdventure;

public class SpawnPoint : Entity
{
    public SpawnPoint(Vector2 position, Color color) : base(["S"], position)
    {
        BackgroundColor = color;
    }
}