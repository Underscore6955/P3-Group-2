using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

public class ShipReader : MonoBehaviour
{
    public BattleGrid grid;
    public GridVisual visual;
    public BoardState board;
    // UDP-porten, hvor programmet modtager skibsdata.
    //public int port = 5005;

    [Header("Fake input for testing")]
    public List<Vector2Int> testShips;

    public bool[,] shipCells;

    /* UdpClient client;
    readonly Queue<string> incoming = new Queue<string>(); */

    //Ship coordinates can be changed in server.py, remember the run the server.
    //Didnt delete anything yet, only commenting things out for testing purposes
    //Feel free to uncomment :)
	private void Awake()
	{
		testShips = gameObject.GetComponent<ReqData>().Test();
	}

	void Start()
    {
        shipCells = new bool[grid.width, grid.height];
        if (board == null)
            board = FindAnyObjectByType<BoardState>();

		if (testShips != null)
            SetShips(testShips);

        /* client = new UdpClient(port);
         * client.BeginReceive(OnReceive, null); */
    }

    /*void OnReceive(System.IAsyncResult ar)
    {
        var ep = new IPEndPoint(IPAddress.Any, 0);
        byte[] data = client.EndReceive(ar, ref ep);
        // Modtagelsen sker asynkront; gem beskeden, så Unity kan behandle den senere.
        lock (incoming) incoming.Enqueue(Encoding.UTF8.GetString(data));
        client.BeginReceive(OnReceive, null);
    }

    void Update()
    {
        // Unity-funktioner skal bruges på hovedtråden, så beskederne behandles her.
        lock (incoming)
            while (incoming.Count > 0)
                SetShips(Parse(incoming.Dequeue()));
    }

    // Beskedformat: "1,2;1,3;1,4", hvor hvert koordinatsæt er en skibscelle.
    List<Vector2Int> Parse(string msg)
    {
        var list = new List<Vector2Int>();
        foreach (var pair in msg.Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries))
        {
            var p = pair.Split(',');
            list.Add(new Vector2Int(int.Parse(p[0]), int.Parse(p[1])));
        }
        return list;
    }*/

    public void SetShips(List<Vector2Int> cells)
    {
        shipCells = new bool[grid.width, grid.height];
        if (cells != null)
        {
            foreach (var c in cells)
                if (grid.InBounds(c)) shipCells[c.x, c.y] = true;
        }

        if (visual != null)
            visual.ShowShips(shipCells);
        if (board != null)
            board.SetShips(cells);
    }

    [ContextMenu("Apply test ships")]
    void ApplyTest() => SetShips(testShips);

    //void OnDestroy() => client?.Close();
}