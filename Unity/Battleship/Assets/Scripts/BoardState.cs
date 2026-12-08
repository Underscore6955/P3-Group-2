using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public enum ShotResult { Invalid, AlreadyShot, Miss, Hit }

public class BoardState : MonoBehaviour
{
    public BattleGrid grid;
    public GridVisual visual;
    [SerializeField] Spawnboats spawnBoats;

    public event Action AllShipsSunk;

    bool[,] ships;
    CellState[,] cells;
    int shipCellsLeft = 0;

    void Awake()
    {
        spawnBoats = GetComponentInParent<Spawnboats>();
        cells = new CellState[grid.width, grid.height]; // all Unknown by default
    }

    public List<Vector2Int> hasShip = new List<Vector2Int>();

	public void SetShips(List<List<Vector2Int>> list)
	{
		ships = new bool[grid.width, grid.height];
		spawnBoats?.SetBoats(list);
		for (int i = 0; i < grid.height; i++)
		{
			for (int j = 0; j < grid.width; j++)
			{
				ships[i, j] = false;
			}
		}
		foreach (List<Vector2Int> i in list)
		{
			int minX = i[0].x;
			int maxX = i[1].x;
			int minY = i[0].y;
			int maxY = i[1].y;
			for (int x = minX; x <= maxX; x++)
			{
				for (int y = minY; y <= maxY; y++)
				{
                    ships[x, y] = true;
					shipCellsLeft += 1;
					hasShip.Add(new Vector2Int(x, y));
					//Debug.Log($"{(x, y)}");
				}
			}
		}

		if (visual != null)
			visual.ShowShips(ships);
	}

	/*public void SetShips(List<List<Vector2Int>> shipList)
    {
        ships = new bool[grid.width, grid.height];
        spawnBoats?.SetBoats(shipList);
        if (shipList != null)
        {
            foreach (List<Vector2Int> ship in shipList)
            {
                bool[,] filledShip = fillShip(ship);

                for (int i = 0; i < grid.height; i++)
                {
                    for (int j = 0; j < grid.width; j++)
                    {
                        bool state = ships[i, j] || filledShip[i, j];
						ships[i, j] = state;
						if (state) shipCellsLeft += 1;
                    }
                }
            }
        }

        if (visual != null)
            visual.ShowShips(ships);
    }*/
    public bool[,] fillShip(List<Vector2Int> ship)
    {
        bool[,] toReturn = new bool[grid.width, grid.height];
        for (int i = Spawnboats.BoatSize(ship); i >= 0; i--)
        {
            Vector2Int coord = new Vector2Int();
            coord.x = (Mathf.Abs(ship[0][0] - ship[1][0]) > Mathf.Abs(ship[0][1] - ship[1][1])) ? Mathf.Max(ship[0][0], ship[1][0]) : Mathf.Max(ship[0][0], ship[1][0]);
            coord.y = (Mathf.Abs(ship[0][0] - ship[1][0]) < Mathf.Abs(ship[0][1] - ship[1][1])) ? Mathf.Max(ship[0][0], ship[1][0]) : Mathf.Max(ship[0][1], ship[1][1]);
            toReturn[coord.x, coord.y] = true;
        }
        return toReturn;
    }

    public ShotResult Fire(Vector2Int c)
    {
        if (!grid.InBounds(c)) return ShotResult.Invalid;
        if (cells[c.x, c.y] != CellState.Unknown) return ShotResult.AlreadyShot;

        bool hit = ships[c.x, c.y];
        cells[c.x, c.y] = hit ? CellState.Hit : CellState.Miss;
        visual.SetState(c.x, c.y, cells[c.x, c.y]);

        if (hit && --shipCellsLeft == 0)
            AllShipsSunk?.Invoke();

        return hit ? ShotResult.Hit : ShotResult.Miss;
    }
}