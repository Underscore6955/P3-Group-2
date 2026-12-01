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

        if (radarVisual == null)
        {
            Debug.LogError("EnemyFogOfWar requires a GridVisual on this object or an assigned radar visual.", this);
            enabled = false;
            return;
        }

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
