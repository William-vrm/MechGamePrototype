using UnityEngine;

public class MechCameraBob : MonoBehaviour
{
	[SerializeField] private float bobAmount = 0.08f;
	[SerializeField] private float bobSpeed = 4.0f;
	[SerializeField] private float stepTiltAmount = 1.5f;

	private Vector3 startPosition;
	private Quaternion startRotation;
	private float timer = 0.0f;

	private void Start()
	{
		startPosition = transform.localPosition;
		startRotation = transform.localRotation;
	}

	private void Update()
	{
		float moveInput = Input.GetAxisRaw("Vertical");

		if (moveInput != 0.0f)
		{
			timer += Time.deltaTime * bobSpeed;

			float yOffset = Mathf.Abs(Mathf.Sin(timer)) * bobAmount;
			float tilt = Mathf.Sin(timer) * stepTiltAmount;

			transform.localPosition = startPosition + new Vector3(0.0f, yOffset, 0.0f);
			transform.localRotation = startRotation * Quaternion.Euler(0.0f, 0.0f, tilt);
		}
		else
		{
			timer = 0.0f;

			transform.localPosition = Vector3.Lerp(
				transform.localPosition,
				startPosition,
				Time.deltaTime * 5.0f
			);

			transform.localRotation = Quaternion.Lerp(
				transform.localRotation,
				startRotation,
				Time.deltaTime * 5.0f
			);
		}
	}
}