using System;
using System.Collections.Generic;
using UnityEngine;


public class Seller : MonoBehaviour, IInteractable
{
    public List<Price> priceList;
    public void Interact()
    {
        List<ItemType> items = PlayerInventary.instance.invetoryItem;

        for(int i = 0; i < items.Count; i++)
        {
            int price = GetPrice(items[i]);
            MoneyManager.instance.AddMoney(price);
        }
    }

    private int GetPrice(ItemType itemType)
    {
        for(int i = 0; i < priceList.Count; i++)
        {
            if (priceList[i].type == itemType)
            {
                return priceList[i].price;
            }
        }
        return -10000;
    }

    [Serializable]
    public struct Price {
        public ItemType type;
        public int price;
    }
}