using System;
using System.Diagnostics;
using Kiloo.Common.Extensions;
using UnityEngine;

namespace Kiloo.Plugins.Supersonic.Internal
{
	public class SupersonicAndroid : MonoBehaviour, ISupersonicPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "SupersonicBridgeReceiver";

		private AndroidJavaObject _androidBridge;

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
			SDebug.LogError("SupersonicAndroid: " + msg, context);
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
			onVideoAvailabilityChanged.SafeInvoke(state == "true");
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

		public static SupersonicAndroid CreatePlugin()
		{
			GameObject gameObject = new GameObject("SupersonicBridgeReceiver");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<SupersonicAndroid>();
		}

		private void Call(string method, params object[] args)
		{
			_androidBridge.Call(method, args);
		}

		private bool CallBool(string method, params object[] args)
		{
			return _androidBridge.Call<bool>(method, args);
		}

		public void Init()
		{
			_androidBridge = new AndroidJavaObject("com.kiloo.unityplugin.supersonic.SupersonicBridgeAndroid");
			Call("init");
		}

		public void ValidateIntegration()
		{
			Call("validateIntegration");
		}

		public void InitRewardedVideo(string appKey, string userId)
		{
			Call("initRewardedVideo", appKey, userId);
		}

		public bool IsRewardedVideoAvailable()
		{
			return CallBool("isRewardedVideoAvailable");
		}

		public void InitInterstitial(string appKey, string userId)
		{
			Call("initInterstitial", appKey, userId);
		}

		public void LoadInterstitial()
		{
			Call("loadInterstitial");
		}

		public bool IsInterstitialReady()
		{
			return CallBool("isInterstitialReady");
		}

		public bool IsInterstitialPlacementCapped(string placementName)
		{
			return CallBool("isInterstitialPlacementCapped", placementName);
		}

		public void ShowInterstitial()
		{
			Call("showInterstitial");
		}

		public void ShowInterstitial(string placementName)
		{
			Call("showInterstitial", placementName);
		}

		public void ShowRewardedVideo()
		{
			Call("showRewardedVideo");
		}

		public void ShowRewardedVideo(string placementName)
		{
			Call("showRewardedVideo", placementName);
		}

		public void ShouldTrackNetworkState(bool shouldTrack)
		{
			Call("shouldTrackNetworkState", shouldTrack);
		}

		public void SetDebugLogsEnabled(bool enabled)
		{
			Call("setDebugLogsEnabled", enabled);
		}
	}
}
