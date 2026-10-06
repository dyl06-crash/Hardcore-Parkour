//Written By Dylan Meyer 10/6/2026
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Player2Movement : MonoBehaviour
{
    //Setting the class variables
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float sprintSpeed = 12f;
    public float groundAcceleration = 50f;
    [Range(0,1f)]
    public float airMultiplier = 0.4f;


    [Header("Jumping")]
    public float jumpForce = 8f;
    public float jumpCooldown = 0.25f;
    public float gravity = -20f;
    public float groundedStickForce = -2f;
    bool readyToJump = true;

    [Header("Ground Check")]
    public LayerMask Ground;
    public float groundCheckExtra = 0.2f;
    bool grounded;

    [Header("Abilities")]
    public bool sprintUnlocked = false;
    public bool IsSprinting { get; private set; }

    public Transform orientation;

    //Input System
    InputAction moveAction;
    InputAction jumpAction;
    InputAction sprintAction;

    Vector2 moveInput;
    Vector3 moveDirection;
    Vector3 horizontalVelocity;
    float verticalVelocity;
    float currentSpeed; //the speed we are aiming for; locked inat takoff while airbone

    CharacterController controller;

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        currentSpeed = moveSpeed;

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");

        sprintAction = new InputAction("Sprint", InputActionType.Button);
        sprintAction.AddBinding("<Keyboard>/leftShift");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        sprintAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        sprintAction.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        GroundCheck();
        MyInput();
        MovePlayer();
    }

    private void GroundCheck()
    {
        Bounds b = controller.bounds;
        float distance = b.extents.y + groundCheckExtra;
        grounded = Physics.Raycast(b.center, Vector3.down, distance, Ground);
    }

    private void MyInput()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        IsSprinting = sprintUnlocked && sprintAction.IsPressed() && moveInput.sqrMagnitude > 0.01f;

        // When to jump
        if (jumpAction.IsPressed() && readyToJump && grounded)
        {
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void MovePlayer()
    {
        moveDirection = orientation.forward * moveInput.y + orientation.right * moveInput.x;
        moveDirection.y = 0;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        if (grounded)
        {
            currentSpeed = IsSprinting ? sprintSpeed : moveSpeed;
        }


        Vector3 targetVelocity = moveDirection * currentSpeed;
        float accel = grounded ? groundAcceleration : groundAcceleration * airMultiplier;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, accel * Time.deltaTime);

        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedStickForce;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if ((controller.collisionFlags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    }

    private void Jump()
    {
        verticalVelocity = jumpForce;
    }

    private void ResetJump()
    {
        readyToJump = true;
    }
}
