using UnityEngine;

public class EnemyFogOfWar : MonoBehaviour
{
    public GridVisual radarVisual;

    [Header("Testing")]
    public bool revealEnemyShipsForTesting;

    bool appliedVisibility;

    void Awake()
    {
        if (radarVisual == null)
            radarVisual = GetComponent<GridVisual>();

        ApplyVisibility();
    }

    void Update()
    {
        if (appliedVisibility != revealEnemyShipsForTesting)
            ApplyVisibility();
    }

    void ApplyVisibility()
    {
        radarVisual.SetShipsVisible(revealEnemyShipsForTesting);
        appliedVisibility = revealEnemyShipsForTesting;
    }
}
