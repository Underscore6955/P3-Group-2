using UnityEngine;

public enum CellState { Unknown, Miss, Hit }

public class GridVisual : MonoBehaviour
{
    public BattleGrid grid;          // the script from before
    public GameObject tilePrefab;    // a Quad (see below)
    public float heightOffset = 0.3f; // set this above your wave height

    public Color unknownColor = new Color(1, 1, 1, 0.1f);
    public Color missColor    = new Color(0.6f, 0.8f, 1f, 0.5f);
    public Color hitColor     = new Color(1f, 0.2f, 0.2f, 0.6f);

    Renderer[,] tiles;
    MaterialPropertyBlock block;
    bool[,] pendingShips;

    void Start()
    {
        block = new MaterialPropertyBlock();
        tiles = new Renderer[grid.width, grid.height];

        for (int x = 0; x < grid.width; x++)
        for (int y = 0; y < grid.height; y++)
        {
            Vector3 pos = grid.CellToWorld(x, y);
            pos.y += heightOffset;

            var tile = Instantiate(tilePrefab, pos, Quaternion.Euler(90, 0, 0), transform);
            tile.transform.localScale = new Vector3(grid.cellSize * 0.95f, grid.cellSize * 0.95f, 1);
            tiles[x, y] = tile.GetComponent<Renderer>();
            SetState(x, y, CellState.Unknown);
        }

        if (pendingShips != null)
            ShowShips(pendingShips);
    }

    public void SetState(int x, int y, CellState state)
    {
        Color c = state == CellState.Hit ? hitColor
                : state == CellState.Miss ? missColor
                : unknownColor;

        tiles[x, y].GetPropertyBlock(block);
        block.SetColor("_BaseColor", c); // URP. Use "_Color" for built-in pipeline
        tiles[x, y].SetPropertyBlock(block);
    }
    public Color shipColor = new Color(0.2f, 1f, 0.3f, 0.6f);

    public void ShowShips(bool[,] ships)
    {
        if (ships == null)
            return;

        if (tiles == null)
        {
            pendingShips = (bool[,])ships.Clone();
            return;
        }

        pendingShips = null;
        for (int x = 0; x < grid.width; x++)
        for (int y = 0; y < grid.height; y++)
        {
            if (!ships[x, y])
            {
                SetState(x, y, CellState.Unknown);
                continue;
            }

            tiles[x, y].GetPropertyBlock(block);
            block.SetColor("_BaseColor", shipColor);
            tiles[x, y].SetPropertyBlock(block);
        }
    }
    
}
