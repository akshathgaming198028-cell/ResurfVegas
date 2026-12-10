using System.Diagnostics;
using Kiloo.Plugins.DeviceUtility;
using Kiloo.Plugins.Supersonic;
using UnityEngine;

public class SupersonicAdsProvider : ScreenAdProvider
{
	private const int MINIMUM_SUPPORTED_IOS_VERSION = 8;

	private const string LOCATION_INTERSTITIAL = "DefaultInterstitial";

	private ScreenAdProvider _supersonicProvider;

	private static SupersonicAdsProvider _instance;

	private bool _isCaching;

	private bool _isBaseInitialized;

	private bool _isInterstitialInitialized;

	private bool _isInterstitialInitializeInProgress;

	private bool _attemptedToCacheBeforeInitialized;

	public override bool isInitialized
	{
		get
		{
			return _isBaseInitialized && _isInterstitialInitialized;
		}
	}

	public static SupersonicAdsProvider instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SupersonicAdsProvider();
			}
			return _instance;
		}
	}

	public override bool isScreenAdProviderSupported
	{
		get
		{
			bool flag = Supersonic.IsSupportedOnPlatform() && !string.IsNullOrEmpty(AdConstants.instance.SupersonicAppId);
			bool flag2 = true;
			return flag && flag2;
		}
	}

	public override bool HasCachedInterstials
	{
		get
		{
			return _isInterstitialInitialized && Supersonic.IsInterstitialReady();
		}
	}

	public override string id
	{
		get
		{
			return "supersonic";
		}
	}

	private SupersonicAdsProvider()
	{
	}

	public override void Init()
	{
		if (!_isBaseInitialized && isScreenAdProviderSupported)
		{
			_isBaseInitialized = true;
			Supersonic.onInterstitialReady += OnInterstitialReady;
			Supersonic.onInterstitialClick += OnInterstitialClick;
			Supersonic.onInterstitialClose += OnInterstitialClose;
			Supersonic.onInterstitialInitFailed += OnInterstitialInitFailed;
			Supersonic.onInterstitialInitSuccess += OnInterstitialInitSuccess;
			Supersonic.onInterstitialLoadFailed += OnInterstitialLoadFailed;
			Supersonic.onInterstitialOpen += OnInterstitialOpen;
			Supersonic.onInterstitialShowFailed += OnInterstitialShowFailed;
			Supersonic.onInterstitialShowSuccess += OnInterstitialShowSuccess;
			Supersonic.Init();
		}
		if (!_isInterstitialInitialized)
		{
			InitInterstitial();
		}
	}

	private void InitInterstitial()
	{
		if (_isInterstitialInitializeInProgress)
		{
			return;
		}
		_isInterstitialInitializeInProgress = true;
		string userId = DeviceUtility.GetDeviceIdentifier();
		if (Application.platform == RuntimePlatform.Android)
		{
			string androidAdvertisingID = DeviceUtility.GetAndroidAdvertisingID();
			if (!string.IsNullOrEmpty(androidAdvertisingID))
			{
				userId = androidAdvertisingID;
			}
		}
		Supersonic.InitInterstitial(AdConstants.instance.SupersonicAppId, userId);
	}

	public override void ShowInterstitial()
	{
		Supersonic.ShowInterstitial("DefaultInterstitial");
	}

	public override void CacheNowInterstitials()
	{
		if (_isCaching)
		{
			return;
		}
		if (!_isInterstitialInitialized)
		{
			_attemptedToCacheBeforeInitialized = true;
			if (!_isInterstitialInitializeInProgress)
			{
				InitInterstitial();
			}
		}
		else
		{
			_isCaching = true;
			Supersonic.LoadInterstitial();
		}
	}

	private void OnInterstitialReady()
	{
		_isCaching = false;
		OnDidCacheInterstitial(this);
	}

	private void OnInterstitialClick()
	{
		_isCaching = false;
		OnDidClickInterstitial(this);
	}

	private void OnInterstitialClose()
	{
		_isCaching = false;
		OnDidDismissInterstitial(this);
	}

	private void OnInterstitialInitFailed(string obj)
	{
		_isInterstitialInitialized = false;
		_isInterstitialInitializeInProgress = false;
	}

	private void OnInterstitialInitSuccess()
	{
		_isInterstitialInitialized = true;
		_isInterstitialInitializeInProgress = false;
		if (_attemptedToCacheBeforeInitialized)
		{
			_attemptedToCacheBeforeInitialized = false;
			CacheNowInterstitials();
		}
	}

	private void OnInterstitialLoadFailed(string obj)
	{
		_isCaching = false;
		OnDidFailToLoadInterstitial(this);
	}

	private void OnInterstitialOpen()
	{
		_isCaching = false;
		OnDidShowInterstitial(this);
	}

	private void OnInterstitialShowFailed(string obj)
	{
		_isCaching = false;
		OnDidFailToShowInterstitial(this);
	}

	private void OnInterstitialShowSuccess()
	{
		_isCaching = false;
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	private static void LogError(string msg, Object context = null)
	{
		SDebug.LogError("SupersonicAdsProvider: " + msg, context);
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	private static void LogWarning(string msg, Object context = null)
	{
	}

	[Conditional("ENABLE_SUPERSONIC_LOGS")]
	private static void Log(string msg, Object context = null)
	{
	}
}
