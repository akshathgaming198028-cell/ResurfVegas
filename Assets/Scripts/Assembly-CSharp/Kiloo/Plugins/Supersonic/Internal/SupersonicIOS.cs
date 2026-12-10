using System;
using System.Diagnostics;
using Kiloo.Common.Extensions;
using UnityEngine;

namespace Kiloo.Plugins.Supersonic.Internal
{
	public class SupersonicIOS : MonoBehaviour, ISupersonicPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "SupersonicBridgeReceiver";

		public event Action onRewardedVideoInitSuccess;

		public event Action<string> onRewardedVideoInitFail;

		public event Action<string> onRewardedVideoShowFail;

		public event Action onRewardedVideoAdOpened;

		public event Action onRewardedVideoAdClosed;

		public event Action<bool> onVideoAvailabilityChanged;

		public event Action onVideoStart;

		public event Action onVideoEnd;

		public event Action<string> onRewardedVideoAdRewarded;

		public event Action onInterstitialInitSuccess;

		public event Action<string> onInterstitialInitFailed;

		public event Action onInterstitialReady;

		public event Action<string> onInterstitialLoadFailed;

		public event Action onInterstitialOpen;

		public event Action onInterstitialClose;

		public event Action onInterstitialShowSuccess;

		public event Action<string> onInterstitialShowFailed;

		public event Action onInterstitialClick;

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogError(string msg, UnityEngine.Object context = null)
		{
			SDebug.LogError("SupersonicIOS: " + msg, context);
		}

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		[Conditional("ENABLE_SUPERSONIC_LOGS")]
		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		public void callback_onRewardedVideoInitSuccess()
		{
			onRewardedVideoInitSuccess.SafeInvoke();
		}

		public void callback_onRewardedVideoInitFail(string error)
		{
			onRewardedVideoInitFail.SafeInvoke(error);
		}

		public void callback_onRewardedVideoShowFail(string error)
		{
			onRewardedVideoShowFail.SafeInvoke(error);
		}

		public void callback_onRewardedVideoAdOpened()
		{
			onRewardedVideoAdOpened.SafeInvoke();
		}

		public void callback_onRewardedVideoAdClosed()
		{
			onRewardedVideoAdClosed.SafeInvoke();
		}

		public void callback_onVideoAvailabilityChanged(string state)
		{
			onVideoAvailabilityChanged.SafeInvoke(state == "YES");
		}

		public void callback_onVideoStart()
		{
			onVideoStart.SafeInvoke();
		}

		public void callback_onVideoEnd()
		{
			onVideoEnd.SafeInvoke();
		}

		public void callback_onRewardedVideoAdRewarded(string rewardInfo)
		{
			onRewardedVideoAdRewarded.SafeInvoke(rewardInfo);
		}

		public void callback_onInterstitialInitSuccess()
		{
			onInterstitialInitSuccess.SafeInvoke();
		}

		public void callback_onInterstitialInitFailed(string error)
		{
			onInterstitialInitFailed.SafeInvoke(error);
		}

		public void callback_onInterstitialReady()
		{
			onInterstitialReady.SafeInvoke();
		}

		public void callback_onInterstitialLoadFailed(string error)
		{
			onInterstitialLoadFailed.SafeInvoke(error);
		}

		public void callback_onInterstitialOpen()
		{
			onInterstitialOpen.SafeInvoke();
		}

		public void callback_onInterstitialClose()
		{
			onInterstitialClose.SafeInvoke();
		}

		public void callback_onInterstitialShowSuccess()
		{
			onInterstitialShowSuccess.SafeInvoke();
		}

		public void callback_onInterstitialShowFailed(string error)
		{
			onInterstitialShowFailed.SafeInvoke(error);
		}

		public void callback_onInterstitialClick()
		{
			onInterstitialClick.SafeInvoke();
		}

		public static SupersonicIOS CreatePlugin()
		{
			GameObject gameObject = new GameObject("SupersonicBridgeReceiver");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<SupersonicIOS>();
		}

		public void Init()
		{
			_supersonicplugin_init();
		}

		private static void _supersonicplugin_init()
		{
		}

		private static void _supersonicplugin_validateIntegration()
		{
		}

		private static void _supersonicplugin_initRewardedVideo(string appKey, string userId)
		{
		}

		private static bool _supersonicplugin_isRewardedVideoAvailable()
		{
			return false;
		}

		private static void _supersonicplugin_initInterstitial(string appKey, string userId)
		{
		}

		private static void _supersonicplugin_loadInterstitial()
		{
		}

		private static bool _supersonicplugin_isInterstitialReady()
		{
			return false;
		}

		private static bool _supersonicplugin_isInterstitialPlacementCapped(string placementName)
		{
			return false;
		}

		private static void _supersonicplugin_showInterstitial()
		{
		}

		private static void _supersonicplugin_showInterstitialWithPlacement(string placementName)
		{
		}

		private static void _supersonicplugin_showRewardedVideo()
		{
		}

		private static void _supersonicplugin_showRewardedVideoWithPlacement(string placementName)
		{
		}

		private static void _supersonicplugin_shouldTrackNetworkState(bool shouldTrack)
		{
		}

		private static void _supersonicplugin_setDebugLogsEnabled(bool enabled)
		{
		}

		public void ValidateIntegration()
		{
			_supersonicplugin_validateIntegration();
		}

		public void InitRewardedVideo(string appKey, string userId)
		{
			_supersonicplugin_initRewardedVideo(appKey, userId);
		}

		public bool IsRewardedVideoAvailable()
		{
			return _supersonicplugin_isRewardedVideoAvailable();
		}

		public void InitInterstitial(string appKey, string userId)
		{
			_supersonicplugin_initInterstitial(appKey, userId);
		}

		public void LoadInterstitial()
		{
			_supersonicplugin_loadInterstitial();
		}

		public bool IsInterstitialReady()
		{
			return _supersonicplugin_isInterstitialReady();
		}

		public bool IsInterstitialPlacementCapped(string placementName)
		{
			return _supersonicplugin_isInterstitialPlacementCapped(placementName);
		}

		public void ShowInterstitial()
		{
			_supersonicplugin_showInterstitial();
		}

		public void ShowInterstitial(string placementName)
		{
			_supersonicplugin_showInterstitialWithPlacement(placementName);
		}

		public void ShowRewardedVideo()
		{
			_supersonicplugin_showRewardedVideo();
		}

		public void ShowRewardedVideo(string placementName)
		{
			_supersonicplugin_showRewardedVideoWithPlacement(placementName);
		}

		public void ShouldTrackNetworkState(bool shouldTrack)
		{
			_supersonicplugin_shouldTrackNetworkState(shouldTrack);
		}

		public void SetDebugLogsEnabled(bool enabled)
		{
			_supersonicplugin_setDebugLogsEnabled(enabled);
		}
	}
}
