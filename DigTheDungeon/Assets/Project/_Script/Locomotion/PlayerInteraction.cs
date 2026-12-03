using System;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[Serializable]
public class PlayerInteraction
{
	/*
	public LayerMask InteractionLayer;
	public float InteractDistance = 3;
	public Transform Hand;
	public HoverHint HoverHint;
	public AudioSource AudioSource;

	private Transform camera;

	private IInteractable previousInteractable;
	private bool isHolding;
	private Transform holdingObject;
	private Transform objectParent;

	public void Init(Transform CameraPivot)
	{
		camera = CameraPivot;
	}

	public void Update()
	{
		if (isHolding)
		{
			if (Input.GetKeyDown(KeyCode.F))
			{
				previousInteractable?.ThrowObject();
				ThrowObject();
				previousInteractable = null;
				isHolding = false;
			}
		}
		else
		{
			Raycast(out RaycastHit hit);
			Interaction(hit);
		}


	}

	private bool Raycast(out RaycastHit hit)
	{
		bool isRaycasted = IsOnObject(out hit);

		if (!isRaycasted)
		{
			if (previousInteractable != null)
			{
				previousInteractable.HoverExit();
				previousInteractable = null;
				HoverHint.Hide();
			}

			return false;
		}

		if (!hit.collider.TryGetComponent(out IInteractable currentInteractable))
		{
			if (previousInteractable != null)
			{
				previousInteractable.HoverExit();
				previousInteractable = null;
				HoverHint.Hide();
			}

			return false;
		}

		if (currentInteractable != previousInteractable)
		{
			previousInteractable?.HoverExit();
			previousInteractable = currentInteractable;
			currentInteractable.HoverEnter();
			if (currentInteractable.IsPickable())
				HoverHint.Hint("Êíîïêà F");
		}
		return true;
	}

	private void Interaction(RaycastHit obj)
	{
		if (previousInteractable == null)
			return;

		if (Input.GetKeyDown(KeyCode.F))
		{
			if (previousInteractable.PickObject())
			{
				PickObject(obj.transform);
				isHolding = true;
			}
		}

		if (!isHolding && Input.GetKeyDown(KeyCode.E))
		{
			previousInteractable.InteractObject();
		}
	}


	public void PickObject(Transform target)
	{
		if (target == null) return;


		objectParent = target.parent;
		holdingObject = target;

		target.SetParent(Hand, false);
		target.localPosition = Vector3.zero;
		target.localRotation = Quaternion.identity;

		AudioSource.Play();


		if (target.TryGetComponent(out Rigidbody rb))
		{
			rb.isKinematic = true;
		}
		if (target.TryGetComponent(out Collider collider))
		{
			collider.enabled = false;
		}

	}

	public void ThrowObject()
	{
		if (holdingObject == null)
			return;

		holdingObject.SetParent(objectParent, true);

		if (holdingObject.TryGetComponent(out Rigidbody rb))
		{
			rb.isKinematic = false;
		}
		if (holdingObject.TryGetComponent(out Collider collider))
		{
			collider.enabled = true;
		}

		holdingObject = null;
		objectParent = null;
		isHolding = false;
	}


	private bool IsOnObject() => IsOnObject(out RaycastHit hit);
	private bool IsOnObject(out RaycastHit hit)
	{
		return Physics.Raycast(camera.position, camera.forward, out hit, InteractDistance, InteractionLayer);
	}
	*/
}
