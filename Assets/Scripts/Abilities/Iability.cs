//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Everything an ability is allowed to hook into on the player
/// Inherit from AbilityBase instead of implementing this directly
/// so you can only override the hooks you care about
/// </summary>
public interface IAbility
{
    void OnUnlock(PlayerMovement p);
    void OnLock(PlayerMovement p);

    //Called while grounded. Take the current speed, return the speed you want.
    float ModifyGroundSpeed(PlayerMovement p, float speed);

    //called on a fresh jump press while ariborne. Return true if you used the press
    bool TryAirJump(PlayerMovement p);

    //called once on the frame the player touches the ground again.
    void OnLanded(PlayerMovement p);

    //Called every frame. Return true to take over movement this frame (dash)
    bool TryOverrideVelocity(PlayerMovement p, out Vector3 velocity);
}
