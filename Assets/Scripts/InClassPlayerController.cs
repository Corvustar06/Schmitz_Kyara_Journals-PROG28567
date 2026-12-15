using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class InClassPlayerController : MonoBehaviour
{

	public Rigidbody2D body2D;

	public float maxSpeed = 5f;
	public float accelerationTime = 0.25f;
	public float decelerationTime = 0.15f;

	public Vector2 groundCheckOffset = new Vector2(0f, -0.65f);
	public Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
	public LayerMask groundLayer;

	public float acceleration;
	public float deceleration;
	private Vector2 velocity;

	public float apexHeight = 3f;
	public float apexTime = 0.5f;

	private float gravity;
	private float jumpVelocity;

	private float terminalVelocity;
	private bool isGrounded;
	private bool isJumping;
	public Keyboard keyboard;

	public enum FacingDirection
	{
		left, right
	}

	void Start()
	{
		keyboard = Keyboard.current;
		body2D.gravityScale = 0;


	}

	void Update()
	{
		//creates and resets the vector each frame
		Vector2 playerInput = new Vector2();


		// The input from the player needs to be determined and
		// then passed in the to the MovementUpdate which should
		// manage the actual movement of the character.

		MovementUpdate(playerInput);
	}

	private void MovementUpdate(Vector2 playerInput)
	{

		
	}

	public bool IsWalking()
	{
		return false;
	}
	public bool IsGrounded()
	{
		return false;
	}

	public FacingDirection GetFacingDirection()
	{
		return FacingDirection.left;
	}
}
