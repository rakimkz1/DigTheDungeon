using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerInventary : MonoBehaviour
{
    public int invertorySize;
    public List<ItemType> invetoryItem;

    public static PlayerInventary instance;
    private int currentItemNumber = 0;


    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        invetoryItem = new List<ItemType>(invertorySize);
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