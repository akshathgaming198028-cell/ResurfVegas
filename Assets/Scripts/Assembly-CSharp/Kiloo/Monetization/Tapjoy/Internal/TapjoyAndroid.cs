using System.Diagnostics;
using UnityEngine;

namespace Kiloo.Monetization.Tapjoy.Internal
{
	public class TapjoyAndroid : MonoBehaviour, ITapjoyBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "TapjoyAndroidReceiver";

		private AndroidJavaObject _androidBridge;

		public event TapjoyConnectEvent onConnect;

		public event TapjoyGetFullScreenAdResponseEvent onGetFullScreenAdResponse;

		public event TapjoyViewDidAppearEvent onViewDidAppear;

		public event TapjoyViewDidDisappearEvent onViewDidDisappear;

		public event TapjoyVideoStartEvent onVideoStart;

		public event TapjoyVideoErrorEvent onVideoError;

		public event TapjoyVideoCompleteEvent onVideoComplete;

		public event TapjoyEarnedPointsEvent onEarnedPoints;

		public event TapjoyGetPointsEvent onGetPoints;

		public event TapjoyGetPointsErrorEvent onGetPointsError;

		public event TapjoySpendPointsEvent onSpendPoints;

		public event TapjoySpendPointsErrorEvent onSpendPointsError;

		public event TapjoyViewWillAppearEvent onViewWillAppear;

		public event TapjoyViewWillDisappearEvent onViewWillDisappear;

		public void Initialize(string appID, string appKey, string eventName)
		{
			_androidBridge = new AndroidJavaObject("com.tapjoy.TapjoyBridge.TapjoyBridge");
			_androidBridge.Set("enableDebugLogs", false);
			_androidBridge.Call("Initialize", appID, appKey, eventName);
		}

		public void GetFullScreenAd()
		{
			_androidBridge.Call("GetFullScreenAd");
		}

		public void ShowFullScreenAd()
		{
			_androidBridge.Call("ShowFullScreenAd");
		}

		public void GetPoints()
		{
			_androidBridge.Call("GetPoints");
		}

		public void SpendPoints(int amount)
		{
			_androidBridge.Call("SpendPoints", amount);
		}

		private void _callback_onConnect(string result)
		{
			if (onConnect != null)
			{
				onConnect(result);
			}
		}

		private void _callback_onGetPoints(string amount)
		{
			if (onGetPoints != null)
			{
				onGetPoints(amount);
			}
		}

		private void _callback_onGetPointsError()
		{
			if (onGetPointsError != null)
			{
				onGetPointsError();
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

		private void _callback_onEarnedPoints(string amount)
		{
			if (onEarnedPoints != null)
			{
				onEarnedPoints(amount);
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

		private void _callback_onGetFullScreenAdResponse(string result)
		{
			if (onGetFullScreenAdResponse != null)
			{
				onGetFullScreenAdResponse(result);
			}
		}

		private void _callback_onVideoStart()
		{
			if (onVideoStart != null)
			{
				onVideoStart();
			}
		}

		private void _callback_onVideoError(string error)
		{
			if (onVideoError != null)
			{
				onVideoError(error);
			}
		}

		private void _callback_onVideoComplete()
		{
			if (onVideoComplete != null)
			{
				onVideoComplete();
			}
		}

		public static TapjoyAndroid CreatePlugin()
		{
			GameObject gameObject = new GameObject("TapjoyAndroidReceiver");
			Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<TapjoyAndroid>();
		}

		private static void LogError(string msg, Object context = null)
		{
			SDebug.LogError("TapjoyAndroid: " + msg, context);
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
