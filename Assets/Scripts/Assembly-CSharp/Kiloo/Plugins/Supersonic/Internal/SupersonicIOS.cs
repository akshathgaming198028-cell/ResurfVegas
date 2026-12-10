using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Kiloo.Common.Extensions;
using UnityEngine;

namespace Kiloo.Plugins.Supersonic.Internal
{
	public class SupersonicIOS : MonoBehaviour, ISupersonicPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "SupersonicBridgeReceiver";

		[method: MethodImpl(32)]
		public event Action onRewardedVideoInitSuccess;

		[method: MethodImpl(32)]
		public event Action<string> onRewardedVideoInitFail;

		[method: MethodImpl(32)]
		public event Action<string> onRewardedVideoShowFail;

		[method: MethodImpl(32)]
		public event Action onRewardedVideoAdOpened;

		[method: MethodImpl(32)]
		public event Action onRewardedVideoAdClosed;

		[method: MethodImpl(32)]
		public event Action<bool> onVideoAvailabilityChanged;

		[method: MethodImpl(32)]
		public event Action onVideoStart;

		[method: MethodImpl(32)]
		public event Action onVideoEnd;

		[method: MethodImpl(32)]
		public event Action<string> onRewardedVideoAdRewarded;

		[method: MethodImpl(32)]
		public event Action onInterstitialInitSuccess;

		[method: MethodImpl(32)]
		public event Action<string> onInterstitialInitFailed;

		[method: MethodImpl(32)]
		public event Action onInterstitialReady;

		[method: MethodImpl(32)]
		public event Action<string> onInterstitialLoadFailed;

		[method: MethodImpl(32)]
		public event Action onInterstitialOpen;

		[method: MethodImpl(32)]
		public event Action onInterstitialClose;

		[method: MethodImpl(32)]
		public event Action onInterstitialShowSuccess;

		[method: MethodImpl(32)]
		public event Action<string> onInterstitialShowFailed;

		[method: MethodImpl(32)]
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
			this.onRewardedVideoInitSuccess.SafeInvoke();
		}

		public void callback_onRewardedVideoInitFail(string error)
		{
			this.onRewardedVideoInitFail.SafeInvoke(error);
		}

		public void callback_onRewardedVideoShowFail(string error)
		{
			this.onRewardedVideoShowFail.SafeInvoke(error);
		}

		public void callback_onRewardedVideoAdOpened()
		{
			this.onRewardedVideoAdOpened.SafeInvoke();
		}

		public void callback_onRewardedVideoAdClosed()
		{
			this.onRewardedVideoAdClosed.SafeInvoke();
		}

		public void callback_onVideoAvailabilityChanged(string state)
		{
			this.onVideoAvailabilityChanged.SafeInvoke(state == "YES");
		}

		public void callback_onVideoStart()
		{
			this.onVideoStart.SafeInvoke();
		}

		public void callback_onVideoEnd()
		{
			this.onVideoEnd.SafeInvoke();
		}

		public void callback_onRewardedVideoAdRewarded(string rewardInfo)
		{
			this.onRewardedVideoAdRewarded.SafeInvoke(rewardInfo);
		}

		public void callback_onInterstitialInitSuccess()
		{
			this.onInterstitialInitSuccess.SafeInvoke();
		}

		public void callback_onInterstitialInitFailed(string error)
		{
			this.onInterstitialInitFailed.SafeInvoke(error);
		}

		public void callback_onInterstitialReady()
		{
			this.onInterstitialReady.SafeInvoke();
		}

		public void callback_onInterstitialLoadFailed(string error)
		{
			this.onInterstitialLoadFailed.SafeInvoke(error);
		}

		public void callback_onInterstitialOpen()
		{
			this.onInterstitialOpen.SafeInvoke();
		}

		public void callback_onInterstitialClose()
		{
			this.onInterstitialClose.SafeInvoke();
		}

		public void callback_onInterstitialShowSuccess()
		{
			this.onInterstitialShowSuccess.SafeInvoke();
		}

		public void callback_onInterstitialShowFailed(string error)
		{
			this.onInterstitialShowFailed.SafeInvoke(error);
		}

		public void callback_onInterstitialClick()
		{
			this.onInterstitialClick.SafeInvoke();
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
