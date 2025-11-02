namespace PiounitAdventure;

public class Vector3
{
    float _x;
    float _y;
    float _z;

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
    public float Z
    {
        get => _z;
        set => _z = value;
    }

    public Vector3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }
    
    public Vector3(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public float Magnitude => (float)Math.Sqrt(X * X + Y * Y + Z * Z);

    public float SqrtMagnitude => X * X + Y * Y + Z * Z;

    public void Normalize()
    {
        float magnitude = Magnitude;
        X /= magnitude; 
        Y /= magnitude; 
        Z /= magnitude; 
    }

    public static Vector3 operator +(Vector3 left, Vector3 right) => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
    public static Vector3 operator -(Vector3 left, Vector3 right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
    public static Vector3 operator *(Vector3 left, float right) => new(left.X * right, left.Y * right, left.Z * right);
    public static Vector3 operator /(Vector3 left, float right) => new(left.X / right, left.Y / right, left.Z / right);

    public override string ToString()
    {
        return "X: " + X + "Y: " + Y + "Z: " + Z;
    }
}