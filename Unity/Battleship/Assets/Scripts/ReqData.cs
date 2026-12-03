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
    Spawnboats spawnBoats;

    public byte[] img = Encoding.ASCII.GetBytes("Will be used to send an image later.");
    byte[] boats = Encoding.ASCII.GetBytes("Will be used to send boats later.");

	private void Awake()
	{
        shipReader = gameObject.GetComponent<ShipReader>();
        spawnBoats = FindAnyObjectByType<Spawnboats>();
	}

	//Changes to match the format used in ShipReader
	public List<Vector2Int> GetShips(List<List<List<int>>> list)
    {
        List<Vector2Int> test = new();
        foreach (var i in list)
        {
            int minX = i[0][0];
            int maxX = i[1][0];
            int minY = i[0][1];
            int maxY = i[1][1];
			for (int x = minX; x <= maxX; x++)
            {
				for (int y = minY; y <= maxY; y++)
				{
                    test.Add(new Vector2Int(x, y));
				}
			}
		}
        return test;
    }

    public List<Vector2Int> GetShipsTemp(List<List<int>> list)
    {
        List<Vector2Int> test = new();
        foreach (var i in list)
        {
            test.Add(new Vector2Int(i[0], i[1]));
		}
		return test;
    }

    public List<List<int>> SendShips(List<Vector2Int> list)
    {
        List<List<int>> test = new();
        for (int i = 0; i < list.Count; i++)
        {
            test.Add(new List<int> { list[i].x, list[i].y });
        }
        return test;
    }

    public void Tex2Byte(Texture2D tex, List<Vector2Int> list)
    {
        img = tex.EncodeToJPG();
        boats = Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(SendShips(list)));

		shipReader.SetShips(Test());
        if (shipReader.boatSpawner)
        {
            spawnBoats.ResetBoats();
			shipReader.SpawnBoatsFromCells(shipReader.testShips);
		}
		print("same gameObject: " + (shipReader.gameObject.name == gameObject.name));
	}

    //Runs when called, will disconnect when it recieves a message.
    //Server only needs to be online when this method is called.
	public List<Vector2Int> Test()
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

				print($"sending boats, with the size of {boats.Length}");
				client.Send(boats);

				recieved = new byte[1024];

                int byteRecieved = client.Receive(recieved);

				//List<List<List<int>>> data = JsonConvert.DeserializeObject<List<List<List<int>>>>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
				List < List<int> > data = JsonConvert.DeserializeObject<List<List<int>>>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
				print($"Message from server: {Encoding.ASCII.GetString(recieved, 0, byteRecieved)}, will now disconnect from server.");

                return GetShipsTemp(data);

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
        return null;
	}
}
