using Assets.Scripts;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Auction : MonoBehaviour
{
	public float CoolDown;
	public List<Auctioneer> AuctioneerList;
	public List<Slot> Slots;
	public Image CdBar;

	public Transform BackButton;
	public Transform ShopButton;
	public GameObject StartAuctionButton;

	public AuctionSlots AuctionSlots;
	public float CostMultiplier;

	public bool isAuctioning;

	public bool cancellWaiting = false;

	public static Auction instance;
	public ArtefactList artefactList;

	public AudioData preparingSound;

	public AudioData sucessSound;

    private void Awake()
    {
        instance = this;
    }

    private void OnEnable()
	{
		CdBar.fillAmount = 0;
        SetSlot();
        if (Slots.Count == 0) return;

        foreach (Slot slot in Slots)
        {
            AuctionSlots.AddSlot(slot);
        }

		StartAuctionButton.SetActive(true);
        Slots.Clear();
    }

    [ContextMenu("StartAuction")]
	public void StartAuction()
	{
		if (AuctionSlots.slots.Count == 0) return;

		_ = AuctionLoop();
	}

    private void SetSlot()
    {
        for(int i = 0; i < ItemStorage.items.Count; i++)
        {
			Debug.Log(ItemStorage.items[i].ToString());
            if (ItemStorage.items[i] != ItemType.Null)
            {
				var slot = artefactList.GetSpriteByItemType(ItemStorage.items[i]);
                Slots.Add(new Slot(slot.cost, slot.itemType, slot.sprite));
                ItemStorage.items[i] = ItemType.Null;
            }
        }
    }

    [ContextMenu("Sale")]
	public void Sold()
	{
		bool isContinue = AuctionSlots.ReleaseLastSlot();
	}


	public void BuySlot(int price)
	{
		MoneyManager.instance.AddMoney(price);

		Debug.Log("BuyingSlot");
		cancellWaiting = true;
		AudioManager.instance.PlayOneShoot(sucessSound);
	}


	public async UniTask AuctionLoop()
	{
		BackButton.DOLocalMoveY(-750, 0.4f).SetEase(Ease.InBack);
		ShopButton.DOLocalMoveX(1437, 0.6f).SetEase(Ease.InBack);

		isAuctioning = true;

		bool isDone = false;
		while (!isDone)
		{
			List<Auctioneer> auctioneers = GetRandomAuctioneers(AuctioneerList, 8);

			AudioManager.instance.PlayOneShoot(preparingSound);

			foreach (Auctioneer a in auctioneers)
			{
				a.GetPrice((int)(AuctionSlots.slots[0].valuable * CostMultiplier));
			}
			float t = 0;

			while (true)
			{
				t += Time.deltaTime / CoolDown;
				t = Mathf.Clamp01(t);

				CdBar.fillAmount = 1 - t;

				if (t == 1)
				{
					auctioneers[0].BuySlot();
				}

				if (cancellWaiting)
				{
					Debug.Log("cancellWaiting");
					cancellWaiting = false;

					bool isContinue = AuctionSlots.ReleaseLastSlot();
					if (!isContinue)
					{
						isDone = true;
					}

					foreach (var a in auctioneers)
					{
						a.SitDawn();
					}

					break;
				}
				await UniTask.Yield();
			}

		}
		CdBar.fillAmount = 0;
		isAuctioning = false;

		PlotMachine.Instance.SendKey("Sell");

		BackButton.DOLocalMoveY(-453, 0.4f).SetEase(Ease.OutBack);
		ShopButton.DOLocalMoveX(657, 0.6f).SetEase(Ease.OutBack);
	}


	private List<Auctioneer> GetRandomAuctioneers(List<Auctioneer> source, int count)
	{
		List<Auctioneer> pool = new List<Auctioneer>(source);
		List<Auctioneer> result = new List<Auctioneer>();

		count = Mathf.Min(count, pool.Count);

		for (int i = 0; i < count; i++)
		{
			int ind = UnityEngine.Random.Range(0, pool.Count);

			result.Add(pool[ind]);
			pool.RemoveAt(ind);
		}

		return result;
	}
}


[Serializable]
public class Slot
{
	public int valuable;
	public ItemType itemType;
	public Sprite sprite;

    public Slot(int valuable, ItemType itemType, Sprite sprite)
    {
        this.valuable = valuable;
        this.itemType = itemType;
        this.sprite = sprite;
    }
}

