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
        if (highestPoint == null ||
            lowestPoint == null ||
            dungionLevels == null ||
            dungionLevels.Count == 0)
        {
            return -1;
        }

        float highestY = Mathf.Max(
            highestPoint.position.y,
            lowestPoint.position.y);

        float lowestY = Mathf.Min(
            highestPoint.position.y,
            lowestPoint.position.y);

        if (Mathf.Approximately(highestY, lowestY))
            return -1;

        if (point.y > highestY || point.y < lowestY)
            return -1;

        float target = Mathf.InverseLerp(highestY, lowestY, point.y);

        for (int i = 0; i < dungionLevels.Count; i++)
        {
            Level level = dungionLevels[i];

            if (level == null)
                continue;

            if (target >= level.highPoint &&
                target <= level.lowPoint)
            {
                return i;
            }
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