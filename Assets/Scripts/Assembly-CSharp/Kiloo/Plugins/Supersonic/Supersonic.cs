#define ENABLE_ERROR_LOGS
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Kiloo.Common.Extensions;
using Kiloo.Plugins.DeviceUtility;
using Kiloo.Plugins.Supersonic.Internal;
using UnityEngine;

namespace Kiloo.Plugins.Supersonic
{
	public static class Supersonic
	{
		private const int MINIMUM_SUPPORTED_ANDROID_API = 17;

		private static ISupersonicPlatformBridge _platformBridge;

		private static bool _rewardedVideoIsAvailable;

		private static bool _interstitialIsAvailable;

		[method: MethodImpl(32)]
		public static event Action onRewardedVideoInitSuccess;

		[method: MethodImpl(32)]
		public static event Action<string> onRewardedVideoInitFail;

		[method: MethodImpl(32)]
		public static event Action<string> onRewardedVideoShowFail;

		[method: MethodImpl(32)]
		public static event Action onRewardedVideoAdOpened;

		[method: MethodImpl(32)]
		public static event Action onRewardedVideoAdClosed;

		[method: MethodImpl(32)]
		public static event Action<string> onRewardedVideoAdRewarded;

		[method: MethodImpl(32)]
		public static event Action<bool> onVideoAvailabilityChanged;

		[method: MethodImpl(32)]
		public static event Action onVideoStart;

		[method: MethodImpl(32)]
		public static event Action onVideoEnd;

		[method: MethodImpl(32)]
		public static event Action onInterstitialInitSuccess;

		[method: MethodImpl(32)]
		public static event Action<string> onInterstitialInitFailed;

		[method: MethodImpl(32)]
		public static event Action onInterstitialReady;

		[method: MethodImpl(32)]
		public static event Action<string> onInterstitialLoadFailed;

		[method: MethodImpl(32)]
		public static event Action onInterstitialOpen;

		[method: MethodImpl(32)]
		public static event Action onInterstitialClose;

		[method: MethodImpl(32)]
		public static event Action onInterstitialShowSuccess;

		[method: MethodImpl(32)]
		public static event Action<string> onInterstitialShowFailed;

		[method: MethodImpl(32)]
		public static event Action onInterstitialClick;

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogError(string msg, UnityEngine.Object context = null)
		{
			SDebug.LogError("Supersonic: " + msg, context);
		}

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		[Conditional("ENABLE_SUPERSONIC_LOGS")]
		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		private static bool IsInitialized()
		{
			if (_platformBridge == null)
			{
				return false;
			}
			return true;
		}

		public static bool IsSupportedOnPlatform()
		{
			switch (Application.platform)
			{
			case RuntimePlatform.Android:
				return !Kiloo.Plugins.DeviceUtility.DeviceUtility.isKindleDevice && Kiloo.Plugins.DeviceUtility.DeviceUtility.GetAndroidApiLevel() >= 17;
			case RuntimePlatform.OSXEditor:
			case RuntimePlatform.WindowsEditor:
			case RuntimePlatform.IPhonePlayer:
				return true;
			default:
				return false;
			}
		}

		private static void SetupEvents()
		{
			_platformBridge.onInterstitialInitSuccess += delegate
			{
				Supersonic.onInterstitialInitSuccess.SafeInvoke();
			};
			_platformBridge.onInterstitialInitFailed += delegate(string obj)
			{
				Supersonic.onInterstitialInitFailed.SafeInvoke(obj);
			};
			_platformBridge.onInterstitialClick += delegate
			{
				Supersonic.onInterstitialClick.SafeInvoke();
			};
			_platformBridge.onInterstitialClose += delegate
			{
				Supersonic.onInterstitialClose.SafeInvoke();
			};
			_platformBridge.onInterstitialLoadFailed += delegate(string obj)
			{
				Supersonic.onInterstitialLoadFailed.SafeInvoke(obj);
			};
			_platformBridge.onInterstitialOpen += delegate
			{
				Supersonic.onInterstitialOpen.SafeInvoke();
			};
			_platformBridge.onInterstitialReady += delegate
			{
				_interstitialIsAvailable = true;
				Supersonic.onInterstitialReady.SafeInvoke();
			};
			_platformBridge.onInterstitialShowFailed += delegate(string obj)
			{
				Supersonic.onInterstitialShowFailed.SafeInvoke(obj);
			};
			_platformBridge.onInterstitialShowSuccess += delegate
			{
				Supersonic.onInterstitialShowSuccess.SafeInvoke();
			};
			_platformBridge.onRewardedVideoAdClosed += delegate
			{
				Supersonic.onRewardedVideoAdClosed.SafeInvoke();
			};
			_platformBridge.onRewardedVideoAdOpened += delegate
			{
				Supersonic.onRewardedVideoAdOpened.SafeInvoke();
			};
			_platformBridge.onRewardedVideoAdRewarded += delegate(string obj)
			{
				Supersonic.onRewardedVideoAdRewarded.SafeInvoke(obj);
			};
			_platformBridge.onRewardedVideoInitFail += delegate(string obj)
			{
				Supersonic.onRewardedVideoInitFail.SafeInvoke(obj);
			};
			_platformBridge.onRewardedVideoInitSuccess += delegate
			{
				Supersonic.onRewardedVideoInitSuccess.SafeInvoke();
			};
			_platformBridge.onRewardedVideoShowFail += delegate(string obj)
			{
				Supersonic.onRewardedVideoShowFail.SafeInvoke(obj);
			};
			_platformBridge.onVideoAvailabilityChanged += delegate(bool obj)
			{
				_rewardedVideoIsAvailable = obj;
				Supersonic.onVideoAvailabilityChanged.SafeInvoke(obj);
			};
			_platformBridge.onVideoStart += delegate
			{
				Supersonic.onVideoStart.SafeInvoke();
			};
			_platformBridge.onVideoEnd += delegate
			{
				Supersonic.onVideoEnd.SafeInvoke();
			};
		}

		public static void Init()
		{
			if (!IsInitialized())
			{
				switch (Application.platform)
				{
				case RuntimePlatform.IPhonePlayer:
					_platformBridge = SupersonicIOS.CreatePlugin();
					break;
				case RuntimePlatform.Android:
					_platformBridge = SupersonicAndroid.CreatePlugin();
					break;
				default:
					LogError("There's no platform bridge for the current platform.");
					return;
				case RuntimePlatform.OSXEditor:
				case RuntimePlatform.WindowsEditor:
					break;
				}
				if (_platformBridge != null)
				{
					SetupEvents();
					_platformBridge.Init();
					_platformBridge.SetDebugLogsEnabled(false);
				}
			}
		}

		public static void ShowInterstitial()
		{
			if (IsInitialized())
			{
				_interstitialIsAvailable = false;
				_platformBridge.ShowInterstitial();
			}
		}

		public static void ShowInterstitial(string placementName)
		{
			if (IsInitialized())
			{
				_interstitialIsAvailable = false;
				_platformBridge.ShowInterstitial(placementName);
			}
		}

		public static void InitInterstitial(string appKey, string userId)
		{
			if (IsInitialized())
			{
				_platformBridge.InitInterstitial(appKey, userId);
			}
		}

		public static void LoadInterstitial()
		{
			if (IsInitialized())
			{
				_interstitialIsAvailable = false;
				_platformBridge.LoadInterstitial();
			}
		}

		public static bool IsInterstitialReady()
		{
			if (!IsInitialized())
			{
				return false;
			}
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return _interstitialIsAvailable;
			}
			return _platformBridge.IsInterstitialReady();
		}

		private static bool IsInterstitialPlacementCapped(string placementName)
		{
			if (!IsInitialized())
			{
				return false;
			}
			return _platformBridge.IsInterstitialPlacementCapped(placementName);
		}

		public static void ShowRewardedVideo()
		{
			if (IsInitialized())
			{
				_platformBridge.ShowRewardedVideo();
			}
		}

		public static void ShowRewardedVideo(string placementName)
		{
			if (IsInitialized())
			{
				_platformBridge.ShowRewardedVideo(placementName);
			}
		}

		public static bool IsRewardedVideoAvailable()
		{
			if (!IsInitialized())
			{
				return false;
			}
			if (_rewardedVideoIsAvailable)
			{
				return _platformBridge.IsRewardedVideoAvailable();
			}
			return false;
		}

		public static void InitRewardedVideo(string appKey, string userId)
		{
			if (IsInitialized())
			{
				_platformBridge.InitRewardedVideo(appKey, userId);
			}
		}

		public static void ValidateIntegration()
		{
			if (IsInitialized())
			{
				_platformBridge.ValidateIntegration();
			}
		}

		public static void ShouldTrackNetworkState(bool shouldTrack)
		{
			if (IsInitialized())
			{
				_platformBridge.ShouldTrackNetworkState(shouldTrack);
			}
		}
	}
}
