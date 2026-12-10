using System;
using System.Diagnostics;
using System.Globalization;
using Kiloo.Plugins.DeviceUtility.Internal;
using Kiloo.Plugins.Utility;
using UnityEngine;

public class DeviceUtilityWSA : IDeviceUtilityPlatformBridge
{
	private const string OS_IDENTIFIER = "windows_phone";

	public bool hasPhysicalBackButton
	{
		get
		{
			return true;
		}
	}

	public bool isKindleDevice
	{
		get
		{
			return false;
		}
	}

	public bool isFlexionDevice
	{
		get
		{
			return false;
		}
	}

	private DeviceUtilityWSA()
	{
	}

	public static DeviceUtilityWSA CreatePlugin()
	{
		return new DeviceUtilityWSA();
	}

	public void SetDeviceUtilityDebugEnabled(bool val)
	{
	}

	public string GetUserDataPath()
	{
		return Application.persistentDataPath;
	}

	public string GetCachePath()
	{
		return Application.temporaryCachePath;
	}

	public string GetDeviceIdentifier()
	{
		return SystemInfo.deviceUniqueIdentifier;
	}

	public string GetBundleVersion()
	{
		return UtilWSA.GetVersion();
	}

	public string GetBundleIdentifier()
	{
		return Application.bundleIdentifier;
	}

	public string GetLocale()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		if (!CultureInfo.InvariantCulture.Equals(currentCulture))
		{
			string text = currentCulture.Name;
			if (text.Length != 5 || text[2] != '-')
			{
				text = currentCulture.TwoLetterISOLanguageName;
				if (text.Length != 2)
				{
					text = "en-US";
				}
			}
			return text;
		}
		return "en-US";
	}

	public string GetOSVersion()
	{
		return string.Empty;
	}

	public string GetOSIdentifier()
	{
		return "windows_phone";
	}

	public string GetBuildIdentifier()
	{
		return "windows_phone";
	}

	public void SetKeyboardReturnType(int returnKeyType)
	{
	}

	public void ShowNativePopup(string title, string message, string cancelButton, string optionalButton1, string optionalButton2, Action<string> onDismissed)
	{
		if (optionalButton2 != null)
		{
			LogError("ShowNativePopup: optionalButton2 is not supported on this platform, ignored");
		}
		if (optionalButton1 == null)
		{
			if (onDismissed == null)
			{
				UtilWSA.ShowOKMessageBox(title, message);
				return;
			}
			UtilWSA.ShowOKMessageBoxWithCallback(title, message, delegate
			{
				onDismissed(cancelButton);
			});
			return;
		}
		UtilWSA.ShowOKCancelMessageBoxWithCallback(title, message, delegate(string s)
		{
			if (s == "1")
			{
				onDismissed(optionalButton1);
			}
			else
			{
				onDismissed(cancelButton);
			}
		});
	}

	public void SetDeviceClipBoard(string text)
	{
	}

	public int GetDeviceFreeMemory()
	{
		return -1;
	}

	public int GetCurrentMemoryUsage()
	{
		return (int)UtilWSA.GetCurrentMemoryUsage() / 1024 / 1024;
	}

	public int GetPeakMemoryUsage()
	{
		return (int)UtilWSA.GetPeakMemoryUsage() / 1024 / 1024;
	}

	public int GetMemoryUsageLimit()
	{
		return (int)UtilWSA.GetMemoryUsageLimit() / 1024 / 1024;
	}

	public int GetBatteryLevel()
	{
		return UtilWSA.GetBatteryPercentage();
	}

	public int GetFreeDiskSpace()
	{
		return -1;
	}

	public int GetTotalDiskSpace()
	{
		return -1;
	}

	public int GetFreeSDCardSpace()
	{
		return -1;
	}

	public int GetTotalSDCardSpace()
	{
		return -1;
	}

	public string GetAndroidExternalSavePath()
	{
		return string.Empty;
	}

	public int GetAndroidApiLevel()
	{
		return -1;
	}

	public int GetAndroidVersionCode()
	{
		return -1;
	}

	public string GetAndroidAdvertisingID()
	{
		return string.Empty;
	}

	public bool GetIOSOtherAudioPlaying()
	{
		return false;
	}

	private static void LogError(string msg)
	{
		SDebug.LogError("[DeviceUtilityWSA] " + msg);
	}

	private static void LogWarning(string msg)
	{
	}

	[Conditional("DEVICE_UTILITY_DEBUG_LOGS")]
	private static void Log(string msg)
	{
	}
}
