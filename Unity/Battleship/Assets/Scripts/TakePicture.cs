using UnityEngine;
using UnityEngine.UI;

public class TakePicture : MonoBehaviour
{
    WebCamTexture webcam;
    public RawImage camView;

	private void Awake()
	{
		webcam = new WebCamTexture();
		webcam.requestedFPS = 30;
		foreach (WebCamDevice i in WebCamTexture.devices)
			print(i.name);
		camView = GetComponent<RawImage>();
		camView.enabled = false;
	}

	public void TakePic()
	{
		if (webcam.isPlaying || camView.enabled)
		{
			Texture2D toSend = new Texture2D(webcam.width, webcam.height);

			toSend.SetPixels(webcam.GetPixels());
			toSend.Apply();
			webcam.Stop();

			FindAnyObjectByType<ReqData>().Tex2Byte(toSend);

			camView.texture = null;
			camView.enabled = false;
		}
		else
		{
			camView.texture = webcam;
			webcam.Play();
			camView.enabled = true;
		}
	}
}
