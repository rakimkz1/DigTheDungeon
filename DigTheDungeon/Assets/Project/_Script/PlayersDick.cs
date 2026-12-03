using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class PlayersDick : MonoBehaviour
{
    public float dickColdown = 1f;
    public float dickDistance = 3f;
    public int dickRadius = 1;
    public LayerMask dickMask;

    private Camera mainCamera;
    private bool isDickable = true;


    private void Start()
    {
        mainCamera = Camera.main;
    }
    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && isDickable)
        {
            DickHole();
            DickColdown();
        }
    }

    private async Task DickColdown()
    {
        isDickable = false;
        await Task.Delay((int)(dickColdown * 1000));
        isDickable = true;
    }

    private void DickHole()
    {
        Physics.Raycast(new Ray(mainCamera.transform.position, mainCamera.transform.forward),out RaycastHit hit, dickDistance, dickMask);
        if(hit.collider != null)
        {
            GroundView.Instance.CarveHole(hit.point, dickRadius);
        }
    }
}