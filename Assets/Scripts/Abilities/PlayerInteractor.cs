//Written by Dylan Meyer 10/20/2026
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// Put on the player. Looks at whatever is in front of the camera and when the interact key is pressed, calls Interact on it.
/// </summary>
[RequireComponent (typeof(PlayerMovement))]
public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;
    public float interactRange = 3f;
    public LayerMask interactMask = ~0; //Everything by default

    /// The interacable currently being looked at, or null. UI can read this for prompts
    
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

        if (!Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, interactRange, interactMask, QueryTriggerInteraction.Ignore)) return null;

        //Collideer might be on a child of the object that has the script
        return hit.collider.GetComponentInParent<IInteractable>();
    }

}
