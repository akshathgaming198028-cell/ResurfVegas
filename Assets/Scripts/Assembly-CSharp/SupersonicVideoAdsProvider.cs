using System.Collections;
using System.Diagnostics;
using Kiloo.Common.Utility;
using Kiloo.Plugins.DeviceUtility;
using Kiloo.Plugins.Supersonic;
using UnityEngine;

public class SupersonicVideoAdsProvider : VideoAdProvider
{
	private const string REWARDEDVIDEO_LOCATION = "DefaultRewardedVideo";

	private const string PROVIDER_SUPERSONIC_PRIORITY = "supersonic_video_priority";

	private const int SUPERSONIC_DEFAULT_PRIORITY = 3;

	private const int SUPERSONIC_DEFAULT_WEIGHT = 50;

	private const string PROVIDER_SUPERSONIC_CACHING_TIMELIMIT = "supersonic_video_caching_timelimit";

	private const int MINIMUM_SUPPORTED_ANDROID_API = 17;

	private bool _isBaseInitialized;

	private bool _videoWatched;

	private int _priority;

	private int _weight;

	private IEnumerator _checkVideoCoroutine;

	private bool _isCheckAvailabilityCoroutineRunning;

	private bool _isInitializingVideos;

	private static readonly int SUPERSONIC_DEFAULT_CACHING_TIMELIMIT = 10;

	private static SupersonicVideoAdsProvider _instance;

	private bool _isRewardedVideosInitialized;

	private bool _hasCachedVideo;

	public static SupersonicVideoAdsProvider instance
	{
		get
		{
			return _instance ?? (_instance = new SupersonicVideoAdsProvider());
		}
	}

	public static bool isVideoProviderSupported
	{
		get
		{
			return Supersonic.IsSupportedOnPlatform() && !string.IsNullOrEmpty(AdConstants.instance.SupersonicAppId);
		}
	}

	public override bool isInitialized
	{
		get
		{
			return _isBaseInitialized && _isRewardedVideosInitialized;
		}
	}

	public override bool IsStopped
	{
		get
		{
			return false;
		}
	}

	public override string id { get; set; }

	public override int weight
	{
		get
		{
			return _weight;
		}
		set
		{
			_weight = value;
		}
	}

	public override int priority
	{
		get
		{
			return _priority;
		}
		set
		{
			_priority = value;
		}
	}

	private SupersonicVideoAdsProvider()
	{
		VideoAdProvider.SetVideoProviderData("supersonic_video_priority", 3, 50, ref _priority, ref _weight);
	}

	public override void Init()
	{
		if (!_isBaseInitialized)
		{
			Supersonic.onRewardedVideoInitSuccess += OnRewardedVideoInitSuccess;
			Supersonic.onRewardedVideoInitFail += OnRewardedVideoInitFail;
			Supersonic.onRewardedVideoAdClosed += OnRewardedVideoAdClosed;
			Supersonic.onRewardedVideoAdOpened += OnRewardedVideoAdOpened;
			Supersonic.onRewardedVideoShowFail += OnRewardedVideoShowFail;
			Supersonic.onRewardedVideoAdRewarded += OnRewardedVideoAdRewarded;
			Supersonic.onVideoAvailabilityChanged += OnVideoAvailabilityChanged;
			Supersonic.onVideoStart += OnVideoStart;
			Supersonic.onVideoEnd += OnVideoEnd;
			Supersonic.Init();
			_isBaseInitialized = true;
		}
		if (!_isRewardedVideosInitialized)
		{
			InitRewardedVideo();
		}
	}

	private void InitRewardedVideo()
	{
		if (_isInitializingVideos)
		{
			return;
		}
		_isInitializingVideos = true;
		string userId = DeviceUtility.GetDeviceIdentifier();
		switch (Application.platform)
		{
		case RuntimePlatform.IPhonePlayer:
			Supersonic.ShouldTrackNetworkState(true);
			break;
		case RuntimePlatform.Android:
		{
			string androidAdvertisingID = DeviceUtility.GetAndroidAdvertisingID();
			if (!string.IsNullOrEmpty(androidAdvertisingID))
			{
				userId = androidAdvertisingID;
			}
			break;
		}
		}
		Supersonic.InitRewardedVideo(AdConstants.instance.SupersonicAppId, userId);
	}

	public override bool PlayVideoIfAvailable()
	{
		_videoWatched = false;
		if (_isBaseInitialized && ProviderHasAdAvailable())
		{
			Supersonic.ShowRewardedVideo("DefaultRewardedVideo");
			return true;
		}
		return false;
	}

	public override void StopProvider()
	{
	}

	public override void ResumeProvider()
	{
	}

	public override void StartCachingVideo()
	{
		if (!_isCheckAvailabilityCoroutineRunning)
		{
			_checkVideoCoroutine = CheckVideoAvailability();
			CoroutineUtil.StartCoroutine(_checkVideoCoroutine);
		}
	}

	private IEnumerator CheckVideoAvailability()
	{
		_isCheckAvailabilityCoroutineRunning = true;
		if (ProviderHasAdAvailable())
		{
			OnVideoCachingSuccess("DefaultRewardedVideo");
			yield break;
		}
		int maxRetries = OnlineSettings.instance.GetValue("supersonic_video_caching_timelimit", SUPERSONIC_DEFAULT_CACHING_TIMELIMIT);
		for (int i = 0; i < maxRetries; i++)
		{
			yield return CoroutineUtil.StartCoroutine(CoroutineUtil.WaitForRealSeconds(1f));
			if (ProviderHasAdAvailable())
			{
				OnVideoCachingSuccess("DefaultRewardedVideo");
				yield break;
			}
		}
		OnVideoCachingTimedOut();
	}

	private bool ProviderHasAdAvailable()
	{
		return _isRewardedVideosInitialized && Supersonic.IsRewardedVideoAvailable();
	}

	public override void OnPause()
	{
	}

	public override void OnResume()
	{
	}

	private void OnVideoAvailabilityChanged(bool obj)
	{
		if (_hasCachedVideo)
		{
			_hasCachedVideo = false;
			InvokeHandlerIfNotNull(_onVideoUnavailable, this, string.Empty);
		}
	}

	private void OnVideoStart()
	{
	}

	private void OnVideoEnd()
	{
	}

	private void OnRewardedVideoInitSuccess()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			Supersonic.ShouldTrackNetworkState(true);
		}
		_isInitializingVideos = false;
		_isRewardedVideosInitialized = true;
	}

	private void OnRewardedVideoInitFail(string obj)
	{
		_isInitializingVideos = false;
		_isRewardedVideosInitialized = false;
	}

	private void OnRewardedVideoAdClosed()
	{
		if (_videoWatched)
		{
			InvokeHandlerIfNotNull(_onVideoWatched, this);
			_videoWatched = false;
		}
		InvokeHandlerIfNotNull(_onTakeoverEnded, this);
	}

	private void OnRewardedVideoAdOpened()
	{
		InvokeHandlerIfNotNull(_onTakeoverBegan, this);
	}

	private void OnRewardedVideoShowFail(string obj)
	{
		InvokeHandlerIfNotNull(_onVideoUnavailable, this, obj);
	}

	private void OnRewardedVideoAdRewarded(string obj)
	{
		_videoWatched = true;
	}

	private void OnVideoCachingSuccess(string location)
	{
		_hasCachedVideo = true;
		StopCheckVideoAvailabilityCouroutine();
		InvokeHandlerIfNotNull(_onVideoAvailable, this);
	}

	private void OnVideoCachingTimedOut()
	{
		StopCheckVideoAvailabilityCouroutine();
		InvokeHandlerIfNotNull(_onCachingTimedOut, this);
	}

	private void StopCheckVideoAvailabilityCouroutine()
	{
		if (_isCheckAvailabilityCoroutineRunning)
		{
			CoroutineUtil.StopCoroutine(_checkVideoCoroutine);
			_isCheckAvailabilityCoroutineRunning = false;
		}
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	private static void LogError(string msg, Object context = null)
	{
		SDebug.LogError("SupersonicVideoProvider: " + msg, context);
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
