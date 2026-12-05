using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class PlotMachine : MonoBehaviour
{
	public static PlotMachine Instance { get; private set; }

	public GameObject ShopInteraction;
	public GameObject ShopSign;
	public GameObject StartParticle;
	public GameObject InkubatorButton;
	public GameObject Inkubator;
	public GameObject OtherShopSlots;
	public PlayersDick dick;
	public GameObject QuotePanel;

	public PlayerToolSwitcher toolSwitcher;
	public CharacterMonologue characterMonologue;
	public TipPopUp PopUp;

	public Button AuctionToShop;
	public Button AuctionToBack;


	private string[] Keys = new string[] { "Shovel", "Fluger", "GetThing", "Auction", "Sell", "ShopEntry", "MoneyEnough", "Inkubator", "Monster", "QuotaEnd", "Monster", "QuotaEnd", "QuotaEnd", "QuotaEnd" };
	public GameObject[] Tips;

	public int CurrentStageIndex = 0;
	public int TipIndex = 0;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		_ = PlotTimeLine();
	}


	public void SendKey(string Key)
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
		// Начало

		characterMonologue.PlayAudio(0);

		ShopInteraction.SetActive(false);
		ShopSign.SetActive(false);
		InkubatorButton.SetActive(true);
		OtherShopSlots.SetActive(false);
		Inkubator.SetActive(false);
		dick.enabled = false;
		QuotePanel.SetActive(false);

		toolSwitcher.isCanShovel = false;
		toolSwitcher.isCanFluger = false;

		int needInd = 0;
		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Подняла лопату

		dick.enabled = true;
		toolSwitcher.isCanShovel = true;
		toolSwitcher.ToShovel();
		StartParticle.SetActive(false);

		characterMonologue.PlayAudio(1, () =>characterMonologue.PlayAudio(2) );
		// Monologue 1

		PopUp.OpenTip(Tips[TipIndex++]);

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Подняла Флюгер

		toolSwitcher.isCanFluger = true;
		toolSwitcher.ToFluger();
		characterMonologue.PlayAudio(3);
		// Monologue 2

		PopUp.OpenTip(Tips[TipIndex++]);

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Нашла что то

		ShopInteraction.SetActive(true);
		ShopSign.SetActive(true);
		characterMonologue.PlayAudio(4);

		// SetActive True Shop
		// Show Tip Images for Shovel and for Fluger 

		PopUp.OpenTip(Tips[TipIndex++]);

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Зашла в аукцион

		AuctionToShop.gameObject.SetActive(false);
		AuctionToBack.gameObject.SetActive(false);

		PopUp.OpenTip(Tips[TipIndex++]);

		characterMonologue.PlayAudio(5);
		// Show Tip Images for Auction
		// Monologue (Мне только надо выбрать самую выгодную для меня цену, иначе они сами примут решение.)

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Продала находку	

		AuctionToShop.gameObject.SetActive(true);

		characterMonologue.PlayAudio(6);
		// Monologue (Тут вроде также есть магазинчик где я могла бы что то купить)

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Зашла в Магазин

		AuctionToBack.gameObject.SetActive(true);
		PopUp.OpenTip(Tips[TipIndex++]);

		if (MoneyStorage.moneyCount >= 15)
		{
			CurrentStageIndex++;
		}

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Деньги собрались для Инкубатора 15

		characterMonologue.PlayAudio(7);

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Купили Инкубатор

		InkubatorButton.SetActive(false);
		Inkubator.SetActive(true);
		OtherShopSlots.SetActive(true);
		PopUp.OpenTip(Tips[TipIndex++]);
		AuctionToBack.onClick.Invoke();
		QuotePanel.SetActive(true);

		characterMonologue.PlayAudio(8, () => characterMonologue.PlayAudio(9));

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Когда собрала первого картонного монстра:


		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Когда собрала всех монстров:

		PopUp.OpenTip(Tips[TipIndex++]);




		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Когда купила первого картонного Огра:


		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Когда выполнила квоту: 

		characterMonologue.PlayAudio(10);

		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Когда выполнила квоту: 

		characterMonologue.PlayAudio(11);


		needInd++;
		await UniTask.WaitUntil(() => CurrentStageIndex == needInd); // Когда девочка отнесла картонную принцессу в глубокую нору:

	}

}
