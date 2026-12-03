using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PlayerInventary : MonoBehaviour
{
    public int invertorySize;
    public List<ItemType> invetoryItem;
    public List<GameObject> invetoryPanels;
    public List<Image> invetoryPanelImage;

    public static PlayerInventary instance;
    private int currentItemNumber = 0;


    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        invetoryItem = new List<ItemType>(invertorySize);
        for(int i = 0; i < invertorySize; i++)
        {
            invetoryPanels[i].SetActive(true);
        }
    }

    public bool AddItem(ItemType item)
    {
        if (currentItemNumber == invertorySize)
            return false;

        for (int i = 0; i < invetoryItem.Count; i++)
        {
            if (invetoryItem[i] == null)
            {
                invetoryItem[i] = item;
                currentItemNumber++;
                return true;
            }
        }
        return false;
    }
}
public enum ItemType
{
    Artefact1
}