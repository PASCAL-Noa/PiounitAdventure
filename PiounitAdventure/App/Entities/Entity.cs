namespace PiounitAdventure;

public class Entity : Sprite
{

    private bool _interacting = false;
    protected Entity? InteractingEntity;
    public bool IsInteracting => _interacting;

    public Entity() : base("", new(0, 0)) { }

    public Entity(string[] sprite, Vector2 position) : base(sprite, position) { }

    public Entity(Vector2 position) : base("P", position)
    {
        GameManager.Instance.RegisterEntity(this);
        ForegroundColor = new(0, 0, 0);
    }

    public virtual void Action() { }

    public override void DrawUI() { }

    public override void Draw()
    {
        base.Draw();
        if (_hasMoved)
        {
            Destroy(true);
        }

        for (int i = 0; i < _sprite.Length; i++)
        {
            _console.Draw((int)Position.X, (int)Position.Y + i, _sprite[i], true, ForegroundColor, BackgroundColor);
        }
    }

    public virtual void OnInteractionEnter(Entity other)
    {
        _interacting = true;
        InteractingEntity = other;
    }
    
    public virtual void OnInteractionExit()
    {
        _interacting = false;
        InteractingEntity = null;
    }
    
}
