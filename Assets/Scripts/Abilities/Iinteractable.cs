//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Anything the player can look at and press the interact key (E) on, e.g. AbilityShrine.
/// PlayerInteractor finds it with a raycast, so it needs a non-trigger collider on it or a child.
/// </summary>

public interface IInteractable
{
    //Text that a UI prompt can show (InteractionUI)
    string Prompt { get; }

    //whether interacting does anything right now (false hides the prompt and E is ignored)
    bool canInteract { get; }

    void Interact(PlayerMovement player);
}
