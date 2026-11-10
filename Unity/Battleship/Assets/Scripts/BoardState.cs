using System;
using System.Collections.Generic;
using UnityEngine;

public enum ShotResult { Invalid, AlreadyShot, Miss, Hit }

public class BoardState : MonoBehaviour
{
    public BattleGrid grid;
    public GridVisual visual;

    [Header("Ships on this board (for testing, CV can call SetShips later)")]
    public List<Vector2Int> testShips;

    public event Action AllShipsSunk;

    bool[,] ships;
    CellState[,] cells;
    int shipCellsLeft;

    void Awake()
    {
        cells = new CellState[grid.width, grid.height]; // all Unknown by default
        if (testShips != null)
            SetShips(testShips);
    }

    public void SetShips(List<Vector2Int> shipList)
    {
        ships = new bool[grid.width, grid.height];
        shipCellsLeft = 0;

        if (shipList != null)
        {
            foreach (var c in shipList)
            {
                if (!grid.InBounds(c) || ships[c.x, c.y]) continue;
                ships[c.x, c.y] = true;
                shipCellsLeft++;
            }
        }

        if (visual != null)
            visual.ShowShips(ships);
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