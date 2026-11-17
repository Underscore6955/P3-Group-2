using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShipType
{
    public string navn;
    public int størrelse;
    public GameObject prefab;
}

public class Spawnboats : MonoBehaviour
{
    public BattleGrid grid;

    public List<ShipType> skibe = new List<ShipType>
    {
        new ShipType { navn = "Hangarskib", størrelse = 5 },
        new ShipType { navn = "Destroyer", størrelse = 4 },
        new ShipType { navn = "Ubåd", størrelse = 3 },
        new ShipType { navn = "Fregat", størrelse = 3 },
        new ShipType { navn = "Jolle", størrelse = 2 },
    };

    bool[,] optaget;

    void Start()
    {
        if (grid == null)
        {
            Debug.LogError("Assign the existing BattleGrid to Spawnboats.", this);
            enabled = false;
            return;
        }

        SpawnAlleSkibe();
    }

    public void SpawnAlleSkibe()
    {
        optaget = new bool[grid.width, grid.height];

        foreach (ShipType skib in skibe)
        {
            if (skib.prefab == null)
            {
                Debug.LogError($"Assign a prefab for {skib.navn}.", this);
                continue;
            }

            if (!SpawnSkib(skib))
                Debug.LogWarning($"Could not place {skib.navn} on the grid.", this);
        }
    }

    bool SpawnSkib(ShipType skib)
    {
        if (skib.størrelse <= 0 || skib.størrelse > Mathf.Max(grid.width, grid.height))
            return false;

        for (int forsøg = 0; forsøg < 100; forsøg++)
        {
            bool vandret = skib.størrelse <= grid.width
                && (skib.størrelse > grid.height || Random.value > 0.5f);

            int maxX = vandret ? grid.width - skib.størrelse : grid.width - 1;
            int maxY = vandret ? grid.height - 1 : grid.height - skib.størrelse;
            int startX = Random.Range(0, maxX + 1);
            int startY = Random.Range(0, maxY + 1);

            if (KanPlaceres(startX, startY, skib.størrelse, vandret))
            {
                Placer(skib, startX, startY, vandret);
                return true;
            }
        }

        return false;
    }

    bool KanPlaceres(int startX, int startY, int størrelse, bool vandret)
    {
        for (int i = 0; i < størrelse; i++)
        {
            int x = vandret ? startX + i : startX;
            int y = vandret ? startY : startY + i;
            if (optaget[x, y])
                return false;
        }

        return true;
    }

    void Placer(ShipType skib, int startX, int startY, bool vandret)
    {
        Vector3 position = Vector3.zero;
        for (int i = 0; i < skib.størrelse; i++)
        {
            int x = vandret ? startX + i : startX;
            int y = vandret ? startY : startY + i;
            optaget[x, y] = true;
            position += grid.CellToWorld(x, y);
        }
        position /= skib.størrelse;

        Quaternion rotation = Quaternion.identity;
        if (skib.størrelse > 1)
        {
            Vector3 direction = vandret
                ? grid.CellToWorld(startX + 1, startY) - grid.CellToWorld(startX, startY)
                : grid.CellToWorld(startX, startY + 1) - grid.CellToWorld(startX, startY);
            rotation = Quaternion.FromToRotation(Vector3.right, direction.normalized);
        }

        GameObject instans = Instantiate(skib.prefab, position, rotation, transform);
        instans.name = skib.navn;
    }
}
