using System;
using System.Collections;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "Battelship water test";
	TMP_InputField input = null;

	public void Awake()
	{
		ReqData.addr = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
	}

	public void StartGame()
    {
		ReqData.gameID = null;
        SceneManager.LoadScene(gameplaySceneName);
	}
    public void JoinGame()
    {
		if (input == null)
		{
			input = FindAnyObjectByType<TMP_InputField>();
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

					print("meow1");

					client.Send(Encoding.UTF8.GetBytes(ReqData.gameID.ToString()));

					print("meow2");

					byte[] recieved = new byte[1];

					int byteRecieved = client.Receive(recieved);

					print(BitConverter.ToBoolean(recieved, 0));
					if (BitConverter.ToBoolean(recieved, 0))
					{
						client.Close();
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
		textBox.SetText("Invalid code");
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
