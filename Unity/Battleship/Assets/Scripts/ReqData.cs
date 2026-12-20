using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ReqData : MonoBehaviour
{
	//ShipReader shipReader;
	[SerializeField] BoardState boardState;
	[SerializeField] BoardState enemy;
	ParticleSpawner effects;
	//Spawnboats spawnBoats;
	[SerializeField] TakePicture takePic;
    public bool boatTime = true;
	public bool host = false;
    
    [SerializeField] public static string gameID;
	[SerializeField] public TextMeshProUGUI codeDisplay;
    public static IPAddress addr = null;
	Socket client = null;

	public List<Vector2Int> dummy = new List<Vector2Int>();

	private void Awake()
	{
        //shipReader = GetComponent<ShipReader>();
        boardState = GetComponentInChildren<BoardState>();
		effects = FindAnyObjectByType<ParticleSpawner>();
        //spawnBoats = FindAnyObjectByType<Spawnboats>();
        takePic = FindAnyObjectByType<TakePicture>();
        if (string.IsNullOrEmpty(gameID)) HostServer();
		else codeDisplay.text += gameID;
		if (addr == null) addr = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);//IPAddress.Parse("192.168.50.106");//("127.0.0.1");
	}

	//Changes to match the format used in ShipReader
	public List<List<Vector2Int>> GetShips(List<List<List<int>>> list)
    {
        List<List<Vector2Int>> test = new();
        //dummy.Clear();
        foreach (List<List<int>> i in list)
        {
            List<Vector2Int> val = new();
            for (int j = 0; j < i.Count; j++)
            {
                val.Add(new Vector2Int(i[j][0], i[j][1]));
                if ((1 + j) % 2 == 0)
                {
                    test.Add(val);
                    //dummy.AddRange(val);
                    val = new();
                }
            }
        }
        return test;
    }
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
			//IPAddress addr = IPAddress.Parse("10.199.163.207"); //LocalHost IP 
            IPEndPoint endPt = new IPEndPoint(addr, 50005);

            if (client == null)
            {
				client = new Socket(addr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				client.Connect(endPt);
				client.Send(new byte[] { Convert.ToByte(false) });
			}
            try
			{
				//client.Connect(endPt);
                //print($"Socket connected to: {client.RemoteEndPoint.ToString()}");
				byte[] r = new byte[8];

				//print($"Send gameID {gameID.ToString()}");
				client.Send(Encoding.UTF8.GetBytes(gameID.ToString()));
                //print($"bool: {boat} to byte: {Convert.ToSByte(boat)}");
                //print($"Send boatTime {boatTime.ToString()}");
				client.Send(new byte[] { Convert.ToByte(boatTime) });

				//print($"script: {name}, sending: {img}, with the size of {img.Length}");
				client.Send(Encoding.ASCII.GetBytes(img.Length.ToString()));

				//print("Recieve arbitrary");
				int b = client.Receive(r);
				print($"Recieved: {Encoding.ASCII.GetString(r, 0, b)}");

				print("Send image");
				client.Send(img);

				//print($"sending boats, with the size of {boats.Length}");
				//client.Send(boats);

				byte[] recieved = new byte[100];
				print("Recieve new bytes");

				int byteRecieved = client.Receive(recieved);

				print($"byteRecieved: {byteRecieved}");
				if (byteRecieved <= 1) //&& You are the player
				{
					//client.Close();
					print("No bytes recieved");
					takePic.TakePic();
                    return;
                }

				print($"Message from server: {Encoding.ASCII.GetString(recieved, 0, byteRecieved)}"); //, will now disconnect from server.");
				(Vector2Int?, List<List<Vector2Int>>) toReturn = (null, null);

				client.Send(new byte[1]);

				try
				{
					if (boatTime)
					{
						boatTime = false;
						print("try parse boats");
						List<List<List<int>>> data = JsonConvert.DeserializeObject<List<List<List<int>>>>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
						toReturn.Item2 = GetShips(data);
						//print(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
					}
					else
					{
						print("try parse shots");
						List<int> data = JsonConvert.DeserializeObject<List<int>>(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
						toReturn.Item1 = new Vector2Int(data[0], data[1]);
					}
				}
				catch
				{
					print("No bytes recieved");
					takePic.TakePic();
					return;
				}

                //print($"Message from server: {Encoding.ASCII.GetString(recieved, 0, byteRecieved)}"); //, will now disconnect from server.");
                sendDataToUnity(toReturn);

				print("begin recieve");
				AsyncResult(client).ContinueWith(t => print(t.Exception), TaskContinuationOptions.OnlyOnFaulted);

				print("After async line");
				takePic.SwitchTurn(false);//, "Click to fire");
				//return GetShips(data);
			}
            catch (Exception e)
            {
                print(e);
				client.Close();
			}
		}
		catch (Exception e)
		{
			print(e);
			client.Close();
			return;
		}
	}

    private static async Task AsyncResult(Socket client)
	{
		//print("async recieve");
		ReqData reqData = FindAnyObjectByType<ReqData>();

		while (true)
		{
			try
			{
				byte[] asyncRecv = new byte[100];
				print("awaiting");
				int byteRecieved = await client.ReceiveAsync(asyncRecv, SocketFlags.None, reqData.destroyCancellationToken);
				print("recieved!");

				if (byteRecieved <= 0) break;

				//print("async result");
				byte[] recData = new byte[byteRecieved];
				Buffer.BlockCopy(asyncRecv, 0, recData, 0, byteRecieved);

				print($"async Message from server: {Encoding.ASCII.GetString(recData, 0, byteRecieved)}");
				(Vector2Int?, List<List<Vector2Int>>) toReturn = (null, null);
				try
				{
					print("async try boat");
					List<List<List<int>>> data = JsonConvert.DeserializeObject<List<List<List<int>>>>(Encoding.ASCII.GetString(recData, 0, byteRecieved));
					toReturn.Item2 = reqData.GetShips(data);
					//print($"async host: {reqData.host}");
					reqData.sendDataToUnity(toReturn, reqData.enemy);
					//print(Encoding.ASCII.GetString(recieved, 0, byteRecieved));
					if (!reqData.host) continue;
					reqData.takePic.SwitchTurn(true);//, "Click to fire");
					break;
				}
				catch
				{
					try
					{
						print("async catch shots");
						List<int> data = JsonConvert.DeserializeObject<List<int>>(Encoding.ASCII.GetString(recData, 0, byteRecieved));
						toReturn.Item1 = new Vector2Int(data[0], data[1]);
						reqData.takePic.SwitchTurn(true);//, "Click to fire");
					}
					catch (Exception e)
					{
						print($"{e}\n{Encoding.ASCII.GetString(recData, 0, byteRecieved)}");
					}
				}
				//print("use data");
				reqData.sendDataToUnity(toReturn, reqData.enemy);
				break;
			}
			catch (OperationCanceledException)
			{
				print("Was destroyed while waiting");
				client.Close();
				break;
			}
			catch (Exception e)
			{
				print(e);
				client.Close();
				break;
			}
		}
	}

    void sendDataToUnity((Vector2Int?, List<List<Vector2Int>>) data, BoardState board = null)
	{
		print("Data to unity");
		if (board == null) board = boardState;
        if (data.Item1 != null)
        {
			print("mrrp1");
            if (board == boardState) board = enemy;
            else board = boardState;
			print("Firing");
			Vector2Int coords = data.Item1.Value;
			ShotResult shot = board.Fire(coords);
			if (effects == null) return;
			print("mrrp2");
			if (board == enemy)
			{
				print("mrrp enemy");
				effects.RadarSound(shot == ShotResult.Hit);
				return;
			}
			switch (shot)
			{
				case ShotResult.Hit:
					print("mrrp hit");
					effects.SpawnHit(board.grid.CellToWorld(coords.x, coords.y), coords);
					return;
				case ShotResult.Miss:
					print("mrrp miss");
					effects.SpawnMiss(board.grid.CellToWorld(coords.x, coords.y));
					return;
				default:
					return;
			}
			/*switch (shot)
            {
                case ShotResult.Hit:
                    //print("hit!");
                    break;
                case ShotResult.Miss:
                    //print("Missed!");
                    break;
                case ShotResult.AlreadyShot:
                    //print("Already Shot there!");
                    break;
                case ShotResult.Invalid:
                    //print("Invalid!");
                    break;
                default:
                    //print("BWAAAAA");
                    break;
            }*/
		}
        if (data.Item2 != null && data.Item2.Count > 0)
		{
            print("Setting boats");
			board.SetShips(data.Item2);
			if (board == enemy) takePic.WaitingText("Prepare for enemy fire...");
		}
    }

    public void HostServer()
    {
		try
		{
			//IPAddress addr = IPAddress.Parse("10.199.163.207"); //LocalHost IP
			IPEndPoint endPt = new IPEndPoint(addr, 50005);

			client = new Socket(addr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

			try
			{
				client.Connect(endPt);
				host = true;
				//print($"host: {host}");
				//print($"Socket connected to: {client.RemoteEndPoint.ToString()}, by {name}");

				client.Send(new byte[] { Convert.ToByte(false) });

				client.Send(new byte[] { Convert.ToByte(0) });

				byte[] recieved = new byte[64];

				int byteRecieved = client.Receive(recieved);

                //print(byteRecieved);

				try
				{
					gameID = Encoding.UTF8.GetString(recieved, 0, byteRecieved);
					codeDisplay.text += gameID;
					takePic.WaitingText("No enemy forces detected nearby. Waiting for signal...");
				}
                catch (Exception e)
                {
                    print(e);
					return;
                }

				//print($"Message from server: {gameID}");
			}
			catch (Exception e)
			{
				print(e);
				client.Close();
				return;
			}
		}
		catch (Exception e)
		{
			print(e);
			client.Close();
			return;
		}
	}

	private void OnDestroy()
	{
		//print("meowrrr");
		//client.Shutdown(SocketShutdown.Both);
        client?.Close();
	}
}
