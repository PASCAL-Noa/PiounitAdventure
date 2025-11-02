namespace PiounitAdventure;

public class Sprite : DrawableObject
{

    protected string[] _sprite;
    public string[] Content
    {
        get => _sprite;
        set
        {
            if (_sprite == value) return;
            _hasMoved = true;
            _sprite = value;
            _clear = new string[_sprite.Length];
            for (int i = 0; i < _sprite.Length; i++)
                for (int j = 0; j < _sprite[i].Length; j++)
                    _clear[i] += " ";
        }
    }
    private string[] _clear;
    
    public Sprite() : base(new Vector2())
    {
        _sprite = [""];
        Initialize();
    }
    
    public Sprite(string sprite, Vector2 position) : base(position)
    {
        _sprite = [sprite];
        Initialize();
    }

    public Sprite(string[] sprite, Vector2 position) : base(position)
    {
        _sprite = sprite;
        Initialize();
    }

    private void Initialize()
    {
        if(_sprite.Length < 1) throw new Exception("Sprite array must contain at least 1 element");
        _clear = new string[_sprite.Length];
        for (int i = 0; i < _sprite.Length; i++)
            for (int j = 0; j < _sprite[i].Length; j++)
                _clear[i] += " ";
    }

    public override void DrawUI()
    {
        if (_hasMoved)
        {
            Destroy(true);
        }

        for (int i = 0; i < _sprite.Length; i++)
        {
            _console.Draw((int)Position.X, (int)Position.Y + i, _sprite[i], true, ForegroundColor, BackgroundColor);
        }
    }
    
    public override void Destroy(bool clear)
    {
        base.Destroy(clear);
        for (int i = 0; i < _sprite.Length; i++)
        {
            _console.Draw((int)LastPosition.X, (int)LastPosition.Y + i, _clear[i], true, null, null);
        }

        if (clear)
        {
            for (int i = 0; i < _sprite.Length; i++)
            {
                _console.Draw((int)Position.X, (int)Position.Y + i, _clear[i], true, null, null);
            }
        }
    }

}