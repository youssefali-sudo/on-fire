using System;
using UnityEngine;

namespace OnFire.World
{
    /// <summary>
    /// Builds an original tropical battle-royale island prototype.
    /// All geometry is generated from Unity primitives and a procedural terrain mesh;
    /// replace the greybox art with original production assets before release.
    /// </summary>
    public sealed class OnFireWorldBlockout : MonoBehaviour
    {
        [Header("Island")]
        [SerializeField, Min(100f)] private float islandRadius = 125f;
        [SerializeField, Range(24, 160)] private int terrainResolution = 90;
        [SerializeField] private float seaLevel = 0f;
        [SerializeField] private bool generateOnAwake = true;
        [SerializeField] private int seed = 417;

        [Header("Materials (optional)")]
        [SerializeField] private Material terrainMaterial;
        [SerializeField] private Material waterMaterial;
        [SerializeField] private Material roadMaterial;
        [SerializeField] private Material buildingMaterial;
        [SerializeField] private Material foliageMaterial;
        [SerializeField] private Material detailMaterial;

        private Transform root;
        private System.Random random;

        private void Awake()
        {
            if (generateOnAwake) Generate();
        }

        [ContextMenu("Generate ON FIRE Island")]
        public void Generate()
        {
            ClearGenerated();
            random = new System.Random(seed);
            root = new GameObject("ON FIRE ISLAND - Generated Prototype").transform;
            root.SetParent(transform, false);

            BuildTerrain();
            BuildWater();
            BuildRoadNetwork();
            BuildLandmarks();
            BuildVegetation();
            BuildSpawnAreas();
        }

        private void BuildTerrain()
        {
            int resolution = terrainResolution;
            float diameter = islandRadius * 2f;
            var mesh = new Mesh { name = "ON FIRE Island Terrain" };
            if (resolution > 100) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

            Vector3[] vertices = new Vector3[(resolution + 1) * (resolution + 1)];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] triangles = new int[resolution * resolution * 6];

            for (int z = 0; z <= resolution; z++)
            for (int x = 0; x <= resolution; x++)
            {
                float px = ((float)x / resolution - 0.5f) * diameter;
                float pz = ((float)z / resolution - 0.5f) * diameter;
                float radius01 = new Vector2(px, pz).magnitude / islandRadius;
                float edge = Mathf.Clamp01((1f - radius01) / 0.22f);
                float hills =
                    8f * Mathf.Exp(-((px - 35f) * (px - 35f) + (pz - 42f) * (pz - 42f)) / 1500f) +
                    6f * Mathf.Exp(-((px + 42f) * (px + 42f) + (pz - 15f) * (pz - 15f)) / 1100f) +
                    4f * Mathf.Exp(-((px + 5f) * (px + 5f) + (pz + 52f) * (pz + 52f)) / 900f);
                float noise = Mathf.PerlinNoise((px + seed) * 0.025f, (pz - seed) * 0.025f) * 2.2f;
                float height = seaLevel + 1.2f + hills + noise;
                height = seaLevel - 2f + (height - seaLevel + 2f) * edge;
                int index = z * (resolution + 1) + x;
                vertices[index] = new Vector3(px, height, pz);
                uv[index] = new Vector2((float)x / resolution, (float)z / resolution);
            }

            int t = 0;
            for (int z = 0; z < resolution; z++)
            for (int x = 0; x < resolution; x++)
            {
                int a = z * (resolution + 1) + x;
                int b = a + 1;
                int c = a + resolution + 1;
                int d = c + 1;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }

            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();

            var terrain = new GameObject("Island Terrain - Mesh");
            terrain.transform.SetParent(root, false);
            var filter = terrain.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            var renderer = terrain.AddComponent<MeshRenderer>();
            if (terrainMaterial != null) renderer.sharedMaterial = terrainMaterial;
            terrain.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        private void BuildWater()
        {
            GameObject water = Create(PrimitiveType.Cylinder, "Ocean", new Vector3(0f, seaLevel - 2.5f, 0f),
                new Vector3(islandRadius * 2.65f, 0.5f, islandRadius * 2.65f), waterMaterial);
            Collider collider = water.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private void BuildRoadNetwork()
        {
            Vector3[] route =
            {
                new Vector3(-82f, 2f, -18f), new Vector3(-48f, 2f, -45f),
                new Vector3(-8f, 2f, -18f), new Vector3(28f, 2f, 12f),
                new Vector3(70f, 2f, 55f)
            };
            for (int i = 0; i < route.Length - 1; i++)
                BuildRoadSegment(route[i], route[i + 1], 8f);

            BuildRoadSegment(new Vector3(-70f, 2f, 52f), new Vector3(-12f, 2f, 62f), 7f);
            BuildRoadSegment(new Vector3(12f, 2f, -70f), new Vector3(72f, 2f, -58f), 7f);
            BuildRoadSegment(new Vector3(-8f, 2f, -18f), new Vector3(12f, 2f, -70f), 6f);
        }

        private void BuildRoadSegment(Vector3 start, Vector3 end, float width)
        {
            Vector3 delta = end - start;
            Vector3 center = (start + end) * 0.5f;
            GameObject road = Create(PrimitiveType.Cube, "Coastal Island Road", center,
                new Vector3(width, 0.35f, delta.magnitude), roadMaterial);
            road.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        }

        private void BuildLandmarks()
        {
            // Main town: compact cluster of varied buildings around a plaza.
            BuildTown("PALM TOWN", new Vector3(-38f, 2f, -28f), 10, 17f);
            // Industrial harbor: warehouses, piers and container stacks.
            BuildWarehouse(new Vector3(-83f, 2f, -62f), 22f, 15f, 10f);
            BuildWarehouse(new Vector3(-61f, 2f, -76f), 18f, 13f, 8f);
            BuildPier(new Vector3(-100f, 1f, -30f));
            // Military compound with perimeter walls and watch posts.
            BuildCompound("MILITARY BASE", new Vector3(58f, 2f, 58f), 38f);
            // Airstrip and hangar.
            BuildRunway(new Vector3(58f, 2f, -65f));
            // Hilltop research station.
            BuildCompound("RESEARCH STATION", new Vector3(48f, 10f, 8f), 23f);
            // Smaller coastal settlement.
            BuildTown("FISHERMAN VILLAGE", new Vector3(-72f, 2f, 54f), 5, 12f);
            // Landmark radar dish.
            Create(PrimitiveType.Cylinder, "Radar Tower", new Vector3(8f, 9f, 72f),
                new Vector3(2f, 14f, 2f), detailMaterial);
            Create(PrimitiveType.Cylinder, "Radar Dish", new Vector3(8f, 17f, 72f),
                new Vector3(10f, 1f, 10f), detailMaterial);
        }

        private void BuildTown(string townName, Vector3 center, int count, float spread)
        {
            Create(PrimitiveType.Cube, townName + " Plaza", center + Vector3.down * 0.5f,
                new Vector3(spread * 1.2f, 0.25f, spread * 1.2f), roadMaterial);
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                Vector3 p = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spread;
                float w = 7f + Next(4f);
                float h = 5f + Next(5f);
                Create(PrimitiveType.Cube, townName + " House " + (i + 1),
                    p + Vector3.up * (h * 0.5f), new Vector3(w, h, w * 0.85f), buildingMaterial);
                Create(PrimitiveType.Cube, townName + " Roof " + (i + 1),
                    p + Vector3.up * (h + 0.25f), new Vector3(w + 1f, 0.5f, w), detailMaterial);
            }
        }

        private void BuildWarehouse(Vector3 p, float width, float depth, float height)
        {
            Create(PrimitiveType.Cube, "Harbor Warehouse", p + Vector3.up * height * 0.5f,
                new Vector3(width, height, depth), buildingMaterial);
            for (int i = 0; i < 3; i++)
                Create(PrimitiveType.Cube, "Shipping Container",
                    p + new Vector3(width * 0.65f, 1.3f, (i - 1) * 5f),
                    new Vector3(5f, 2.6f, 4f), detailMaterial);
        }

        private void BuildPier(Vector3 p)
        {
            Create(PrimitiveType.Cube, "Harbor Pier", p,
                new Vector3(9f, 1f, 35f), buildingMaterial);
            for (int i = 0; i < 5; i++)
                Create(PrimitiveType.Cylinder, "Pier Support",
                    p + new Vector3(-3f, -1.2f, -15f + i * 7.5f),
                    new Vector3(0.8f, 2.4f, 0.8f), detailMaterial);
        }

        private void BuildCompound(string label, Vector3 center, float size)
        {
            float half = size * 0.5f;
            Create(PrimitiveType.Cube, label + " Yard", center + Vector3.down * 0.6f,
                new Vector3(size, 0.2f, size), roadMaterial);
            Create(PrimitiveType.Cube, label + " North Wall", center + new Vector3(0f, 1.5f, half),
                new Vector3(size, 3f, 1.2f), detailMaterial);
            Create(PrimitiveType.Cube, label + " South Wall", center + new Vector3(0f, 1.5f, -half),
                new Vector3(size, 3f, 1.2f), detailMaterial);
            Create(PrimitiveType.Cube, label + " East Wall", center + new Vector3(half, 1.5f, 0f),
                new Vector3(1.2f, 3f, size), detailMaterial);
            Create(PrimitiveType.Cube, label + " West Wall", center + new Vector3(-half, 1.5f, 0f),
                new Vector3(1.2f, 3f, size), detailMaterial);
            Create(PrimitiveType.Cube, label + " Main Building", center + Vector3.up * 4f,
                new Vector3(size * 0.38f, 8f, size * 0.32f), buildingMaterial);
            for (int i = 0; i < 4; i++)
            {
                Vector3 post = center + new Vector3((i % 2 == 0 ? -1f : 1f) * (half - 3f),
                    3f, (i < 2 ? -1f : 1f) * (half - 3f));
                Create(PrimitiveType.Cube, label + " Watch Post", post,
                    new Vector3(4f, 6f, 4f), detailMaterial);
            }
        }

        private void BuildRunway(Vector3 center)
        {
            Create(PrimitiveType.Cube, "AIRSTRIP Runway", center,
                new Vector3(19f, 0.25f, 75f), roadMaterial);
            for (int i = 0; i < 7; i++)
                Create(PrimitiveType.Cube, "Runway Center Mark",
                    center + new Vector3(0f, 0.2f, -30f + i * 10f),
                    new Vector3(0.6f, 0.08f, 4f), detailMaterial);
            Create(PrimitiveType.Cube, "Airstrip Hangar", center + new Vector3(22f, 5f, 18f),
                new Vector3(22f, 10f, 18f), buildingMaterial);
        }

        private void BuildVegetation()
        {
            int trees = 95;
            for (int i = 0; i < trees; i++)
            {
                Vector2 point = RandomIslandPoint();
                if (Mathf.Abs(point.x) < 17f || Mathf.Abs(point.y) < 17f) continue;
                if (point.magnitude > islandRadius * 0.82f) continue;
                float trunk = 2.5f + Next(2f);
                Vector3 basePoint = new Vector3(point.x, 2f, point.y);
                Create(PrimitiveType.Cylinder, "Palm Tree Trunk",
                    basePoint + Vector3.up * trunk * 0.5f,
                    new Vector3(0.65f, trunk * 0.5f, 0.65f), detailMaterial);
                Create(PrimitiveType.Sphere, "Palm Canopy",
                    basePoint + Vector3.up * (trunk + 1.2f),
                    new Vector3(4.5f, 2.2f, 4.5f), foliageMaterial);
            }
        }

        private void BuildSpawnAreas()
        {
            Vector3[] spawns =
            {
                new Vector3(-92f, 2.5f, 12f), new Vector3(92f, 2.5f, -12f),
                new Vector3(0f, 2.5f, -92f), new Vector3(0f, 2.5f, 92f)
            };
            for (int i = 0; i < spawns.Length; i++)
                Create(PrimitiveType.Cylinder, "Squad Spawn Zone " + (i + 1), spawns[i],
                    new Vector3(7f, 0.15f, 7f), detailMaterial);
        }

        private Vector2 RandomIslandPoint()
        {
            float angle = Next(Mathf.PI * 2f);
            float radius = Mathf.Sqrt(Next(1f)) * islandRadius * 0.88f;
            return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
        }

        private float Next(float max) => (float)random.NextDouble() * max;

        private GameObject Create(PrimitiveType type, string objectName, Vector3 position, Vector3 scale, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = objectName;
            item.transform.SetParent(root, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            Renderer renderer = item.GetComponent<Renderer>();
            if (renderer != null && material != null) renderer.sharedMaterial = material;
            return item;
        }

        private void ClearGenerated()
        {
            Transform old = transform.Find("ON FIRE ISLAND - Generated Prototype");
            if (old == null) return;
            if (Application.isPlaying) Destroy(old.gameObject);
            else DestroyImmediate(old.gameObject);
        }
    }
}
