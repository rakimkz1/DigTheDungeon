using System.Collections;
using UnityEngine;


public class GroundView : MonoBehaviour
{
    public static GroundView Instance;
    public int sizeX;
    public int sizeY;
    public int SizeZ;
    public float cellSize;
    private MeshFilter meshFilter;
    private MeshCollider meshColider;

    private MarchingCubesVolume cubesVolume;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        cubesVolume = new MarchingCubesVolume(sizeX, sizeY, SizeZ, cellSize);
        meshFilter = GetComponent<MeshFilter>();
        meshColider = GetComponent<MeshCollider>();
        cubesVolume.Fill(1f);
        meshFilter.sharedMesh = cubesVolume.BuildMesh();
        meshColider.sharedMesh = meshFilter.sharedMesh;
    }

    public void CarveHole(Vector3 pos, float radius)
    {
        cubesVolume.CarveSphere(pos - transform.position, radius);
        meshFilter.sharedMesh = cubesVolume.BuildMesh();
        meshColider.sharedMesh = meshFilter.sharedMesh;
    }
    public bool IsPosInGround(Vector3 pos)
    {
        Vector3 localPos = pos - transform.position;
        float value = cubesVolume.Raw[cubesVolume.Index(Mathf.RoundToInt(localPos.x), Mathf.RoundToInt(localPos.y), Mathf.RoundToInt(localPos.z))];
        return (value > 0f) ? true : false;
    }
}