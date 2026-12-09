using System;
using System.Collections.Generic;
using UnityEngine;

// Fallback for the "Quit the game?" prompt on Android.
// The native AlertDialog bridge (com.kiloo.unityplugin.deviceutility.DeviceUtilityBridgeAndroid) is not
// in this repo, so DeviceUtility.ShowNativePopup silently does nothing on the device. When the bridge
// class cannot be found, this draws the same prompt in-engine (IMGUI) with the same texts and buttons
// as the 1.56 native dialog: "Return" closes it (the back key does too), "Quit" runs the quit action.
public class ExitConfirmFallback : MonoBehaviour
{
	private const float DESIGN_HEIGHT = 480f;

	private const float BOX_WIDTH = 360f;

	private const float BOX_HEIGHT = 190f;

	private const float BUTTON_WIDTH = 150f;

	private const float BUTTON_HEIGHT = 36f;

	private static ExitConfirmFallback _instance;

	private static bool _nativeChecked;

	private static bool _nativeAvailable;

	private string _title = string.Empty;

	private string _message = string.Empty;

	private string _returnText = string.Empty;

	private string _quitText = string.Empty;

	private Action _onQuit;

	private bool _showing;

	private int _openedFrame = -1;

	private int _closedFrame = -1;

	private readonly List<UICamera> _disabledCameras = new List<UICamera>();

	private GUIStyle _messageStyle;

	public static bool IsShowing
	{
		get
		{
			return _instance != null && _instance._showing;
		}
	}

	// True when the native bridge class is present (DeviceUtility handles the prompt).
	// Always true outside Android, where DeviceUtility has its own implementation.
	public static bool IsNativePopupAvailable
	{
		get
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			if (!_nativeChecked)
			{
				_nativeChecked = true;
				try
				{
					using (new AndroidJavaClass("com.kiloo.unityplugin.deviceutility.DeviceUtilityBridgeAndroid"))
					{
					}
					_nativeAvailable = true;
				}
				catch (Exception)
				{
					_nativeAvailable = false;
				}
			}
			return _nativeAvailable;
#else
			return true;
#endif
		}
	}

	public static void Show(string title, string message, string returnText, string quitText, Action onQuit)
	{
		if (IsShowing)
		{
			return;
		}
		if (_instance == null)
		{
			GameObject gameObject = new GameObject("ExitConfirmFallback");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			_instance = gameObject.AddComponent<ExitConfirmFallback>();
		}
		_instance.Open(title, message, returnText, quitText, onQuit);
	}

	private void Open(string title, string message, string returnText, string quitText, Action onQuit)
	{
		if (_showing || _closedFrame == Time.frameCount)
		{
			return;
		}
		_title = title;
		_message = message;
		_returnText = returnText;
		_quitText = quitText;
		_onQuit = onQuit;
		_showing = true;
		_openedFrame = Time.frameCount;
		// Stop NGUI from receiving touches behind the prompt (re-enabled in Close).
		_disabledCameras.Clear();
		UICamera[] cameras = FindObjectsOfType<UICamera>();
		foreach (UICamera camera in cameras)
		{
			if (camera.enabled)
			{
				_disabledCameras.Add(camera);
				camera.enabled = false;
			}
		}
	}

	private void Close()
	{
		_showing = false;
		_closedFrame = Time.frameCount;
		_onQuit = null;
		foreach (UICamera camera in _disabledCameras)
		{
			if (camera != null)
			{
				camera.enabled = true;
			}
		}
		_disabledCameras.Clear();
	}

	private void Update()
	{
		// Back key closes the prompt as "Return". Skipped on the frame it was opened by that same key press.
		if (_showing && _openedFrame != Time.frameCount && Input.GetKeyDown(KeyCode.Escape))
		{
			Close();
		}
	}

	private void OnGUI()
	{
		if (!_showing)
		{
			return;
		}
		if (_messageStyle == null)
		{
			_messageStyle = new GUIStyle(GUI.skin.label)
			{
				wordWrap = true
			};
		}
		float scale = Mathf.Max(1f, Screen.height / DESIGN_HEIGHT);
		float width = Screen.width / scale;
		float height = Screen.height / scale;
		GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

		GUI.color = new Color(0f, 0f, 0f, 0.6f);
		GUI.DrawTexture(new Rect(0f, 0f, width, height), Texture2D.whiteTexture);
		GUI.color = Color.white;

		Rect box = new Rect((width - BOX_WIDTH) * 0.5f, (height - BOX_HEIGHT) * 0.5f, BOX_WIDTH, BOX_HEIGHT);
		GUI.Box(box, _title);
		GUI.Label(new Rect(box.x + 16f, box.y + 40f, box.width - 32f, box.height - 100f), _message, _messageStyle);

		float buttonY = box.yMax - 50f;
		if (GUI.Button(new Rect(box.x + 16f, buttonY, BUTTON_WIDTH, BUTTON_HEIGHT), _returnText))
		{
			Close();
		}
		if (GUI.Button(new Rect(box.xMax - 16f - BUTTON_WIDTH, buttonY, BUTTON_WIDTH, BUTTON_HEIGHT), _quitText))
		{
			Action onQuit = _onQuit;
			Close();
			if (onQuit != null)
			{
				onQuit();
			}
		}

		GUI.matrix = Matrix4x4.identity;
	}
}
