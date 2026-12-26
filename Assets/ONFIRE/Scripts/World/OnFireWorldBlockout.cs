using UnityEngine;

namespace OnFire.World
{
    /// <summary>Creates a lightweight greybox island for early gameplay testing.</summary>
    public sealed class OnFireWorldBlockout : MonoBehaviour
    {
        [Header("World")]
        [SerializeField, Min(80f)] private float worldSize = 180f;
        [SerializeField, Min(1f)] private float roadWidth = 9f;
        [SerializeField] private bool generateOnAwake = true;
        [SerializeField] private int obstacleSeed = 417;

        [Header("Materials")]
        [SerializeField] private Material groundMaterial;
        [SerializeField] private Material roadMaterial;
        [SerializeField] private Material buildingMaterial;
        [SerializeField] private Material accentMaterial;

        private Transform generatedRoot;

        private void Awake()
        {
            if (generateOnAwake) Generate();
        }

        [ContextMenu("Generate ON FIRE Blockout")]
        public void Generate()
        {
            ClearGenerated();
            generatedRoot = new GameObject("ON FIRE - Generated Greybox").transform;
            generatedRoot.SetParent(transform, false);

            CreatePrimitive("Island Ground", PrimitiveType.Cube,
                new Vector3(0f, -1.1f, 0f), new Vector3(worldSize, 2f, worldSize), groundMaterial);

            CreatePrimitive("North-South Road", PrimitiveType.Cube,
                new Vector3(0f, 0.02f, 0f), new Vector3(roadWidth, 0.12f, worldSize), roadMaterial);
            CreatePrimitive("East-West Road", PrimitiveType.Cube,
                new Vector3(0f, 0.025f, 0f), new Vector3(worldSize, 0.13f, roadWidth), roadMaterial);

            CreateDistrict("Harbor", new Vector2(-48f, -48f), 8, 15f);
            CreateDistrict("Industrial", new Vector2(48f, 48f), 7, 17f);
            CreateDistrict("Outpost", new Vector2(-48f, 48f), 6, 13f);
            CreateDistrict("Research", new Vector2(48f, -48f), 6, 13f);
            CreateCover();
            CreateSpawnMarkers();

            // A low perimeter wall keeps the prototype play space readable.
            float half = worldSize * 0.5f;
            CreatePrimitive("Boundary North", PrimitiveType.Cube, new Vector3(0, 2f, half), new Vector3(worldSize, 4f, 2f), accentMaterial);
            CreatePrimitive("Boundary South", PrimitiveType.Cube, new Vector3(0, 2f, -half), new Vector3(worldSize, 4f, 2f), accentMaterial);
            CreatePrimitive("Boundary East", PrimitiveType.Cube, new Vector3(half, 2f, 0), new Vector3(2f, 4f, worldSize), accentMaterial);
            CreatePrimitive("Boundary West", PrimitiveType.Cube, new Vector3(-half, 2f, 0), new Vector3(2f, 4f, worldSize), accentMaterial);
        }

        private void CreateDistrict(string district, Vector2 center, int count, float spacing)
        {
            var random = new System.Random(obstacleSeed + district.GetHashCode());
            for (int i = 0; i < count; i++)
            {
                float x = center.x + (float)(random.NextDouble() - 0.5) * spacing * 2f;
                float z = center.y + (float)(random.NextDouble() - 0.5) * spacing * 2f;
                // Keep buildings away from the two central roads.
                if (Mathf.Abs(x) < roadWidth * 1.4f || Mathf.Abs(z) < roadWidth * 1.4f)
                    continue;

                float width = 7f + (float)random.NextDouble() * 7f;
                float depth = 7f + (float)random.NextDouble() * 7f;
                float height = 5f + (float)random.NextDouble() * 13f;
                CreatePrimitive(district + " Building " + i, PrimitiveType.Cube,
                    new Vector3(x, height * 0.5f, z), new Vector3(width, height, depth), buildingMaterial);
            }
        }

        private void CreateCover()
        {
            Vector3[] positions =
            {
                new Vector3(-18f, 1f, -24f), new Vector3(20f, 1f, 24f),
                new Vector3(-25f, 1f, 18f), new Vector3(26f, 1f, -18f),
                new Vector3(0f, 1f, 25f), new Vector3(0f, 1f, -25f)
            };
            for (int i = 0; i < positions.Length; i++)
                CreatePrimitive("Concrete Cover " + (i + 1), PrimitiveType.Cube,
                    positions[i], new Vector3(5f, 2f, 2f), accentMaterial);
        }

        private void CreateSpawnMarkers()
        {
            Vector3[] spawns =
            {
                new Vector3(-65f, 0.15f, 0f), new Vector3(65f, 0.15f, 0f),
                new Vector3(0f, 0.15f, -65f), new Vector3(0f, 0.15f, 65f)
            };
            for (int i = 0; i < spawns.Length; i++)
                CreatePrimitive("Spawn Marker " + (i + 1), PrimitiveType.Cylinder,
                    spawns[i], new Vector3(3f, 0.15f, 3f), accentMaterial);
        }

        private GameObject CreatePrimitive(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = objectName;
            item.transform.SetParent(generatedRoot, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            if (material != null)
                item.GetComponent<Renderer>().sharedMaterial = material;
            return item;
        }

        private void ClearGenerated()
        {
            Transform old = transform.Find("ON FIRE - Generated Greybox");
            if (old == null) return;
            if (Application.isPlaying) Destroy(old.gameObject);
            else DestroyImmediate(old.gameObject);
        }
    }
}
