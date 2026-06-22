using UnityEngine;

public class MechMovement : MonoBehaviour
{
	[SerializeField] private float maxSpeed = 3.5f;
	[SerializeField] private float acceleration = 3.0f;
	[SerializeField] private float deceleration = 4.5f;
	[SerializeField] private float turnSpeed = 55.0f;
	[SerializeField] private float gravity = -20.0f;

	private CharacterController controller;
	private float currentSpeed = 0.0f;
	private float verticalVelocity = 0.0f;

	private void Awake()
	{
		controller = GetComponent<CharacterController>();
	}

	private void Update()
	{
		HandleTurning();
		HandleMovement();
	}

	private void HandleTurning()
	{
		float turnInput = Input.GetAxisRaw("Horizontal");
		float turnAmount = turnInput * turnSpeed * Time.deltaTime;

		transform.Rotate(0.0f, turnAmount, 0.0f);
	}

	private void HandleMovement()
	{
		float moveInput = Input.GetAxisRaw("Vertical");
		float targetSpeed = moveInput * maxSpeed;

		if (moveInput != 0.0f)
		{
			currentSpeed = Mathf.MoveTowards(
				currentSpeed,
				targetSpeed,
				acceleration * Time.deltaTime
			);
		}
		else
		{
			currentSpeed = Mathf.MoveTowards(
				currentSpeed,
				0.0f,
				deceleration * Time.deltaTime
			);
		}

		if (controller.isGrounded && verticalVelocity < 0.0f)
		{
			verticalVelocity = -1.0f;
		}
		else
		{
			verticalVelocity += gravity * Time.deltaTime;
		}

		Vector3 movement = transform.forward * currentSpeed;
		movement.y = verticalVelocity;

		controller.Move(movement * Time.deltaTime);
	}
}