using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TakePicture : MonoBehaviour
{
    WebCamTexture webcam;
	CanvasGroup canvas;
	ReqData reqData;
	[SerializeField] GameObject button;
	[SerializeField] TextMeshProUGUI buttonText;
	[SerializeField] TextMeshProUGUI destroyed;
	[SerializeField] GameObject endScreen;
	[SerializeField] TextMeshProUGUI endText;
	[SerializeField] TextMeshProUGUI waitText;

	public RawImage camView;

	private void Awake()
	{
		webcam = new WebCamTexture();
		webcam.requestedFPS = 30;
		foreach (WebCamDevice i in WebCamTexture.devices)
			print(i.name);
		camView = GetComponent<RawImage>();
		canvas = camView.GetComponent<CanvasGroup>();
		canvas.alpha = 0;
		reqData = FindAnyObjectByType<ReqData>();
		if (button == null) button = FindAnyObjectByType<Button>().gameObject;
		waitText = button.GetComponentInParent<TextMeshProUGUI>();
	}

	private void Start()
	{
		endScreen.SetActive(false);
		TakePic();
	}

	public void TakePic()
	{
		//print($"if: {webcam.isPlaying || canvas.alpha > 0.1}, webcam playing: {webcam.isPlaying}, texture: {camView.texture}, alpha: {canvas.alpha}");
		if (webcam.isPlaying || canvas.alpha > 0.1)
		{
			reqData.codeDisplay.SetText("Join code: " + ReqData.gameID);
			Texture2D toSend = new Texture2D(webcam.width, webcam.height);

			toSend.SetPixels(webcam.GetPixels());
			toSend.Apply();
			webcam.Stop();

			camView.texture = null;
			canvas.alpha = 0;

			reqData.SendImg(toSend);
		}
		else
		{
			reqData.codeDisplay.SetText("Place boats on your game board");
			camView.texture = webcam;
			webcam.Play();
			canvas.alpha = 1;
		}
	}

	public void WaitingText(string text)
	{
		waitText.text = text;
	}

	public void SwitchTurn(bool show)//, string text)
	{
		print("swap, show button: " + show);
		button.SetActive(show);
		//if (show && buttonText.text != "Place a yellow peg on the board where you'll shoot")
		if (webcam.isPlaying) reqData.codeDisplay.SetText("Place a yellow peg on the board where you'll shoot");
	}

	public void DestroyedShip()
	{
		destroyed.text = (1 + char.GetNumericValue(destroyed.text[0])) + " enemy ships destroyed";
	}

	public void WonGame() => EndGame("You won!");
	public void LostGame() => EndGame("You lost!");

	void EndGame(string text)
	{
		button.SetActive(false);
		waitText.gameObject.SetActive(false);
		endScreen.SetActive(true);
		endText.text = text;
	}

	public void MainMenu()
	{
		SceneManager.LoadScene("MainMenu");
	}
}
