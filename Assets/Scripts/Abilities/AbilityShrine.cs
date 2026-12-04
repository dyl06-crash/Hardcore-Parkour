//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Put on a GameObject to have it become "interactible". 
/// Pressing "E" when looking at the object unlocks the ability that is assigned to it.
/// </summary>

public class AbilityShrine : MonoBehaviour, IInteractable
{
    // Class Tools.
    public AbilityType ability;
    public bool disableAfterUse = true;

    bool used;

    public string Prompt => $"Press E to unlock {ability}";
    public bool canInteract => !used;

    void Start()
    {
        //Already collected earlier (this level or a previous one): don't offer it again
        if (AbilityProgress.Has(ability))
        {
            used = true;
            if (disableAfterUse) gameObject.SetActive(false);
        }
    }

    // If player interacts with this item, run this.
    public void Interact(PlayerMovement player)
    {
        if (used) return;

        //Unlock returns false if the player already has the ability
        if (!player.Unlock(AbilityFactory.Create(ability))) return;

        AbilityProgress.Add(ability); //Remebered for later levels

        used = true;
        if (disableAfterUse) gameObject.SetActive(false);
    }
}
