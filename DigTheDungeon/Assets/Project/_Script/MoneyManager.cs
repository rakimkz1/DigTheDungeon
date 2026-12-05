using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public TextMeshProUGUI moneyCountText;
    public static MoneyManager instance;

    private bool isMarked = false;
    private void Awake()
    {
        instance = this;
        MoneyStorage.moneyCount = 100000;
        ShowCashCount();
    }
    public void AddMoney(int cash)
    {
        MoneyStorage.moneyCount += cash;
        ShowCashCount();

        if (MoneyStorage.moneyCount >= 15 && !isMarked)
        {
			isMarked = true;
            PlotMachine.Instance.SendKey("MoneyEnough");
		}
        else if (MoneyStorage.moneyCount < 15 && isMarked)
		{
			isMarked = false;
		}
    }

    public bool SpendCash(int cash)
    {
        if(MoneyStorage.moneyCount >= cash)
        {
            MoneyStorage.moneyCount -= cash;
            ShowCashCount();
            return true;
        }
        return false;
    }
    public void ShowCashCount()
    {
        moneyCountText.text = MoneyStorage.moneyCount.ToString();
    }
}
public static class MoneyStorage
{
    public static int moneyCount = 0;
}