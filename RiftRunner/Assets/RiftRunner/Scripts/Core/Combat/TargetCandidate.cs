using System;

namespace RiftRunner.Combat
{
public sealed class TargetCandidate
{
    public TargetCandidate(string id, Float2 position, bool isTargetable, bool isAlive)
    {
        if (string.IsNullOrEmpty(id))
        {
            throw new ArgumentException("Target id is required.", nameof(id));
        }

        Id = id;
        Position = position;
        IsTargetable = isTargetable;
        IsAlive = isAlive;
    }

    public string Id { get; }

    public Float2 Position { get; }

    public bool IsTargetable { get; }

    public bool IsAlive { get; }
}
}
