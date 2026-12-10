using System.Collections;
using Kiloo.Common.Utility;
using UnityEngine;

public class SkipTutorialDebugButton : MonoBehaviour
{
	private const int NUMBER_OF_CLICKS_TO_OPEN = 2;

	private const int TIME_TO_DOUBLE_CLICK = 1;

	private int _taps;

	private void OnClick()
	{
		if (DebugSettingsPopup.IsAllowingDebugging())
		{
			_taps++;
			CoroutineUtil.StartCoroutine(ResetTapsOnTimeOut());
			if (_taps == 2)
			{
				_taps = 0;
				DebugSettingsPopup.DebugButtonSkipTutorialLevel();
			}
		}
	}

	private IEnumerator ResetTapsOnTimeOut()
	{
		yield return new WaitForSeconds(1f);
		_taps = 0;
	}
}
