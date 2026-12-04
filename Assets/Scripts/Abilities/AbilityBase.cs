//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Base class for every ability (Sprint, DoubleJump, Dash): do-nothing defaults for each IAbility hook,
/// so an ability only overrides what it needs. Abilities are plain C# objects that PlayerMovement runs.
/// (Used instead of default interface methods, which Unity doesn't reliably support.)
/// </summary>
public abstract class AbilityBase : IAbility
{
    public virtual void OnUnlock(PlayerMovement p) { }
    public virtual void OnLock(PlayerMovement p) { }

    public virtual float ModifyGroundSpeed(PlayerMovement p, float speed) => speed;

    public virtual bool TryAirJump(PlayerMovement p) => false;

    public virtual void OnLanded(PlayerMovement p) { }

    public virtual bool TryOverrideVelocity(PlayerMovement p, out Vector3 velocity)
    {
        velocity = default;
        return false;
    }
}
