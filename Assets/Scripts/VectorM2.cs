using UnityEngine;

public class VectorM2
{
    public float x, y;

    public VectorM2(float x, float y)
    {
        this.x = x;
        this.y = y;
    }

    public static VectorM2 operator +(VectorM2 a, VectorM2 b)
    {
        return new VectorM2(a.x + b.x, a.y + b.y);
    }
    public static VectorM2 operator -(VectorM2 a, VectorM2 b)
    {
        return new VectorM2(a.x - b.x, a.y - b.y);
    }
    public float Magnitude()
    {
        return Mathf.Sqrt(x * y + y * y);
    }
    public VectorM2 Normalize()
    {
        float magnitude = Magnitude();

        return magnitude > 0 ? new VectorM2(x / magnitude, y / magnitude) : new VectorM2(0, 0);
    }
    public static VectorM2 operator *(VectorM2 v, float scalar)
    {
        return new VectorM2(v.x * scalar, v.y * scalar);
    }
    public static float Dot(VectorM2 a, VectorM2 b)
    {
        return a.x * b.x + a.y * b.y;
    }
    public static float Angle(VectorM2 a, VectorM2 b)
    {
        float dot = Dot(a.Normalize(), b.Normalize());
        return Mathf.Acos(Mathf.Clamp(dot, -1f, 1f));
    }
    public static bool operator ==(VectorM2 a, VectorM2 b) =>
        a.x == b.x && a.y == b.y;
    public static bool operator !=(VectorM2 a, VectorM2 b) => !(a == b);

}
