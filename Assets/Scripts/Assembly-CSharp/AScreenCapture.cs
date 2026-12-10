using System.IO;
using UnityEngine;

public abstract class AScreenCapture
{
	private string _captureFolder = string.Empty;

	private int _width;

	private int _height;

	private Camera _camera;

	private RenderTexture _renderTexture;

	private Texture2D _screenshotTexture;

	public AScreenCapture(string captureFolder, int width, int height, Camera camera, int antiAliasing = 8)
	{
		_captureFolder = captureFolder;
		Directory.CreateDirectory(_captureFolder);
		_width = width;
		_height = height;
		_camera = camera;
		_renderTexture = new RenderTexture(_width, _height, 32);
		_renderTexture.antiAliasing = antiAliasing;
		_screenshotTexture = new Texture2D(_renderTexture.width, _renderTexture.height, TextureFormat.ARGB32, false);
	}

	public virtual void Cleanup()
	{
		Object.Destroy(_renderTexture);
	}

	protected void SaveScreenshot(string name)
	{
		Screenshot();
		byte[] bytes = _screenshotTexture.EncodeToPNG();
		File.WriteAllBytes(Path.Combine(_captureFolder, name + ".png"), bytes);
	}

	private void Screenshot()
	{
		_camera.targetTexture = _renderTexture;
		_camera.Render();
		_camera.targetTexture = null;
		RenderTexture.active = _renderTexture;
		_screenshotTexture.ReadPixels(new Rect(0f, 0f, _renderTexture.width, _renderTexture.height), 0, 0);
		_screenshotTexture.Apply();
		RenderTexture.active = null;
	}
}
