using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Разрушаемая земля: матрица плотности (MarchingCubesVolume) разбита на чанки.
/// При копании перестраиваются только затронутые чанки, меш строится на GPU (compute shader),
/// коллайдеры запекаются в фоновом потоке. Публичный API прежний: CarveHole(...) и IsPosInGround(...).
///
/// Объекты чанков создаются как дочерние объекты этого GameObject (только для непустых чанков).
/// MeshFilter / MeshCollider на самом GroundView больше не нужны.
/// </summary>
public class GroundView : MonoBehaviour
{
    public static GroundView Instance;

    [Header("Размер матрицы (в точках)")]
    public int sizeX;
    public int sizeY;
    public int SizeZ;
    public float cellSize;

    [Header("Чанки")]
    [Tooltip("Размер чанка в ячейках по каждой оси. 16–32 — разумный диапазон.")]
    public int chunkSize = 32;
    [Tooltip("Материал чанков. Если пусто — берётся материал MeshRenderer с этого объекта.")]
    public Material material;

    [Header("GPU (Compute Shader)")]
    public bool useComputeShader = true;
    [Tooltip("MarchingCubes.compute. Если не назначен — ищется в Resources по имени \"MarchingCubes\".")]
    public ComputeShader marchingCubesShader;
    [Tooltip("Сколько пачек чанков может одновременно ждать чтения с GPU.")]
    public int batchesInFlight = 3;
    [Tooltip("Сколько чанков строится за один заход.")]
    public int chunksPerBatch = 16;
    [Tooltip("Размер буфера треугольников на одну пачку (72 байта на треугольник).")]
    public int maxTrianglesPerBatch = 131072;

    [Header("Коллайдеры")]
    [Tooltip("Запекать MeshCollider в фоновом потоке (Physics.BakeMesh), чтобы не было просадки кадра.")]
    public bool asyncColliderBake = true;

    [Header("CPU-режим (если compute shader недоступен или выключен)")]
    public int cpuChunksPerFrame = 4;

    static readonly VertexAttributeDescriptor[] VertexLayout =
    {
        new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
    };

    MarchingCubesVolume volume;
    GpuMarchingCubes gpu;
    GroundChunk[] chunks;
    Vector3Int grid;
    Material chunkMaterial;

    readonly List<GroundChunk> dirty = new List<GroundChunk>();
    readonly List<GroundChunk> batchScratch = new List<GroundChunk>();
    readonly List<GroundChunk> baking = new List<GroundChunk>();

    public MarchingCubesVolume Volume { get { return volume; } }
    public Material ChunkMaterial { get { return chunkMaterial; } }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        chunkSize = Mathf.Max(4, chunkSize);

        volume = new MarchingCubesVolume(sizeX, sizeY, SizeZ, cellSize);
        volume.Fill(1f);

        chunkMaterial = material;
        if (chunkMaterial == null)
        {
            MeshRenderer own = GetComponent<MeshRenderer>();
            if (own != null) chunkMaterial = own.sharedMaterial;
        }

        BuildChunkGrid();

        if (useComputeShader) TryCreateGpu();
        RebuildAll();

        // CPU-режим строит стартовый мир сразу, как раньше; GPU-режим достраивает его за несколько кадров.
        if (gpu == null) PumpCpu(int.MaxValue);
    }

    private void Update()
    {
        if (volume == null) return;

        if (gpu != null) PumpGpu();
        else PumpCpu(cpuChunksPerFrame);

        PollBakes();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;

        if (gpu != null)
        {
            gpu.Dispose();
            gpu = null;
        }
        if (chunks != null)
        {
            for (int i = 0; i < chunks.Length; i++) chunks[i].Dispose();
        }
    }

    // ------------------------------------------------------------------
    //  Публичный API
    // ------------------------------------------------------------------

    public void CarveHole(Vector3 pos, float radius)
    {
        Edit(pos, radius, true);
    }

    /// <summary>Обратная операция: насыпает шар земли.</summary>
    public void AddGround(Vector3 pos, float radius)
    {
        Edit(pos, radius, false);
    }

    public bool IsPosInGround(Vector3 pos)
    {
        // Точка матрицы (x, y, z) лежит в локальной позиции (x, y, z) * cellSize, поэтому делим на cellSize.
        Vector3 local = (pos - transform.position) / cellSize;
        int x = Mathf.RoundToInt(local.x);
        int y = Mathf.RoundToInt(local.y);
        int z = Mathf.RoundToInt(local.z);
        if (!volume.InBounds(x, y, z)) return false;

        // Чтобы совпадало с видимой поверхностью точно, можно сравнивать с volume.IsoLevel вместо 0.
        return volume.Raw[volume.Index(x, y, z)] > 0.7f;
    }

    /// <summary>Перестроить весь мир (после ручной записи в Volume.Raw / Fill / загрузки сохранения).</summary>
    public void RebuildAll()
    {
        if (gpu != null) gpu.UploadAll();
        for (int i = 0; i < chunks.Length; i++) MarkDirty(chunks[i]);
    }

    // ------------------------------------------------------------------
    //  Редактирование и очередь перестроения
    // ------------------------------------------------------------------

    void Edit(Vector3 pos, float radius, bool carve)
    {
        Vector3 local = pos - transform.position;

        BoundsInt box = carve ? volume.CarveSphere(local, radius) : volume.AddSphere(local, radius);
        if (box.size.x <= 0 || box.size.y <= 0 || box.size.z <= 0) return;   // шар вне матрицы

        if (gpu != null) gpu.ApplySphere(local, radius, box, carve);
        MarkDirty(box);
    }

    void MarkDirty(BoundsInt cells)
    {
        int x0 = ChunkIndex(cells.xMin, grid.x), x1 = ChunkIndex(cells.xMax - 1, grid.x);
        int y0 = ChunkIndex(cells.yMin, grid.y), y1 = ChunkIndex(cells.yMax - 1, grid.y);
        int z0 = ChunkIndex(cells.zMin, grid.z), z1 = ChunkIndex(cells.zMax - 1, grid.z);

        for (int z = z0; z <= z1; z++)
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    MarkDirty(chunks[x + grid.x * (y + grid.y * z)]);
    }

    int ChunkIndex(int cell, int count)
    {
        if (cell < 0) return 0;
        return Mathf.Min(cell / chunkSize, count - 1);
    }

    void MarkDirty(GroundChunk chunk)
    {
        if (chunk.queued) return;
        chunk.queued = true;
        dirty.Add(chunk);
    }

    void BuildChunkGrid()
    {
        int cellsX = volume.SizeX - 1, cellsY = volume.SizeY - 1, cellsZ = volume.SizeZ - 1;
        grid = new Vector3Int(
            Mathf.CeilToInt(cellsX / (float)chunkSize),
            Mathf.CeilToInt(cellsY / (float)chunkSize),
            Mathf.CeilToInt(cellsZ / (float)chunkSize));

        chunks = new GroundChunk[grid.x * grid.y * grid.z];
        for (int z = 0; z < grid.z; z++)
            for (int y = 0; y < grid.y; y++)
                for (int x = 0; x < grid.x; x++)
                {
                    var min = new Vector3Int(x * chunkSize, y * chunkSize, z * chunkSize);
                    var count = new Vector3Int(
                        Mathf.Min(chunkSize, cellsX - min.x),
                        Mathf.Min(chunkSize, cellsY - min.y),
                        Mathf.Min(chunkSize, cellsZ - min.z));
                    chunks[x + grid.x * (y + grid.y * z)] =
                        new GroundChunk(this, new Vector3Int(x, y, z), grid, min, count);
                }
    }

    // ------------------------------------------------------------------
    //  GPU-путь
    // ------------------------------------------------------------------

    bool TryCreateGpu()
    {
        if (!SystemInfo.supportsComputeShaders || !SystemInfo.supportsAsyncGPUReadback)
        {
            Debug.LogWarning("GroundView: compute shader или AsyncGPUReadback не поддерживается, используется CPU-режим.");
            return false;
        }

        if (marchingCubesShader == null)
            marchingCubesShader = Resources.Load<ComputeShader>("MarchingCubes");
        if (marchingCubesShader == null)
        {
            Debug.LogWarning("GroundView: не назначен MarchingCubes.compute, используется CPU-режим.");
            return false;
        }

        gpu = new GpuMarchingCubes(marchingCubesShader, volume, batchesInFlight, chunksPerBatch, maxTrianglesPerBatch);
        gpu.ChunkReady = OnGpuChunkReady;
        gpu.ChunkRetry = OnGpuChunkRetry;
        return true;
    }

    void PumpGpu()
    {
        int limit = gpu.MaxChunksPerBatch;

        while (dirty.Count > 0 && gpu.HasFreeBatch)
        {
            batchScratch.Clear();

            // Чанк, который уже считается на GPU, ждёт: его результат может прийти позже нового.
            for (int i = 0; i < dirty.Count && batchScratch.Count < limit;)
            {
                GroundChunk c = dirty[i];
                if (c.inFlight) { i++; continue; }

                dirty.RemoveAt(i);
                c.queued = false;
                c.inFlight = true;
                batchScratch.Add(c);
            }

            if (batchScratch.Count == 0) break;
            gpu.Begin(batchScratch);
        }
    }

    void OnGpuChunkReady(GroundChunk chunk, NativeArray<GpuVertex> vertices)
    {
        chunk.inFlight = false;

        if (!vertices.IsCreated || vertices.Length == 0)
        {
            chunk.ApplyMesh(null, false);
            return;
        }

        int n = vertices.Length;
        const MeshUpdateFlags flags = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;

        // Новый Mesh на каждую перестройку: старый может ещё запекаться в фоне, трогать его нельзя.
        var mesh = new Mesh { name = "GroundChunk" };
        mesh.SetVertexBufferParams(n, VertexLayout);
        mesh.SetVertexBufferData(vertices, 0, 0, n, 0, flags);
        mesh.SetIndexBufferParams(n, IndexFormat.UInt32);
        mesh.SetIndexBufferData(gpu.SequentialIndices, 0, 0, n, flags);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, n, MeshTopology.Triangles), flags);
        mesh.bounds = chunk.localBounds;

        chunk.ApplyMesh(mesh, asyncColliderBake);
    }

    void OnGpuChunkRetry(GroundChunk chunk)
    {
        chunk.inFlight = false;
        if (chunk.queued) return;

        chunk.queued = true;
        dirty.Insert(0, chunk);   // в начало, чтобы чанк, не влезший в прошлую пачку, попал в следующую первым
    }

    // ------------------------------------------------------------------
    //  CPU-путь (запасной)
    // ------------------------------------------------------------------

    void PumpCpu(int budget)
    {
        while (budget-- > 0 && dirty.Count > 0)
        {
            GroundChunk c = dirty[0];
            dirty.RemoveAt(0);
            c.queued = false;

            var mesh = new Mesh { name = "GroundChunk" };
            volume.BuildMesh(mesh, c.cellMin, c.cellCount);

            if (mesh.vertexCount == 0)
            {
                Destroy(mesh);
                c.ApplyMesh(null, false);
            }
            else
            {
                c.ApplyMesh(mesh, asyncColliderBake);
            }
        }
    }

    // ------------------------------------------------------------------
    //  Фоновое запекание коллайдеров
    // ------------------------------------------------------------------

    internal void RegisterBake(GroundChunk chunk)
    {
        baking.Add(chunk);
    }

    void PollBakes()
    {
        for (int i = baking.Count - 1; i >= 0; i--)
        {
            if (baking[i].TryFinishBake()) baking.RemoveAt(i);
        }
    }
}

struct BakeMeshJob : IJob
{
    public int meshId;

    public void Execute()
    {
        Physics.BakeMesh(meshId, false);
    }
}

/// <summary>Один чанк земли: область ячеек + (лениво создаваемый) объект с MeshFilter / MeshRenderer / MeshCollider.</summary>
public sealed class GroundChunk
{
    public readonly Vector3Int index;
    /// <summary>Первая ячейка чанка; объект чанка стоит в позиции cellMin * cellSize.</summary>
    public readonly Vector3Int cellMin;
    /// <summary>Сколько ячеек чанк "обслуживает" без учёта замыкающих.</summary>
    public readonly Vector3Int cellCount;
    /// <summary>Фактическая область построения: у края матрицы расширена на замыкающую ячейку (CloseBoundaries).</summary>
    public readonly Vector3Int regionMin;
    public readonly Vector3Int regionCount;
    /// <summary>Границы меша в локальных координатах чанка.</summary>
    public readonly Bounds localBounds;

    public bool queued;
    public bool inFlight;

    readonly GroundView owner;
    GameObject go;
    MeshFilter meshFilter;
    MeshRenderer meshRenderer;
    MeshCollider meshCollider;

    Mesh visual;          // меш, который сейчас рисуется
    Mesh colliderMesh;    // меш, который сейчас в коллайдере (может быть старее visual, пока запекается новый)
    bool bakePending;
    JobHandle bakeHandle;

    public GroundChunk(GroundView owner, Vector3Int index, Vector3Int grid, Vector3Int cellMin, Vector3Int cellCount)
    {
        this.owner = owner;
        this.index = index;
        this.cellMin = cellMin;
        this.cellCount = cellCount;

        Vector3Int lo = cellMin;
        Vector3Int hi = cellMin + cellCount;
        if (owner.Volume.CloseBoundaries)
        {
            // Крайние чанки забирают замыкающие ячейки за краем матрицы — как в MarchingCubesVolume.ClampRegion.
            if (index.x == 0) lo.x -= 1;
            if (index.y == 0) lo.y -= 1;
            if (index.z == 0) lo.z -= 1;
            if (index.x == grid.x - 1) hi.x += 1;
            if (index.y == grid.y - 1) hi.y += 1;
            if (index.z == grid.z - 1) hi.z += 1;
        }
        regionMin = lo;
        regionCount = hi - lo;

        float cs = owner.Volume.CellSize;
        Vector3 size = new Vector3(regionCount.x, regionCount.y, regionCount.z) * cs;
        Vector3 min = new Vector3(lo.x - cellMin.x, lo.y - cellMin.y, lo.z - cellMin.z) * cs;
        localBounds = new Bounds(min + size * 0.5f, size);
    }

    /// <summary>
    /// Ставит новый меш чанку. null — у чанка больше нет поверхности (объект выключается).
    /// Визуально меш появляется сразу, коллайдер переключается, когда закончится запекание.
    /// </summary>
    public void ApplyMesh(Mesh mesh, bool asyncBake)
    {
        // Запекание предыдущего меша уже не нужно, но дождаться его надо, прежде чем его уничтожать.
        if (bakePending)
        {
            bakeHandle.Complete();
            bakePending = false;
        }

        Mesh old = visual;
        visual = mesh;

        if (mesh == null)
        {
            if (go != null)
            {
                meshFilter.sharedMesh = null;
                meshCollider.sharedMesh = null;
                go.SetActive(false);
            }
            DestroyMesh(old);
            if (colliderMesh != old) DestroyMesh(colliderMesh);
            colliderMesh = null;
            return;
        }

        EnsureObject();
        go.SetActive(true);
        meshFilter.sharedMesh = mesh;
        if (old != null && old != colliderMesh) DestroyMesh(old);

        if (asyncBake)
        {
            bakeHandle = new BakeMeshJob { meshId = mesh.GetInstanceID() }.Schedule();
            bakePending = true;
            JobHandle.ScheduleBatchedJobs();
            owner.RegisterBake(this);
        }
        else
        {
            SetCollider(mesh);
        }
    }

    /// <summary>Вызывается каждый кадр, пока идёт запекание. true — запекание закончено (или его не было).</summary>
    public bool TryFinishBake()
    {
        if (!bakePending) return true;
        if (!bakeHandle.IsCompleted) return false;

        bakeHandle.Complete();
        bakePending = false;
        if (visual != null) SetCollider(visual);
        return true;
    }

    public void Dispose()
    {
        if (bakePending)
        {
            bakeHandle.Complete();
            bakePending = false;
        }
        if (go != null)
        {
            meshFilter.sharedMesh = null;
            meshCollider.sharedMesh = null;
        }
        DestroyMesh(visual);
        if (colliderMesh != visual) DestroyMesh(colliderMesh);
        visual = null;
        colliderMesh = null;
    }

    void SetCollider(Mesh mesh)
    {
        Mesh prev = colliderMesh;
        meshCollider.sharedMesh = mesh;
        colliderMesh = mesh;
        if (prev != null && prev != mesh && prev != visual) DestroyMesh(prev);
    }

    void EnsureObject()
    {
        if (go != null) return;

        go = new GameObject("Chunk " + index.x + "," + index.y + "," + index.z,
                            typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
        Transform t = go.transform;
        t.SetParent(owner.transform, false);
        t.localPosition = owner.Volume.CellToLocal(cellMin);

        go.layer = owner.gameObject.layer;
        go.tag = owner.gameObject.tag;

        meshFilter = go.GetComponent<MeshFilter>();
        meshRenderer = go.GetComponent<MeshRenderer>();
        meshCollider = go.GetComponent<MeshCollider>();
        meshRenderer.sharedMaterial = owner.ChunkMaterial;
    }

    static void DestroyMesh(Mesh mesh)
    {
        if (mesh != null) Object.Destroy(mesh);
    }
}
