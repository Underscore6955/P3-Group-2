using System;
using System.Collections;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Android;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "PythonConnectTest";
	[SerializeField] BackgroundSound backgroundSound;
	[SerializeField] TMP_InputField input;
	[SerializeField] TMP_InputField ipAddr;

	public void Awake()
	{
		ReqData.addr = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork); //IPAddress.Parse("127.0.0.1");
		if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
		{
			Permission.RequestUserPermission(Permission.Camera);
		}
	}

	public void StartGame()
    {
		if (!string.IsNullOrWhiteSpace(ipAddr.text))
		{
			IPAddress.TryParse(ipAddr.text, out ReqData.addr);
		}
		ReqData.gameID = null;
		backgroundSound.PlayBattleSound();
		SceneManager.LoadScene(gameplaySceneName);
	}
    public void JoinGame()
    {
		if (!string.IsNullOrWhiteSpace(ipAddr.text))
		{
			IPAddress.TryParse(ipAddr.text, out ReqData.addr);
		}

		ReqData.gameID = input.text;
        print(ReqData.gameID);
        if (ReqData.gameID.Length == 6)
        {
			try
			{
				//IPAddress addr = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork); //IPAddress.Parse("127.0.0.1"); //LocalHost IP 127.0.0.1
				IPEndPoint endPt = new IPEndPoint(ReqData.addr, 50005);

				Socket client = new Socket(ReqData.addr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

				try
				{
					client.Connect(endPt);
					print($"Socket connected to: {client.RemoteEndPoint.ToString()}, by {name}");

					client.Send(new byte[] { Convert.ToByte(true) });

					client.Send(Encoding.UTF8.GetBytes(ReqData.gameID.ToString()));

					byte[] recieved = new byte[1];

					int byteRecieved = client.Receive(recieved);

					print(BitConverter.ToBoolean(recieved, 0));
					if (BitConverter.ToBoolean(recieved, 0))
					{
						client.Close();
						backgroundSound.PlayBattleSound();
						SceneManager.LoadScene(gameplaySceneName);
					}
					else
					{
						input.SetTextWithoutNotify("");
						StartCoroutine(NotFound(input.placeholder.GetComponent<TextMeshProUGUI>()));
					}
					return;
				}
				catch
				{
					return;
				}
			}
			catch (Exception e)
			{
				print(e);
				return;
			}
			
		}
	}

	IEnumerator NotFound(TextMeshProUGUI textBox)
	{
		textBox.SetText("Game not found or full");
		textBox.fontStyle = FontStyles.Bold | FontStyles.Italic;
		yield return new WaitForSeconds(2);
		textBox.fontStyle = FontStyles.Italic;
		textBox.SetText("Input game code...");
	}

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
