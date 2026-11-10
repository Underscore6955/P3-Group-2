using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

public class ShipReader : MonoBehaviour
{
    public BattleGrid grid;
    public GridVisual visual;
    public int port = 5005;

    [Header("Fake input for testing")]
    public List<Vector2Int> testShips;

    public bool[,] shipCells;

    UdpClient client;
    readonly Queue<string> incoming = new Queue<string>();

    void Start()
    {
        shipCells = new bool[grid.width, grid.height];
        client = new UdpClient(port);
        client.BeginReceive(OnReceive, null);
    }

    void OnReceive(System.IAsyncResult ar)
    {
        var ep = new IPEndPoint(IPAddress.Any, 0);
        byte[] data = client.EndReceive(ar, ref ep);
        lock (incoming) incoming.Enqueue(Encoding.UTF8.GetString(data));
        client.BeginReceive(OnReceive, null);
    }

    void Update()
    {
        // Unity API can only be used on the main thread, so handle messages here
        lock (incoming)
            while (incoming.Count > 0)
                SetShips(Parse(incoming.Dequeue()));
    }

    // message format: "1,2;1,3;1,4"
    List<Vector2Int> Parse(string msg)
    {
        var list = new List<Vector2Int>();
        foreach (var pair in msg.Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries))
        {
            var p = pair.Split(',');
            list.Add(new Vector2Int(int.Parse(p[0]), int.Parse(p[1])));
        }
        return list;
    }

    public void SetShips(List<Vector2Int> cells)
    {
        shipCells = new bool[grid.width, grid.height];
        foreach (var c in cells)
            if (grid.InBounds(c)) shipCells[c.x, c.y] = true;
        visual.ShowShips(shipCells);
    }

    [ContextMenu("Apply test ships")]
    void ApplyTest() => SetShips(testShips);

    void OnDestroy() => client?.Close();
}