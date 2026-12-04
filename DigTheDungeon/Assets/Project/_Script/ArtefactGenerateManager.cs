using System;
using System.Collections.Generic;
using UnityEngine;

public class ArtefactGenerateManager : MonoBehaviour
{
    public int sizeX;
    public int sizeY;
    public int SizeZ;
    public float cellSize;
    public List<ArtefactDate> artefactDates = new();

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
        if (artefactCount <= 0 || artefactDates == null || artefactDates.Count == 0)
            return;

        int curveSamples = Mathf.Max(2, sizeY);
        float[] heightWeights = new float[curveSamples];
        float totalWeight = 0f;

        for (int i = 0; i < curveSamples; i++)
        {
            float height = curveSamples == 1 ? 0f : (float)i / (curveSamples - 1);
            float weight = countCurve == null ? 1f : Mathf.Max(0f, countCurve.Evaluate(height));

            heightWeights[i] = weight;
            totalWeight += weight;
        }

        for (int i = 0; i < artefactCount; i++)
        {
            int heightIndex = 0;
            if (totalWeight > 0f)
            {
                float randomWeight = UnityEngine.Random.value * totalWeight;
                for (int j = 0; j < heightWeights.Length; j++)
                {
                    randomWeight -= heightWeights[j];
                    if (randomWeight <= 0f)
                    {
                        heightIndex = j;
                        break;
                    }
                }
            }
            else
            {
                heightIndex = UnityEngine.Random.Range(0, curveSamples);
            }

            float normalizedHeight = curveSamples == 1
                ? 0f
                : (float)heightIndex / (curveSamples - 1);
            float height = normalizedHeight * sizeY;
            float targetCost = costCurve == null ? 0f : costCurve.Evaluate(normalizedHeight);

            ArtefactDate selectedArtefact = null;
            float closestCostDifference = float.MaxValue;
            foreach (ArtefactDate artefact in artefactDates)
            {
                if (artefact == null || artefact.ArtefactPrefab == null)
                    continue;

                float costDifference = Mathf.Abs(artefact.cost - targetCost);
                if (selectedArtefact == null || costDifference < closestCostDifference)
                {
                    selectedArtefact = artefact;
                    closestCostDifference = costDifference;
                }
            }

            if (selectedArtefact == null)
                continue;

            Vector3 localPosition = new(UnityEngine.Random.Range(0f, sizeX) * cellSize,height * cellSize,UnityEngine.Random.Range(0f, SizeZ) * cellSize);

            GameObject target = Instantiate(selectedArtefact.ArtefactPrefab,transform.TransformPoint(localPosition),Quaternion.identity,transform);
            ArtefactsPosition.Add(target.transform);
        }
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
    public float cost;
}