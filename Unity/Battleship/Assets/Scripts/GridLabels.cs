using TMPro;
using UnityEngine;

public class GridLabels : MonoBehaviour
{
    const string CullModeProperty = "_CullMode";

    public BattleGrid grid;
    public float heightOffset = 0.3f;
    public float rotationY = 0f;     // set to 180 if the text looks upside down
    public Color color = Color.white;

    Material labelMaterial;

    void Start()
    {
        float size = grid.cellSize * 4f;

        // numbers 1-10 along the x axis
        for (int x = 0; x < grid.width; x++)
            MakeLabel((x + 1).ToString(), grid.CellToWorld(x, -1), size);

        // letters A-J along the y axis
        for (int y = 0; y < grid.height; y++)
            MakeLabel(((char)('A' + y)).ToString(), grid.CellToWorld(-1, y), size);
    }

    void MakeLabel(string text, Vector3 pos, float size)
    {
        pos.y += heightOffset;
        var go = new GameObject("Label " + text);
        go.transform.SetParent(transform);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(90, rotationY, 0); // lie flat, facing up

        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.ForceMeshUpdate();

        var textRenderer = go.GetComponent<MeshRenderer>();
        var textBounds = tmp.mesh.bounds;
        textBounds.Expand(grid.cellSize * 2f);
        textRenderer.localBounds = textBounds;

        if (labelMaterial == null)
        {
            labelMaterial = new Material(tmp.fontSharedMaterial);
            if (!labelMaterial.HasProperty(CullModeProperty))
            {
                Debug.LogError("The TextMeshPro shader does not support double-sided rendering.", this);
                Destroy(labelMaterial);
                labelMaterial = null;
                return;
            }

            labelMaterial.SetFloat(CullModeProperty, (float)UnityEngine.Rendering.CullMode.Off);
        }

        tmp.fontSharedMaterial = labelMaterial;
    }

    void OnDestroy()
    {
        if (labelMaterial != null)
            Destroy(labelMaterial);
    }
}