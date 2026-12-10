using SYBO.Subway.Cameras;
using UnityEngine;

[RequireComponent(typeof(UIRoot))]
public class RootScaler : MonoBehaviour
{
	private UIRoot myUIRoot;

	private int _screenWidth;

	private int _screenHeight;

	private void Awake()
	{
		myUIRoot = base.gameObject.GetComponent<UIRoot>();
		ApplyManualHeight();
		_screenWidth = Screen.width;
		_screenHeight = Screen.height;
	}

	// Rotation does not re-run Awake, so detect a screen size change here and
	// redo the same manualHeight calculation, then the run camera FOV.
	private void Update()
	{
		if (Screen.width == _screenWidth && Screen.height == _screenHeight)
		{
			return;
		}
		_screenWidth = Screen.width;
		_screenHeight = Screen.height;
		ApplyManualHeight();
		myUIRoot.UpdateScale(true);
		if (CharacterCamera.Instance != null)
		{
			CharacterCamera.Instance.RefreshForScreenChange();
		}
	}

	private void ApplyManualHeight()
	{
		if (UIScreen.IsScreenHeightOutOfProportion())
		{
			float num = Screen.height;
			if (num > 480f)
			{
				float num2 = (float)Screen.width / 320f;
				num2 = (float)Screen.height / num2;
				myUIRoot.manualHeight = (int)num2;
			}
		}
		else
		{
			myUIRoot.manualHeight = 480;
		}
	}
}
