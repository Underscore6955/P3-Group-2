using UnityEngine;
using UnityEngine.InputSystem;

public class ClickToFire : MonoBehaviour
{
    public BoardState board;
    public BattleGrid grid;
    public Camera cam;

    void Update()
    {
        if (board == null || grid == null || cam == null) return;
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        // ray from the mouse onto a flat plane at the grid's height
        var plane = new Plane(Vector3.up, grid.transform.position);
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        if (!plane.Raycast(ray, out float dist)) return;

        Vector2Int cell = grid.WorldToCell(ray.GetPoint(dist));
        ShotResult result = board.Fire(cell);
        Debug.Log($"{grid.CellName(cell)}: {result}");
    }
}