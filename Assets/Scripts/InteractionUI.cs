using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    public PlayerInteractor interactor;
    public TextMeshProUGUI promptText;

    //LatUpdate so the interactor has already refreshed current this frame
    private void LateUpdate()
    {
        IInteractable target = interactor.Current;
        bool show = target != null && target.canInteract;

        promptText.gameObject.SetActive(show);
        if (show) promptText.text = target.Prompt;
    }
}
