namespace PiounitAdventure;

public abstract class DrawableObject
{
    
    protected GameConsole _console = GameManager.Instance.GameConsole;
    
    private static int nextId = 0;
    public int id { get; }
    
    private Vector2 _position = new Vector2(0, 0);
    private Vector2 _lastPosition = new Vector2(0, 0);
    protected bool _hasMoved = false;
    
    public Vector2 Position
    {
        get => _position;
        set
        {
            if (_lastPosition != _position) 
                LastPosition = _position;
            _position = value;
        }
    }
    
    public Vector2 LastPosition
    {
        get => _lastPosition;
        protected set
        {
            _hasMoved = true;
            _lastPosition = value;
        }
    }
    
    public Color? BackgroundColor = null;
    public Color? ForegroundColor = new(255, 255, 255);

    public DrawableObject(Vector2 position)
    {
        id = nextId++;
        Position = position;
    }
    
    public void Up()    => Move(0, -1);
    public void Down()  => Move(0, 1);
    public void Left()  => Move(-1, 0);
    public void Right() => Move(1, 0);

    public void Move(int x, int y)
    {
        Vector2 direction = new Vector2(x, y);
        Vector2 nextPosition = Position + direction;
        Pixel? nextPixel = _console.GetPixelData((int)nextPosition.X, (int)nextPosition.Y);
        if (nextPixel is { IsWalkable: true })
        {
            Position = nextPosition;
        }
        else
            Debug.Log("Not Walkable");
    }

    public virtual void DrawUI() {}

    public virtual void Draw() {}

    public virtual void Destroy(bool clear)
    {
        _hasMoved = false;
    }
}