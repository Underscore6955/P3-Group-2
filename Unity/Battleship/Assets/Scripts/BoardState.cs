using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public enum ShotResult { Invalid, AlreadyShot, Miss, Hit }

public class BoardState : MonoBehaviour
{
    public BattleGrid grid;
    public GridVisual visual;

    public event Action AllShipsSunk;

    bool[,] ships;
    CellState[,] cells;
    int shipCellsLeft;

    void Awake()
    {
        cells = new CellState[grid.width, grid.height]; // all Unknown by default
        ships = new bool[grid.width, grid.height];
    }

    public void SetShips(List<List<Vector2Int>> shipList)
    {
        ships = new bool[grid.width, grid.height];
        shipCellsLeft = 0;

        if (shipList != null)
        {
            foreach (List<Vector2Int> ship in shipList)
            {
                bool[,] filledShip = fillShip(ship);

                for (int i = 0; i < grid.height; i++)
                {
                    for (int j = 0; j < grid.width; j++)
                    {
                        ships[i, j] = ships[i, j] || filledShip[i, j];
                    }
                }
            }
        }

        if (visual != null)
            visual.ShowShips(ships);
    }
    public bool[,] fillShip(List<Vector2Int> ship)
    {
        bool[,] toReturn = new bool[grid.width, grid.height];
        for (int i = Mathf.Max(Mathf.Abs(ship[0][0] - ship[1][0]), Mathf.Abs(ship[0][1] - ship[1][1])); i >= 0; i--)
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