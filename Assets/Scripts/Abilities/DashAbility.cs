//Written by Dylan Meyer 10/20/2026
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Press Q for a short, flat burst of speed in the direction you're moving (or facing, if standing still).
/// Works on the ground and in the air; PlayerMovement skips gravity while the dash is overriding velocity.
/// </summary>
public class DashAbility : AbilityBase
{
    // Speed in m/s, times in seconds: 25 m/s for 0.15 s is about 3.75 m per dash. The cooldown counts from
    // the start of the dash. When it ends you keep ExitSpeedFraction of walk speed (moveSpeed), not 25 m/s.
    const float DashSpeed = 25f;
    const float DashDuration = 0.15f;
    const float DashCooldown = 1f;
    const float ExitSpeedFraction = 0.8f;

    InputAction dashAction;
    float dashTimer;
    float cooldownTimer;
    bool dashing;
    Vector3 dashDirection;

    // The ability owns its own Q input action; OnLock (also called from PlayerMovement.OnDestroy) disposes it
    public override void OnUnlock(PlayerMovement p)
    {
        dashAction = new InputAction("Dash", InputActionType.Button, "<Keyboard>/q");
        dashAction.Enable();
    }

    public override void OnLock(PlayerMovement p)
    {
        dashAction.Disable();
        dashAction.Dispose();
    }

    // PlayerMovement calls this every frame, so the timers are ticked here too
    public override bool TryOverrideVelocity(PlayerMovement p, out Vector3 velocity)
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        //Start a dash: the way the player is steering, or straight ahead if no move key is held
        if (dashTimer <= 0f && cooldownTimer <= 0f && dashAction.WasPressedThisFrame())
        {
            dashDirection = p.MoveDirection.sqrMagnitude > 0.01f
                ? p.MoveDirection.normalized
                : p.transform.forward;

            dashTimer = DashDuration;
            cooldownTimer = DashCooldown;
            dashing = true;
        }

        if (dashing)
        {
            dashTimer -= Time.deltaTime;

            if (dashTimer > 0f)
            {
                velocity = dashDirection * DashSpeed;
                return true;
            }

            //Dash over: hand back to normal movement without stopping dead
            dashing = false;
            p.HorizontalVelocity = dashDirection * p.moveSpeed * ExitSpeedFraction;
        }

        velocity = default;
        return false;
    }
}
