//Written by Dylan Meyer 10/20/2026
using UnityEngine;
using UnityEngine.InputSystem;

public class DashAbility : AbilityBase
{
    const float DashSpeed = 25f;
    const float DashDuration = 0.15f;
    const float DashCooldown = 1f;
    const float ExitSpeedFraction = 0.8f;

    InputAction dashAction;
    float dashTimer;
    float cooldownTimer;
    bool dashing;
    Vector3 dashDirection;

    public override void OnUnlock(PlayerMovement p)
    {
        dashAction = new InputAction("Dash", InputActionType.Button, "<Keyboard>/leftCtrl");
        dashAction.Enable();
    }

    public override void OnLock(PlayerMovement p)
    {
        dashAction.Disable();
        dashAction.Dispose();
    }

    public override bool TryOverrideVelocity(PlayerMovement p, out Vector3 velocity)
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        //Start a dash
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

            dashing = false;
            p.HorizontalVelocity = dashDirection * p.moveSpeed * ExitSpeedFraction;
        }

        velocity = default;
        return false;
    }
}
