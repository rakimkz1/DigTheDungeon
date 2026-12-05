using UnityEngine;

public class StoreItem : MonoBehaviour
{
	public string Name;
	public string LongDescription;
	public StoreItemType Type;

	[SerializeField] private ShopUpgrade upgrade;

	public void PointerEnter()
	{
		
	}

	public void PointerExit()
	{

	}

	public void OnClick()
	{
		upgrade.Select(Name, LongDescription, Type);
	}
}


public enum StoreItemType
{
	Inventory,
	Distance,
	Radius,
	Cooldown,
	Income,
	Building,
	Inkubator
}