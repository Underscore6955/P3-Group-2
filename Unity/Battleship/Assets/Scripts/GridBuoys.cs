using UnityEngine;

public class GridBuoys : MonoBehaviour
{
    public BattleGrid grid;
    [SerializeField] Renderer waterRenderer; // Water surface used to match buoy positions to the waves.
    public GameObject cornerBuoyPrefab;      // optional, leave empty to use a red sphere
    public GameObject rimBuoyPrefab;         // optional, leave empty to use a yellow cylinder
    public float heightOffset = 0f;          // raise if the buoys sink into the waves
    public Vector3 rimBuoySize = Vector3.one * 3f;
    public Vector3 cornerBuoySize = Vector3.one * 5.4f;
    public Vector3 rimBuoyRotation = Vector3.zero;
    public Vector3 cornerBuoyRotation = new Vector3(180f, 180f, 90f);

    void Awake()
    {
        if (grid == null)
        {
            Debug.LogError("Assign the BattleGrid reference on GridBuoys.", this);
            enabled = false;
            return;
        }

        if (waterRenderer == null)
        {
            // Prefabs can't reference scene objects, so look it up at runtime.
            var waterObj = GameObject.Find("Water");
            if (waterObj != null)
                waterRenderer = waterObj.GetComponent<Renderer>();
        }

        if (waterRenderer == null)
        {
            Debug.LogError("Assign the water renderer to GridBuoys.", this);
            enabled = false;
            return;
        }
    }

    void Start()
    {
        if (grid == null)
            return;

        for (int x = 0; x <= grid.width; x++)
        for (int y = 0; y <= grid.height; y++)
        {
            bool edgeX = (x == 0 || x == grid.width);
            bool edgeY = (y == 0 || y == grid.height);
            if (!edgeX && !edgeY) continue; // inside the board, skip

            bool corner = edgeX && edgeY;
            Vector3 pos = grid.transform.position
                        + new Vector3(x * grid.cellSize, heightOffset, y * grid.cellSize);

            Spawn(corner ? cornerBuoyPrefab : rimBuoyPrefab, pos, corner);
        }
    }

    void Spawn(GameObject prefab, Vector3 pos, bool corner)
    {
        Vector3 size = corner ? cornerBuoySize : rimBuoySize;
        Vector3 rotation = corner ? cornerBuoyRotation : rimBuoyRotation;
        GameObject go;
        if (prefab != null)
        {
            go = Instantiate(prefab, pos, Quaternion.identity, transform);
            go.transform.localRotation = Quaternion.Euler(rotation);
            go.transform.localScale = Vector3.Scale(go.transform.localScale, size);

            var rb = go.GetComponent<Rigidbody>();
            if (rb != null)
                rb.constraints = RigidbodyConstraints.FreezePositionX
                               | RigidbodyConstraints.FreezePositionZ
                               | RigidbodyConstraints.FreezeRotation;

            var buoyancy = go.GetComponent<WaterBuoyancy>();
            if (buoyancy != null)
                buoyancy.SetWaterRenderer(waterRenderer);
        }
        else
        {
            // fallback so you can test without any models
            go = GameObject.CreatePrimitive(corner ? PrimitiveType.Sphere : PrimitiveType.Cylinder);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform);
            go.transform.position = pos;
            go.transform.localScale = size;
            go.transform.localRotation = Quaternion.Euler(rotation);

            var rb = go.GetComponent<Rigidbody>();
            if (rb == null)
                rb = go.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezePositionX
                           | RigidbodyConstraints.FreezePositionZ
                           | RigidbodyConstraints.FreezeRotation;

            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", corner ? Color.red : Color.yellow); // URP
            go.GetComponent<Renderer>().SetPropertyBlock(block);
        }
        go.name = corner ? "Corner Buoy" : "Rim Buoy";
    }
}