using System;

public readonly struct Float2
{
    public Float2(float x, float y)
    {
        ValidateFinite(x, nameof(x));
        ValidateFinite(y, nameof(y));

        X = x;
        Y = y;
    }

    public float X { get; }

    public float Y { get; }

    public float SquaredMagnitude
    {
        get { return X * X + Y * Y; }
    }

    public Float2 Normalized
    {
        get
        {
            float squaredMagnitude = SquaredMagnitude;
            if (squaredMagnitude == 0f)
            {
                return new Float2(0f, 0f);
            }

            float inverseMagnitude = 1f / (float)Math.Sqrt(squaredMagnitude);
            return new Float2(X * inverseMagnitude, Y * inverseMagnitude);
        }
    }

    public static Float2 operator -(Float2 left, Float2 right)
    {
        return new Float2(left.X - right.X, left.Y - right.Y);
    }

    public static float Dot(Float2 left, Float2 right)
    {
        return left.X * right.X + left.Y * right.Y;
    }

    private static void ValidateFinite(float value, string parameterName)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
