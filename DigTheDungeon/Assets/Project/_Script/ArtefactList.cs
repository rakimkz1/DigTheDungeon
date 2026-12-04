using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ArtefactList", menuName = "ScriptableObjects/ArtefactList", order = 1)]
public class ArtefactList : ScriptableObject
{
    public List<ArtefactSprite> artefactSprites = new List<ArtefactSprite>();

    public ArtefactSprite GetSpriteByItemType(ItemType itemType)
    {
        foreach (var artefactSprite in artefactSprites)
        {
            if (artefactSprite.itemType == itemType)
            {
                return artefactSprite;
            }
        }
        return null;
    }

    [Serializable]
    public class ArtefactSprite
    {
        public ItemType itemType;
        public Sprite sprite;
        public int cost;
    }
}