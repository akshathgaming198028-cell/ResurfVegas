using UnityEngine;

[ExecuteInEditMode]
public class SplashScaler : MonoBehaviour
{
	private const float Y_SCALE = 1.775f;

	private bool passed;

	[SerializeField]
	private UITexture _textureToScale;

	[SerializeField]
	private bool repositionNow;

	private void Update()
	{
		if (repositionNow)
		{
			passed = false;
			repositionNow = false;
		}
		if (passed)
		{
			return;
		}
		float f = (float)_textureToScale.width * 1.775f;
		_textureToScale.height = Mathf.RoundToInt(f);
		switch (Application.platform)
		{
		case RuntimePlatform.OSXEditor:
		case RuntimePlatform.WindowsEditor:
		case RuntimePlatform.IPhonePlayer:
			switch (DeviceInfo.Instance.formFactor)
			{
			case DeviceInfo.FormFactor.iPad:
				base.transform.localPosition = new Vector3(0f, 30.5f, 0f);
				break;
			case DeviceInfo.FormFactor.iPhone:
			case DeviceInfo.FormFactor.iPhone5:
			case DeviceInfo.FormFactor.iPhone6:
			case DeviceInfo.FormFactor.iPhone6Plus:
				base.transform.localPosition = new Vector3(0f, 0f, 0f);
				break;
			}
			break;
		case RuntimePlatform.Android:
		case RuntimePlatform.MetroPlayerARM:
			base.transform.localPosition = new Vector3(0f, 0f, 0f);
			break;
		}
		passed = true;
	}
}
