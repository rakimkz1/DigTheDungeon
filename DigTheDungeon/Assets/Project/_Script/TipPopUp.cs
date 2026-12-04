using DG.Tweening;
using TMPro;
using UnityEngine;

public class TipPopUp : MonoBehaviour
{
	public Transform Content;

	public Vector3 ClosedPos;
	public Vector3 OpenedPos;

	[SerializeField] private TextMeshProUGUI CloseTip, NextTip;

	public GameObject[] Tips;
	public int currentTip;

	public bool isTipOpened = false;

	private void Start()
	{
		transform.localPosition = ClosedPos;
	}

	private void Update()
	{
		if (isTipOpened)
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				CloseOrNext();
			}
		}
	}

	public void OpenTip(GameObject[] tips)
	{
		if (tips == null || tips.Length == 0) return;

		transform.DOLocalMove(OpenedPos, 0.6f).SetEase(Ease.OutBack);
		isTipOpened = true;

		if (tips.Length > 1)
		{
			CloseTip.gameObject.SetActive(false);
			NextTip.gameObject.SetActive(true);
		}
		else
		{
			CloseTip.gameObject.SetActive(true);
			NextTip.gameObject.SetActive(false);
		}

	}

	public void CloseOrNext()
	{
		currentTip++;

		if (currentTip >= Tips.Length)
		{
			transform.DOLocalMove(ClosedPos, 0.6f).SetEase(Ease.OutBack);
			isTipOpened = false;
			return;
		}

		Tips[currentTip - 1].gameObject.SetActive(false);
		Tips[currentTip].gameObject.SetActive(true);

	}
}
