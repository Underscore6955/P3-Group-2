using UnityEngine;
using UnityEngine.UI;

public class TakePicture : MonoBehaviour
{
    WebCamTexture webcam;
    public RawImage camView;
	CanvasGroup canvas;

	private void Awake()
	{
		webcam = new WebCamTexture();
		webcam.requestedFPS = 30;
		foreach (WebCamDevice i in WebCamTexture.devices)
			print(i.name);
		camView = GetComponent<RawImage>();
		canvas = camView.GetComponent<CanvasGroup>();
		canvas.alpha = 0;
	}

	public void TakePic()
	{
		if (webcam.isPlaying || canvas.alpha > 0.1)
		{
			Texture2D toSend = new Texture2D(webcam.width, webcam.height);

			toSend.SetPixels(webcam.GetPixels());
			toSend.Apply();
			webcam.Stop();

			foreach (ShipReader i in FindObjectsByType<ShipReader>())
			{
				ReqData j = i.GetComponent<ReqData>();
				j.Tex2Byte(toSend);
				i.SetShips(j.Test());
			}

			camView.texture = null;
			canvas.alpha = 0;
		}
		else
		{
			camView.texture = webcam;
			webcam.Play();
			canvas.alpha = 1;
		}
	}
}
