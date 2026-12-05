using UnityEngine;
using UnityEngine.UI;

public class EscExit : MonoBehaviour
{
	public GameObject Container;
	public Image Image;
	public TipPopUp PopUp;

	public float CloseDuration = 3f;

	float time = 0;

	private void Update()
	{
		if (PopUp.isTipOpened) { return; }

		if (Input.GetKey(KeyCode.Escape))
		{
			time += Time.deltaTime;
		}
		else
		{
			time -= Time.deltaTime;
		}

		time = Mathf.Clamp(time, 0, CloseDuration);
		Image.fillAmount = time / CloseDuration;

		if (time > 0)
		{
			Container.SetActive(true);
		}
		else
		{
			Container.SetActive(false);
		}

		if (time >= CloseDuration)
		{
			Application.Quit();
		}
	}
}
