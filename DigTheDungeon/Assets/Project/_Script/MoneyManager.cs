using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public int moneyCount;
    public TextMeshProUGUI moneyCountText;
    public static MoneyManager instance;
    private void Awake()
    {
        instance = this;
    }
    public void AddMoney(int cash)
    {
        moneyCount += cash;
        ShowCashCount();
    }

    public bool SpendCash(int cash)
    {
        if(moneyCount >= cash)
        {
            moneyCount -= cash;
            ShowCashCount();
            return true;
        }
        return false;
    }
    public void ShowCashCount()
    {
        moneyCountText.text = moneyCount.ToString();
    }
}