using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Kiloo.Common.Extensions;
using UnityEngine;

namespace Kiloo.Plugins.Supersonic.Internal
{
	public class SupersonicAndroid : MonoBehaviour, ISupersonicPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "SupersonicBridgeReceiver";

		private AndroidJavaObject _androidBridge;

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
			this.onVideoAvailabilityChanged.SafeInvoke(state == "true");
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
