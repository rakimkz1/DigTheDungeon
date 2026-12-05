using System;
using System.Collections.Generic;
using UnityEngine;

public class ArtefactGenerateManager : MonoBehaviour
{
    public int sizeX;
    public int sizeY;
    public int SizeZ;
    public float cellSize;
    public List<ArtefactDate> artefact1Level = new();
    public List<ArtefactDate> artefact2Level = new();
    public List<ArtefactDate> arterfact3Level = new();
    public List<ArtefactDate> arterfact4Level = new();
    public List<int> artefactNumber;
    public int artefactMaxCount;
    public int artefactMinCount;
    public AnimationCurve costCurve;
    public AnimationCurve countCurve;
    public List<Transform> ArtefactsPosition;

    public static ArtefactGenerateManager instance;

    private int artefactCount;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        artefactCount = UnityEngine.Random.Range(artefactMinCount, artefactMaxCount);
        GenerateArtefacts();
    }

    private void GenerateArtefacts()
    {
        for(int i = 0; i < artefactNumber.Count; i++)
        {
            Vector2 range = DunguenLevelManager.instance.GetLevelRange(i);
            for(int j = 0; j < artefactNumber[i]; j++)
            {
                Vector3 localPosition = new(UnityEngine.Random.Range(0f, sizeX) * cellSize, UnityEngine.Random.Range(range.x, range.y) + sizeY * cellSize, UnityEngine.Random.Range(0f, SizeZ) * cellSize);
                GameObject target = Instantiate(GetRandomArtefact(i), transform.TransformPoint(localPosition), Quaternion.LookRotation(UnityEngine.Random.onUnitSphere), transform);
                ArtefactsPosition.Add(target.transform);
            }
        }
    }

    private GameObject GetRandomArtefact(int i)
    {
        if (i == 0)
            return artefact1Level[UnityEngine.Random.Range(0, artefact1Level.Count - 1)].ArtefactPrefab;
        if (i == 1)
            return artefact2Level[UnityEngine.Random.Range(0, artefact2Level.Count - 1)].ArtefactPrefab;
        if (i == 2)
            return arterfact3Level[UnityEngine.Random.Range(0, arterfact3Level.Count - 1)].ArtefactPrefab;
        return arterfact4Level[UnityEngine.Random.Range(0, arterfact4Level.Count - 1)].ArtefactPrefab;
    }

    public Transform GetClosestArtefact(Vector3 pos)
    {
        float min = float.MaxValue;
        for (int i = 0; i < ArtefactsPosition.Count; i++)
        {
            min = Mathf.Min(min, (ArtefactsPosition[i].position - pos).sqrMagnitude);
        }
        for(int i = 0; i < ArtefactsPosition.Count; i++)
        {
            if ((ArtefactsPosition[i].position - pos).sqrMagnitude == min)
                return ArtefactsPosition[i];
        }
        return ArtefactsPosition[0];
    }
}
[Serializable]
public class ArtefactDate
{
    public GameObject ArtefactPrefab;
}