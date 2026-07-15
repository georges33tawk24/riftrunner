using System;

namespace RiftRunner.Combat
{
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
        get
        {
            double result = ((double)X * X) + ((double)Y * Y);
            return ToFiniteFloat(result);
        }
    }

    public Float2 Normalized
    {
        get
        {
            float scale = Math.Max(Math.Abs(X), Math.Abs(Y));
            if (scale == 0f)
            {
                return new Float2(0f, 0f);
            }

            double scaledX = X / (double)scale;
            double scaledY = Y / (double)scale;
            double scaledMagnitude = Math.Sqrt((scaledX * scaledX) + (scaledY * scaledY));
            return new Float2(
                ToFiniteFloat(scaledX / scaledMagnitude),
                ToFiniteFloat(scaledY / scaledMagnitude));
        }
    }

    public static Float2 operator -(Float2 left, Float2 right)
    {
        return new Float2(
            ToFiniteFloat((double)left.X - right.X),
            ToFiniteFloat((double)left.Y - right.Y));
    }

    public static float Dot(Float2 left, Float2 right)
    {
        double result = ((double)left.X * right.X) + ((double)left.Y * right.Y);
        return ToFiniteFloat(result);
    }

    private static void ValidateFinite(float value, string parameterName)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }

    private static float ToFiniteFloat(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value > float.MaxValue || value < -float.MaxValue)
        {
            throw new OverflowException("Float2 result cannot be represented as a finite float.");
        }

        return (float)value;
    }
}
}
