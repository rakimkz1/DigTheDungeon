using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuoteManager : MonoBehaviour
{
    public List<Quote> quoteList;
    public static QuoteManager instance;
    public TextMeshProUGUI quoteLevel;
    public TextMeshProUGUI quoteText;
    public string[] quoteContent;

    private int placedFigure;
    public int currentQuote = 0;
    private void Awake()
    {
        instance = this;
        ShowQuoteContent();
    }

    private void ShowQuoteContent()
    {
        quoteText.text = quoteContent[currentQuote] + $" {placedFigure} / {quoteList[currentQuote].count}";
        quoteLevel.text = (currentQuote + 1).ToString();
    }

    public void PlaceFigure(CardanFigurType type)
    {
        if (quoteList[currentQuote].type == type)
        {
            placedFigure++;
            if(placedFigure == quoteList[currentQuote].count)
            {
                CompleteQuote();
            }
        }
    }

    private void CompleteQuote()
    {
        currentQuote++;
        PlotMachine.Instance.SendKey("QuotaEnd");

        if(currentQuote == quoteList.Count)
        {
            GameOver();
        }
    }

    private void GameOver()
    {

    }
}
[Serializable]
public class Quote
{
    public CardanFigurType type;
    public int count;
}
