// Dylan Meyer
// 10/22/2026
using TMPro;
using UnityEngine;

//Shows the interact prompt (e.g. "Press E to unlock Dash") while the player looks at something usable.
//GameUI adds it to the HUD canvas at runtime in every level that has a PlayerInteractor.
public class InteractionUI : MonoBehaviour
{
    public PlayerInteractor interactor; //the player's interactor; GameUI fills this in when it creates the prompt
    public TextMeshProUGUI promptText;

    //LateUpdate so the interactor has already refreshed Current this frame
    private void LateUpdate()
    {
        IInteractable target = interactor.Current;
        bool show = target != null && target.canInteract;

        promptText.gameObject.SetActive(show);
        if (show) promptText.text = target.Prompt;
    }
}
