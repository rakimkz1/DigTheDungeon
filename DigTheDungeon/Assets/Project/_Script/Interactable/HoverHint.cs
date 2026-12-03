using TMPro;
using UnityEngine;

public class HoverHint : MonoBehaviour
{
	public TextMeshProUGUI text;

	public void Hint(string hint)
	{
		text.text = hint;
	}
	public void Hide()
	{
		text.text = "";
	}
}
