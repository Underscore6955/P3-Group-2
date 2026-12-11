using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public enum CellState { Unknown, Miss, Hit }

public class GridVisual : MonoBehaviour
{
    const string CullProperty = "_Cull";

    public BattleGrid grid;          
    public GameObject tilePrefab;    
    public float heightOffset = 0.3f; 

    public Color unknownColor = new Color(1, 1, 1, 0.1f);
    public Material missMaterial;
    public Material hitMaterial;
    public Color shipColor = new Color(0.2f, 1f, 0.3f, 0.6f);

    Renderer[,] tiles;
    MaterialPropertyBlock block;
    Material tileMaterial;
    Material missTileMaterial;
    Material hitTileMaterial;
	//bool[,] ships;
	List<Vector2Int> boats = new();
	CellState[,] states;
    [SerializeField] bool showShips = true;

    void Start()
    {
        var prefabRenderer = tilePrefab.GetComponent<Renderer>();
        if (prefabRenderer == null || prefabRenderer.sharedMaterial == null)
        {
            Debug.LogError("The grid tile prefab needs a Renderer with a material.", this);
            return;
        }

        tileMaterial = new Material(prefabRenderer.sharedMaterial);
        if (!tileMaterial.HasProperty(CullProperty))
        {
            Debug.LogError("The grid tile shader does not support double-sided rendering.", this);
            Destroy(tileMaterial);
            tileMaterial = null;
        }
        else
        {
            tileMaterial.SetFloat(CullProperty, (float)UnityEngine.Rendering.CullMode.Off);
        }

        if (missMaterial == null)
            Debug.LogError("Assign a miss material to GridVisual.", this);
        else
            missTileMaterial = CreateTileMaterial(missMaterial);

        if (hitMaterial == null)
            Debug.LogError("Assign a hit material to GridVisual.", this);
        else
            hitTileMaterial = CreateTileMaterial(hitMaterial);

        block = new MaterialPropertyBlock();
        tiles = new Renderer[grid.width, grid.height];
        states = new CellState[grid.width, grid.height];

        for (int x = 0; x < grid.width; x++)
        for (int y = 0; y < grid.height; y++)
        {
            Vector3 pos = grid.CellToWorld(x, y);
            pos.y += heightOffset;

            var tile = Instantiate(tilePrefab, pos, Quaternion.Euler(90, 0, 0), transform);
            tile.transform.localScale = new Vector3(grid.cellSize * 0.95f, grid.cellSize * 0.95f, 1);
            tiles[x, y] = tile.GetComponent<Renderer>();
            if (tileMaterial != null)
                tiles[x, y].sharedMaterial = tileMaterial;
            SetState(x, y, CellState.Unknown);
        }
    }

    void OnDestroy()
    {
        if (tileMaterial != null)
            Destroy(tileMaterial);
        if (missTileMaterial != null)
            Destroy(missTileMaterial);
        if (hitTileMaterial != null)
            Destroy(hitTileMaterial);
    }

    Material CreateTileMaterial(Material source)
    {
        Material instance = new Material(source);
        if (instance.HasProperty(CullProperty))
            instance.SetFloat(CullProperty, (float)UnityEngine.Rendering.CullMode.Off);
        return instance;
    }

    public void SetState(int x, int y, CellState state)
    {
        states[x, y] = state;
        RenderCell(x, y);
    }

    public void ShowShips(List<Vector2Int> boats)//bool[,] ships)
    {
        if (boats == null || tiles == null)
            return;

        this.boats.AddRange(boats);

		for (int x = 0; x < grid.width; x++)
			for (int y = 0; y < grid.height; y++)
				RenderCell(x, y);
		//RenderAll();
	}

    public void SinkShip(List<Vector2Int> ship)
	{
		foreach (Vector2Int i in ship)
        {
            tiles[i.x, i.y].GetComponentsInChildren<RectTransform>().Last().Rotate(180, 0, 0, Space.Self);
		}
    }

    public void SetShipsVisible(bool visible)
    {
        showShips = visible;
        //RenderAll();
    }

	/*void RenderAll()
    {
        if (tiles == null)
            return;

        for (int x = 0; x < grid.width; x++)
        for (int y = 0; y < grid.height; y++)
            RenderCell(x, y);
    }*/

	void RenderCell(int x, int y)
    {
        if (tiles == null)
            return;

		CellState state = states[x, y];
		Material stateMaterial = state == CellState.Hit ? hitTileMaterial
		        : state == CellState.Miss ? missTileMaterial
		        : null;

		if (state == CellState.Hit || state == CellState.Miss)
		{
		    if (stateMaterial == null)
		        return;

		    tiles[x, y].SetPropertyBlock(null);
		    tiles[x, y].sharedMaterial = stateMaterial;
		    return;
		}

		tiles[x, y].sharedMaterial = tileMaterial;
		Color color = showShips && boats != null && boats.Contains(new Vector2Int(x, y))
		        ? shipColor
		        : unknownColor;
		tiles[x, y].GetPropertyBlock(block);
		block.SetColor("_BaseColor", color);
		tiles[x, y].SetPropertyBlock(block);
    }
}
