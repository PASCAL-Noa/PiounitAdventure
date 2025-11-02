namespace PiounitAdventure;

public struct Color(int r, int g, int b) : IEquatable<Color>
{
    public int R = r;
    public int G = g;
    public int B = b;

    public static bool operator !=(Color left, Color right) => left.R !=  right.R || left.G != right.G || left.B != right.B;
    public static bool operator ==(Color left, Color right) => !(left != right);

    public bool Equals(Color other)
    {
        return R == other.R && G == other.G && B == other.B;
    }

    public override bool Equals(object? obj)
    {
        return obj is Color other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(R, G, B);
    }
}

public class Pixel(int x, int y)
{
    
    private Color _foregroundColor;
    private Color _backgroundColor;
    
    private char _Data = ' ';
    private bool _isDirty = true;
    public bool IsWalkable = true;
    
    public int X => x;
    public int Y => x;
    
    public Color ForegroundColor
    {
        get => _foregroundColor;
        set
        {
            if (value == _foregroundColor) return;
            _isDirty = true;
            _foregroundColor = value;
        }
    }

    public Color BackgroundColor
    {
        get => _backgroundColor;
        set
        {
            if (value == _backgroundColor) return;
            _isDirty = true;
            _backgroundColor = value;
        }
    }


    public char Data
    {
        get => _Data;
        set
        {
            if (value == _Data) return;
            _isDirty = true;
            _Data = value;
        }
    }

    public bool IsDirty
    {
        get => _isDirty;
        set => _isDirty = value;
    }

    public void Draw()
    {
        Console.SetCursorPosition(y,x);
        Console.Write("\x1b[38;2;" + ForegroundColor.R + ";" + ForegroundColor.G + ";" + ForegroundColor.B + "m" + 
                      "\x1b[48;2;" + BackgroundColor.R + ";" + BackgroundColor.G + ";" + BackgroundColor.B + "m" 
                      + Data);
        _isDirty = false;
    }

    public override string ToString()
    {
        return Data.ToString();
    }
    
}