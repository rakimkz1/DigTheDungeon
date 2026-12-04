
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

	private float currentYaw;
	private float angularVelocity;

	private float currentWobble;
	private float wobbleVelocity;

	private float previousAngularVelocity;

	private void Start()
	{
		currentYaw = transform.localEulerAngles.y;
	}

	private void Update()
	{
		UpdateRotation();
		UpdateWobble();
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

		// Spring physics
		float acceleration = difference * rotationStiffness
						  - angularVelocity * rotationDamping;

		angularVelocity += acceleration * Time.deltaTime;
		currentYaw += angularVelocity * Time.deltaTime;

		transform.localRotation = Quaternion.Euler(
			currentWobble,
			currentYaw,
			-currentWobble * 0.5f
		);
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

	public void SetWindDirection(Vector3 direction)
	{
		WindDirection = direction.normalized;
	}
}
