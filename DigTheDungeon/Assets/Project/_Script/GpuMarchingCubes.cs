using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Вершина, как её пишет compute shader (позиция + нормаль, 24 байта). Совпадает с struct Vertex в .compute.</summary>
[StructLayout(LayoutKind.Sequential)]
public struct GpuVertex
{
    public Vector3 position;
    public Vector3 normal;
}

/// <summary>
/// GPU-часть: хранит копию матрицы плотности в ComputeBuffer, вырезает шары прямо на GPU
/// и строит треугольники для чанков.
///
/// Как это работает:
///  1. Begin(chunks) — для каждого чанка в пачке запускается kernel March; все они пишут в один Append-буфер
///     подряд, после каждого чанка счётчик копируется в массив counts (счётчики накопительные).
///  2. Асинхронно читаем counts (несколько int) — узнаём, сколько треугольников у каждого чанка.
///  3. Асинхронно читаем ровно столько байт треугольников, сколько нужно, и отдаём каждому чанку свой кусок
///     через ChunkReady. Данные в NativeArray валидны только внутри этого вызова.
///
/// Пачек одновременно может быть несколько (batchCount), поэтому GPU не простаивает, пока ждём чтение.
/// Не потокобезопасен: вызывать только из главного потока.
/// </summary>
public sealed class GpuMarchingCubes : IDisposable
{
    const int TriangleStride = 72;  // 3 вершины * (float3 + float3) * 4 байта
    const int GroupSize = 8;        // numthreads(8,8,8) в .compute

    static readonly int DensityId = Shader.PropertyToID("_Density");
    static readonly int TriTableId = Shader.PropertyToID("_TriTable");
    static readonly int TrisId = Shader.PropertyToID("_Tris");
    static readonly int SizeId = Shader.PropertyToID("_Size");
    static readonly int IsoId = Shader.PropertyToID("_Iso");
    static readonly int ClosedId = Shader.PropertyToID("_Closed");
    static readonly int CellSizeId = Shader.PropertyToID("_CellSize");
    static readonly int RegionMinId = Shader.PropertyToID("_RegionMin");
    static readonly int RegionCountId = Shader.PropertyToID("_RegionCount");
    static readonly int OriginCellId = Shader.PropertyToID("_OriginCell");
    static readonly int CarveCenterId = Shader.PropertyToID("_CarveCenter");
    static readonly int CarveRadiusId = Shader.PropertyToID("_CarveRadius");
    static readonly int CarveMinId = Shader.PropertyToID("_CarveMin");
    static readonly int CarveCountId = Shader.PropertyToID("_CarveCount");
    static readonly int CarveAddId = Shader.PropertyToID("_CarveAdd");

    sealed class Batch
    {
        public ComputeBuffer triangles;   // Append-буфер, вмещает capacity треугольников на всю пачку
        public ComputeBuffer counts;      // накопительные счётчики по чанкам пачки
        public readonly List<GroundChunk> chunks = new List<GroundChunk>();
        public int[] cumulative;          // накопительное число треугольников (только для принятых чанков)
        public int readyChunks;           // сколько первых чанков пачки уместилось в буфер
        public bool busy;
        public Action<AsyncGPUReadbackRequest> onCounts;
        public Action<AsyncGPUReadbackRequest> onData;
    }

    /// <summary>Чанк готов. vertices — по 3 вершины на треугольник; пустой/не созданный массив = у чанка нет поверхности.</summary>
    public Action<GroundChunk, NativeArray<GpuVertex>> ChunkReady;

    /// <summary>Чанк не удалось построить в этой пачке (ошибка чтения или не влез в буфер) — его надо поставить в очередь снова.</summary>
    public Action<GroundChunk> ChunkRetry;

    readonly ComputeShader shader;
    readonly MarchingCubesVolume volume;
    readonly int kMarch;
    readonly int kCarve;
    readonly int maxChunksPerBatch;
    readonly int capacity;
    readonly ComputeBuffer density;
    readonly ComputeBuffer triTable;
    readonly Batch[] batches;
    NativeArray<int> sequential;
    bool disposed;

    /// <summary>0, 1, 2, ... — готовый индексный буфер для меша из "супа треугольников" (вершины не разделяются).</summary>
    public NativeArray<int> SequentialIndices { get { return sequential; } }

    public int MaxChunksPerBatch { get { return maxChunksPerBatch; } }

    public bool HasFreeBatch
    {
        get
        {
            for (int i = 0; i < batches.Length; i++)
                if (!batches[i].busy) return true;
            return false;
        }
    }

    public GpuMarchingCubes(ComputeShader shader, MarchingCubesVolume volume,
                            int batchCount, int chunksPerBatch, int trianglesPerBatch)
    {
        this.shader = shader;
        this.volume = volume;
        maxChunksPerBatch = Mathf.Max(1, chunksPerBatch);
        capacity = Mathf.Max(1024, trianglesPerBatch);
        kMarch = shader.FindKernel("March");
        kCarve = shader.FindKernel("Carve");

        density = new ComputeBuffer(volume.Raw.Length, sizeof(float));
        triTable = new ComputeBuffer(256 * 16, sizeof(int));
        triTable.SetData(MarchingCubesTables.BuildFlatTable());

        batches = new Batch[Mathf.Max(1, batchCount)];
        for (int i = 0; i < batches.Length; i++)
        {
            var b = new Batch();
            b.triangles = new ComputeBuffer(capacity, TriangleStride, ComputeBufferType.Append);
            b.counts = new ComputeBuffer(maxChunksPerBatch, sizeof(int), ComputeBufferType.Raw);
            b.cumulative = new int[maxChunksPerBatch];
            b.onCounts = req => OnCounts(b, req);
            b.onData = req => OnData(b, req);
            batches[i] = b;
        }

        sequential = new NativeArray<int>(capacity * 3, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        for (int i = 0; i < sequential.Length; i++) sequential[i] = i;

        UploadAll();
    }

    /// <summary>Заливает всю матрицу с CPU на GPU. Нужно после Fill / загрузки сохранения / генерации мира.</summary>
    public void UploadAll()
    {
        density.SetData(volume.Raw);
    }

    /// <summary>
    /// Повторяет на GPU то же вырезание (или добавление) шара, что CarveSphere/AddSphere сделали на CPU.
    /// center и radius — в локальных единицах объёма; box — область, которую вернул CPU-метод.
    /// </summary>
    public void ApplySphere(Vector3 center, float radius, BoundsInt box, bool carve)
    {
        float cs = volume.CellSize;
        shader.SetBuffer(kCarve, DensityId, density);
        shader.SetVector(CarveCenterId, center / cs);
        shader.SetFloat(CarveRadiusId, radius / cs);
        shader.SetFloat(IsoId, volume.IsoLevel);
        shader.SetInts(SizeId, volume.SizeX, volume.SizeY, volume.SizeZ);
        shader.SetInts(CarveMinId, box.xMin, box.yMin, box.zMin);
        shader.SetInts(CarveCountId, box.size.x, box.size.y, box.size.z);
        shader.SetInt(CarveAddId, carve ? 0 : 1);
        shader.Dispatch(kCarve, CeilDiv(box.size.x), CeilDiv(box.size.y), CeilDiv(box.size.z));
    }

    /// <summary>Запускает пачку чанков (не больше MaxChunksPerBatch). Вызывать только при HasFreeBatch.</summary>
    public void Begin(List<GroundChunk> chunks)
    {
        Batch b = null;
        for (int i = 0; i < batches.Length; i++)
        {
            if (!batches[i].busy) { b = batches[i]; break; }
        }
        if (b == null || chunks.Count == 0 || chunks.Count > maxChunksPerBatch)
            throw new InvalidOperationException("GpuMarchingCubes.Begin: нет свободной пачки или неверный размер списка.");

        b.busy = true;
        b.chunks.Clear();
        b.chunks.AddRange(chunks);

        shader.SetBuffer(kMarch, DensityId, density);
        shader.SetBuffer(kMarch, TriTableId, triTable);
        shader.SetBuffer(kMarch, TrisId, b.triangles);
        shader.SetInts(SizeId, volume.SizeX, volume.SizeY, volume.SizeZ);
        shader.SetFloat(IsoId, volume.IsoLevel);
        shader.SetInt(ClosedId, volume.CloseBoundaries ? 1 : 0);
        shader.SetFloat(CellSizeId, volume.CellSize);

        b.triangles.SetCounterValue(0);
        for (int i = 0; i < chunks.Count; i++)
        {
            GroundChunk c = chunks[i];
            shader.SetInts(RegionMinId, c.regionMin.x, c.regionMin.y, c.regionMin.z);
            shader.SetInts(RegionCountId, c.regionCount.x, c.regionCount.y, c.regionCount.z);
            shader.SetInts(OriginCellId, c.cellMin.x, c.cellMin.y, c.cellMin.z);
            shader.Dispatch(kMarch, CeilDiv(c.regionCount.x), CeilDiv(c.regionCount.y), CeilDiv(c.regionCount.z));

            // Счётчик Append-буфера не сбрасываем — он накопительный: i-й чанк занимает [counts[i-1], counts[i]).
            ComputeBuffer.CopyCount(b.triangles, b.counts, i * sizeof(int));
        }

        AsyncGPUReadback.Request(b.counts, chunks.Count * sizeof(int), 0, b.onCounts);
    }

    void OnCounts(Batch b, AsyncGPUReadbackRequest req)
    {
        if (disposed) return;

        int n = b.chunks.Count;
        if (req.hasError)
        {
            for (int i = 0; i < n; i++) Retry(b.chunks[i]);
            Release(b);
            return;
        }

        NativeArray<int> data = req.GetData<int>();
        int ok = 0;
        for (int i = 0; i < n; i++)
        {
            int cum = data[i];
            if (cum > capacity)
            {
                if (i == 0)
                {
                    // Один чанк больше всего буфера — строим обрезанным, иначе он никогда не построится.
                    Debug.LogWarning("GroundView: чанк не влез в буфер треугольников, увеличьте maxTrianglesPerBatch или уменьшите chunkSize.");
                    b.cumulative[0] = capacity;
                    ok = 1;
                }
                break;   // всё, что после переполнения, — недостоверно, этих чанков перестроим в другой пачке
            }
            b.cumulative[i] = cum;
            ok = i + 1;
        }

        for (int i = ok; i < n; i++) Retry(b.chunks[i]);
        b.readyChunks = ok;

        int total = ok > 0 ? b.cumulative[ok - 1] : 0;
        if (total == 0)
        {
            // У всех принятых чанков нет поверхности — второе чтение не нужно.
            try
            {
                for (int i = 0; i < ok; i++) Deliver(b.chunks[i], default(NativeArray<GpuVertex>));
            }
            finally { Release(b); }
            return;
        }

        AsyncGPUReadback.Request(b.triangles, total * TriangleStride, 0, b.onData);
    }

    void OnData(Batch b, AsyncGPUReadbackRequest req)
    {
        if (disposed) return;

        int ok = b.readyChunks;
        if (req.hasError)
        {
            for (int i = 0; i < ok; i++) Retry(b.chunks[i]);
            Release(b);
            return;
        }

        try
        {
            NativeArray<GpuVertex> all = req.GetData<GpuVertex>();
            int startTri = 0;
            for (int i = 0; i < ok; i++)
            {
                int endTri = b.cumulative[i];
                int triCount = endTri - startTri;
                NativeArray<GpuVertex> slice = triCount > 0
                    ? all.GetSubArray(startTri * 3, triCount * 3)
                    : default(NativeArray<GpuVertex>);
                Deliver(b.chunks[i], slice);
                startTri = endTri;
            }
        }
        finally { Release(b); }
    }

    void Deliver(GroundChunk chunk, NativeArray<GpuVertex> vertices)
    {
        if (ChunkReady != null) ChunkReady(chunk, vertices);
    }

    void Retry(GroundChunk chunk)
    {
        if (ChunkRetry != null) ChunkRetry(chunk);
    }

    static void Release(Batch b)
    {
        b.chunks.Clear();
        b.busy = false;
    }

    static int CeilDiv(int value)
    {
        return Mathf.Max(1, (value + GroupSize - 1) / GroupSize);
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;

        // Буферы нельзя освобождать, пока по ним идёт асинхронное чтение.
        AsyncGPUReadback.WaitAllRequests();

        for (int i = 0; i < batches.Length; i++)
        {
            batches[i].triangles.Release();
            batches[i].counts.Release();
        }
        density.Release();
        triTable.Release();
        if (sequential.IsCreated) sequential.Dispose();
    }
}
