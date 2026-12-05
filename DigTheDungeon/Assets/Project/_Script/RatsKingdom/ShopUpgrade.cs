using TMPro;
using UnityEngine;

public class ShopUpgrade : MonoBehaviour
{
	public bool isWorking = true;

	[SerializeField] PlayersDick Dick;
	[SerializeField] PlayerInventary Inventary;
	[SerializeField] Auction Auction;

	[SerializeField] private TextMeshProUGUI descriptionText;
	[SerializeField] private GameObject BuyButton;

	[SerializeField] private StoreItemType SelectedType;



	readonly float[] RadiusByLevel = new float[] { 0.34f, 0.44f, 0.52f, 0.6f };
	readonly float[] CDByLevel = new float[] { 0.7f, 0.5f, 0.3f, 0.12f };
	readonly float[] DistanceByLevel = new float[] { 1.2f, 1.7f, 2.2f, 3f };
	readonly float[] CostIncreaseByLevel = new float[] { 1f, 1.5f, 2};
	readonly int[] InventorySizeByLevel = new int[] { 3, 4, 5};

	readonly int[] RadiusCosts = new int[] { 10, 40, 100};
	readonly int[] CDCosts = new int[] { 10, 40, 100 };
	readonly int[] DistanceCosts = new int[] { 10, 40, 100 };
	readonly int[] CostIncreaseCosts = new int[] { 35, 70 };
	readonly int[] InventorySizeCosts = new int[] { 30, 50 };

	private int RadiusLevel = 0;
	private int CDLevel = 0;
	private int DistanceLevel = 0;
	private int CostIncreaseLevel = 0;
	private int InventoryLevel = 0;


	private void Start()
	{
		Dick.dickColdown = CDByLevel[0];
		Dick.dickDistance = DistanceByLevel[0];
		Dick.dickRadius = RadiusByLevel[0];
		Auction.CostMultiplier = CostIncreaseByLevel[0];
		Inventary.invertorySize = InventorySizeByLevel[0];
	}


	private void OnEnable()
	{
		BuyButton.SetActive(false);
		descriptionText.text = "";
	}



	public void Select(string name, string description, StoreItemType type)
	{
		descriptionText.text = $"{description}\nСтоит {GetCostByType(type)} коробок";
		BuyButton.SetActive(true);
		SelectedType = type;
	}

	private int GetCostByType(StoreItemType type)
	{
		switch (type)
		{
			case StoreItemType.Inventory:
				return InventorySizeCosts[InventoryLevel];
			case StoreItemType.Distance:
				return DistanceCosts[DistanceLevel];
			case StoreItemType.Radius:
				return RadiusCosts[RadiusLevel];
			case StoreItemType.Cooldown:
				return CDCosts[CDLevel];
			case StoreItemType.Building:
				return 0;
			case StoreItemType.Income:
				return CostIncreaseCosts[CostIncreaseLevel];
			case StoreItemType.Inkubator:
				return 15;
		}

		return -1;
	}

	public void Buy()
	{
		switch (SelectedType)
		{
			case StoreItemType.Inventory:
				BuyInventorySize();
				break;
			case StoreItemType.Distance:
				BuyDistance();
				break;
			case StoreItemType.Radius:
				BuyRadius();
				break;
			case StoreItemType.Cooldown:
				BuyInventorySize();
				break;
			case StoreItemType.Building:
				BuyCooldown();
				break;
			case StoreItemType.Income:
				BuyCostIncrease();
				break;
			case StoreItemType.Inkubator:
				PlotMachine.Instance.SendKey("Inkubator");
				break;
		}
	}

	public void BuyRadius()
	{
		if (RadiusLevel >= RadiusCosts.Length) { return; }

		if (MoneyManager.instance.SpendCash(RadiusCosts[RadiusLevel]))
		{
			RadiusLevel++;
			Dick.dickRadius = RadiusByLevel[RadiusLevel];
		}
	}
	public void BuyCooldown()
	{
		if (CDLevel >= CDCosts.Length) { return; }

		if (MoneyManager.instance.SpendCash(CDCosts[CDLevel]))
		{
			CDLevel++;
			Dick.dickColdown = CDByLevel[CDLevel];
		}
	}
	public void BuyDistance()
	{
		if (DistanceLevel >= DistanceCosts.Length) { return; }

		if (MoneyManager.instance.SpendCash(DistanceCosts[DistanceLevel]))
		{
			DistanceLevel++;
			Dick.dickDistance = DistanceByLevel[DistanceLevel];
		}
	}

	public void BuyCostIncrease()
	{
		if (CostIncreaseLevel >= CostIncreaseCosts.Length) { return; }

		if (MoneyManager.instance.SpendCash(CostIncreaseCosts[CostIncreaseLevel]))
		{
			CostIncreaseLevel++;
			Auction.CostMultiplier = CostIncreaseByLevel[CostIncreaseLevel];
		}
	}

	public void BuyInventorySize()
	{
		if (InventoryLevel >= InventorySizeCosts.Length) { return; }

		if (MoneyManager.instance.SpendCash(InventorySizeCosts[InventoryLevel]))
		{
			InventoryLevel++;
			Inventary.invertorySize = InventorySizeByLevel[InventoryLevel];
		}
	}
}
