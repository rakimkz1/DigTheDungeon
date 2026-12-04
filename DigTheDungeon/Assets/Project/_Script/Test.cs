using UnityEngine;

public class Test : MonoBehaviour
{
    private void Update()
    {
        Debug.Log(GroundView.Instance.IsPosInGround(transform.position));
    }
}
