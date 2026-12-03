using UnityEngine;
using UnityEngine.Events;

public class InteractableObject : MonoBehaviour, IInteractable
{
	public UnityEvent OnInteract;
	public UnityEvent OnPick;
	public UnityEvent OnThrow;
	public UnityEvent OnHoverEnter;
	public UnityEvent OnHoverExit;

	public bool isPickable = true;

	public virtual bool IsPickable() => isPickable;

	public virtual void HoverEnter()
	{
		OnHoverEnter?.Invoke();
	}

	public virtual void HoverExit()
	{
		OnHoverExit?.Invoke();
	}

	public virtual bool InteractObject()
	{
		OnInteract?.Invoke();
		return true;
	}

	public virtual bool PickObject()
	{
		OnPick?.Invoke();
		return isPickable;
	}

	public virtual bool ThrowObject()
	{
		OnThrow?.Invoke();
		return true;
	}
}
