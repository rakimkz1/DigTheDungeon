using DG.Tweening;
using UnityEngine;

public class RatsKingdom : MonoBehaviour
{
	public Transform kingdom;
	public Transform auction;
	public Transform shop;
	public HUD hud;


	private bool isDoing = false;


	private void Start()
	{
		kingdom.gameObject.SetActive(false);
		auction.gameObject.SetActive(false);
		shop.gameObject.SetActive(false);
	}


	[ContextMenu("Show")]
	public void Show()
	{
		if (isDoing) return;

		Cursor.lockState = CursorLockMode.None;
        kingdom.localScale = Vector3.zero;

		auction.transform.position = Vector3.zero;
		shop.transform.position = Vector3.left * 2120;

		kingdom.gameObject.SetActive(true);
		auction.gameObject.SetActive(true);
		shop.gameObject.SetActive(false);

		hud.Hide();

		PlotMachine.Instance.SendKey("Auction");

		isDoing = true;
		kingdom.DOScale(1, 0.6f).SetEase(Ease.InOutBack).OnComplete(() => isDoing = false);
	}

	[ContextMenu("Hide")]
	public void Hide()
	{
		if (isDoing) return;

		Cursor.lockState = CursorLockMode.Locked;
        isDoing = true;
		kingdom.DOScale(0, 0.6f).SetEase(Ease.InOutBack).OnComplete(() => { kingdom.gameObject.SetActive(false); isDoing = false; });
		hud.Show();
	}


	public void ToShop()
	{
		if (isDoing) return;

		PlotMachine.Instance.SendKey("ShopEntry");

		//hud.Show();

		shop.gameObject.SetActive(true);
		isDoing = true;
		auction.DOMoveX(-2120+960, 0.6f).SetEase(Ease.OutBack).OnComplete(() => auction.gameObject.SetActive(false));
		shop.DOMoveX(960, 0.6f).SetEase(Ease.OutBack).OnComplete(() => isDoing = false);
	}

	public void ToAuction()
	{
		if (isDoing) return;

		auction.gameObject.SetActive(true);
		isDoing = true;
		shop.DOMoveX(2120+960, 0.6f).SetEase(Ease.OutBack).OnComplete(() => shop.gameObject.SetActive(false));
		auction.DOMoveX(960, 0.6f).SetEase(Ease.OutBack).OnComplete(() => isDoing = false);
	}
}
