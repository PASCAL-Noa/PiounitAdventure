namespace PiounitAdventure;

public class Vector2
{
    float _x;
    float _y;

    public float X
    {
        get => _x;
        set => _x = value;
    }
    public float Y
    {
        get => _y;
        set => _y = value;
    }
    
    public Vector2()
    {
        X = 0;
        Y = 0;
    }

    public Vector2(float x, float y)
    {
        X = x;
        Y = y;
    }
    
    public Vector2(int x, int y)
    {
        X = x;
        Y = y;
    }

    public float Magnitude => (float)Math.Sqrt(X * X + Y * Y);

    public float SqrtMagnitude => X * X + Y * Y;

    public void Normalize()
    {
        float magnitude = Magnitude;
        X /= magnitude; 
        Y /= magnitude; 
    }

    public static Vector2 operator +(Vector2 left, Vector2 right) => new(left.X + right.X, left.Y + right.Y);
    public static Vector2 operator -(Vector2 left, Vector2 right) => new(left.X - right.X, left.Y - right.Y);
    public static Vector2 operator *(Vector2 left, float right) => new(left.X * right, left.Y * right);
    public static Vector2 operator /(Vector2 left, float right) => new(left.X / right, left.Y / right);
    
    public static bool operator !=(Vector2 left, Vector2 right) => Math.Abs(left.X - right.X) > 0.01f || Math.Abs(left.Y - right.Y) > 0.01;
    public static bool operator ==(Vector2 left, Vector2 right) => !(left != right);

    public override string ToString()
    {
        return "X: " + X + "Y: " + Y;
    }
}