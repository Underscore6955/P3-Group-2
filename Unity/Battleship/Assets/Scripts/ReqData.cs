using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;

public class ReqData : MonoBehaviour
{
    ShipReader shipReader;
    BoardState boardState;
    Spawnboats spawnBoats;
    TakePicture takePic;
    public string gameID;
    Socket client = null;
    public bool host = false;

	private void Awake()
	{
        shipReader = GetComponent<ShipReader>();
        boardState = shipReader.board;
        spawnBoats = FindAnyObjectByType<Spawnboats>();
        takePic = FindAnyObjectByType<TakePicture>();
        if (host) HostServer();
	}

	//Changes to match the format used in ShipReader
	public List<List<Vector2Int>> GetShips(List<List<List<int>>> list)
    {
        List<List<Vector2Int>> test = new();
        foreach (List<List<int>> i in list)
        {
            List<Vector2Int> val = new();
            for (int j = 0; j < i.Count; j++)
            {
                val.Add(new Vector2Int(i[j][0], i[j][1]));
                if ((1 + j) % 2 == 0)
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
            int minX = i[0].x;
            int maxX = i[1].x;
            int minY = i[0].y;
            int maxY = i[1].y;
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    test.Add(new Vector2Int(x, y));
                    //Debug.Log($"{(x, y)}");
                }
            }
        }
        return test;
    }

    //Runs when called, will disconnect when it recieves a message.
    //Server only needs to be online when this method is called.
	public void SendImg(Texture2D tex)
    {
        byte[] img = tex.EncodeToJPG();
		try
		{
			//IPHostEntry server = Dns.GetHostEntry(Dns.GetHostName());
			IPAddress addr = IPAddress.Parse("127.0.0.1"); //LocalHost IP
            IPEndPoint endPt = new IPEndPoint(addr, 5005);

            if (client == null)
            {
				client = new Socket(addr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				client.Connect(endPt);
			}

            try
			{
				//client.Connect(endPt);
                print($"Socket connected to: {client.RemoteEndPoint.ToString()}");
				byte[] recieved = new byte[64];

				client.Send(Encoding.UTF8.GetBytes(gameID.ToString()));
				//print($"bool: {boat} to byte: {Convert.ToSByte(boat)}");
				print($"script: {name}, sending: {img}, with the size of {img.Length}");
                if (host) client.Send(new byte[] { Convert.ToByte(spawnBoats.transform.childCount <= 0) });
                else client.Send(new byte[] { Convert.ToByte(true) });
				//print((spawnBoats.transform.childCount <= 0) + ": " + Convert.ToByte(spawnBoats.transform.childCount <= 0));
				client.Send(Encoding.ASCII.GetBytes(img.Length.ToString()));

				client.Receive(recieved);
				client.Send(img);

				//print($"sending boats, with the size of {boats.Length}");
				//client.Send(boats);

				recieved = new byte[1024];

                int byteRecieved = client.Receive(recieved);

				print($"byteRecieved: {byteRecieved}");
				if (byteRecieved <= 0 && shipReader.side == 0)
				{
					//client.Close();
					takePic.TakePic();
                    return;
                }

				(Vector2Int?, List<List<Vector2Int>>) toReturn = (null, null);
                try
                {
                    List<List<List<int>>> data = JsonConvert.DeserializeObject<List<List<List<int>>>>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
                    toReturn.Item2 = GetShips(data);
                    print(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
                }
                catch
                {
                    List<int> data = JsonConvert.DeserializeObject<List<int>>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
                    toReturn.Item1 = new Vector2Int(data[0], data[1]);
                }
                print($"Message from server: {Encoding.ASCII.GetString(recieved, 0, byteRecieved)}"); //, will now disconnect from server.");
                sendDataToUnity(toReturn);
                //return GetShips(data);
            }
            catch (Exception e)
            {
                //client.Close();
                print(e);
			}
		}
		catch (Exception e)
		{
			print(e);
		}
	}
    void sendDataToUnity((Vector2Int?, List<List<Vector2Int>>) data)
    {
        if (data.Item1 != null) boardState.Fire(data.Item1.Value);
        if (data.Item2 != null && data.Item2.Count > 0)
        {
            shipReader.SetShips(data.Item2);
            if (shipReader.boatSpawner)
            {
                spawnBoats.ResetBoats();
                shipReader.SpawnBoatsFromCells(GetShipsTemp(data.Item2));
            }
        }
    }

    public void HostServer()
    {
		try
		{
			IPAddress addr = IPAddress.Parse("127.0.0.1"); //LocalHost IP
			IPEndPoint endPt = new IPEndPoint(addr, 5005);

			client = new Socket(addr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

			try
			{
				client.Connect(endPt);
				print($"Socket connected to: {client.RemoteEndPoint.ToString()}, by {name}");

				client.Send(new byte[] { Convert.ToByte(0) });

				byte[] recieved = new byte[64];

				int byteRecieved = client.Receive(recieved);

                print(byteRecieved);

                gameID = Encoding.UTF8.GetString(recieved, 0, byteRecieved);

				try
				{
					gameID = Encoding.UTF8.GetString(recieved, 0, byteRecieved);
                    foreach (ReqData i in FindObjectsByType<ReqData>())
                    {
                        i.gameID = gameID;
                    }
				}
                catch
                {
                    print("Server didn't respond :(");
                }

				print($"Message from server: {gameID}");
			}
			catch (Exception e)
			{
				print(e);
			}
		}
		catch (Exception e)
		{
			print(e);
		}
	}

	private void OnDestroy()
	{
        client?.Close();
	}
}
