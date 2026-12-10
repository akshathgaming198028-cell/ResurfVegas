using SYBO.Common.Components.Singleton;
using UnityEngine;

namespace SYBO.Subway.Managers
{
	public class DemoVideoModeManager
	{
		public const string DEMO_VIDEO_MODE_IS_ENABLED = "DEMO_VIDEO_MODE_IS_ENABLED";

		public static bool IsEnabled
		{
			get
			{
				int @int = PlayerPrefs.GetInt("DEMO_VIDEO_MODE_IS_ENABLED", 0);
				return @int == 1;
			}
			set
			{
				if (Application.isPlaying)
				{
					SDebug.LogError("Demo Video Mode can be toggled in edit-mode only.");
					return;
				}
				if (value)
				{
					PlayerPrefs.SetInt("DEMO_VIDEO_MODE_IS_ENABLED", 1);
				}
				else
				{
					PlayerPrefs.SetInt("DEMO_VIDEO_MODE_IS_ENABLED", 0);
				}
				if (value)
				{
					SingletonMonobehavior<QualitySettingsManager>.Instance.SetQualityType(QualityType.DemoVideoMode);
				}
				else
				{
					SingletonMonobehavior<QualitySettingsManager>.Instance.SetQualityType(QualityType.Default);
				}
			}
		}

		public static void RefreshIsEnabled()
		{
			IsEnabled = IsEnabled;
		}
	}
}
