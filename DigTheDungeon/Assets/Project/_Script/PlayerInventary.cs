using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayerInventary : MonoBehaviour
{
    public int invertorySize;
    public List<GameObject> invetoryPanels;
    public List<Image> invetoryPanelImage;

    public ArtefactList so_spriteList;
    public static PlayerInventary instance;
    private int currentItemNumber = 0;  

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        if(ItemStorage.items == null || ItemStorage.items.Count == 0)
        {
            ItemStorage.items = new List<ItemType>();
            for(int  i = 0; i < invertorySize; i++)
            {
                ItemStorage.items.Add(ItemType.Null);
            }
        }
    }
    public bool IsFull()
    {
        return currentItemNumber == invertorySize;
    }

    public bool AddItem(ItemType item)
    {
        if (currentItemNumber == invertorySize)
            return false;

        for (int i = 0; i < invertorySize; i++)
        {
            if (ItemStorage.items[i] == ItemType.Null)
            {
                ItemStorage.items[i] = item;
                ShowItem(i);
                currentItemNumber++;
                return true;
            }
        }
        return false;
    }
    public void RemoveAll()
    {
        for(int i = 0; i < ItemStorage.items.Count; i++)
        {
            ItemStorage.items[i] = ItemType.Null;
            HideItem(i);
        }
        currentItemNumber = 0;
    }
    public void ShowItem(int index)
    {
        invetoryPanels[index].SetActive(true);
        invetoryPanels[index].transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).From(Vector3.zero);
        invetoryPanelImage[index].sprite = so_spriteList.GetSpriteByItemType(ItemStorage.items[index]).sprite;  
    }
    public void HideItem(int index)
    {
        invetoryPanels[index].SetActive(false);
    }
}
public static class ItemStorage 
{
    public static List<ItemType> items = new();
}
