// Dylan Meyer, Fletcher Johnson
// 10/5/2026
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;

/// <summary>
/// First-person movement on the Player object (CharacterController): walking, sprinting, jumping and gravity.
/// Abilities (Sprint, DoubleJump, Dash) hook in through IAbility; Start hands out the level's abilities.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    //Speeds in m/s. groundAcceleration (m/s^2) = how fast velocity catches up to the target speed,
    //airMultiplier = the fraction of that you get in the air (air control)
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float sprintSpeed = 12f;
    public float groundAcceleration = 50f;
    [UnityEngine.Range(0,1f)]
    public float airMultiplier = 0.4f;


    //jumpForce is the upward speed (m/s) set on take-off, not a physics force. jumpCooldown in seconds,
    //gravity in m/s^2. groundedStickForce = small downward speed (m/s) used while standing on ground
    [Header("Jumping")]
    public float jumpForce = 8f;
    public float jumpCooldown = 0.25f;
    public float gravity = -20f;
    public float groundedStickForce = -2f;
    bool readyToJump = true;

    //Ground = the layers you can jump off. groundCheckExtra = how far (m) below the capsule the ground ray reaches
    [Header("Ground Check")]
    public LayerMask Ground;
    public float groundCheckExtra = 0.2f;
    bool grounded;
    bool wasGrounded;

    //Input System (actions are built in code in Awake, not read from an Input Actions asset)
    InputAction moveAction;
    InputAction jumpAction;
    InputAction sprintAction;

    Vector2 moveInput;
    Vector3 moveDirection;
    Vector3 horizontalVelocity;
    float verticalVelocity;
    float currentSpeed; //the speed we are aiming for; locked in at take-off while airborne

    CharacterController controller;

    //Unlocked Abilities
    readonly List<IAbility> abilities = new List<IAbility>();

    // ---- Read/Write access for abilities ----
    public bool SprintHeld { get; private set; }
    //Ground speed is above walk speed; keeps its take-off value while airborne (Footsteps uses it)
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
    //Only one ability of each type; returns false if it was already unlocked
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
        //A level's LevelLoadout decides its abilities, so it always plays the way it was designed.
        //Scenes without one (test scenes) use whatever has been unlocked so far.
        //This is in Start, not Awake, because LevelLoadout.Current is only set in LevelLoadout's Awake.
        IEnumerable<AbilityType> types = LevelLoadout.Current != null
            ? (IEnumerable<AbilityType>)LevelLoadout.Current.abilities
            : AbilityProgress.Unlocked;

        foreach(AbilityType type in types)
        {
            Unlock(AbilityFactory.Create(type));
        }
    }


    //Key bindings: WASD or arrow keys to move, Space to jump, Left Shift to sprint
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

    void Update()
    {
        GroundCheck();
        MyInput();
        MovePlayer();
    }

    //Ray from the capsule's centre to just below its feet. Only the Ground layers count (unlike
    //CharacterController.isGrounded, which is true on any surface), so you can only jump off real ground.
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

        //Whether Shift is held while moving. Whether that actually does anything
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
        //Input relative to the way the player faces, capped at length 1 so diagonals aren't faster
        moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;
        moveDirection.y = 0;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        //Does an ability want to take over this frame (dash)? It moves the player directly and gravity is skipped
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

        //Target speed is only picked on the ground (abilities like Sprint can raise it);
        //in the air the take-off speed is kept, so you can't start sprinting mid-jump
        if (grounded)
        {
            float speed = moveSpeed;
            for (int i = 0; i < abilities.Count; i++)
                speed = abilities[i].ModifyGroundSpeed(this, speed);

            currentSpeed = speed;
            IsSprinting = currentSpeed > moveSpeed;
        }


        //Ease toward the target velocity; the lower acceleration in the air gives limited air control
        Vector3 targetVelocity = moveDirection * currentSpeed;
        float accel = grounded ? groundAcceleration : groundAcceleration * airMultiplier;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, accel * Time.deltaTime);

        //On the ground, hold a small downward speed instead of piling up gravity, so the controller
        //stays pressed onto slopes and steps and walking off a ledge doesn't start with a big fall speed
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

        //Bumped your head on a ceiling: stop rising straight away instead of hanging under it until gravity wins
        if ((controller.collisionFlags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }

        //Standing on something that isn't Ground (a wall top, a railing): you can't jump from it, but don't
        //keep building up falling speed while standing there either, or stepping off it would be a sudden plunge
        if (!grounded && (controller.collisionFlags & CollisionFlags.Below) != 0 && verticalVelocity < groundedStickForce)
        {
            verticalVelocity = groundedStickForce;
        }
    }

    /// <summary>Moves the player instantly and stops all movement (PlayerRespawn uses it).</summary>
    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        //An enabled CharacterController overrides changes to the transform, so switch it off for the move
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

    //Called through Invoke, jumpCooldown seconds after a ground jump
    private void ResetJump()
    {
        readyToJump = true;
    }
}
