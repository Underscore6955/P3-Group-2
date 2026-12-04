using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

public class ReqData : MonoBehaviour
{
    ShipReader shipReader;
    BoardState boardState;
    Spawnboats spawnBoats;

    //public byte[] img = Encoding.ASCII.GetBytes("Will be used to send an image later.");
    byte[] boats = Encoding.ASCII.GetBytes("Will be used to send boats later.");

	private void Awake()
	{
        shipReader = gameObject.GetComponent<ShipReader>();
        boardState = gameObject.GetComponent<BoardState>();
        spawnBoats = FindAnyObjectByType<Spawnboats>();
	}

	//Changes to match the format used in ShipReader
	public List<List<Vector2Int>> GetShips(List<List<List<int>>> list)
    {
        List<List<Vector2Int>> test = new();
        foreach (var i in list)
        {
            print("HIIIIIIII");
            List<Vector2Int> val = new();
            for (int j = 0; j < i.Count; j++)
            {
                val.Add(new Vector2Int(i[j][0], i[j][1]));
                if (j + 1 % 2 == 0)
                {
                    test.Add(val);
                    dummy = val;
                    val = new();
                }
            }
        }
        return test;
    }
    public List<Vector2Int> dummy = new List<Vector2Int>();
    public List<Vector2Int> dummy2 = new List<Vector2Int>();
    public List<Vector2Int> GetShipsTemp(List<List<Vector2Int>> list)
    {
        List<Vector2Int> test = new();
        foreach (List<Vector2Int> i in list)
        {
            dummy = i;
            print("Boo");
            int minX = i[0].x;
            int maxX = i[1].x;
            int minY = i[0].y;
            int maxY = i[1].y;
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    test.Add(new Vector2Int(x, y));
                    Debug.Log(x + " " + y);
                }
            }
        }
        return test;
    }

    public void Tex2Byte(Texture2D tex)
    {
        SendImg(tex.EncodeToJPG());
	}

    //Runs when called, will disconnect when it recieves a message.
    //Server only needs to be online when this method is called.
	public void SendImg(byte[] img)
    {
        try
        {
            //IPHostEntry server = Dns.GetHostEntry(Dns.GetHostName());
            IPAddress addr = IPAddress.Parse("127.0.0.1"); //LocalHost IP
            IPEndPoint endPt = new IPEndPoint(addr, 5005);

            Socket client = new Socket(addr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                client.Connect(endPt);
                print($"Socket connected to: {client.RemoteEndPoint.ToString()}");
				byte[] recieved = new byte[64];

				print($"sending: {img}, with the size of {img.Length}");
                client.Send(Encoding.ASCII.GetBytes(img.Length.ToString()));

				client.Receive(recieved);
				client.Send(img);

				//print($"sending boats, with the size of {boats.Length}");
				//client.Send(boats);

				recieved = new byte[1024];

                int byteRecieved = client.Receive(recieved);

                (Vector2Int?, List<List<Vector2Int>>) toReturn = (null, null);
                try
                {
                    List<List<List<int>>> data = JsonConvert.DeserializeObject<List<List<List<int>>>>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
                    toReturn.Item2 = GetShips(data);
                    print(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
                }
                catch
                {
                    Vector2Int data = JsonConvert.DeserializeObject<Vector2Int>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
                    toReturn.Item1 = data;
                }
				print($"Message from server: {Encoding.ASCII.GetString(recieved, 0, byteRecieved)}, will now disconnect from server.");
                sendDataToUnity(toReturn);
                //return GetShips(data);
            }
            catch (Exception e)
            {
                print(e.ToString());
            }
		}
		catch (Exception e)
		{
			print(e.ToString());
		}
	}
    void sendDataToUnity((Vector2Int?, List<List<Vector2Int>>) data)
    {
        if (data.Item1 != null) boardState.Fire(data.Item1.Value);
        if (data.Item2.Count > 0)
        {
            print(data.Item2);
            shipReader.SetShips(data.Item2);
            if (shipReader.boatSpawner)
            {
                spawnBoats.ResetBoats();
                Debug.Log("HELOOOOOOOOOO");
                shipReader.SpawnBoatsFromCells(GetShipsTemp(data.Item2));
            }
            print("same gameObject: " + (shipReader.gameObject.name == gameObject.name));
        }
    }
}
