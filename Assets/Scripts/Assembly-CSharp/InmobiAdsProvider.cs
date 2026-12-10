using System.Diagnostics;
using Kiloo.Common.Extensions;
using Kiloo.Monetization.Inmobi;
using UnityEngine;

public class InmobiAdsProvider : ScreenAdProvider
{
	private const string INMOBI_INTERSTITIAL_TEST_APP_ID = "inmobi_interstitial_test_appid";

	private const string KEY_INTERSTITIAL = "interstitial";

	private ScreenAdProvider _inmobiProvider;

	private static InmobiAdsProvider _instance;

	private bool _isCaching;

	private bool _isPluginInitialized;

	private string _inmobiTestAppID = string.Empty;

	public static InmobiAdsProvider instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InmobiAdsProvider();
			}
			return _instance;
		}
	}

	public override bool isInitialized
	{
		get
		{
			return _isPluginInitialized;
		}
	}

	public override bool isScreenAdProviderSupported
	{
		get
		{
			return Inmobi.IsSupportedOnPlatform() && !string.IsNullOrEmpty(AdConstants.instance.InmobiAppIdInterstitial);
		}
	}

	public override bool HasCachedInterstials
	{
		get
		{
			return Inmobi.HasCachedAd("interstitial", AdConstants.instance.InmobiAppIdInterstitial);
		}
	}

	public override string id
	{
		get
		{
			return "inmobi";
		}
	}

	private InmobiAdsProvider()
	{
	}

	public override void Init()
	{
		if (!_isPluginInitialized && isScreenAdProviderSupported)
		{
			_isPluginInitialized = true;
			Inmobi.Initialize(AdConstants.instance.InmobiAppIdInterstitial);
			Inmobi.onCacheAd += OnDidCacheInterstitial;
			Inmobi.onFailToLoadAd += OnDidFailToLoadInterstitial;
			Inmobi.onDismissAd += OnDidDismissScreen;
			Inmobi.willShowAd += OnShowInterstitial;
			if (OnlineSettings.instance.HasValue("inmobi_interstitial_test_appid"))
			{
				_inmobiTestAppID = OnlineSettings.instance.GetValue("inmobi_interstitial_test_appid", string.Empty);
			}
		}
	}

	public override void CacheNowInterstitials()
	{
		if (!_isCaching)
		{
			if (_inmobiTestAppID.IsNullOrEmpty())
			{
				Inmobi.CacheAd("interstitial", AdConstants.instance.InmobiAppIdInterstitial);
			}
			else
			{
				Inmobi.CacheAd("interstitial", _inmobiTestAppID);
			}
		}
	}

	public override void ShowInterstitial()
	{
		Inmobi.ShowAd("interstitial", AdConstants.instance.InmobiAppIdInterstitial);
	}

	private void OnDidCacheInterstitial(string key)
	{
		if (key.Equals("interstitial"))
		{
			_isCaching = false;
			OnDidCacheInterstitial(this);
		}
	}

	private void OnDidFailToLoadInterstitial(string key)
	{
		if (key.Equals("interstitial"))
		{
			_isCaching = false;
			OnDidFailToLoadInterstitial(this);
		}
	}

	private void OnDidDismissScreen(string key)
	{
		if (key.Equals("interstitial"))
		{
			_isCaching = false;
			OnDidDismissInterstitial(this);
		}
	}

	private void OnDidClickInterstitial(string key)
	{
		if (key.Equals("interstitial"))
		{
			_isCaching = false;
			OnDidClickInterstitial(this);
		}
	}

	private void OnShowInterstitial(string key)
	{
		if (key.Equals("interstitial"))
		{
			OnDidShowInterstitial(this);
		}
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	private static void LogError(string msg, Object context = null)
	{
		SDebug.LogError(msg, context);
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	private static void LogWarning(string msg, Object context = null)
	{
	}

	[Conditional("ENABLE_INMOBI_LOGS")]
	private static void Log(string msg, Object context = null)
	{
	}
}
