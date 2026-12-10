using System.Diagnostics;
using UnityEngine;

namespace Kiloo.Monetization.Tapjoy.Internal
{
	public class TapjoyIOS : MonoBehaviour, ITapjoyBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "TapJoyIOSReceiver";

		public event TapjoyConnectEvent onConnect;

		public event TapjoyGetFullScreenAdResponseEvent onGetFullScreenAdResponse;

		public event TapjoySpendPointsEvent onSpendPoints;

		public event TapjoySpendPointsErrorEvent onSpendPointsError;

		public event TapjoyViewWillAppearEvent onViewWillAppear;

		public event TapjoyViewDidAppearEvent onViewDidAppear;

		public event TapjoyViewWillDisappearEvent onViewWillDisappear;

		public event TapjoyViewDidDisappearEvent onViewDidDisappear;

		public event TapjoyVideoCompleteEvent onVideoComplete;

		public event TapjoyVideoStartEvent onVideoStart;

		public event TapjoyVideoErrorEvent onVideoError;

		public event TapjoyEarnedPointsEvent onEarnedPoints;

		public event TapjoyGetPointsEvent onGetPoints;

		public event TapjoyGetPointsErrorEvent onGetPointsError;

		private static void _tapjoyplugin_Initialize(string appID, string key, string eventName)
		{
		}

		private static void _tapjoyplugin_GetFullScreenAd()
		{
		}

		private static void _tapjoyplugin_ShowFullScreenAd()
		{
		}

		private static void _tapjoyplugin_EnableDebugLogs(bool enabled)
		{
		}

		public void Initialize(string appID, string appKey, string eventName)
		{
			_tapjoyplugin_Initialize(appID, appKey, eventName);
		}

		public void GetFullScreenAd()
		{
			_tapjoyplugin_GetFullScreenAd();
		}

		public void ShowFullScreenAd()
		{
			_tapjoyplugin_ShowFullScreenAd();
		}

		public void GetPoints()
		{
		}

		public void SpendPoints(int amount)
		{
		}

		private void _callback_onConnect(string result)
		{
			if (onConnect != null)
			{
				onConnect(result);
			}
		}

		private void _callback_onGetFullScreenAdResponse(string result)
		{
			if (onGetFullScreenAdResponse != null)
			{
				onGetFullScreenAdResponse(result);
			}
		}

		private void _callback_onSpendPoints(string amount)
		{
			if (onSpendPoints != null)
			{
				onSpendPoints(amount);
			}
		}

		private void _callback_onSpendPointsError()
		{
			if (onSpendPointsError != null)
			{
				onSpendPointsError();
			}
		}

		private void _callback_onViewWillAppear(string viewType)
		{
			if (onViewWillAppear != null)
			{
				onViewWillAppear(viewType);
			}
		}

		private void _callback_onViewDidAppear(string viewType)
		{
			if (onViewDidAppear != null)
			{
				onViewDidAppear(viewType);
			}
		}

		private void _callback_onViewWillDisappear(string viewType)
		{
			if (onViewWillDisappear != null)
			{
				onViewWillDisappear(viewType);
			}
		}

		private void _callback_onViewDidDisappear(string viewType)
		{
			if (onViewDidDisappear != null)
			{
				onViewDidDisappear(viewType);
			}
		}

		private void _callback_onVideoAdCompleted()
		{
			if (onVideoComplete != null)
			{
				onVideoComplete();
			}
		}

		private void _callback_onVideoAdError(string error)
		{
			if (onVideoError != null)
			{
				onVideoError(error);
			}
		}

		public static TapjoyIOS CreatePlugin()
		{
			_tapjoyplugin_EnableDebugLogs(false);
			GameObject gameObject = new GameObject("TapJoyIOSReceiver");
			Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<TapjoyIOS>();
		}

		private static void LogError(string msg, Object context = null)
		{
			SDebug.LogError("TapJoyIOS: " + msg, context);
		}

		private static void LogWarning(string msg, Object context = null)
		{
		}

		[Conditional("ENABLE_TAPJOY_LOGS")]
		private static void Log(string msg, Object context = null)
		{
		}
	}
}
