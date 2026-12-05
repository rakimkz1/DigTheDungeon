using UnityEngine;

public class StoreItem : MonoBehaviour
{
	public string Name;
	public string LongDescription;
	public int Cost;

	[SerializeField] private ShopUpgrade upgrade;

	public void PointerEnter()
	{
		
	}

	public void PointerExit()
	{

	}
}
