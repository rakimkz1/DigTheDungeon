using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public TextMeshProUGUI moneyCountText;
    public static MoneyManager instance;
    private void Awake()
    {
        instance = this;
    }
    public void AddMoney(int cash)
    {
        MoneyStorage.moneyCount += cash;
        ShowCashCount();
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