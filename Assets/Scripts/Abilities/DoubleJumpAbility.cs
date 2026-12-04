//Written by Dylan Meyer 10/20/2026
using UnityEngine;

/// <summary>
/// One extra jump in mid-air (needs a fresh Space press), recharged on landing. It sets upward speed to the
/// normal jump speed, so it also cancels a fall. Only landing on the Ground layer recharges it (OnLanded).
/// </summary>
public class DoubleJumpAbility : AbilityBase
{
    bool used;

    public override void OnUnlock(PlayerMovement p)
    {
        used = false;
    }

    public override bool TryAirJump(PlayerMovement p)
    {
        if (used) return false;

        used = true;
        p.VerticalVelocity = p.jumpForce;
        return true;
    }

    public override void OnLanded(PlayerMovement p)
    {
        used = false;
    }
}
