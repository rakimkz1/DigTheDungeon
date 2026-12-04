using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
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

    public GameObject teleportPreporationEffect;

    public bool isTeleporting = false;
	public bool isPermanent = false;

	private CancellationTokenSource _cancelation;
	private Transform trackingPoint;
	float time = 0;

	private void Start()
	{
		PermanentTeleportLight.intensity = 0;
        ArtefactTrack();
    }

	private void Update()
	{
		if (!isOnHand) return;

		teleportation.Update();

		if(trackingPoint != null)
		{
			weathervane.WindDirection = trackingPoint.position - transform.position;
		}
		else
            trackingPoint = ArtefactGenerateManager.instance.GetClosestArtefact(transform.position);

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
			teleportPreporationEffect.SetActive(true);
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
            teleportPreporationEffect.SetActive(false);
            weathervane.Deactivate();
			PermanentTeleportLight.intensity = 0;
		}
	}

    private async UniTask ArtefactTrack()
    {
		_cancelation = new CancellationTokenSource();
		while (!_cancelation.IsCancellationRequested)
		{
			trackingPoint = ArtefactGenerateManager.instance.GetClosestArtefact(transform.position);
			await UniTask.Delay(1500);
		}
	}

    private void PermanentTeleporting()
	{
		Player.position = permanentTeleportPosition.position;
		Instantiate(teleportation.teleportExplodeEffect, Player.position, Quaternion.identity);
	}
	private void OnDestroy()
    {
		_cancelation?.Cancel();
    }
}