using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class PlotMachine : MonoBehaviour
{
	public static PlotMachine Instance { get; private set; }

	public GameObject ShopInteraction;
	public GameObject ShopSign;
	public GameObject StartParticle;

	public PlayerToolSwitcher toolSwitcher;

	public Button AuctionToShop;
	public Button AuctionToBack;


	public string[] Keys = new string[] { "Shovel", "Fluger", "GetThing", "Auction", "Sell", "ShopEntry", "GetTheHighLevel" };

	public int CurrentStageIndex = 0;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		_ = PlotTimeLine();
	}


	public void GoNext(string Key)
	{
		if (Keys[CurrentStageIndex] == Key)
		{
			CurrentStageIndex++;
		}
	}

	[ContextMenu("GoNext")]
	public void GoNextCheat()
	{
		CurrentStageIndex++;
	}

	public async UniTask PlotTimeLine()
	{
		ShopInteraction.SetActive(false);
		ShopSign.SetActive(false);

		toolSwitcher.isCanShovel = false;
		toolSwitcher.isCanFluger = false;

		await UniTask.WaitUntil(() => CurrentStageIndex == 1);

		toolSwitcher.isCanShovel = true;
		toolSwitcher.ToShovel();
		StartParticle.SetActive(false);
		// Monologue 1

		await UniTask.WaitUntil(() => CurrentStageIndex == 2);

		toolSwitcher.isCanFluger = true;
		toolSwitcher.ToFluger();
		// Monologue 2

		await UniTask.WaitUntil(() => CurrentStageIndex == 3);

		ShopInteraction.SetActive(true);
		ShopSign.SetActive(true);

		// SetActive True Shop
		// Show Tip Images for Shovel and for Fluger 

		await UniTask.WaitUntil(() => CurrentStageIndex == 4);

		AuctionToShop.enabled = false;
		AuctionToBack.enabled = false;

		// Show Tip Images for Auction
		// Monologue (Мне только надо выбрать самую выгодную для меня цену, иначе они сами примут решение.)

		await UniTask.WaitUntil(() => CurrentStageIndex == 5);

		AuctionToShop.enabled = true;

		// Monologue (Тут вроде также есть магазинчик где я могла бы что то купить)

		await UniTask.WaitUntil(() => CurrentStageIndex == 6);

		// Скорее пока он не пришел, мне нужно создать свое подземелье крепость!


		await UniTask.WaitUntil(() => CurrentStageIndex == 7);

		// Монолог вместе с экраном позказки
	}

}
