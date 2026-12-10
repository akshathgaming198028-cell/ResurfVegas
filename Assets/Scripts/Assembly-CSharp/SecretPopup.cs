using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Kiloo.Common.UI;
using Kiloo.Common.Utility;
using Kiloo.Plugins.DeviceUtility;
using UnityEngine;

public class SecretPopup : UIScreen
{
	public class SecretListAdapter : ListAdapter<SecretCell>
	{
		private const int SECRET_INFO_PREFAB = 0;

		private const int SECRET_SUBTITLE_PREFAB = 1;

		private const int SECRET_ENDLIST_PREFAB = 2;

		private const int SECRET_INFO_DOUBLE_PREFAB = 3;

		public SecretPopup secretScreen;

		public GameObject secretPrefab;

		public GameObject secretSubtitlePrefab;

		public GameObject secretEndList;

		public GameObject secretInfoDoublePrefab;

		public SecretListAdapter(List<SecretCell> contentList, GameObject newSecretPrefab, GameObject newInfoDoublePrefab, GameObject newSecretSubtitlePrefab, GameObject newSecretEndList, SecretPopup screenReference)
			: base(contentList)
		{
			secretPrefab = newSecretPrefab;
			secretInfoDoublePrefab = newInfoDoublePrefab;
			secretSubtitlePrefab = newSecretSubtitlePrefab;
			secretEndList = newSecretEndList;
			secretScreen = screenReference;
		}

		public void setNewDataList(List<SecretCell> leaderboardListT)
		{
			base.dataList = leaderboardListT;
			NotifyDataSetChanged();
		}

		public override int GetModelType(int index)
		{
			switch (GetItem(index).cellType)
			{
			case SecretCellType.Info:
				return 0;
			case SecretCellType.Subtitle:
				return 1;
			case SecretCellType.EndList:
				return 2;
			case SecretCellType.DoubleInfo:
				return 3;
			default:
				return 0;
			}
		}

		public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass)
		{
			Container container2 = container;
			SecretCell item = GetItem(dataIndex);
			if (container2 == null)
			{
				SecretCellReferences secretCellReferences = new SecretCellReferences();
				switch (item.cellType)
				{
				case SecretCellType.Info:
				{
					container2 = new Container(secretPrefab);
					SecretHelper component4 = container2.model.GetComponent<SecretHelper>();
					secretCellReferences.secretHelper = component4;
					container2.tag = secretCellReferences;
					break;
				}
				case SecretCellType.DoubleInfo:
				{
					container2 = new Container(secretInfoDoublePrefab);
					SecretHelper component3 = container2.model.GetComponent<SecretHelper>();
					secretCellReferences.secretHelper = component3;
					container2.tag = secretCellReferences;
					break;
				}
				case SecretCellType.Subtitle:
				{
					container2 = new Container(secretSubtitlePrefab);
					SecretHelper component2 = container2.model.GetComponent<SecretHelper>();
					secretCellReferences.secretHelper = component2;
					container2.tag = secretCellReferences;
					break;
				}
				case SecretCellType.EndList:
				{
					container2 = new Container(secretEndList);
					SecretHelper component = container2.model.GetComponent<SecretHelper>();
					secretCellReferences.secretHelper = component;
					container2.tag = secretCellReferences;
					break;
				}
				}
			}
			SecretCellReferences secretCellReferences2 = (SecretCellReferences)container2.tag;
			switch (item.cellType)
			{
			case SecretCellType.Info:
				secretCellReferences2.secretHelper.UpdateInfo(item.cellInfo, item.cellValue);
				break;
			case SecretCellType.DoubleInfo:
				secretCellReferences2.secretHelper.UpdateInfoDouble(item.cellInfo, item.cellValue, item.cellInfo2, item.cellValue2);
				break;
			case SecretCellType.Subtitle:
				secretCellReferences2.secretHelper.UpdateTitle(item.cellTitle);
				break;
			default:
				SDebug.LogError("No cell type match for: " + item.cellType);
				break;
			case SecretCellType.EndList:
				break;
			}
			return container2;
		}
	}

	private const string ONLINESETTINGS_ANALYTICS_SAMPLE_SIZE_KEY = "kiloo_analytics_sample";

	private const float DEFAULT_ANALYTICS_SAMPLE_SIZE = 0f;

	[SerializeField]
	private UILabel _popupTitle;

	[SerializeField]
	private GameObject _copyButton;

	[SerializeField]
	private GameObject _copiedTextGO;

	[SerializeField]
	private UILabel _copiedTextLabel;

	[SerializeField]
	private GameObject SecretCellPrefab;

	[SerializeField]
	private GameObject SecretCellSubtitlePrefab;

	[SerializeField]
	private GameObject SecretCellEndList;

	[SerializeField]
	private GameObject SecretCellInfoDouble;

	private List<SecretCell> _contentList = new List<SecretCell>();

	private SecretListAdapter _adapter;

	[SerializeField]
	private ScrollView _scrollView;

	private StringBuilder _infoToBeCopiedToClipboard;

	private int lastIndex;

	public override void Init()
	{
		base.Init();
		if (_contentList != null)
		{
			_adapter = new SecretListAdapter(_contentList, SecretCellPrefab, SecretCellInfoDouble, SecretCellSubtitlePrefab, SecretCellEndList, this);
		}
	}

	public override void Show()
	{
		base.Show();
		ReloadList();
		_copiedTextGO.SetActive(false);
		if (IsWPDevice())
		{
			_copyButton.SetActive(false);
		}
		else
		{
			_copyButton.SetActive(true);
		}
		ScrollToLastIndex(lastIndex);
	}

	public override void Hide()
	{
		base.Hide();
		SaveIndex();
	}

	private void OnEnable()
	{
		VideoAdsManager.instance.AddOnVideoStateChangedHandler(VideoStateOrProviderChangedHandling);
		VideoAdsManager.instance.AddOnVideoProviderChangedHandler(VideoStateOrProviderChangedHandling);
	}

	private void OnDisable()
	{
		VideoAdsManager.instance.RemoveOnVideoStateChangedHandler(VideoStateOrProviderChangedHandling);
		VideoAdsManager.instance.RemoveOnVideoProviderChangedHandler(VideoStateOrProviderChangedHandling);
	}

	private bool IsAndroidDevice()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			return true;
		}
		return false;
	}

	private bool IsiOSDevice()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return true;
		}
		return false;
	}

	private bool IsWPDevice()
	{
		if (Application.platform == RuntimePlatform.MetroPlayerARM)
		{
			return true;
		}
		return false;
	}

	private void VideoStateOrProviderChangedHandling()
	{
		SaveIndex();
		ReloadList();
		ScrollToLastIndex(lastIndex);
	}

	private void ReloadList()
	{
		SetContentList();
		if (_scrollView != null && _adapter != null)
		{
			_scrollView.SetAdapter(_adapter);
		}
	}

	private void SetContentList()
	{
		ResetList();
		InsertTitle("Plugin Information");
		InsertInfo("Facebook ID", GetFacebookID());
		if (IsiOSDevice())
		{
			InsertInfo("GID", GetGameCenterID());
		}
		InsertDoubleInfo("LIP", GetLastIntertialProvider(), "CIP", GetCurrentIntertialProvider());
		InsertDoubleInfo("LVP", GetLastVideoProvider(), "CVP", GetCurrentVideoProvider());
		InsertDoubleInfo("OS Set", GetOnlineSettings(), "OS Platform", GetOnlineSettingsPlatform());
		InsertInfo("OS CS", GetOnlineSettingsChecksum());
		InsertTitle("General Information");
		InsertDoubleInfo("Version", DeviceUtility.GetBundleVersion(), "Debug", GetDebugMode());
		InsertInfo("Pre-cached Bundles", AssetBundleManager.Instance.GetPreCachedBundles());
		InsertInfo("Downloaded Bundles", AssetBundleManager.Instance.GetDownloadedBundles());
		InsertDoubleInfo("IAP Legacy", CheckForInAppLegacyPurchase(), "IAP Restore", CheckForInAppRestoredPurchase());
		InsertDoubleInfo("IAP Cons", CheckForInAppConsumablePurchase(), "IAP Noncons", CheckForInAppNonconsumablePurchase());
		InsertInfo("Initial Date Installed", GetInitialInstallDate());
		InsertInfo("Most Recent Date Updated", PlayerInfo.Instance.lastTimeAppWasUpdatedOrInstalled.ToString());
		InsertDoubleInfo("Double Coins", (!PlayerInfo.Instance.HasDoubleCoinsUpgrade) ? "No" : "Yes", "Jackpots Won", PlayerInfo.Instance.stats[Stat.JackpotsWon].ToString());
		InsertDoubleInfo("Current Coins", PlayerInfo.Instance.amountOfCoins.ToString(), "Current Keys", PlayerInfo.Instance.amountOfKeys.ToString());
		InsertTitle("Device Information");
		InsertInfo("Device Model", SystemInfo.deviceModel);
		InsertInfo("Device Name", SystemInfo.deviceName);
		InsertInfo("Operating System", SystemInfo.operatingSystem);
		InsertDoubleInfo("Locale", DeviceUtility.GetLocale(), "Language", Application.systemLanguage.ToString());
		if (IsAndroidDevice())
		{
			InsertInfo("RD", CheckForRootedDevice());
		}
		if (IsiOSDevice())
		{
			InsertInfo("JD", CheckForJailbrokenDevice());
		}
		if (Globals.DEBUG)
		{
			InsertInfo("Performance Level", DeviceInfo.Instance.performanceLevel.ToString());
		}
		InsertDoubleInfo("ResType", (!DeviceInfo.Instance.isHighres) ? "Low" : "High", "Resolution", Screen.width + "x" + Screen.height);
		InsertTitle("Time");
		InsertInfo("Device Timezone", GetTimezone());
		InsertInfo("Device Time", DateTime.Now.ToString());
		InsertInfo("Server Time", PlayerInfo.Instance.lastKnownServerTime.ToString());
		InsertTitle("Hardware");
		InsertDoubleInfo("D.RAM Used", GetUsedDeviceMemory(), "D.RAM Total", SystemInfo.systemMemorySize + " MB");
		InsertDoubleInfo("A.MEM Used", GetApplicationMemoryUsage(), "A.MEM Limit", GetApplicationMemoryLimit());
		if (IsWPDevice())
		{
			InsertInfo("A.MEM Peak Used", GetPeakMemoryUsage());
		}
		if (IsiOSDevice() || IsAndroidDevice())
		{
			InsertDoubleInfo("Disk Used", GetUsedDiskSpace(), "Disk Total", GetTotalDiskSpace());
		}
		if (IsAndroidDevice())
		{
			InsertDoubleInfo("SD Used", GetUsedSDCardSpace(), "SD Total", GetTotalSDCardSpace());
		}
		InsertInfo("CPU", SystemInfo.processorType);
		InsertInfo("GPU", SystemInfo.graphicsDeviceName);
		InsertInfo("Screen DPI", GetScreenDPI());
		InsertInfo("Battery Level", GetBatteryLevel());
		if (Globals.DEBUG_SHOW_PERFORMANCE_INFO)
		{
			InsertTitle("Performance");
			InsertInfo("GPU score", DeviceInfo.Instance.gpuScore.ToString());
			InsertInfo("GPU category", DeviceInfo.Instance.gpuCategory.ToString());
			InsertInfo("FPS", InRunAverageFPSCounter.runAverageFPS.ToString());
			InsertInfo("Run Length", InRunAverageFPSCounter.runLength.ToString());
		}
		_contentList.Add(new SecretCell
		{
			cellType = SecretCellType.EndList
		});
	}

	private void InsertInfo(string label, string value)
	{
		_contentList.Add(new SecretCell
		{
			cellInfo = label,
			cellValue = value,
			cellType = SecretCellType.Info
		});
	}

	private void InsertTitle(string title)
	{
		_contentList.Add(new SecretCell
		{
			cellTitle = title,
			cellType = SecretCellType.Subtitle
		});
	}

	private void InsertDoubleInfo(string label1, string value1, string label2, string value2)
	{
		_contentList.Add(new SecretCell
		{
			cellInfo = label1,
			cellValue = value1,
			cellInfo2 = label2,
			cellValue2 = value2,
			cellType = SecretCellType.DoubleInfo
		});
	}

	private void ResetList()
	{
		_contentList.Clear();
	}

	private void SaveIndex()
	{
		Container firstVisibleContainerOnScreen = _scrollView.GetFirstVisibleContainerOnScreen();
		lastIndex = firstVisibleContainerOnScreen.dataIndex;
	}

	private int GetSubtitleIndexInTheList(string subtitle)
	{
		int result = -1;
		if (_contentList != null)
		{
			for (int i = 0; i < _contentList.Count; i++)
			{
				if (_contentList[i].cellType == SecretCellType.Subtitle && _contentList[i].cellTitle == subtitle)
				{
					result = i;
				}
			}
		}
		return result;
	}

	private void ScrollToLastIndex(int index)
	{
		_scrollView.SetSelection(index, ContainerPivot.Top, 0f);
	}

	public void ScrollToPlugins()
	{
		int subtitleIndexInTheList = GetSubtitleIndexInTheList("Plugin Information");
		_scrollView.SetSelection(subtitleIndexInTheList, ContainerPivot.Top, 0f);
	}

	public void ScrollToGeneral()
	{
		int subtitleIndexInTheList = GetSubtitleIndexInTheList("General Information");
		_scrollView.SetSelection(subtitleIndexInTheList, ContainerPivot.Top, 0f);
	}

	public void ScrollToDeviceInformation()
	{
		int subtitleIndexInTheList = GetSubtitleIndexInTheList("Device Information");
		_scrollView.SetSelection(subtitleIndexInTheList, ContainerPivot.Top, 0f);
	}

	public void ScrollToTime()
	{
		int subtitleIndexInTheList = GetSubtitleIndexInTheList("Time");
		_scrollView.SetSelection(subtitleIndexInTheList, ContainerPivot.Top, 0f);
	}

	public void ScrollToHardware()
	{
		int subtitleIndexInTheList = GetSubtitleIndexInTheList("Hardware");
		_scrollView.SetSelection(subtitleIndexInTheList, ContainerPivot.Top, 0f);
	}

	private IEnumerator ShowTextCopied()
	{
		_copiedTextGO.SetActive(true);
		_copiedTextLabel.alpha = 1f;
		_copyButton.SetActive(false);
		yield return new WaitForSeconds(0.6f);
		float duration = 0.7f;
		float fromAlpha = 1f;
		float toAlpha = 0f;
		float factor2 = 0f;
		while (factor2 < 1f)
		{
			factor2 += RealTimeTracker.deltaTime / duration;
			factor2 = Mathf.Clamp01(factor2);
			_copiedTextLabel.alpha = Mathf.Lerp(fromAlpha, toAlpha, factor2);
			yield return null;
		}
		yield return new WaitForSeconds(0.05f);
		_copiedTextGO.SetActive(false);
		_copyButton.SetActive(true);
	}

	private string GetInitialInstallDate()
	{
		if (PlayerInfo.Instance.firstInstallDate == DateTime.MinValue)
		{
			return "PreUpdateInstallDate";
		}
		return PlayerInfo.Instance.firstInstallDate.ToString();
	}

	private string GetUsedDeviceMemory()
	{
		int systemMemorySize = SystemInfo.systemMemorySize;
		int deviceFreeMemory = DeviceUtility.GetDeviceFreeMemory();
		string result = systemMemorySize - deviceFreeMemory + " MB";
		if (deviceFreeMemory == 0)
		{
			result = "Unknown";
		}
		return result;
	}

	private string GetApplicationMemoryLimit()
	{
		int memoryUsageLimit = DeviceUtility.GetMemoryUsageLimit();
		string result = memoryUsageLimit + " MB";
		if (memoryUsageLimit == 0)
		{
			result = "Unknown";
		}
		return result;
	}

	private string GetApplicationMemoryUsage()
	{
		int currentMemoryUsage = DeviceUtility.GetCurrentMemoryUsage();
		string result = currentMemoryUsage + " MB";
		if (currentMemoryUsage == 0)
		{
			result = "Unknown";
		}
		return result;
	}

	private string GetPeakMemoryUsage()
	{
		int peakMemoryUsage = DeviceUtility.GetPeakMemoryUsage();
		if (peakMemoryUsage == 0)
		{
			return "Unknown";
		}
		return peakMemoryUsage + " MB";
	}

	private string GetDebugMode()
	{
		if (Globals.DEBUG)
		{
			return "ON";
		}
		return "Off";
	}

	private string GetScreenDPI()
	{
		if (Screen.dpi == 0f)
		{
			return "Unknown";
		}
		return Screen.dpi + " DPI";
	}

	private string GetBatteryLevel()
	{
		int batteryLevel = DeviceUtility.GetBatteryLevel();
		if (batteryLevel == -1)
		{
			return "Unknown";
		}
		return batteryLevel + "%";
	}

	private string GetTotalDiskSpace()
	{
		float num = (float)DeviceUtility.GetTotalDiskSpace() / 1024f;
		string text = string.Format("{0:F2}", num);
		text += " GB";
		if (num == -1f)
		{
			text = "Unknown";
		}
		return text;
	}

	private string GetUsedDiskSpace()
	{
		float num = (float)DeviceUtility.GetFreeDiskSpace() / 1024f;
		float num2 = (float)DeviceUtility.GetTotalDiskSpace() / 1024f;
		float num3 = num2 - num;
		string text = string.Format("{0:F2}", num3);
		text += " GB";
		if (num == -1f)
		{
			text = "Unknown";
		}
		return text;
	}

	private string GetUsedSDCardSpace()
	{
		float num = (float)DeviceUtility.GetFreeSDCardSpace() / 1024f;
		float num2 = (float)DeviceUtility.GetTotalSDCardSpace() / 1024f;
		float num3 = num2 - num;
		string text = string.Format("{0:F2}", num3);
		text += " GB";
		if (num == -1f)
		{
			text = "Unknown";
		}
		return text;
	}

	private string GetTotalSDCardSpace()
	{
		float num = (float)DeviceUtility.GetTotalSDCardSpace() / 1024f;
		string text = string.Format("{0:F2}", num);
		text += " GB";
		if (num == -1f)
		{
			text = "Unknown";
		}
		return text;
	}

	private string GetOnlineSettings()
	{
		if (Globals.DEBUG_USE_ONLINESETTINGS_SET && !string.IsNullOrEmpty(Globals.ONLINESETTINGS_SET))
		{
			string oNLINESETTINGS_SET = Globals.ONLINESETTINGS_SET;
			string text = oNLINESETTINGS_SET[0].ToString();
			return (oNLINESETTINGS_SET.Length <= 0) ? oNLINESETTINGS_SET : (text.ToUpper() + oNLINESETTINGS_SET.Substring(1));
		}
		return "Live";
	}

	private string GetOnlineSettingsPlatform()
	{
		string currentPlatform = OnlineSettings.instance.GetCurrentPlatform();
		string text = currentPlatform[0].ToString();
		if (currentPlatform == "ios")
		{
			return "iOS";
		}
		if (currentPlatform == "wp8")
		{
			return "WP8";
		}
		return (currentPlatform.Length <= 0) ? currentPlatform : (text.ToUpper() + currentPlatform.Substring(1));
	}

	private string GetOnlineSettingsChecksum()
	{
		string checksumToShow = OnlineSettings.instance.GetChecksumToShow();
		if (checksumToShow == null)
		{
			return "No";
		}
		return checksumToShow;
	}

	private string GetTimezone()
	{
		double totalHours = DateTime.Now.GetCurrentTimeZoneUTCOffset().TotalHours;
		if (totalHours > 0.0)
		{
			return "GMT+" + totalHours.ToString("00") + ":00";
		}
		return "GMT" + totalHours.ToString("00") + ":00";
	}

	private string CheckForInAppLegacyPurchase()
	{
		return PlayerInfo.Instance.inAppLegacyPurchaseCount.ToString();
	}

	private string CheckForInAppConsumablePurchase()
	{
		return PlayerInfo.Instance.inAppConsumablePurchaseCount.ToString();
	}

	private string CheckForInAppNonconsumablePurchase()
	{
		return PlayerInfo.Instance.inAppNonconsumablePurchaseCount.ToString();
	}

	private string CheckForInAppRestoredPurchase()
	{
		return PlayerInfo.Instance.inAppRestoredPurchaseCount.ToString();
	}

	private string GetFacebookID()
	{
		if (SocialManager.instance.facebookIsLoggedIn && SocialManager.instance.facebookProfile != null && SocialManager.instance.facebookProfile.fullName != null && SocialManager.instance.facebookProfile.id != null)
		{
			return SocialManager.instance.facebookProfile.fullName + " (id: " + SocialManager.instance.facebookProfile.id + ")";
		}
		return "Not logged in to Facebook";
	}

	private string GetGameCenterID()
	{
		if (SocialManager.instance.gamecenterIsLoggedIn)
		{
			string id = SocialManager.instance.gamecenterProfile.id;
			byte[] bytes = Encoding.ASCII.GetBytes(id);
			string text = string.Empty;
			byte[] array = bytes;
			foreach (byte b in array)
			{
				text = text + b + " ";
			}
			return string.Empty + text;
		}
		return "Not logged in.";
	}

	private string CheckForRootedDevice()
	{
		bool flag = false;
		string[] array = new string[8] { "/sbin/", "/system/bin/", "/system/xbin/", "/data/local/xbin/", "/data/local/bin/", "/system/sd/xbin/", "/system/bin/failsafe/", "/data/local/" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (File.Exists(text + "su"))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return "Yes";
		}
		return "No";
	}

	private string GetCurrentIntertialProvider()
	{
		bool hasCached;
		bool isCaching;
		string currentProvider = ScreenAdsManager.instance.GetCurrentProvider(out hasCached, out isCaching);
		if (currentProvider == null)
		{
			return "None";
		}
		string text = ((!hasCached) ? "Uncached" : "Cached");
		if (isCaching)
		{
			text = "Chaching";
		}
		return currentProvider.Substring(0, 2) + " (" + text + ")";
	}

	private string GetCurrentVideoProvider()
	{
		VideoAdsManager.VideoState currentVideoState = VideoAdsManager.instance.currentVideoState;
		VideoAdProvider currentProvider = VideoAdsManager.instance.GetCurrentProvider();
		if (currentProvider == null)
		{
			return "None";
		}
		string text = currentVideoState.ToString();
		text = text.Substring(text.IndexOf('.') + 1);
		return currentProvider.id.Substring(0, 2) + " (" + text + ")";
	}

	private string GetLastIntertialProvider()
	{
		string lastShownProvider = ScreenAdsManager.instance.GetLastShownProvider();
		if (lastShownProvider == null)
		{
			return "None";
		}
		return lastShownProvider.Substring(0, 2);
	}

	private string GetLastVideoProvider()
	{
		VideoAdProvider lastShownProvider = VideoAdsManager.instance.GetLastShownProvider();
		if (lastShownProvider == null)
		{
			return "None";
		}
		return lastShownProvider.id.Substring(0, 2);
	}

	private string CheckForJailbrokenDevice()
	{
		if (Directory.Exists("/bin/bash"))
		{
			return "Yes";
		}
		return "No";
	}

	public void CopyToClipboard()
	{
		_infoToBeCopiedToClipboard = new StringBuilder();
		foreach (SecretCell content in _contentList)
		{
			if (content.cellType == SecretCellType.Info)
			{
				_infoToBeCopiedToClipboard.Append(content.cellInfo + ": " + content.cellValue + Environment.NewLine);
			}
			else if (content.cellType == SecretCellType.DoubleInfo)
			{
				_infoToBeCopiedToClipboard.Append(content.cellInfo + ": " + content.cellValue + Environment.NewLine);
				_infoToBeCopiedToClipboard.Append(content.cellInfo2 + ": " + content.cellValue2 + Environment.NewLine);
			}
		}
		DeviceUtility.SetDeviceClipBoard(_infoToBeCopiedToClipboard.ToString());
		StartCoroutine(ShowTextCopied());
	}
}
