//Written by Dylan Meyer 10/20/2026
using UnityEngine;

public class SprintAbility : AbilityBase
{
    public override float ModifyGroundSpeed(PlayerMovement p, float speed) => p.SprintHeld ? p.sprintSpeed : speed;
}
