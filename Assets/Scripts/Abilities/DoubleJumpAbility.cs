//Written by Dylan Meyer 10/20/2026
using UnityEngine;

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
