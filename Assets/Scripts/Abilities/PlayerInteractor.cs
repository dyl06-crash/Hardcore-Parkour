//Written by Dylan Meyer 10/20/2026
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// Put on the player. Looks at whatever is in front of the camera and, when the interact key (E)
/// is pressed, calls Interact on it (e.g. an AbilityShrine).
/// </summary>
[RequireComponent (typeof(PlayerMovement))]
public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;
    // How far from the camera you can interact, in metres
    public float interactRange = 3f;
    public LayerMask interactMask = ~0; //Everything by default

    /// <summary>The interactable currently being looked at, or null. InteractionUI reads this for prompts.</summary>
    
    public IInteractable Current {  get; private set; }

    InputAction interactAction;
    PlayerMovement player;

    void Awake()
    {
        player = GetComponent<PlayerMovement>();
        if (playerCamera == null) playerCamera = Camera.main;

        interactAction = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
    }
    void OnEnable() => interactAction.Enable();
    void OnDisable() => interactAction.Disable();
    void OnDestroy() => interactAction.Dispose();

    void Update()
    {
        Current = FindInteractable();

        if (Current != null && Current.canInteract && interactAction.WasPressedThisFrame())
            Current.Interact(player);
    }

    IInteractable FindInteractable()
    {
        Transform cam = playerCamera.transform;

        //Trigger volumes are ignored so they don't block the ray; interactables need a solid collider
        if (!Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, interactRange, interactMask, QueryTriggerInteraction.Ignore)) return null;

        //Collider might be on a child of the object that has the script
        return hit.collider.GetComponentInParent<IInteractable>();
    }

}
