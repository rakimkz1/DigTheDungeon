using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PlayerInventary : MonoBehaviour
{
    public int invertorySize;
    public List<ItemType> invetoryItem;
    public List<GameObject> invetoryPanels;
    public List<Image> invetoryPanelImage;

    public ArtefactSpriteList so_spriteList;
    public static PlayerInventary instance;
    private int currentItemNumber = 0;


    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        invetoryItem = new List<ItemType>();
        for(int  i = 0; i < invertorySize; i++)
        {
            invetoryItem.Add(ItemType.Null);
           
        }
    }

    public bool AddItem(ItemType item)
    {
        if (currentItemNumber == invertorySize)
            return false;

        for (int i = 0; i < invertorySize; i++)
        {
            if (invetoryItem[i] == ItemType.Null)
            {
                invetoryItem[i] = item;
                ShowItem(i);
                currentItemNumber++;
                return true;
            }
        }
        return false;
    }
    public void ShowItem(int index)
    {
        invetoryPanels[index].SetActive(true);
        invetoryPanels[index].transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).From(Vector3.zero);
        invetoryPanelImage[index].sprite = so_spriteList.GetSpriteByItemType(invetoryItem[index]);
    }
    public void HideItem(int index)
    {
        invetoryPanels[index].SetActive(false);
    }
}
