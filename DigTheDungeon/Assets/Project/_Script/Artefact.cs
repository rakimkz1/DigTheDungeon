using System;
using System.Collections;
using UnityEngine;

public class Artefact : MonoBehaviour, IInteractable
{
    public Transform[] points;
    public float cost;
    public float carveThroushold;

    public void Interact()
    {
        CheckThrousHold();
    }

    private void CheckThrousHold()
    {
        int count = 0;
        for(int i = 0; i < points.Length; i++)
        {
            if (!GroundView.Instance.IsPosInGround(points[i].position))
                count++;
        }
        //if(count / points.Length >= carveThroushold)


    }
}