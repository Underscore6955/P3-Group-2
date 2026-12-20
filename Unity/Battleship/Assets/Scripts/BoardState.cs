using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public enum ShotResult { Invalid, AlreadyShot, Miss, Hit }

public class BoardState : MonoBehaviour
{
    public BattleGrid grid;
    public GridVisual visual;
    [SerializeField] Spawnboats spawnBoats;
	List<Dictionary<Vector2Int, bool>> boats = new();
	TakePicture takePic;

	public event Action AllShipsSunk;

    //bool[,] ships;
    CellState[,] cells;
    //int shipCellsLeft = 0;

    void Awake()
	{
		spawnBoats = GetComponentInParent<Spawnboats>();

		var sound = FindAnyObjectByType<BackgroundSound>();
		takePic = FindAnyObjectByType<TakePicture>();
		if (spawnBoats != null)
		{
			AllShipsSunk += sound.PlayLoseSound;
			AllShipsSunk += takePic.LostGame;
		}
		else
		{
			AllShipsSunk += sound.PlayVictorySound;
			AllShipsSunk += takePic.WonGame;
		}

		cells = new CellState[grid.width, grid.height]; // all Unknown by default
    }

    public List<Vector2Int> hasShip = new List<Vector2Int>();

	public void SetShips(List<List<Vector2Int>> list)
	{
		//ships = new bool[grid.width, grid.height];
		spawnBoats?.SetBoats(list);
		/*for (int i = 0; i < grid.height; i++)
		{
			for (int j = 0; j < grid.width; j++)
			{
				ships[i, j] = false;
			}
		}*/
		boats = new();
		foreach (List<Vector2Int> i in list)
		{
			boats.Add(new());
			int minX = i[0].x;
			int maxX = i[1].x;
			int minY = i[0].y;
			int maxY = i[1].y;
			for (int x = minX; x <= maxX; x++)
			{
				for (int y = minY; y <= maxY; y++)
				{
					boats[boats.Count()-1].Add(new Vector2Int(x, y), true);
                    //ships[x, y] = true;
					//shipCellsLeft += 1;
					hasShip.Add(new Vector2Int(x, y));
					//Debug.Log($"{(x, y)}");
				}
			}
		}

		if (visual != null)
			visual.ShowShips(hasShip);
	}

    public ShotResult Fire(Vector2Int c)
    {
        if (!grid.InBounds(c)) return ShotResult.Invalid;
        if (cells[c.x, c.y] != CellState.Unknown) return ShotResult.AlreadyShot;

		bool hit = false;
		foreach (Dictionary<Vector2Int, bool> i in boats)
		{
			if (!i.ContainsKey(c)) continue;
			hit = true;
			i[c] = false;
			if (i.Values.All(v => v == false))
			{
				if (spawnBoats == null)
				{
					takePic.DestroyedShip();
					visual.SinkShip(i.Keys.ToList());
				}
				boats.Remove(i);
				break;
			}
		}
        cells[c.x, c.y] = hit ? CellState.Hit : CellState.Miss;
        visual.SetState(c.x, c.y, cells[c.x, c.y]);

        spawnBoats?.CheckShips(c);

        if (hit && boats.Count == 0)
            AllShipsSunk?.Invoke();

        return hit ? ShotResult.Hit : ShotResult.Miss;
    }
}