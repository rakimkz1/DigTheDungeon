using UnityEngine;

public class HUD : MonoBehaviour
{
	[SerializeField] private GameObject HUDContainer;

	public void Hide()
	{
		HUDContainer.SetActive(false);
	}
	public void Show()
	{
		HUDContainer.SetActive(true);
	}
}
