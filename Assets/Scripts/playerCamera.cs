//Written by Dylan Meyer 10/6/2026
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [Header("References")]
    public Transform playerBody;

    [Header("Look")]
    public float mouseSensitivity = 0.1f;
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

    // Update is called once per frame
    private void Update()
    {
        //Escape frees the mouse, clicking the game window locks it again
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

    private void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

}
