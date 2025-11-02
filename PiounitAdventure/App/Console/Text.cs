namespace PiounitAdventure;

public class Text : DrawableObject
{
    
    private string _text;
    public string Content
    {
        get => _text;
        set
        {
            if (_text == value) return;
            _hasMoved = true;
            _text = value;
            _clear = "";
            for (int i = 0; i < _text.Length; i++)
                _clear += " ";
        }
    }
    private string _clear;

    public Text(string text, Vector2 position) : base(position)
    {
        if(text.Length == 0) throw new Exception("Sprite array must contain at least 1 element");
        Content = text;
    }

    public override void DrawUI()
    {
        if (_hasMoved)
        {
            Destroy(true);
        }
        
        _console.Draw((int)Position.X, (int)Position.Y, _text, true, ForegroundColor, BackgroundColor);
        
    }
    
    public override void Destroy(bool clear)
    {
        base.Destroy(clear);
        _console.Draw((int)LastPosition.X, (int)LastPosition.Y, _clear, true, null, null);
        
        if (clear)
        {
            _console.Draw((int)Position.X, (int)Position.Y, _clear, true, null, null);
        }
    }

}