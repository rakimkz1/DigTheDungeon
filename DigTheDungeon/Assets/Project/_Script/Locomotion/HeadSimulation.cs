using Assets.Scripts;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

[Serializable]
public class HeadSimulation
{
	public float SittingStrength = 0.6f;
	public float Damping;			// Position Lerp
	public float Strength;			// value how mush effect will seen
	public float ShakingSpeed;		// Sin Frequency when running

	public Vector2 NoiseStrength;   // noise amplitude when standing
	public LayerMask groundLayer;
	public AudioData[] floorStep;
	public AudioData[] groundStep;
	public float stepSpeed;

	private PlayerManager player;	// basic class
	private Rigidbody rb;
	private Transform head;	
	private Transform cameraPivot;
	private CancellationTokenSource _cancel;

	private Vector3 velocity = Vector3.zero;    // camera velocity 

	private float headHeight;
	private bool isSitting;
	private float sittingHeight => Mathf.Lerp(0, headHeight, SittingStrength);

	private float tick;				// custom time counter

	public void Init(PlayerManager playerManager)
	{
		player = playerManager;
		rb = player.rigidbody;
		cameraPivot = player.cameraPivot;
		head = player.head;
        FootStepSound();

		headHeight = head.localPosition.y;
	}

    private async void FootStepSound()
    {
		_cancel = new CancellationTokenSource();
		while (!_cancel.IsCancellationRequested)
		{
			await UniTask.Delay((int)(stepSpeed * 1000f));
			if (velocity.sqrMagnitude < 0.1f)
				continue;
			if(Physics.Raycast(new Ray(head.position, Vector3.down), out RaycastHit hit, 2f, groundLayer))
			{
				if (hit.collider != null && hit.collider.tag == "Ground")
				{
					int random = UnityEngine.Random.Range(0, groundStep.Length);
					AudioManager.instance.PlayOneShoot(groundStep[random]);
				}
				else
				{
					int random = UnityEngine.Random.Range(0, floorStep.Length);
					AudioManager.instance.PlayOneShoot(floorStep[random]);
				}
			}
		}
    }

    public void Update()
	{
		float height = Sitting();

		if (height != headHeight || isSitting)
		{
			if (height == headHeight)
			{
				isSitting = false;
			}

			isSitting = true;
			head.localPosition = Vector3.up * height;
		}

		tick += Time.deltaTime * ShakingSpeed * rb.linearVelocity.magnitude * 0.2f;

		velocity = Vector3.Lerp(velocity, rb.linearVelocity, Time.deltaTime * Damping);

		Vector3 shake = Vector3.up * (Mathf.PerlinNoise(0, Time.timeSinceLevelLoad) * Mathf.Sin(tick) * Mathf.Clamp01(velocity.magnitude) * 1.5f);
		Vector3 lowShake = ((cameraPivot.transform.right * Mathf.PerlinNoise(Time.timeSinceLevelLoad, 0) * NoiseStrength.x) + (Vector3.up * Mathf.PerlinNoise(0, Time.timeSinceLevelLoad) * NoiseStrength.y)) * (1 - Mathf.Clamp01(velocity.magnitude * 0.1f));

		Vector3 dir = velocity + (Vector3.down * velocity.magnitude * 0.2f);

		if (player.Locomotion.onGround)
		{
			dir += shake;
			dir += lowShake;
		}
		
		cameraPivot.position = (dir * Strength) + cameraPivot.parent.position;
	}

	public void OnGizmos(Transform head)
	{
		float lerped = Mathf.Lerp(0, head.localPosition.y, SittingStrength);
		Vector3 SittingPos = head.parent.position + Vector3.up * lerped;

		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(head.position, 0.1f);
		Gizmos.DrawLine	(head.position, SittingPos);
		Gizmos.DrawSphere(SittingPos, 0.1f);
	}

	private float Sitting()
	{
		//RaycastHit hit;
		//if (Physics.Raycast(player.transform.position + Vector3.up * 0.1f, player.transform.up, out hit, headHeight, groundLayer))
		//{
		//	float height = hit.point.y - player.transform.position.y - 0.12f;
		//	return height;
		//}

		return headHeight;
	}
}
