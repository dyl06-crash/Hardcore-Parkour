//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Everything an ability is allowed to hook into on the player (PlayerMovement calls these for each unlocked ability)
/// Inherit from AbilityBase instead of implementing this directly
/// so you can only override the hooks you care about
/// </summary>
public interface IAbility
{
    //Called when the ability is added to / removed from the player (OnLock also runs when the player is destroyed).
    //Create and dispose your own input actions here.
    void OnUnlock(PlayerMovement p);
    void OnLock(PlayerMovement p);

    //Called while grounded. Take the current speed, return the speed you want (m/s).
    float ModifyGroundSpeed(PlayerMovement p, float speed);

    //called on a fresh jump press while airborne. Return true if you used the press
    bool TryAirJump(PlayerMovement p);

    //called once on the frame the player touches the ground again.
    void OnLanded(PlayerMovement p);

    //Called every frame. Return true to take over movement this frame (dash): the player moves at 'velocity' (m/s)
    //and vertical speed is reset to 0 with no gravity while you do
    bool TryOverrideVelocity(PlayerMovement p, out Vector3 velocity);
}
