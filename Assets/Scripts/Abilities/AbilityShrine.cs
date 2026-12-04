//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Ability pickup (the Shrine prefabs). Needs a solid, non-trigger collider: the player looks at it and
/// presses E (PlayerInteractor) to unlock the chosen ability, which is also saved in AbilityProgress.
/// </summary>

public class AbilityShrine : MonoBehaviour, IInteractable
{
    public AbilityType ability;
    // Hide the shrine once used (or straight away when it isn't needed in this level)
    public bool disableAfterUse = true;
    // Jingle played on unlock (set by LevelPolish; empty = silent)
    public AudioClip unlockSound;

    bool used;

    public string Prompt => $"Press E to unlock {ability}";
    public bool canInteract => !used;

    void Start()
    {
        //Already collected earlier (this level or a previous one), or this level hands it out
        //by itself (LevelLoadout): don't offer it again
        if (AbilityProgress.Has(ability) || LevelLoadout.Grants(ability))
        {
            used = true;
            if (disableAfterUse) gameObject.SetActive(false);
        }
    }

    public void Interact(PlayerMovement player)
    {
        if (used) return;

        //Unlock returns false if the player already has the ability
        if (!player.Unlock(AbilityFactory.Create(ability))) return;

        AbilityProgress.Add(ability); //Remembered for later levels
        SoundFx.Play(unlockSound);

        used = true;
        if (disableAfterUse) gameObject.SetActive(false);
    }
}
