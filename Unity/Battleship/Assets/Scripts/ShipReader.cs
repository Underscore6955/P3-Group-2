using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

public enum ShipSide { Player, Enemy }

public class ShipReader : MonoBehaviour
{
    public ShipSide side;
    public BoardState board;

    /*[Header("Network input")]
    [Tooltip("Enable this side's independent UDP input.")]
    public bool listenForUdp = true;
    public int port = 5005;*/

    [Header("Ships for this side (testing)")]
    public List<Vector2Int> testShips;

    //public bool[,] shipCells;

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
        if (board == null || board.grid == null || board.visual == null)
        {
            Debug.LogError("Assign this ShipReader to its side's BoardState, with a grid and visual.", this);
            enabled = false;
            return;
        }

		if (testShips != null)
            SetShips(testShips);

        /* if (listenForUdp)
        {
            client = new UdpClient(port);
            client.BeginReceive(OnReceive, null);
        }*/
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
        board.SetShips(cells);
    }

    [ContextMenu("Apply test ships")]
    void ApplyTest() => SetShips(testShips);

    //void OnDestroy() => client?.Close();
}