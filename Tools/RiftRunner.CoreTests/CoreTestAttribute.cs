using System;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class CoreTestAttribute : Attribute
{
    public CoreTestAttribute(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("A display name is required.", nameof(displayName));
        }

        DisplayName = displayName;
    }

    public string DisplayName { get; }
}
