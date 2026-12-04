using UnityEngine;

public class Fluger : MonoBehaviour
{
	public bool isUsed = false;

	[SerializeField] private Teleportation teleportation;


	private void Update()
	{
		teleportation.Update();
	}
}
