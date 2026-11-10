using UnityEngine;

public class GridLines : MonoBehaviour
{
    public BattleGrid grid;
    public float heightOffset = 0.35f;   // slightly above the tiles
    public float lineWidth = 0.15f;
    public Color color = new Color(1, 1, 1, 0.6f);

    void Start()
    {
        var mat = new Material(Shader.Find("Sprites/Default"));
        Vector3 o = grid.transform.position + Vector3.up * heightOffset;
        float w = grid.width * grid.cellSize;
        float h = grid.height * grid.cellSize;

        for (int x = 0; x <= grid.width; x++)
            MakeLine(mat, o + new Vector3(x * grid.cellSize, 0, 0), o + new Vector3(x * grid.cellSize, 0, h));

        for (int y = 0; y <= grid.height; y++)
            MakeLine(mat, o + new Vector3(0, 0, y * grid.cellSize), o + new Vector3(w, 0, y * grid.cellSize));
    }

    void MakeLine(Material mat, Vector3 a, Vector3 b)
    {
        var go = new GameObject("Line");
        go.transform.SetParent(transform);
        var lr = go.AddComponent<LineRenderer>();
        lr.material = mat;
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
        lr.startWidth = lr.endWidth = lineWidth;
        lr.startColor = lr.endColor = color;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}