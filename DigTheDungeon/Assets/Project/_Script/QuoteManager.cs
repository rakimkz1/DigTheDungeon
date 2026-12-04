using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class QuoteManager : MonoBehaviour
{
    public List<Quote> quoteList;
    public static QuoteManager instance;

    private int placedFigure;
    public int currentQuote = 0;
    private void Awake()
    {
        instance = this;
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
