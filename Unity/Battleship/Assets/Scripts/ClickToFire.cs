using UnityEngine;
using UnityEngine.InputSystem;

public class ClickToFire : MonoBehaviour
{
    public BoardState board;
    public BattleGrid grid;
    public Camera cam;
    public ParticleSpawner particleSpawner;

    [Header("Testing")]
    public bool fireOnPlayerBoardForTesting;
    public BoardState playerBoard;

    void Start()
    {
        var sound = FindAnyObjectByType<BackgroundSound>();
        board.AllShipsSunk += sound.PlayVictorySound;
        playerBoard.AllShipsSunk += sound.PlayLoseSound;
    }

    void Update()
    {
        BoardState targetBoard = board;
        BattleGrid targetGrid = grid;

        if (fireOnPlayerBoardForTesting)
        {
            if (playerBoard == null || playerBoard.grid == null)
            {
                Debug.LogError("Assign the player's BoardState and grid to test firing on the player board.", this);
                return;
            }

            targetBoard = playerBoard;
            targetGrid = playerBoard.grid;
        }

        if (targetBoard == null || targetGrid == null || cam == null) return;
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        // ray from the mouse onto a flat plane at the grid's height
        var plane = new Plane(Vector3.up, targetGrid.transform.position);
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        if (!plane.Raycast(ray, out float dist)) return;

        Vector2Int cell = targetGrid.WorldToCell(ray.GetPoint(dist));
        ShotResult result = targetBoard.Fire(cell);
        if (result == ShotResult.Hit || result == ShotResult.Miss)
        {
            if (particleSpawner == null)
                Debug.LogError("Assign a ParticleSpawner to enable shot effects.", this);
            else if (result == ShotResult.Hit)
                particleSpawner.SpawnHit(targetGrid.CellToWorld(cell.x, cell.y), null);
            else
                particleSpawner.SpawnMiss(targetGrid.CellToWorld(cell.x, cell.y));
        }

        Debug.Log($"{targetGrid.CellName(cell)}: {result}");
    }
}