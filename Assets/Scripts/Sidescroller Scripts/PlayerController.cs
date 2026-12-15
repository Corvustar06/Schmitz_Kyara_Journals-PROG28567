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
    public BoxCollider2D collider;

    [Header("Horizontal")]
    public float maxSpeed = 5f;
    public float accelerationTime = 0.25f;
    public float decelerationTime = 0.15f;
    //how fast the boost is that the player receives upon dashing
    public float dashSpeed;

    [Header("Vertical")]
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    //whether or not the player has already double jumped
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
    //whether or not the player is actively dashing
    private bool isDashing = false;
    //whether or not the player is capable of triggering a dash
    private bool canDash = true;
    //which way the player was facing the last time they pushed a button
    private float currentDirection;
    //stores the original deceleration value 
    private float tempDecel;
    //the rate of deceleration after a dash
    private float dashDecel;
    private float slideDecel;
    private Vector2 colliderSize;
    private bool onLeftWall, onRightWall, leftWallJump, rightWallJump = false;
    private Vector2 leftWallVelocity, rightWallVelocity; 


    private FacingDirection facingDirection = FacingDirection.right;

    private Keyboard keyboard;

    void Start()
    {
        body2D.gravityScale = 0;

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        //additional deceleration speeds to be switched between
        tempDecel = deceleration;
        dashDecel = maxSpeed / 0.25f;
        slideDecel = maxSpeed / 0.75f;

        colliderSize = collider.size;

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;
        terminalVelocity = gravity;
        
        //wallJump speeds
        leftWallVelocity = new Vector2(dashSpeed, 1.5f*jumpVelocity/2);
        rightWallVelocity = new Vector2(-dashSpeed, 1.5f*jumpVelocity / 2);

        keyboard = Keyboard.current;
    }

    void Update()
    {
        CheckForGround();
        CheckForWall();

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
        if (keyboard.spaceKey.wasPressedThisFrame && !hasDoubleJumped&&!isGrounded&&(!onLeftWall&&!onRightWall))
        {
            isJumping = true;
            //Now they've successfully double jumped and can't do it again until they hit the ground
            hasDoubleJumped = true;
        }

        if(keyboard.spaceKey.wasPressedThisFrame&&(onLeftWall||onRightWall)&&!isGrounded){
            leftWallJump = onLeftWall;
            rightWallJump = onRightWall;
        }

        //if the player hits the button to dash and is able to dash
        if(keyboard.ctrlKey.wasPressedThisFrame&&canDash){
            //they are now dashing and can't do it again immediately
            isDashing = true;
            canDash = false;
        }

        //hold whatever deceleration was before sliding
        float prevDecel = deceleration;
        //I'm now realizing that this doesn't do anything ^^ since it gets reset every time
        //if the slide button is actively being held
        if(keyboard.shiftKey.isPressed){
            //change the deceleration to something slower
            deceleration = slideDecel;
            //change the size of the collider to be shorter
            collider.size = new Vector2(colliderSize.y, colliderSize.x);
            //make sure the collider is alligned with both the floor and the sprite
            collider.offset = new Vector2(-0.05f, -0.35f);
        }
        else{
            //meant to revert deceleration when thebutton is released
            deceleration = prevDecel;
            //resets the collider
            collider.size = colliderSize;
            collider.offset = new Vector2(-0.05f, -0.15f);
        }

        
        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        //move normally so long as they aren't dashing, and have slowed back to maxspeed
        if (playerInput.x != 0 && !isDashing && canDash)
        {
            velocity.x += acceleration * playerInput.x * Time.deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
        }
        //if they are dashing
        else if(isDashing){
            //make deceleration slower
            deceleration = dashDecel;
            //no longer dashing
            isDashing = false;
            //set the velocity to boost them whichever way they're facing
            velocity.x = dashSpeed * currentDirection;
        }
        //if they are beside either wall and either wall jump is being triggered
        else if((onLeftWall||onRightWall)&&(leftWallJump||rightWallJump)){
            //if they are jumping off the left wall
			if (leftWallJump)
			{
                //instantly change the velocity to the jump vector
				velocity = leftWallVelocity;
                //decrease deceleration
				deceleration = dashDecel;
                //make sure the sprite faces the right way
                facingDirection = FacingDirection.right;
                //the jump has been triggered and doesn't need to be triggered again
				leftWallJump = false;
			}

			if (rightWallJump)
			{
				velocity = rightWallVelocity;
				deceleration = dashDecel;
                facingDirection = FacingDirection.left;
				rightWallJump = false;
			}
		}
        else
        {   
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
            //once the velocity has slowed to under maxspeed in either direction
            if(((currentDirection>0 && velocity.x<=maxSpeed)||(currentDirection<0 && velocity.x>=-maxSpeed))){
                //now they can dash again
                canDash = true;
                //and the deceleration is back to normal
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

    public void CheckForWall(){
        onLeftWall = Physics2D.BoxCast(transform.position, /** this has been transform.localScale before -> */collider.size, 
        0f, Vector2.left, .2f, groundCheckMask);
        onRightWall=Physics2D.BoxCast(transform.position, collider.size, 0f, Vector2.right, .2f, groundCheckMask);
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
