using System;
using System.Collections.Generic;

public static class AssertEx
{
    public static void True(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void False(bool condition, string message)
    {
        if (condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void Equal<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void Near(float expected, float actual, float tolerance, string message)
    {
        if (float.IsNaN(tolerance) || tolerance < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(tolerance),
                "Tolerance must be a non-negative number.");
        }

        if (float.IsNaN(expected) || float.IsNaN(actual))
        {
            throw new InvalidOperationException(message);
        }

        if (Math.Abs(expected - actual) > tolerance)
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void Throws<TException>(Action action, string message)
        where TException : Exception
    {
        if (action == null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(message, exception);
        }

        throw new InvalidOperationException(message);
    }
}
