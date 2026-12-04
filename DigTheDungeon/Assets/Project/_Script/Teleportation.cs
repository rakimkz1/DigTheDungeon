using System;
using UnityEngine;

[Serializable]
public class Teleportation
{
	[Header("References")]
	[SerializeField] private Transform player;
	[SerializeField] private Transform arcOrigin;
	[SerializeField] private CharacterController characterController;

	[SerializeField] private LineRenderer lineRenderer;
	[SerializeField] private GameObject teleportMarker;

	[Header("Arc Settings")]
	[SerializeField] private float launchVelocity = 10f;
	[SerializeField] private float gravityScale = 1f;
	[SerializeField] private float maxTime = 2f;
	[SerializeField] private int segments = 30;

	[Header("Teleport Settings")]
	[SerializeField] private LayerMask groundMask;
	[SerializeField] private float maxSlopeAngle = 45f;
	[SerializeField] private float teleportOffset = 0.05f;
	[SerializeField] private float ActivationTime = 0.2f;

    public GameObject teleportExplodeEffect;

    private bool isAiming;
	private bool hasValidPoint;

	private Vector3 targetPoint;
	private Vector3 targetNormal;

	private float time;

	public void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			isAiming = true;
			lineRenderer.enabled = true;
			time = 0;
		}

		if (isAiming && Input.GetMouseButton(0))
		{
			UpdateArc();

			time += Time.deltaTime;
		}

		if (Input.GetMouseButtonUp(0) && isAiming)
		{
			UpdateArc();

			if (hasValidPoint && time >= ActivationTime)
				Teleport();

			StopAiming();
		}
	}

	private void UpdateArc()
	{
		hasValidPoint = false;

		Vector3 previousPoint = arcOrigin.position;

		lineRenderer.positionCount = segments + 1;
		lineRenderer.SetPosition(0, previousPoint);

		for (int i = 1; i <= segments; i++)
		{
			float time = (float)i / segments * maxTime;

			Vector3 currentPoint = CalculateArcPoint(time);

			Vector3 direction = currentPoint - previousPoint;
			float distance = direction.magnitude;

			if (Physics.Raycast(
				previousPoint,
				direction.normalized,
				out RaycastHit hit,
				distance,
				groundMask,
				QueryTriggerInteraction.Ignore))
			{
				lineRenderer.positionCount = i + 1;
				lineRenderer.SetPosition(i, hit.point);

				float slope = Vector3.Angle(hit.normal, Vector3.up);

				if (slope <= maxSlopeAngle)
				{
					hasValidPoint = true;

					targetPoint = hit.point;
					targetNormal = hit.normal;

					teleportMarker.SetActive(true);
					teleportMarker.transform.position =
						hit.point + hit.normal * teleportOffset;

					teleportMarker.transform.rotation =
						Quaternion.FromToRotation(Vector3.up, hit.normal);
				}
				else
				{
					teleportMarker.SetActive(false);
				}

				return;
			}

			lineRenderer.SetPosition(i, currentPoint);
			previousPoint = currentPoint;
		}

		teleportMarker.SetActive(false);
	}

	private Vector3 CalculateArcPoint(float time)
	{
		Vector3 velocity = arcOrigin.forward * launchVelocity;

		Vector3 gravity = Physics.gravity * gravityScale;

		return arcOrigin.position
			 + velocity * time
			 + 0.5f * gravity * time * time;
	}

	private void Teleport()
	{
		Vector3 destination = targetPoint + Vector3.up * teleportOffset;

		if (characterController != null)
		{
			bool wasEnabled = characterController.enabled;

			characterController.enabled = false;

			Vector3 currentFeet =
				player.position +
				characterController.center -
				Vector3.up * (characterController.height * 0.5f);

			player.position += destination - currentFeet;
			GameObject.Instantiate(teleportExplodeEffect, player.position, Quaternion.identity);
			characterController.enabled = wasEnabled;
		}
		else
        {
            player.position = destination;
            GameObject.Instantiate(teleportExplodeEffect, player.position, Quaternion.identity);
		}
	}

	private void StopAiming()
	{
		isAiming = false;
		hasValidPoint = false;
		time = 0;

		lineRenderer.enabled = false;
		teleportMarker.SetActive(false);
	}
}