using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Debug.DrawRay(transform.position, Vector3.down * 1f, Color.red);

    public enum FacingDirection
    {
        left, right
    }

    [Header("References")]
    public Rigidbody2D body2D;

    [Header("Horizontal")]
    public float maxSpeed = 5f;
    public float accelerationTime = 0.25f;
    public float decelerationTime = 0.15f;
    public float dashSpeed;

    [Header("Vertical")]
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
	public bool hasDoubleJumped;

	[Header("Ground Checking")]
    public Vector2 groundCheckOffset = new (0f, -0.65f);
    public Vector2 groundCheckSize = new(0.5f, 0.1f);
    public LayerMask groundCheckMask;

    private float acceleration;
    private float deceleration;

    private float gravity;
    private float jumpVelocity;
    private float terminalVelocity;

    private Vector2 velocity;

    private bool isGrounded = false;
    private bool isJumping = false;
    private bool isDashing = false;
    private bool canDash = true;
    private float currentDirection;
    private float tempDecel;
    private float dashDecel;

    private FacingDirection facingDirection = FacingDirection.right;

    private Keyboard keyboard;

    void Start()
    {
        body2D.gravityScale = 0;

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
        tempDecel = deceleration;
        dashDecel = maxSpeed / 0.25f;

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;
        terminalVelocity = gravity;

        keyboard = Keyboard.current;
    }

    void Update()
    {
        CheckForGround();

        Vector2 playerInput = new ();

        if (keyboard.aKey.isPressed)
        {
            playerInput.x += -1;
            facingDirection = FacingDirection.left;
            currentDirection = -1;
        }

        if (keyboard.dKey.isPressed)
        {
            playerInput.x += 1;
            facingDirection = FacingDirection.right;
            currentDirection = 1;
        }

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            isJumping = true;
        }

        //added a seperate if statement to check that the player is in the air, trying to jump, and has not yet double jumped
        if (keyboard.spaceKey.wasPressedThisFrame && !hasDoubleJumped&&!isGrounded)
        {
            isJumping = true;
            //Now they've successfully double jumped and can't do it again until they hit the ground
            hasDoubleJumped = true;
        }

        if(keyboard.ctrlKey.wasPressedThisFrame&&canDash){
            isDashing = true;
            canDash = false;
        }
        
        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        if (playerInput.x != 0 && !isDashing && canDash)
        {
            velocity.x += acceleration * playerInput.x * Time.deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
        }
        else if(isDashing){
            deceleration = dashDecel;
            isDashing = false;
            velocity.x = dashSpeed * currentDirection;
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
            if(((currentDirection>0 && velocity.x<=maxSpeed)||(currentDirection<0 && velocity.x>=-maxSpeed))){
                canDash = true;
                deceleration = tempDecel;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);
        }
        else
        {
            velocity.y = 0;
        }

        if (isJumping)
        {
            velocity.y = jumpVelocity;
            isJumping = false;
        }
        
        body2D.linearVelocity = velocity;
    }

    private void CheckForGround()
    {
        isGrounded = Physics2D.OverlapBox(
            transform.position + (Vector3)groundCheckOffset,
            groundCheckSize,
            0,
            groundCheckMask);
            //if they are grounded, then they haven't double jumped and can therefore do it the next time they are in the air
        if(isGrounded){
            hasDoubleJumped = false;
        }
    }

    public bool IsWalking()
    {
        return velocity.x != 0;
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + (Vector3)groundCheckOffset, groundCheckSize);
    }
}
