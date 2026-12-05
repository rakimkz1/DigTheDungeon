using System;
using System.Collections.Generic;
using UnityEngine;

public class DunguenLevelManager : MonoBehaviour
{
    public Transform highestPoint;
    public Transform lowestPoint;

    public Transform ScalePanelAppearPoint;
    public GameObject ScalerPanel;
    public Transform ScaleLowPoint;
    public Transform ScaleHighPoint;
    public Transform ScalePointer;
    public List<Level> dungionLevels;
    public Transform playerPos;
    public static DunguenLevelManager instance;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        Vector3 pos = playerPos.position;
        if(pos.y < ScalePanelAppearPoint.position.y)
        {
            ShowScalePanel();
        }
        else
        {
            CloseScalePanel();
        }
    }

    private void CloseScalePanel()
    {
        ScalerPanel.SetActive(false);
    }

    private void ShowScalePanel()
    {
        ScalerPanel.SetActive(true);
        float target = Mathf.InverseLerp(highestPoint.position.y, lowestPoint.position.y, playerPos.position.y);
        ScalePointer.position = Vector3.Lerp(ScaleLowPoint.position, ScaleHighPoint.position, target);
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
    public Vector2 GetLevelRange(int level)
    {
        float min = Vector3.Lerp(highestPoint.position, lowestPoint.position, 1 - dungionLevels[level].lowPoint).y;
        float max = Vector3.Lerp(highestPoint.position, lowestPoint.position, 1 - dungionLevels[level].highPoint).y;
        return new Vector2(min, max);
    }

    [Serializable]
    public class Level
    {
        public float highPoint;// 0-1
        public float lowPoint;// 0-1
        public float diggingHardness;
    }
}