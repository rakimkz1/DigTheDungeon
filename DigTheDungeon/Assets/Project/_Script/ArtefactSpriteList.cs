using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ArtefactSpriteList", menuName = "ScriptableObjects/ArtefactSpriteList", order = 1)]
public class ArtefactSpriteList : ScriptableObject
{
    public List<ArtefactSprite> artefactSprites = new List<ArtefactSprite>();

    public Sprite GetSpriteByItemType(ItemType itemType)
    {
        foreach (var artefactSprite in artefactSprites)
        {
            if (artefactSprite.itemType == itemType)
            {
                return artefactSprite.sprite;
            }
        }
        return null;
    }

    [Serializable]
    public class ArtefactSprite
    {
        public ItemType itemType;
        public Sprite sprite;
    }
}