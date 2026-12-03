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

    public GameObject SpawnBaad(string navn, List<Vector2Int> celler)
    {
        ShipType skib = skibe.Find(s => s.navn == navn);
        if (skib == null)
        {
            Debug.LogError($"Fandt ikke bådtypen '{navn}'.", this);
            return null;
        }

        if (skib.prefab == null)
        {
            Debug.LogError($"Båden {skib.navn} mangler en prefab.", this);
            return null;
        }

        if (celler == null || celler.Count != skib.størrelse)
        {
            Debug.LogWarning(
                $"{skib.navn} kræver {skib.størrelse} celler, men fik {celler?.Count ?? 0}.",
                this);
            return null;
        }

        Vector2Int firstCell = celler[0];
        int minX = firstCell.x;
        int maxX = firstCell.x;
        int minY = firstCell.y;
        int maxY = firstCell.y;
        bool sameRow = true;
        bool sameColumn = true;
        HashSet<Vector2Int> uniqueCells = new HashSet<Vector2Int>();

        foreach (Vector2Int cell in celler)
        {
            if (!grid.InBounds(cell) || !uniqueCells.Add(cell))
            {
                Debug.LogWarning("Bådens celler skal være unikke og inden for gridet.", this);
                return null;
            }

            sameRow &= cell.y == firstCell.y;
            sameColumn &= cell.x == firstCell.x;
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);
            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        if (sameRow && maxX - minX + 1 == skib.størrelse)
            return SpawnBaad(skib, minX, firstCell.y, true);

        if (sameColumn && maxY - minY + 1 == skib.størrelse)
            return SpawnBaad(skib, firstCell.x, minY, false);

        Debug.LogWarning(
            $"Cellerne for {skib.navn} skal ligge sammenhængende på én række eller kolonne.",
            this);
        return null;
    }

    public List<GameObject> SpawnBoatsFromCells(List<Vector2Int> cells)
    {
        List<GameObject> spawnedBoats = new List<GameObject>();
        if (cells == null || cells.Count == 0)
        {
            Debug.LogWarning("Der er ingen skibsceller at spawne fra.", this);
            return spawnedBoats;
        }

        HashSet<Vector2Int> allCells = new HashSet<Vector2Int>();
        foreach (Vector2Int cell in cells)
        {
            if (!grid.InBounds(cell) || !allCells.Add(cell))
            {
                Debug.LogWarning("Skibscellerne skal være unikke og inden for gridet.", this);
                return spawnedBoats;
            }
        }

        List<List<Vector2Int>> groups = FindCellGroups(cells, allCells);
        List<ShipType> availableShips = new List<ShipType>(skibe);
        List<BoatSpawnPlan> plans = new List<BoatSpawnPlan>();

        foreach (List<Vector2Int> group in groups)
        {
            ShipType ship = availableShips.Find(
                s => s != null && s.størrelse == group.Count && s.prefab != null);
            if (ship == null)
            {
                ShipType withoutPrefab = availableShips.Find(
                    s => s != null && s.størrelse == group.Count);
                if (withoutPrefab != null)
                {
                    Debug.LogError($"Båden {withoutPrefab.navn} mangler en prefab.", this);
                    availableShips.Remove(withoutPrefab);
                }
                else
                {
                    Debug.LogWarning(
                        $"Ingen ledig bådtype passer til en gruppe på {group.Count} celler.",
                        this);
                }
                continue;
            }

            if (!TryGetStraightPlacement(group, out int startX, out int startY, out bool horizontal))
            {
                Debug.LogWarning(
                    $"Gruppen på {group.Count} celler skal være en ubrudt række eller kolonne.",
                    this);
                continue;
            }

            if (!KanPlaceres(startX, startY, ship.størrelse, horizontal))
            {
                Debug.LogWarning($"Der er allerede en båd på nogle af {ship.navn}s celler.", this);
                continue;
            }

            plans.Add(new BoatSpawnPlan(ship, startX, startY, horizontal));
            availableShips.Remove(ship);
        }

        foreach (BoatSpawnPlan plan in plans)
            spawnedBoats.Add(Placer(plan.ship, plan.startX, plan.startY, plan.horizontal));

        return spawnedBoats;
    }

    List<List<Vector2Int>> FindCellGroups(List<Vector2Int> cells, HashSet<Vector2Int> allCells)
    {
        List<List<Vector2Int>> groups = new List<List<Vector2Int>>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        foreach (Vector2Int cell in cells)
        {
            if (!visited.Add(cell))
                continue;

            List<Vector2Int> group = new List<Vector2Int>();
            Queue<Vector2Int> pending = new Queue<Vector2Int>();
            pending.Enqueue(cell);

            while (pending.Count > 0)
            {
                Vector2Int current = pending.Dequeue();
                group.Add(current);

                Vector2Int[] neighbours =
                {
                    new Vector2Int(current.x - 1, current.y),
                    new Vector2Int(current.x + 1, current.y),
                    new Vector2Int(current.x, current.y - 1),
                    new Vector2Int(current.x, current.y + 1)
                };

                foreach (Vector2Int neighbour in neighbours)
                {
                    if (allCells.Contains(neighbour) && visited.Add(neighbour))
                        pending.Enqueue(neighbour);
                }
            }

            groups.Add(group);
        }

        return groups;
    }

    bool TryGetStraightPlacement(
        List<Vector2Int> cells,
        out int startX,
        out int startY,
        out bool horizontal)
    {
        startX = 0;
        startY = 0;
        horizontal = false;
        if (cells == null || cells.Count == 0)
            return false;

        Vector2Int first = cells[0];
        int minX = first.x;
        int maxX = first.x;
        int minY = first.y;
        int maxY = first.y;
        bool sameRow = true;
        bool sameColumn = true;

        foreach (Vector2Int cell in cells)
        {
            sameRow &= cell.y == first.y;
            sameColumn &= cell.x == first.x;
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);
            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        if (sameRow && maxX - minX + 1 == cells.Count)
        {
            startX = minX;
            startY = first.y;
            horizontal = true;
            return true;
        }

        if (sameColumn && maxY - minY + 1 == cells.Count)
        {
            startX = first.x;
            startY = minY;
            return true;
        }

        return false;
    }

    sealed class BoatSpawnPlan
    {
        public readonly ShipType ship;
        public readonly int startX;
        public readonly int startY;
        public readonly bool horizontal;

        public BoatSpawnPlan(ShipType ship, int startX, int startY, bool horizontal)
        {
            this.ship = ship;
            this.startX = startX;
            this.startY = startY;
            this.horizontal = horizontal;
        }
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

        Vector3 retning = vandret
            ? grid.CellToWorld(startX + 1, startY) - grid.CellToWorld(startX, startY)
            : grid.CellToWorld(startX, startY + 1) - grid.CellToWorld(startX, startY);
        retning.y = 0f;

        GameObject instans = Instantiate(skib.prefab, position, Quaternion.identity, transform);
        instans.name = skib.navn;

        BoxCollider pladsCollider = instans.GetComponent<BoxCollider>();
        if (pladsCollider == null)
            pladsCollider = instans.AddComponent<BoxCollider>();

        Renderer[] synligeDele = instans.GetComponentsInChildren<Renderer>();
        float desiredLength = skib.størrelse * grid.cellSize;
        bool lengthAlongX = true;
        if (synligeDele.Length == 0)
        {
            Debug.LogWarning($"Prefab'en for {skib.navn} har ingen Renderer og kan ikke skaleres.", instans);
        }
        else
        {
            float lengthX = FindLengthAlongAxis(synligeDele, Vector3.right);
            float lengthZ = FindLengthAlongAxis(synligeDele, Vector3.forward);
            lengthAlongX = lengthX >= lengthZ;
            Vector3 localLengthAxis = lengthAlongX ? Vector3.right : Vector3.forward;
            float currentLength = lengthAlongX ? lengthX : lengthZ;

            if (currentLength > 0.001f)
            {
                Vector3 skala = instans.transform.localScale;
                if (lengthAlongX)
                    skala.x *= desiredLength / currentLength;
                else
                    skala.z *= desiredLength / currentLength;
                instans.transform.localScale = skala;

                instans.transform.rotation =
                    Quaternion.FromToRotation(localLengthAxis, retning.normalized);
            }
            else
            {
                Debug.LogWarning($"Kunne ikke måle længden på prefab'en for {skib.navn}.", instans);
            }
        }

        if (synligeDele.Length > 0)
        {
            Bounds modelOmraade = synligeDele[0].bounds;
            for (int i = 1; i < synligeDele.Length; i++)
                modelOmraade.Encapsulate(synligeDele[i].bounds);

            Vector3 centerOffset = position - modelOmraade.center;
            instans.transform.position += centerOffset;
        }

        float skalaX = Mathf.Max(Mathf.Abs(instans.transform.lossyScale.x), 0.001f);
        float skalaY = Mathf.Max(Mathf.Abs(instans.transform.lossyScale.y), 0.001f);
        float skalaZ = Mathf.Max(Mathf.Abs(instans.transform.lossyScale.z), 0.001f);
        pladsCollider.center = instans.transform.InverseTransformPoint(position);
        pladsCollider.size = lengthAlongX
            ? new Vector3(desiredLength / skalaX, 1f / skalaY, grid.cellSize / skalaZ)
            : new Vector3(grid.cellSize / skalaX, 1f / skalaY, desiredLength / skalaZ);

        Rigidbody rigidbody = instans.GetComponent<Rigidbody>();
        if (rigidbody != null)
        {
            rigidbody.constraints =
                RigidbodyConstraints.FreezePositionX |
                RigidbodyConstraints.FreezePositionZ |
                RigidbodyConstraints.FreezeRotationX |
                RigidbodyConstraints.FreezeRotationY |
                RigidbodyConstraints.FreezeRotationZ;
            rigidbody.linearVelocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
        }
        return instans;
    }

    float FindLengthAlongAxis(Renderer[] renderers, Vector3 axis)
    {
        float min = float.PositiveInfinity;
        float max = float.NegativeInfinity;

        foreach (Renderer renderer in renderers)
        {
            Bounds bounds = renderer.bounds;
            Vector3 center = bounds.center;
            Vector3 extents = bounds.extents;

            for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 corner = center + Vector3.Scale(extents, new Vector3(x, y, z));
                float projection = Vector3.Dot(corner, axis);
                min = Mathf.Min(min, projection);
                max = Mathf.Max(max, projection);
            }
        }

        return max - min;
    }

    //For board clearing, unnecessary in final build
    public void ResetBoats()
    {
		optaget = new bool[grid.width, grid.height];
        foreach (Rigidbody i in GetComponentsInChildren<Rigidbody>())
        {
            Destroy(i.gameObject);
        }
	} 
}
