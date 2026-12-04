using DG.Tweening;
using UnityEngine;

public class Fluger : MonoBehaviour
{
	public bool isOnHand = false;

	[SerializeField] private Teleportation teleportation;
	[SerializeField] private Weathervane weathervane;

	[SerializeField] private Transform Player;

	[SerializeField] private Vector3 TeleportHandRotation;
	[SerializeField] private Transform permanentTeleportPosition;
	[SerializeField] private float permanentTeleportDuration;

	[SerializeField] private Light PermanentTeleportLight;
	[SerializeField] private float teleportLightMaxIntensity;

	public bool isTeleporting = false;
	public bool isPermanent = false;

	float time = 0;


	private void Start()
	{
		PermanentTeleportLight.intensity = 0;
	}


	private void Update()
	{
		if (!isOnHand) return;

		teleportation.Update();

		if (Input.GetMouseButtonDown(0) && !isPermanent)
		{
			transform.DOKill();
			transform.DOLocalRotate(TeleportHandRotation, 0.4f).SetEase(Ease.InOutSine);
			isTeleporting = true;
		}

		if (Input.GetMouseButtonUp(0))
		{
			transform.DOKill();
			transform.DOLocalRotate(Vector3.zero, 0.4f).SetEase(Ease.InOutSine);
			isTeleporting = false;
		}


		if (Input.GetMouseButtonDown(1) && !isTeleporting)
		{
			weathervane.Activate();
			isPermanent = true;
			time = 0;
		}

		if (isPermanent)
		{
			time += Time.deltaTime;
			float t = time / permanentTeleportDuration;
			t = Mathf.Clamp01(t);
			PermanentTeleportLight.intensity = Mathf.Lerp(0, teleportLightMaxIntensity, t);

			if (time >= permanentTeleportDuration)
			{
				isPermanent = false;
				weathervane.Deactivate();
				PermanentTeleportLight.intensity = 0;

				PermanentTeleporting();
			}
		}

		if (Input.GetMouseButtonUp(1))
		{
			isPermanent = false;
			weathervane.Deactivate();
			PermanentTeleportLight.intensity = 0;
		}
	}


	private void PermanentTeleporting()
	{
		Player.position = permanentTeleportPosition.position;
	}
}
