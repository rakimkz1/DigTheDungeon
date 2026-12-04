
using UnityEngine;

public class Weathervane : MonoBehaviour
{
	[Header("Wind")]
	public Vector3 WindDirection = Vector3.forward;

	[Header("Rotation")]
	[SerializeField] private float rotationStiffness = 8f;
	[SerializeField] private float rotationDamping = 3.5f;

	[Header("Wobble")]
	[SerializeField] private float wobbleStrength = 0.15f;
	[SerializeField] private float wobbleStiffness = 12f;
	[SerializeField] private float wobbleDamping = 4f;
	[SerializeField] private float maxWobble = 15f;

	[Header("Spin")]
	[SerializeField] private float maxSpinSpeed = 720f;
	[SerializeField] private float spinAcceleration = 180f;
	[SerializeField] private float spinDamping = 2f;
	[SerializeField] private float spinDirection = 1f;

	private float currentYaw;
	private float angularVelocity;

	private float currentWobble;
	private float wobbleVelocity;
	private float previousAngularVelocity;

	private float spinAngle;
	private float currentSpinSpeed;
	private bool isSpinning;

	private void Start()
	{
		currentYaw = transform.localEulerAngles.y;
	}

	private void Update()
	{
		UpdateRotation();
		UpdateWobble();
		UpdateSpin();

		transform.localRotation = Quaternion.Euler(
			currentWobble,
			currentYaw + spinAngle,
			-currentWobble * 0.5f
		);
	}

	private void UpdateRotation()
	{
		Vector3 localWind =
			transform.parent != null
			? transform.parent.InverseTransformDirection(WindDirection)
			: WindDirection;

		localWind.y = 0f;

		if (localWind.sqrMagnitude < 0.001f)
			return;

		localWind.Normalize();

		float targetYaw =
			Mathf.Atan2(localWind.x, localWind.z) * Mathf.Rad2Deg;

		float difference = Mathf.DeltaAngle(currentYaw, targetYaw);

		float acceleration =
			difference * rotationStiffness
			- angularVelocity * rotationDamping;

		angularVelocity += acceleration * Time.deltaTime;
		currentYaw += angularVelocity * Time.deltaTime;
	}

	private void UpdateWobble()
	{
		float angularAcceleration =
			(angularVelocity - previousAngularVelocity) /
			Mathf.Max(Time.deltaTime, 0.0001f);

		previousAngularVelocity = angularVelocity;

		float targetWobble = Mathf.Clamp(
			-angularAcceleration * wobbleStrength,
			-maxWobble,
			maxWobble
		);

		float acceleration =
			(targetWobble - currentWobble) * wobbleStiffness
			- wobbleVelocity * wobbleDamping;

		wobbleVelocity += acceleration * Time.deltaTime;
		currentWobble += wobbleVelocity * Time.deltaTime;
	}

	private void UpdateSpin()
	{
		if (isSpinning)
		{
			currentSpinSpeed = Mathf.MoveTowards(
				currentSpinSpeed,
				maxSpinSpeed,
				spinAcceleration * Time.deltaTime
			);
		}
		else
		{
			// Exponential damping: speed gradually approaches zero.
			currentSpinSpeed *= Mathf.Exp(
				-spinDamping * Time.deltaTime
			);

			if (Mathf.Abs(currentSpinSpeed) < 0.1f)
				currentSpinSpeed = 0f;
		}

		spinAngle += currentSpinSpeed * spinDirection * Time.deltaTime;

		spinAngle = Mathf.Repeat(spinAngle, 360f);
	}

	// Activate spinning
	public void Activate()
	{
		isSpinning = true;
	}

	// Deactivate spinning
	public void Deactivate()
	{
		isSpinning = false;
	}

	// Directly control spinning state
	public void SetSpinning(bool value)
	{
		isSpinning = value;
	}

	public void SetWindDirection(Vector3 direction)
	{
		WindDirection = direction.normalized;
	}
}
