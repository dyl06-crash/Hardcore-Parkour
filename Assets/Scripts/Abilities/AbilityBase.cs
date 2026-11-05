//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Does nothing defaults for every hook, so each ability only overrides what it needs
/// (Used instead of default interface methods, which Unity does reliably support.)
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
