// Written by Dylan Meyer 11/4/2026
/// <summary>
/// Every ability the player can unlock. Keep the order of these stable (add new ones at the end):
/// shrines and LevelLoadouts in your scenes store the number, so reordering would change which ability they give
/// </summary>
public enum AbilityType { Sprint, DoubleJump, Dash}

/// <summary>
/// Makes a fresh ability object for an AbilityType (used by PlayerMovement and AbilityShrine).
/// A new ability needs a case here; null is ignored by PlayerMovement.Unlock.
/// </summary>
public static class AbilityFactory
{
    public static IAbility Create(AbilityType type)
    {
        switch (type)
        {
            case AbilityType.Sprint: return new SprintAbility();
            case AbilityType.DoubleJump: return new DoubleJumpAbility();
            case AbilityType.Dash: return new DashAbility();
            default: return null;
        }
    }
}
