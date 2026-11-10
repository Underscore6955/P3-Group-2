using UnityEngine;

public class BattleGrid : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public float cellSize = 2f;

    public bool flipX = true;
    public bool flipY = false;

    public Vector3 CellToWorld(int x, int y)
    {
        int gx = flipX ? width - 1 - x : x;
        int gy = flipY ? height - 1 - y : y;
        return transform.position + new Vector3((gx + 0.5f) * cellSize, 0, (gy + 0.5f) * cellSize);
    }

    public Vector2Int WorldToCell(Vector3 worldPos)
    {
        Vector3 local = worldPos - transform.position;
        int gx = Mathf.FloorToInt(local.x / cellSize);
        int gy = Mathf.FloorToInt(local.z / cellSize);
        return new Vector2Int(flipX ? width - 1 - gx : gx,
                            flipY ? height - 1 - gy : gy);
    }

    public bool InBounds(Vector2Int c) =>
        c.x >= 0 && c.x < width && c.y >= 0 && c.y < height;

    public string CellName(Vector2Int cell)
    {
        if (!InBounds(cell))
            return "Invalid";

        char column = (char)('A' + cell.x);
        return $"{column}{cell.y + 1}";
    }

    // Shows the grid in the Scene view so you can line it up with the water
    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        for (int x = 0; x <= width; x++)
            Gizmos.DrawLine(transform.position + new Vector3(x * cellSize, 0, 0),
                            transform.position + new Vector3(x * cellSize, 0, height * cellSize));
        for (int y = 0; y <= height; y++)
            Gizmos.DrawLine(transform.position + new Vector3(0, 0, y * cellSize),
                            transform.position + new Vector3(width * cellSize, 0, y * cellSize));
    }
}