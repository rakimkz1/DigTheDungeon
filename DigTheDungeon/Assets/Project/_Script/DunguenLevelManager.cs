using System;
using System.Collections.Generic;
using UnityEngine;


public class DunguenLevelManager : MonoBehaviour
{
    public Transform highestPoint;
    public Transform lowestPoint;

    public List<Level> dungionLevels;
    public static DunguenLevelManager instance;

    private void Awake()
    {
        instance = this;
    }

    public int GetDungeonLevelOnPoint(Vector3 point)
    {
        if (point.y > highestPoint.position.y || point.y < lowestPoint.position.y)
            return -1;
        float target = Mathf.InverseLerp(highestPoint.position.y, lowestPoint.position.y, point.y);

        for(int i = 0; i < dungionLevels.Count; i++)
        {
            if (dungionLevels[i].lowPoint < target && dungionLevels[i].highPoint > target)
                return (dungionLevels.Count - 1) - i;
        }
        return -1;
    }

    [Serializable]
    public class Level
    {
        public float highPoint;// 0-1
        public float lowPoint;// 0-1
        public float diggingHardness;
    }
}