using System;

namespace RiftRunner.Enemies
{
public enum EnemyArchetype
{
    FlyingShooter,
    GroundChaser,
    LeapingAmbusher,
    ArmoredBruiser,
    EliteSkirmisher
}

public enum EnemyAttackStyle
{
    Contact,
    Projectile
}

public sealed class EnemyProfile
{
    public EnemyProfile(
        EnemyArchetype archetype,
        EnemyAttackStyle attackStyle,
        string displayName,
        string artFolder,
        string idleFolder,
        string moveFolder,
        string attackFolder,
        float maximumHealth,
        float damage,
        float movementSpeed,
        float detectionRange,
        float attackRange,
        float attackDuration,
        float recoveryDuration,
        float telegraphDuration,
        float leapImpulse,
        float leapCooldown,
        float width,
        float height)
    {
        if (!Enum.IsDefined(typeof(EnemyArchetype), archetype))
        {
            throw new ArgumentOutOfRangeException(nameof(archetype));
        }

        if (!Enum.IsDefined(typeof(EnemyAttackStyle), attackStyle))
        {
            throw new ArgumentOutOfRangeException(nameof(attackStyle));
        }

        ValidateText(displayName, nameof(displayName));
        ValidateText(artFolder, nameof(artFolder));
        ValidateText(idleFolder, nameof(idleFolder));
        ValidateText(moveFolder, nameof(moveFolder));
        ValidateText(attackFolder, nameof(attackFolder));
        ValidatePositive(maximumHealth, nameof(maximumHealth));
        ValidatePositive(damage, nameof(damage));
        ValidatePositive(movementSpeed, nameof(movementSpeed));
        ValidatePositive(detectionRange, nameof(detectionRange));
        ValidatePositive(attackRange, nameof(attackRange));
        ValidatePositive(attackDuration, nameof(attackDuration));
        ValidatePositive(recoveryDuration, nameof(recoveryDuration));
        ValidatePositive(telegraphDuration, nameof(telegraphDuration));
        ValidateNonNegative(leapImpulse, nameof(leapImpulse));
        ValidateNonNegative(leapCooldown, nameof(leapCooldown));
        if (leapImpulse > 0f)
        {
            ValidatePositive(leapCooldown, nameof(leapCooldown));
        }
        ValidatePositive(width, nameof(width));
        ValidatePositive(height, nameof(height));
        if (attackRange > detectionRange)
        {
            throw new ArgumentOutOfRangeException(nameof(attackRange));
        }

        Archetype = archetype;
        AttackStyle = attackStyle;
        DisplayName = displayName;
        ArtFolder = artFolder;
        IdleFolder = idleFolder;
        MoveFolder = moveFolder;
        AttackFolder = attackFolder;
        MaximumHealth = maximumHealth;
        Damage = damage;
        MovementSpeed = movementSpeed;
        DetectionRange = detectionRange;
        AttackRange = attackRange;
        AttackDuration = attackDuration;
        RecoveryDuration = recoveryDuration;
        TelegraphDuration = telegraphDuration;
        LeapImpulse = leapImpulse;
        LeapCooldown = leapCooldown;
        Width = width;
        Height = height;
    }

    public EnemyArchetype Archetype { get; }
    public EnemyAttackStyle AttackStyle { get; }
    public string DisplayName { get; }
    public string ArtFolder { get; }
    public string IdleFolder { get; }
    public string MoveFolder { get; }
    public string AttackFolder { get; }
    public float MaximumHealth { get; }
    public float Damage { get; }
    public float MovementSpeed { get; }
    public float DetectionRange { get; }
    public float AttackRange { get; }
    public float AttackDuration { get; }
    public float RecoveryDuration { get; }
    public float TelegraphDuration { get; }
    public float LeapImpulse { get; }
    public float LeapCooldown { get; }
    public float Width { get; }
    public float Height { get; }

    private static void ValidateText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A non-empty value is required.", parameterName);
        }
    }

    private static void ValidatePositive(float value, string parameterName)
    {
        if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }

    private static void ValidateNonNegative(float value, string parameterName)
    {
        if (value < 0f || float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
}
