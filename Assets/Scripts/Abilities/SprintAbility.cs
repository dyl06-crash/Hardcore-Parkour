// Dylan Meyer, Fletcher Johnson
// 10/20/2026
using UnityEngine;

/// <summary>
/// Hold Left Shift while moving on the ground to run at PlayerMovement.sprintSpeed instead of moveSpeed.
/// Ground speed is kept through a jump, so a sprint-jump carries the extra speed.
/// </summary>
public class SprintAbility : AbilityBase
{
    public override float ModifyGroundSpeed(PlayerMovement p, float speed) => p.SprintHeld ? p.sprintSpeed : speed;
}
