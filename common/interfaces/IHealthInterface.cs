/// <summary>
/// Defines an interface for objects that have health, can be healed, damaged, or killed,
/// and may have an invulnerability state.
/// </summary>
public interface IHealthInterface
{
    /// <summary>
    /// Gets the maximum health value.
    /// </summary>
    int MaxHealth { get; }

    /// <summary>
    /// Gets the current health value.
    /// </summary>
    int CurrentHealth { get; }

    /// <summary>
    /// Gets a value indicating whether the object is currently invulnerable to damage.
    /// </summary>
    bool Invulnerable { get; }

    /// <summary>
    /// Heals the object by the specified amount.
    /// </summary>
    /// <param name="amount">The amount of health to restore.</param>
    void Heal(int amount);

    /// <summary>
    /// Damages the object by the specified amount.
    /// </summary>
    /// <param name="amount">The amount of health to subtract.</param>
    void Damage(int amount);

    /// <summary>
    /// Instantly kills the object, setting its health to zero.
    /// </summary>
    void Kill();
}