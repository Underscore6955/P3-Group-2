using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Spawnboats : MonoBehaviour
{
    [SerializeField] BattleGrid grid;
    [SerializeField] private Dictionary<GameObject, int> ships = new Dictionary<GameObject, int>();
	Dictionary<List<Vector2Int>, GameObject> spawnedShips = new Dictionary<List<Vector2Int>, GameObject>();

	private void Start()
	{
        spawnedShips = new();
		if (grid == null)
            grid = GetComponent<BattleGrid>();
	}

	public void SetBoats(List<List<Vector2Int>> ships)
    {
        foreach (List<Vector2Int> boat in ships)
        {
            SpawnBoat(boat);
        }
    }
    GameObject FindShip(int size)
    {
        List<GameObject> matchingShips= new List<GameObject>();
        foreach (KeyValuePair<GameObject, int> curShip in ships)
        {
            if (curShip.Value == size)
            {
                matchingShips.Add(curShip.Key);
            }
        }
        return matchingShips[Random.Range(0,matchingShips.Count)]; 
    }
    void SpawnBoat(List<Vector2Int> boat)
    {
        GameObject curBoat = Instantiate(FindShip(BoatSize(boat)));
        curBoat.transform.position = FindBoatLoc(boat);
        curBoat.transform.eulerAngles = FindBoatRotation(boat);
        curBoat.transform.SetParent(null);
        spawnedShips.Add(GetAllCoords(boat), curBoat);
	}
    public static int BoatSize(List<Vector2Int> boat)
    {
        return Mathf.Max(Mathf.Abs(boat[0].x - boat[1].x), Mathf.Abs(boat[0].y - boat[1].y))+1;
    }
    Vector3 FindBoatLoc(List<Vector2Int> boat)
    {
        /*if (BoatSize(boat) == 5) { 
            print(grid.CellToWorld(boat[0].x, boat[0].y)); print(grid.CellToWorld(boat[1].x, boat[1].y));
        }*/
        return Vector3.Lerp(grid.CellToWorld(boat[0].x, boat[0].y), grid.CellToWorld(boat[1].x, boat[1].y), 0.5f) + new Vector3(0,10,0);
    }
    Vector3 FindBoatRotation(List<Vector2Int> boat)
    {
        return new Vector3(0, ((Mathf.Abs(boat[0][0] - boat[1][0]) > Mathf.Abs(boat[0][1] - boat[1][1])) ? 0 : 90), 0);
    }

    public GameObject GetShipObj(Vector2Int coords) => spawnedShips.Single(c => c.Key.Contains(coords)).Value;

	List<Vector2Int> GetAllCoords(List<Vector2Int> c)
    {
		List<Vector2Int> coords = new();
		int minX = c[0].x;
		int maxX = c[1].x;
		int minY = c[0].y;
		int maxY = c[1].y;
		for (int x = minX; x <= maxX; x++)
		{
			for (int y = minY; y <= maxY; y++)
			{
				coords.Add(new Vector2Int(x, y));
			}
		}
		return coords;
	}

    public void CheckShips(Vector2Int hit)
    {
		foreach (KeyValuePair<List<Vector2Int>, GameObject> i in spawnedShips)
        {
            print("contains? " + i.Key.Contains(hit));
            if (i.Key.Contains(hit))
            {
                //i.Key.Remove(hit);
				//print("list length 0? " + (i.Key.Count <= 0));
				if (i.Value.GetComponentsInChildren<ParticleSystem>().Count() == i.Key.Count()-1) StartCoroutine(SinkShip(i));
                return;
            }
        }
	}

    IEnumerator SinkShip(KeyValuePair<List<Vector2Int>, GameObject> ship)
	{
        ship.Value.GetComponentInChildren<Rigidbody>().mass = 250;
        foreach (ParticleSystem i in ship.Value.GetComponentsInChildren<ParticleSystem>())
        {
			i.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            ParticleSystem.MainModule m = i.main;
            m.simulationSpeed *= 3;
		}
        yield return new WaitForSeconds(5);
		Destroy(ship.Value);
		spawnedShips.Remove(ship.Key);
	}
}
