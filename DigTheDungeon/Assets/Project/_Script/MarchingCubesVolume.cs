using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Marching Cubes без визуализации: хранит 3D-матрицу плотности и по запросу строит из неё Mesh.
///
/// Соглашения:
///  • 0 = воздух, 1 = земля. Поверхность проходит там, где плотность пересекает IsoLevel (по умолчанию 0.5).
///  • Точка матрицы (x, y, z) лежит в локальной позиции (x, y, z) * CellSize.
///  • Это обычный класс (не MonoBehaviour): создаёшь через new и кладёшь результат в любой MeshFilter / MeshCollider.
///  • Не потокобезопасен (внутри переиспользуются буферы): один экземпляр — один поток.
///
/// Пример:
///   var vol = new MarchingCubesVolume(64, 32, 64, 0.25f);
///   vol.Fill((x, y, z) => y < 20 ? 1f : 0f);                  // ровная земля
///   meshFilter.sharedMesh = vol.BuildMesh();
///
///   // копаем:
///   vol.CarveSphere(transform.InverseTransformPoint(hit.point), 0.8f);
///   vol.BuildMesh(meshFilter.sharedMesh);                       // перестроить в тот же Mesh
///   meshCollider.sharedMesh = meshFilter.sharedMesh;            // обновить коллайдер
///
/// Чанки (для больших миров): CarveSphere возвращает область ячеек, которую надо перестроить.
/// Для каждого затронутого чанка вызываешь BuildMesh(chunkMesh, chunkMin, chunkSize), а объект чанка
/// ставишь в localPosition = vol.CellToLocal(chunkMin). Нормали считаются по всей матрице, поэтому швов нет.
/// </summary>
public class MarchingCubesVolume
{
    public const float Air = 0f;
    public const float Solid = 1f;

    /// <summary>Размер матрицы в точках (значениях плотности) по осям.</summary>
    public readonly int SizeX, SizeY, SizeZ;

    /// <summary>Порог поверхности: плотность >= IsoLevel считается землёй.</summary>
    public float IsoLevel = 0.5f;

    /// <summary>Расстояние между соседними точками матрицы в локальных единицах.</summary>
    public float CellSize = 1f;

    /// <summary>
    /// true — за краем матрицы считается воздух, и меш замыкается (у блока земли будут стенки и дно).
    /// false — по краям матрицы меш остаётся открытым.
    /// </summary>
    public bool CloseBoundaries = true;

    readonly float[] data;

    // Буферы переиспользуются между вызовами, чтобы не создавать мусор при частых перестройках.
    readonly List<Vector3> vertices = new List<Vector3>(4096);
    readonly List<Vector3> normals = new List<Vector3>(4096);
    readonly List<int> triangles = new List<int>(16384);
    readonly float[] corner = new float[8];
    int[] edgeCache = new int[0];

    // Состояние текущего прохода (регион, для которого построен edgeCache).
    int regionX, regionY, regionZ, cacheW, cacheH;
    Vector3 meshOrigin;

    public MarchingCubesVolume(int sizeX, int sizeY, int sizeZ, float cellSize = 1f)
    {
        if (sizeX < 2 || sizeY < 2 || sizeZ < 2)
            throw new ArgumentException("Минимальный размер матрицы — 2x2x2.");

        SizeX = sizeX;
        SizeY = sizeY;
        SizeZ = sizeZ;
        CellSize = cellSize;
        data = new float[sizeX * sizeY * sizeZ];
    }

    // ------------------------------------------------------------------
    //  Матрица
    // ------------------------------------------------------------------

    public float this[int x, int y, int z]
    {
        get { return data[x + SizeX * (y + SizeY * z)]; }
        set { data[x + SizeX * (y + SizeY * z)] = value; }
    }

    /// <summary>Плоский массив данных, индекс = x + SizeX * (y + SizeY * z). Для быстрой записи вручную.</summary>
    public float[] Raw { get { return data; } }

    public int Index(int x, int y, int z) { return x + SizeX * (y + SizeY * z); }

    public bool InBounds(int x, int y, int z)
    {
        return x >= 0 && y >= 0 && z >= 0 && x < SizeX && y < SizeY && z < SizeZ;
    }

    public void Fill(float value)
    {
        for (int i = 0; i < data.Length; i++) data[i] = value;
    }

    public void Fill(Func<int, int, int, float> f)
    {
        int i = 0;
        for (int z = 0; z < SizeZ; z++)
            for (int y = 0; y < SizeY; y++)
                for (int x = 0; x < SizeX; x++)
                    data[i++] = f(x, y, z);
    }

    /// <summary>Копирует готовую матрицу src[x, y, z] (берётся пересечение размеров).</summary>
    public void CopyFrom(float[,,] src)
    {
        int sx = Mathf.Min(SizeX, src.GetLength(0));
        int sy = Mathf.Min(SizeY, src.GetLength(1));
        int sz = Mathf.Min(SizeZ, src.GetLength(2));
        for (int z = 0; z < sz; z++)
            for (int y = 0; y < sy; y++)
                for (int x = 0; x < sx; x++)
                    data[x + SizeX * (y + SizeY * z)] = src[x, y, z];
    }

    /// <summary>Позиция начала ячейки в локальных координатах (для расстановки чанков).</summary>
    public Vector3 CellToLocal(Vector3Int cell) { return (Vector3)cell * CellSize; }

    // ------------------------------------------------------------------
    //  Редактирование (копание)
    // ------------------------------------------------------------------

    /// <summary>
    /// Вырезает шар. center и radius — в локальных единицах объёма (тех же, что CellSize).
    /// Возвращает область ячеек (position + size), меш которой изменился: её надо перестроить.
    /// </summary>
    public BoundsInt CarveSphere(Vector3 center, float radius)
    {
        return ApplySphere(center, radius, true);
    }

    /// <summary>Добавляет шар земли (обратная операция к CarveSphere). Возвращает область ячеек для перестройки.</summary>
    public BoundsInt AddSphere(Vector3 center, float radius)
    {
        return ApplySphere(center, radius, false);
    }

    BoundsInt ApplySphere(Vector3 center, float radius, bool carve)
    {
        Vector3 c = center / CellSize;
        float r = radius / CellSize;
        float reach = r + 1f;

        int minX = Mathf.Max(0, Mathf.FloorToInt(c.x - reach));
        int minY = Mathf.Max(0, Mathf.FloorToInt(c.y - reach));
        int minZ = Mathf.Max(0, Mathf.FloorToInt(c.z - reach));
        int maxX = Mathf.Min(SizeX - 1, Mathf.CeilToInt(c.x + reach));
        int maxY = Mathf.Min(SizeY - 1, Mathf.CeilToInt(c.y + reach));
        int maxZ = Mathf.Min(SizeZ - 1, Mathf.CeilToInt(c.z + reach));
        if (minX > maxX || minY > maxY || minZ > maxZ) return new BoundsInt();

        float iso = IsoLevel;
        for (int z = minZ; z <= maxZ; z++)
        {
            float dz = z - c.z;
            for (int y = minY; y <= maxY; y++)
            {
                float dy = y - c.y;
                int i = minX + SizeX * (y + SizeY * z);
                for (int x = minX; x <= maxX; x++, i++)
                {
                    float dx = x - c.x;
                    float d = Mathf.Sqrt(dx * dx + dy * dy + dz * dz);

                    // Поле шара с наклоном 1 на ячейку: поверхность ровно на расстоянии r, плавный переход
                    // (поэтому края ямы гладкие, а не ступеньками по сетке).
                    if (carve)
                    {
                        float s = Mathf.Clamp01(iso + (d - r));
                        if (s < data[i]) data[i] = s;
                    }
                    else
                    {
                        float s = Mathf.Clamp01(iso - (d - r));
                        if (s > data[i]) data[i] = s;
                    }
                }
            }
        }

        // Изменённые точки влияют на ячейки вокруг них (+1 на нормали, считающиеся по соседям).
        return new BoundsInt(minX - 2, minY - 2, minZ - 2,
                             maxX - minX + 4, maxY - minY + 4, maxZ - minZ + 4);
    }

    // ------------------------------------------------------------------
    //  Построение меша
    // ------------------------------------------------------------------

    /// <summary>Строит новый Mesh из всей матрицы. Вершины — в локальных координатах объёма.</summary>
    public Mesh BuildMesh()
    {
        var mesh = new Mesh { name = "MarchingCubesMesh" };
        mesh.MarkDynamic();
        BuildMesh(mesh);
        return mesh;
    }

    /// <summary>Перестраивает существующий Mesh из всей матрицы (без аллокаций Mesh).</summary>
    public void BuildMesh(Mesh mesh)
    {
        int x0 = 0, y0 = 0, z0 = 0, x1 = SizeX - 1, y1 = SizeY - 1, z1 = SizeZ - 1;
        if (CloseBoundaries) { x0 = y0 = z0 = -1; x1 = SizeX; y1 = SizeY; z1 = SizeZ; }
        Build(mesh, x0, y0, z0, x1, y1, z1, Vector3.zero);
    }

    /// <summary>
    /// Строит меш только для части матрицы — для чанка. cellMin/cellCount — в ячейках
    /// (ячейка (i,j,k) лежит между точками (i,j,k) и (i+1,j+1,k+1)). Делите диапазон [0, Size-1) на чанки.
    /// Вершины считаются относительно CellToLocal(cellMin): объект чанка ставьте в эту позицию.
    /// Чанк на краю матрицы сам забирает замыкающие ячейки, если включён CloseBoundaries.
    /// </summary>
    public void BuildMesh(Mesh mesh, Vector3Int cellMin, Vector3Int cellCount)
    {
        int x0 = cellMin.x, x1 = cellMin.x + cellCount.x;
        int y0 = cellMin.y, y1 = cellMin.y + cellCount.y;
        int z0 = cellMin.z, z1 = cellMin.z + cellCount.z;
        ClampRegion(ref x0, ref x1, SizeX);
        ClampRegion(ref y0, ref y1, SizeY);
        ClampRegion(ref z0, ref z1, SizeZ);
        Build(mesh, x0, y0, z0, x1, y1, z1, CellToLocal(cellMin));
    }

    void ClampRegion(ref int lo, ref int hi, int size)
    {
        if (hi <= lo) { lo = hi = 0; return; }

        if (CloseBoundaries)
        {
            if (lo <= 0) lo = -1;           // крайняя ячейка за матрицей (воздух) принадлежит первому чанку
            if (hi >= size - 1) hi = size;  // и последнему
            lo = Mathf.Max(lo, -1);
            hi = Mathf.Min(hi, size);
        }
        else
        {
            lo = Mathf.Max(lo, 0);
            hi = Mathf.Min(hi, size - 1);
        }
    }

    void Build(Mesh mesh, int x0, int y0, int z0, int x1, int y1, int z1, Vector3 origin)
    {
        vertices.Clear();
        normals.Clear();
        triangles.Clear();

        int nx = x1 - x0, ny = y1 - y0, nz = z1 - z0;
        if (nx > 0 && ny > 0 && nz > 0)
        {
            regionX = x0; regionY = y0; regionZ = z0;
            cacheW = nx + 1;
            cacheH = ny + 1;
            meshOrigin = origin;

            // Кэш вершин по рёбрам сетки: 3 ребра (X, Y, Z) на каждую точку. 0 = пусто, иначе индекс + 1.
            int cacheSize = cacheW * cacheH * (nz + 1) * 3;
            if (edgeCache.Length < cacheSize) edgeCache = new int[cacheSize];
            else Array.Clear(edgeCache, 0, cacheSize);

            March(x0, y0, z0, x1, y1, z1);
        }

        mesh.Clear();
        mesh.indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetTriangles(triangles, 0, false);
        mesh.RecalculateBounds();
    }

    void March(int x0, int y0, int z0, int x1, int y1, int z1)
    {
        float iso = IsoLevel;
        int strideY = SizeX;
        int strideZ = SizeX * SizeY;
        float[] c = corner;

        for (int z = z0; z < z1; z++)
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    // Углы ячейки в порядке классической таблицы (Paul Bourke):
                    // 0:(0,0,0) 1:(1,0,0) 2:(1,1,0) 3:(0,1,0) 4:(0,0,1) 5:(1,0,1) 6:(1,1,1) 7:(0,1,1)
                    if (x >= 0 && y >= 0 && z >= 0 && x < SizeX - 1 && y < SizeY - 1 && z < SizeZ - 1)
                    {
                        int i = x + strideY * y + strideZ * z;
                        c[0] = data[i]; c[1] = data[i + 1];
                        c[3] = data[i + strideY]; c[2] = data[i + strideY + 1];
                        i += strideZ;
                        c[4] = data[i]; c[5] = data[i + 1];
                        c[7] = data[i + strideY]; c[6] = data[i + strideY + 1];
                    }
                    else
                    {
                        c[0] = Sample(x, y, z); c[1] = Sample(x + 1, y, z);
                        c[2] = Sample(x + 1, y + 1, z); c[3] = Sample(x, y + 1, z);
                        c[4] = Sample(x, y, z + 1); c[5] = Sample(x + 1, y, z + 1);
                        c[6] = Sample(x + 1, y + 1, z + 1); c[7] = Sample(x, y + 1, z + 1);
                    }

                    int cubeIndex = 0;
                    for (int k = 0; k < 8; k++)
                        if (c[k] < iso) cubeIndex |= 1 << k;
                    if (cubeIndex == 0 || cubeIndex == 255) continue;   // целиком воздух или целиком земля

                    int[] tri = MarchingCubesTables.Triangles[cubeIndex];
                    for (int k = 0; k < tri.Length; k += 3)
                    {
                        int a = EdgeVertex(tri[k], x, y, z);
                        int b = EdgeVertex(tri[k + 1], x, y, z);
                        int d = EdgeVertex(tri[k + 2], x, y, z);
                        triangles.Add(a);
                        triangles.Add(b);
                        triangles.Add(d);
                    }
                }
    }

    /// <summary>Вершина на ребре ячейки. Соседние ячейки делят вершины через edgeCache.</summary>
    int EdgeVertex(int edge, int x, int y, int z)
    {
        int bx = x + MarchingCubesTables.EdgeBaseX[edge];
        int by = y + MarchingCubesTables.EdgeBaseY[edge];
        int bz = z + MarchingCubesTables.EdgeBaseZ[edge];
        int axis = MarchingCubesTables.EdgeAxis[edge];

        int slot = ((bx - regionX) + cacheW * ((by - regionY) + cacheH * (bz - regionZ))) * 3 + axis;
        int cached = edgeCache[slot];
        if (cached != 0) return cached - 1;

        // Всегда интерполируем от нижнего конца ребра к верхнему — тогда обе соседние ячейки получают одинаковую вершину.
        float a = corner[MarchingCubesTables.EdgeLo[edge]];
        float b = corner[MarchingCubesTables.EdgeHi[edge]];
        float t = Mathf.Clamp01((IsoLevel - a) / (b - a));

        int ex = axis == 0 ? 1 : 0, ey = axis == 1 ? 1 : 0, ez = axis == 2 ? 1 : 0;

        Vector3 p = new Vector3(bx + ex * t, by + ey * t, bz + ez * t);
        vertices.Add(p * CellSize - meshOrigin);

        // Нормаль — градиент плотности (смотрит в сторону уменьшения плотности, т.е. из земли в воздух).
        Vector3 g0 = Gradient(bx, by, bz);
        Vector3 g1 = Gradient(bx + ex, by + ey, bz + ez);
        Vector3 n = -(g0 + (g1 - g0) * t);
        float m = n.magnitude;
        normals.Add(m > 1e-6f ? n / m : Vector3.up);

        int index = vertices.Count - 1;
        edgeCache[slot] = index + 1;
        return index;
    }

    Vector3 Gradient(int x, int y, int z)
    {
        return new Vector3(
            Sample(x + 1, y, z) - Sample(x - 1, y, z),
            Sample(x, y + 1, z) - Sample(x, y - 1, z),
            Sample(x, y, z + 1) - Sample(x, y, z - 1));
    }

    float Sample(int x, int y, int z)
    {
        if (x < 0 || y < 0 || z < 0 || x >= SizeX || y >= SizeY || z >= SizeZ)
        {
            if (CloseBoundaries) return Air;
            x = Mathf.Clamp(x, 0, SizeX - 1);
            y = Mathf.Clamp(y, 0, SizeY - 1);
            z = Mathf.Clamp(z, 0, SizeZ - 1);
        }
        return data[x + SizeX * (y + SizeY * z)];
    }
}

/// <summary>Классические таблицы Marching Cubes (Lorensen &amp; Cline / Paul Bourke).</summary>
internal static class MarchingCubesTables
{
    // 12 рёбер куба. Для каждого: нижний угол ребра (смещение), ось ребра (0=X, 1=Y, 2=Z)
    // и индексы углов куба (Lo — нижний, Hi — верхний конец по оси).
    public static readonly int[] EdgeBaseX = { 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 1, 0 };
    public static readonly int[] EdgeBaseY = { 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 1 };
    public static readonly int[] EdgeBaseZ = { 0, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0, 0 };
    public static readonly int[] EdgeAxis = { 0, 1, 0, 1, 0, 1, 0, 1, 2, 2, 2, 2 };
    public static readonly int[] EdgeLo = { 0, 1, 3, 0, 4, 5, 7, 4, 0, 1, 2, 3 };
    public static readonly int[] EdgeHi = { 1, 2, 2, 3, 5, 6, 6, 7, 4, 5, 6, 7 };

    // Для каждой из 256 конфигураций углов — список треугольников. Каждый символ — номер ребра в hex (0..b),
    // каждые три символа — один треугольник.
    static readonly string[] TriangleStrings =
    {
        "", "083", "019", "183981", "12a", "08312a", "92a029", "2832a8a98",
        "3b2", "0b28b0", "19023b", "1b219b98b", "3a1ba3", "0a108a8ba", "3903b9ba9", "98aa8b",
        "478", "430734", "019847", "419471731", "12a847", "34730412a", "92a902847", "2a9297273794",
        "8473b2", "b47b24204", "90184723b", "47b94b9b2921", "3a13ba784", "1ba14b1047b4", "47890b9bab03", "47b4b99ba",
        "954", "954083", "054150", "854835315", "12a954", "30812a495", "52a542402", "2a5325354348",
        "95423b", "0b208b495", "05401523b", "21525828b485", "a3ba13954", "4950818a18ba", "54050b5bab03", "54858aa8b",
        "978579", "930953573", "078017157", "153357", "978957a12", "a12950530573", "802825857a52", "2a5253357",
        "7957893b2", "95797292027b", "23b018178157", "b21b17715", "958857a13a3b", "5705097b010aba0", "ba0b03a50807570", "ba57b5",
        "a65", "0835a6", "9015a6", "1831985a6", "165261", "165126308", "965906026", "598582526328",
        "23ba65", "b08b20a65", "01923b5a6", "5a61929b298b", "63b653513", "08b0b50515b6", "3b6036065059", "65969bb98",
        "5a6478", "43047365a", "1905a6847", "a65197173794", "612651478", "125526304347", "847905065026", "739794329596269",
        "3b2784a65", "5a647242027b", "01947823b5a6", "9219b294b7b45a6", "8473b53515b6", "51b5b610b7b404b", "059065036b63847", "65969b4797b9",
        "a4964a", "4a649a083", "a01a60640", "83181686461a", "149124264", "308129249264", "024426", "832824426",
        "a49a64b23", "08228b49a4a6", "3b201606461a", "64161a48121b8b1", "964936913b63", "8b1810b61914641", "3b6360064", "648b68",
        "7a678a89a", "0730a709a67a", "a671a7178180", "a67a71173", "126168189867", "269291679093739", "780706602", "732672",
        "23ba68a89867", "20727b09767a9a7", "1801781a767a23b", "b21b17a61671", "896867916b63136", "091b67", "7807063b0b60", "7b6",
        "76b", "308b76", "019b76", "819831b76", "a126b7", "12a3086b7", "2902a96b7", "6b72a3a83a98",
        "723627", "708760620", "276237019", "162186198876", "a76a17137", "a7617a187108", "03707a0a96a7", "76a7a88a9",
        "684b86", "36b306046", "86b846901", "946963931b36", "6846b82a1", "12a30b06b046", "4b846b0292a9", "a93a32943b36463",
        "823842462", "042462", "190234246438", "194142246", "8138618466a1", "a10a06604", "4634386a3039a93", "a946a4",
        "49576b", "083495b76", "50154076b", "b76834354315", "954a1276b", "6b712a083495", "76b54a42a402", "348354325a52b76",
        "723762549", "954086062687", "362376150540", "628687218485158", "954a16176137", "16a176107870954", "40a4a503a6a737a", "76a7a854a48a",
        "6956b9b89", "36b063056095", "0b805b01556b", "6b3635531", "12a95b9b8b56", "0b306b09656912a", "b85b56805a52025", "6b36352a3a53",
        "589528562382", "956960062", "158180568382628", "156216", "13616a386569896", "a10a06950560", "03856a", "a56",
        "b5a75b", "b5ab75830", "5b75ab190", "a75ab7981831", "b12b71751", "08312717572b", "9759279022b7", "75272b592328982",
        "25a235375", "820852875a25", "9015a35373a2", "982921872a25752", "135375", "087071175", "903935537", "987597",
        "5845a8ab8", "5045b05abb30", "01984a8aba45", "ab4a45b34941314", "2512852b8458", "04b0b345b2b151b", "0250592b5458b85", "9452b3",
        "25a352345384", "5a2524420", "3a235a385458019", "5a2524192942", "845853351", "045105", "845853905035", "945",
        "4b749b9ab", "0834979b79ab", "1ab1b414074b", "3143481a474bab4", "4b79b492b912", "9749b791b2b1083", "b74b42240", "b74b42834324",
        "29a279237749", "9a7974a27870207", "37a3a274a1a040a", "1a2874", "491417713", "491417081871", "403743", "487",
        "9a8ab8", "30939bb9a", "01a0a88ab", "31ab3a", "12b1b99b8", "30939b1292b9", "02b80b", "32b",
        "23828aa89", "9a2092", "23828a0181a8", "1a2", "138918", "091", "038", ""
    };

    public static readonly int[][] Triangles = Parse();

    static int[][] Parse()
    {
        var table = new int[256][];
        for (int i = 0; i < 256; i++)
        {
            string s = TriangleStrings[i];
            table[i] = new int[s.Length];
            for (int k = 0; k < s.Length; k++)
                table[i][k] = s[k] <= '9' ? s[k] - '0' : s[k] - 'a' + 10;
        }
        return table;
    }

    /// <summary>
    /// Плоская таблица для GPU: 256 строк по 16 int. В строке — номера рёбер (по три на треугольник),
    /// дальше -1 как терминатор. Загружается в ComputeBuffer один раз при старте.
    /// </summary>
    public static int[] BuildFlatTable()
    {
        var flat = new int[256 * 16];
        for (int i = 0; i < 256; i++)
        {
            int[] t = Triangles[i];
            for (int k = 0; k < 16; k++)
                flat[i * 16 + k] = k < t.Length ? t[k] : -1;
        }
        return flat;
    }
}