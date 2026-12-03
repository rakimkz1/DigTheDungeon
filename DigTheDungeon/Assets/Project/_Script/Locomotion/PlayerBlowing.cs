using System;
using UnityEngine;
using static UnityEngine.ParticleSystem;


[Serializable]
public class PlayerBlowing
{
	public float BlowDistance;
	public LayerMask BlowLayer;
	public ParticleSystem particles;
	public AudioSource audioSource;

	public float MaxBreath;
	public float Breath;
	public float Loss;
	public float Power;


	public float dyspnea = 1.5f;

	private Action OnDyspnea;


	private PlayerManager manager;
	private Transform camera;

	private bool isBonfire = false;
	private bool isBlowing = false;

	private float cd;


	public void Init(PlayerManager playerManager)
	{
		manager = playerManager;
		camera = manager.cameraPivot;
	}


	public void Update()
	{
		if (IsOnObject(out RaycastHit hit) && hit.collider.CompareTag("Bonfire"))
		{
			if (!isBonfire)
			{
				isBonfire = true;
			}

			TryToBlow();
		}
		else if (isBonfire)
		{
			isBonfire = false;

		}

		if (!isBlowing)
		{
			Breath = MathF.Min(Breath + (Time.deltaTime * 3), MaxBreath);

			if (particles.isPlaying)
				particles.Stop();

			if (audioSource.isPlaying)
				audioSource.Stop();
		}
		else
		{
			isBlowing = false;

			if (!particles.isPlaying)
				particles.Play();

			if (!audioSource.isPlaying)
				audioSource.Play();
		}


		cd = MathF.Max(cd - Time.deltaTime, 0);
	}

	private void TryToBlow()
	{
		if (Input.GetMouseButton(0) && cd <= 0)
		{
			Blow();
		}
	}

	private void Blow()
	{
		float air = Mathf.Min(Loss * Time.deltaTime, Breath);
		Breath -= air;

		manager.bonfire.Blow(Power);
		isBlowing = true;

		if (Breath <= 0)
		{
			cd = dyspnea;
			OnDyspnea?.Invoke();
		}

	}


	private bool IsOnObject(out RaycastHit hit)
	{
		return Physics.Raycast(camera.position, camera.forward, out hit, BlowDistance, BlowLayer);
	}
}
