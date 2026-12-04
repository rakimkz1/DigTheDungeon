using DG.Tweening;
using TMPro;
using UnityEngine;

public class Auctioneer : MonoBehaviour
{
	public Transform Sign;
	public TextMeshProUGUI SignText;
	public Auction Auction;

	public float maxScale = 1.8f;
	public float minScale = 0.4f;
	public int Price;

	private Vector3 initPos;


	private void Awake()
	{
		initPos = transform.position;
	}

	public int GetPrice(int valuable)
	{
		int price = Random.Range(Mathf.RoundToInt(valuable * minScale), Mathf.RoundToInt(valuable * maxScale));
		price = Mathf.Max(price, 1);
		Price = price;

		SignText.text = price.ToString();

		Sign.DOKill();
		Sign.localPosition = Vector3.zero;
		Sign.gameObject.SetActive(true);

		Sign.DOMoveY(initPos.y + 60, 1).SetEase(Ease.OutElastic).OnComplete(() => { Sign.DOLocalMoveY(5, 1).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo); });

		return price;
	}

	public void SitDawn()
	{
		Sign.DOKill();

		Sign.DOMoveY(initPos.y, 1).SetEase(Ease.OutElastic).OnComplete(() => Sign.gameObject.SetActive(false));
	}

	public void BuySlot()
	{
		Auction.BuySlot(Price);
		//SitDawn();
	}
}