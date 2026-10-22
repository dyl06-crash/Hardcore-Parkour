//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Put on a GameObject with a trigger collider. Walking into it unlocks the chosen ability
/// </summary>

public class AbilityShrine : MonoBehaviour, IInteractable
{
    public enum AbilityType { Sprint, DoubleJump, Dash}

    public AbilityType ability;
    public bool disableAfterUse = true;

    bool used;

    public string Prompt => $"Press E to unlock {ability}";
    public bool canInteract => !used;

    public void Interact(PlayerMovement player)
    {
        if (used) return;

        //Unlock returns false if the player already has the ability
        if (!player.Unlock(Create(ability))) return;

        used = true;
        if (disableAfterUse) gameObject.SetActive(false);
    }

    static IAbility Create(AbilityType type)
    {
        switch (type)
        {
            case AbilityType.Sprint: return new SprintAbility();
            case AbilityType.DoubleJump: return new DoubleJumpAbility();
            case AbilityType.Dash: return new DashAbility();
            default: return null;
        }
    }
}
