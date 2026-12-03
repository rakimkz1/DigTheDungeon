using System;
using System.Collections;
using UnityEngine;

public class PlayersDick : MonoBehaviour
{
    public float dickColdown = 1f;
    public float dickDistance = 3f;
    public int dickRadius = 1;

    private bool isDickable = true;
    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && isDickable)
        {
            DickHole();
        }
    }

    private void DickHole()
    {
        throw new NotImplementedException();
    }
}