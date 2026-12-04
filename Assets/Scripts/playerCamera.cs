//Written by Dylan Meyer 10/6/2026
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First-person mouse look, on the player's camera (a child of the player). Mouse X turns the player body,
/// mouse Y tilts the camera. Also locks the cursor and applies the Field of View setting.
/// </summary>
public class PlayerCamera : MonoBehaviour
{
    [Header("References")]
    //The body that turns left/right; left empty it uses this object's parent
    public Transform playerBody;

    [Header("Look")]
    //Degrees turned per pixel of mouse movement (times the Settings sensitivity)
    public float mouseSensitivity = 0.1f;
    //Up/down limit in degrees; kept under 90 so the view can't flip over
    public float maxLookAngle = 89f;

    InputAction lookAction;
    Camera cam;
    float yaw;
    float pitch;

    private void Awake()
    {
        if (playerBody == null)
        {
            playerBody = transform.parent;
        }

        lookAction = new InputAction("Look", InputActionType.Value);
        lookAction.AddBinding("<Mouse>/delta");
    }

    private void Start()
    {
        yaw = playerBody.eulerAngles.y;
        LockCursor(true);

        //Field of view comes from the Settings menu (also updates live while paused)
        cam = GetComponent<Camera>();
        if (cam == null) { cam = GetComponentInChildren<Camera>(); }
        ApplySettings();
        GameSettings.Changed += ApplySettings;
    }

    private void OnDestroy()
    {
        GameSettings.Changed -= ApplySettings;
    }

    private void ApplySettings()
    {
        if (cam != null) { cam.fieldOfView = GameSettings.FieldOfView; }
    }

    private void OnEnable()
    {
        lookAction.Enable();
    }

    private void OnDisable()
    {
        lookAction.Disable();
    }

    private void Update()
    {
        //Escape frees the mouse, clicking the game window locks it again
        //(PauseMenu switches this script off while paused, so clicking its buttons doesn't re-lock)
        if (Keyboard.current.escapeKey.wasPressedThisFrame) { LockCursor(false); }
        if (Mouse.current.leftButton.wasPressedThisFrame) { LockCursor(true); }

        //Don't look around while cursor is free
        if (Cursor.lockState != CursorLockMode.Locked) { return; }

        //Mouse delta is already "per frame" so no need to multiply by Time.deltaTime
        //GameSettings.MouseSensitivity is the multiplier from the Settings menu (1 = unchanged)
        Vector2 look = lookAction.ReadValue<Vector2>() * mouseSensitivity * GameSettings.MouseSensitivity;
        if (GameSettings.InvertY) { look.y = -look.y; }
        yaw += look.x;
        pitch = Mathf.Clamp(pitch - look.y, -maxLookAngle, maxLookAngle);

        playerBody.rotation = Quaternion.Euler(0f, yaw, 0f); //body turns left/right
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f); //Tilts camera up/down

    }

    /// <summary>Turn to face a direction straight away (used when respawning at a checkpoint).
    /// Update rewrites the body's rotation from yaw every frame, so setting the body alone wouldn't stick.</summary>
    public void SnapTo(float newYaw)
    {
        yaw = newYaw;
        pitch = 0f;
        playerBody.rotation = Quaternion.Euler(0f, yaw, 0f);
        transform.localRotation = Quaternion.identity;
    }

    private void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

}
