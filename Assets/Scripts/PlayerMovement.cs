//Written By Dylan Meyer 10/6/2026
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    //Setting the class variables
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float sprintSpeed = 12f;
    public float groundAcceleration = 50f;
    [UnityEngine.Range(0,1f)]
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
    bool wasGrounded;

    //Input System
    InputAction moveAction;
    InputAction jumpAction;
    InputAction sprintAction;

    Vector2 moveInput;
    Vector3 moveDirection;
    Vector3 horizontalVelocity;
    float verticalVelocity;
    float currentSpeed; //the speed we are aiming for; locked in at takoff while airbone

    CharacterController controller;

    //Unlocked Abilities
    readonly List<IAbility> abilities = new List<IAbility>();

    // ---- Read/Write access for abilities ----
    public bool SprintHeld { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsGrounded => grounded;
    public Vector3 MoveDirection => moveDirection;

    public float VerticalVelocity
    {
        get => verticalVelocity;
        set => verticalVelocity = value;
    }

    public Vector3 HorizontalVelocity
    {
        get => horizontalVelocity;
        set => horizontalVelocity = value;
    }

    // ---- Ability management (called by shrines) ----
    public bool Unlock(IAbility ability)
    {
        if (ability == null || Has(ability.GetType())) return false;

        abilities.Add(ability);
        ability.OnUnlock(this);
        return true;
    }

    public bool Lock(IAbility ability)
    {
        if (!abilities.Remove(ability)) return false;

        ability.OnLock(this);
        return true;
    }

    public bool Has<T>() where T : IAbility => Has(typeof(T));

    public bool Has(Type type)
    {
        for (int i = 0; i < abilities.Count; i++)
            if (abilities[i].GetType() == type) return true;
        return false;
    }

    void Start()
    {
        foreach(AbilityType type in AbilityProgress.Unlocked)
        {
            Unlock(AbilityFactory.Create(type));
        }
    }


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

    private void OnDestroy()
    {
        //let abilities clean up their own input actions
        foreach (var a in abilities) a.OnLock(this);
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

        //Just touched down this frame
        if (grounded && !wasGrounded)
        {
            for (int i = 0; i < abilities.Count; i++)
                abilities[i].OnLanded(this);
        }
        wasGrounded = grounded;
    }

    private void MyInput()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        //Whether Shift is held while moving. Whether that actually does anyting
        // depends on SprintAbility being unlocked
        SprintHeld = sprintAction.IsPressed() && moveInput.sqrMagnitude > 0.01f;

        if (grounded)
        {
            //Ground jump: held-to-jump with cooldown
            if(jumpAction.IsPressed() && readyToJump)
            {
                readyToJump = false;
                Jump();
                Invoke(nameof(ResetJump), jumpCooldown);
            }
        }
        else if (jumpAction.WasPressedThisFrame())
        {
            // Air Jump: needs a fresh press, otherwise holding space would burn it instantly
            for(int i = 0; i < abilities.Count; i++)
            {
                if (abilities[i].TryAirJump(this)) break;
            }
        }
    }

    private void MovePlayer()
    {
        moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;
        moveDirection.y = 0;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        //Does an ability want to take over this frame?
        for (int i = 0; i < abilities.Count; i++) 
        {
            if (abilities[i].TryOverrideVelocity(this, out Vector3 overrideVelocity))
            {
                horizontalVelocity = overrideVelocity;
                verticalVelocity = 0f;
                controller.Move(overrideVelocity * Time.deltaTime);
                return;
            }
        }

        //
        if (grounded)
        {
            float speed = moveSpeed;
            for (int i = 0; i < abilities.Count; i++)
                speed = abilities[i].ModifyGroundSpeed(this, speed);

            currentSpeed = speed;
            IsSprinting = currentSpeed > moveSpeed;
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

    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controller.enabled = true;

        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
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
