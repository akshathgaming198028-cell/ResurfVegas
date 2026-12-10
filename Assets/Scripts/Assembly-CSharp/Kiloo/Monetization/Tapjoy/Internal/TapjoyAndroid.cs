using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.Tapjoy.Internal
{
	public class TapjoyAndroid : MonoBehaviour, ITapjoyBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "TapjoyAndroidReceiver";

		private AndroidJavaObject _androidBridge;

		[method: MethodImpl(32)]
		public event TapjoyConnectEvent onConnect;

		[method: MethodImpl(32)]
		public event TapjoyGetFullScreenAdResponseEvent onGetFullScreenAdResponse;

		[method: MethodImpl(32)]
		public event TapjoyViewDidAppearEvent onViewDidAppear;

		[method: MethodImpl(32)]
		public event TapjoyViewDidDisappearEvent onViewDidDisappear;

		[method: MethodImpl(32)]
		public event TapjoyVideoStartEvent onVideoStart;

		[method: MethodImpl(32)]
		public event TapjoyVideoErrorEvent onVideoError;

		[method: MethodImpl(32)]
		public event TapjoyVideoCompleteEvent onVideoComplete;

		[method: MethodImpl(32)]
		public event TapjoyEarnedPointsEvent onEarnedPoints;

		[method: MethodImpl(32)]
		public event TapjoyGetPointsEvent onGetPoints;

		[method: MethodImpl(32)]
		public event TapjoyGetPointsErrorEvent onGetPointsError;

		[method: MethodImpl(32)]
		public event TapjoySpendPointsEvent onSpendPoints;

		[method: MethodImpl(32)]
		public event TapjoySpendPointsErrorEvent onSpendPointsError;

		[method: MethodImpl(32)]
		public event TapjoyViewWillAppearEvent onViewWillAppear;

		[method: MethodImpl(32)]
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
			if (this.onConnect != null)
			{
				this.onConnect(result);
			}
		}

		private void _callback_onGetPoints(string amount)
		{
			if (this.onGetPoints != null)
			{
				this.onGetPoints(amount);
			}
		}

		private void _callback_onGetPointsError()
		{
			if (this.onGetPointsError != null)
			{
				this.onGetPointsError();
			}
		}

		private void _callback_onSpendPoints(string amount)
		{
			if (this.onSpendPoints != null)
			{
				this.onSpendPoints(amount);
			}
		}

		private void _callback_onSpendPointsError()
		{
			if (this.onSpendPointsError != null)
			{
				this.onSpendPointsError();
			}
		}

		private void _callback_onEarnedPoints(string amount)
		{
			if (this.onEarnedPoints != null)
			{
				this.onEarnedPoints(amount);
			}
		}

		private void _callback_onViewWillAppear(string viewType)
		{
			if (this.onViewWillAppear != null)
			{
				this.onViewWillAppear(viewType);
			}
		}

		private void _callback_onViewDidAppear(string viewType)
		{
			if (this.onViewDidAppear != null)
			{
				this.onViewDidAppear(viewType);
			}
		}

		private void _callback_onViewWillDisappear(string viewType)
		{
			if (this.onViewWillDisappear != null)
			{
				this.onViewWillDisappear(viewType);
			}
		}

		private void _callback_onViewDidDisappear(string viewType)
		{
			if (this.onViewDidDisappear != null)
			{
				this.onViewDidDisappear(viewType);
			}
		}

		private void _callback_onGetFullScreenAdResponse(string result)
		{
			if (this.onGetFullScreenAdResponse != null)
			{
				this.onGetFullScreenAdResponse(result);
			}
		}

		private void _callback_onVideoStart()
		{
			if (this.onVideoStart != null)
			{
				this.onVideoStart();
			}
		}

		private void _callback_onVideoError(string error)
		{
			if (this.onVideoError != null)
			{
				this.onVideoError(error);
			}
		}

		private void _callback_onVideoComplete()
		{
			if (this.onVideoComplete != null)
			{
				this.onVideoComplete();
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
