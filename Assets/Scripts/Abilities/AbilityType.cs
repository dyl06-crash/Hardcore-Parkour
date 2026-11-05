// Written by Dylan Meyer 11/4/2026
/// <summary>
/// Keep the order of these stable: shines in your scenes store the number,
/// so reordering would change which ability each shrine gives
/// </summary>
public enum AbilityType { Sprint, DoubleJump, Dash}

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
