//using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class InteractableButton : InteractableObject
{
	public float PressDistance = 0.1f;
	public AnimationCurve PressCurve;

	public bool isPresed = false;

	public UnityEvent OnActivate;

	private void Start()
	{
		isPickable = false;


		OnInteract.AddListener(Press);
		OnPick.AddListener(Press);
	}

	private void Press()
	{
		/*
		if (isPresed) { return; }

		Vector3 dest = transform.position - transform.forward * PressDistance;
		transform.DOMove(dest, 0.6f).SetEase(PressCurve);
		isPresed = true;
		OnActivate?.Invoke();

		StartCoroutine(PressedCD());
		*/
	}

	private IEnumerator PressedCD()
	{
		yield return new WaitForSeconds(0.7f);
		isPresed = false;
	}
}
