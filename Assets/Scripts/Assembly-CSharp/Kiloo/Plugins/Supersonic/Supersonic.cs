#define ENABLE_ERROR_LOGS
using System;
using System.Diagnostics;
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

		public static event Action onRewardedVideoInitSuccess;

		public static event Action<string> onRewardedVideoInitFail;

		public static event Action<string> onRewardedVideoShowFail;

		public static event Action onRewardedVideoAdOpened;

		public static event Action onRewardedVideoAdClosed;

		public static event Action<string> onRewardedVideoAdRewarded;

		public static event Action<bool> onVideoAvailabilityChanged;

		public static event Action onVideoStart;

		public static event Action onVideoEnd;

		public static event Action onInterstitialInitSuccess;

		public static event Action<string> onInterstitialInitFailed;

		public static event Action onInterstitialReady;

		public static event Action<string> onInterstitialLoadFailed;

		public static event Action onInterstitialOpen;

		public static event Action onInterstitialClose;

		public static event Action onInterstitialShowSuccess;

		public static event Action<string> onInterstitialShowFailed;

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
			_platformBridge.onInterstitialInitSuccess += () =>
			{
				onInterstitialInitSuccess.SafeInvoke();
			};
			_platformBridge.onInterstitialInitFailed += (string obj) =>
			{
				onInterstitialInitFailed.SafeInvoke(obj);
			};
			_platformBridge.onInterstitialClick += () =>
			{
				onInterstitialClick.SafeInvoke();
			};
			_platformBridge.onInterstitialClose += () =>
			{
				onInterstitialClose.SafeInvoke();
			};
			_platformBridge.onInterstitialLoadFailed += (string obj) =>
			{
				onInterstitialLoadFailed.SafeInvoke(obj);
			};
			_platformBridge.onInterstitialOpen += () =>
			{
				onInterstitialOpen.SafeInvoke();
			};
			_platformBridge.onInterstitialReady += () =>
			{
				_interstitialIsAvailable = true;
				onInterstitialReady.SafeInvoke();
			};
			_platformBridge.onInterstitialShowFailed += (string obj) =>
			{
				onInterstitialShowFailed.SafeInvoke(obj);
			};
			_platformBridge.onInterstitialShowSuccess += () =>
			{
				onInterstitialShowSuccess.SafeInvoke();
			};
			_platformBridge.onRewardedVideoAdClosed += () =>
			{
				onRewardedVideoAdClosed.SafeInvoke();
			};
			_platformBridge.onRewardedVideoAdOpened += () =>
			{
				onRewardedVideoAdOpened.SafeInvoke();
			};
			_platformBridge.onRewardedVideoAdRewarded += (string obj) =>
			{
				onRewardedVideoAdRewarded.SafeInvoke(obj);
			};
			_platformBridge.onRewardedVideoInitFail += (string obj) =>
			{
				onRewardedVideoInitFail.SafeInvoke(obj);
			};
			_platformBridge.onRewardedVideoInitSuccess += () =>
			{
				onRewardedVideoInitSuccess.SafeInvoke();
			};
			_platformBridge.onRewardedVideoShowFail += (string obj) =>
			{
				onRewardedVideoShowFail.SafeInvoke(obj);
			};
			_platformBridge.onVideoAvailabilityChanged += (bool obj) =>
			{
				_rewardedVideoIsAvailable = obj;
				onVideoAvailabilityChanged.SafeInvoke(obj);
			};
			_platformBridge.onVideoStart += () =>
			{
				onVideoStart.SafeInvoke();
			};
			_platformBridge.onVideoEnd += () =>
			{
				onVideoEnd.SafeInvoke();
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
