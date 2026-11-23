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

    void Awake()
    {
        if (grid == null)
        {
            Debug.LogError("Træk dit BattleGrid ind i Spawnboats.", this);
            enabled = false;
            return;
        }
        optaget = new bool[grid.width, grid.height];
    }

    // Spawn en båd via dens index i listen
    public GameObject SpawnBaad(int index)
    {
        if (index < 0 || index >= skibe.Count) return null;
        return SpawnBaad(skibe[index]);
    }

    // Spawn en båd via navn, fx SpawnBaad("Ubåd")
    public GameObject SpawnBaad(string navn)
    {
        ShipType skib = skibe.Find(s => s.navn == navn);
        return skib != null ? SpawnBaad(skib) : null;
    }

    // Spawn på en bestemt celle (til når spilleren selv placerer)
    public GameObject SpawnBaad(ShipType skib, int startX, int startY, bool vandret)
    {
        if (skib == null || skib.prefab == null) return null;
        if (!ErIndenforGrid(startX, startY, skib.størrelse, vandret)) return null;
        if (!KanPlaceres(startX, startY, skib.størrelse, vandret)) return null;
        return Placer(skib, startX, startY, vandret);
    }

    // Spawn på en tilfældig ledig plads
    public GameObject SpawnBaad(ShipType skib)
    {
        if (skib == null || skib.prefab == null)
        {
            Debug.LogError("Båden mangler en prefab.", this);
            return null;
        }

        for (int forsøg = 0; forsøg < 100; forsøg++)
        {
            bool vandret = Random.value > 0.5f;
            int maxX = vandret ? grid.width - skib.størrelse : grid.width - 1;
            int maxY = vandret ? grid.height - 1 : grid.height - skib.størrelse;
            if (maxX < 0 || maxY < 0) continue;

            int x = Random.Range(0, maxX + 1);
            int y = Random.Range(0, maxY + 1);

            if (KanPlaceres(x, y, skib.størrelse, vandret))
                return Placer(skib, x, y, vandret);
        }

        Debug.LogWarning($"Kunne ikke placere {skib.navn}.", this);
        return null;
    }

    bool ErIndenforGrid(int startX, int startY, int størrelse, bool vandret)
    {
        int slutX = vandret ? startX + størrelse - 1 : startX;
        int slutY = vandret ? startY : startY + størrelse - 1;
        return startX >= 0 && startY >= 0 && slutX < grid.width && slutY < grid.height;
    }

    bool KanPlaceres(int startX, int startY, int størrelse, bool vandret)
    {
        for (int i = 0; i < størrelse; i++)
        {
            int x = vandret ? startX + i : startX;
            int y = vandret ? startY : startY + i;
            if (optaget[x, y]) return false;
        }
        return true;
    }

    GameObject Placer(ShipType skib, int startX, int startY, bool vandret)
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
            Vector3 retning = vandret
                ? grid.CellToWorld(startX + 1, startY) - grid.CellToWorld(startX, startY)
                : grid.CellToWorld(startX, startY + 1) - grid.CellToWorld(startX, startY);
            rotation = Quaternion.FromToRotation(Vector3.right, retning.normalized);
        }

        GameObject instans = Instantiate(skib.prefab, position, rotation, transform);
        instans.name = skib.navn;
        return instans;
    }
}
