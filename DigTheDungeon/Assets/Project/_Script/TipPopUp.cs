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
	public GameObject currentTip;
	public int currentTipIndex;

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

	public void OpenTip(GameObject tip)
	{
		if (tip == null) return;

		if (currentTip != null)
		{
			Destroy(currentTip);
		}

		transform.DOLocalMove(OpenedPos, 0.6f).SetEase(Ease.OutBack);
		isTipOpened = true;

		CloseTip.gameObject.SetActive(true);
		NextTip.gameObject.SetActive(false);

		currentTip = Instantiate(tip, Content);
	}

	public void CloseOrNext()
	{
		currentTipIndex++;

		if (currentTip != null)
		{
			Destroy(currentTip);
		}

		if (currentTipIndex >= Tips.Length)
		{
			transform.DOLocalMove(ClosedPos, 0.6f).SetEase(Ease.OutBack);
			isTipOpened = false;

			
			return;
		}


		//Tips[currentTipIndex].gameObject.SetActive(true);
	}
}
