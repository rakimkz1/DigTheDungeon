using UnityEngine;
using UnityEngine.Events;

public class TriggerZone : MonoBehaviour
{
	public UnityEvent<Collider> OnEnter;
	public UnityEvent OnExit;
	public UnityEvent OnStay;

	private void OnTriggerEnter(Collider other)
	{
		OnEnter?.Invoke(other);
	}

	private void OnTriggerExit(Collider other)
	{
		OnExit?.Invoke();
	}

	private void OnTriggerStay(Collider other)
	{
		OnStay?.Invoke();
	}
}
