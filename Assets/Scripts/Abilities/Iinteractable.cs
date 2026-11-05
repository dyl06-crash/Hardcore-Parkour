//Written by Dylan Meyer 10/20/2026
using UnityEngine;
/// <summary>
/// Anything the player can look at and press the interact key on
/// </summary>

public interface IInteractable
{
    //Text that a UI prompt can show
    string Prompt { get; }

    //whether interacting does anything right now (false hides the prompt)
    bool canInteract { get; }

    void Interact(PlayerMovement player);
}
