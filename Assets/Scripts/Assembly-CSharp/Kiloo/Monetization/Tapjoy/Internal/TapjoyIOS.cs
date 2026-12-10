using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.Tapjoy.Internal
{
	public class TapjoyIOS : MonoBehaviour, ITapjoyBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "TapJoyIOSReceiver";

		[method: MethodImpl(32)]
		public event TapjoyConnectEvent onConnect;

		[method: MethodImpl(32)]
		public event TapjoyGetFullScreenAdResponseEvent onGetFullScreenAdResponse;

		[method: MethodImpl(32)]
		public event TapjoySpendPointsEvent onSpendPoints;

		[method: MethodImpl(32)]
		public event TapjoySpendPointsErrorEvent onSpendPointsError;

		[method: MethodImpl(32)]
		public event TapjoyViewWillAppearEvent onViewWillAppear;

		[method: MethodImpl(32)]
		public event TapjoyViewDidAppearEvent onViewDidAppear;

		[method: MethodImpl(32)]
		public event TapjoyViewWillDisappearEvent onViewWillDisappear;

		[method: MethodImpl(32)]
		public event TapjoyViewDidDisappearEvent onViewDidDisappear;

		[method: MethodImpl(32)]
		public event TapjoyVideoCompleteEvent onVideoComplete;

		[method: MethodImpl(32)]
		public event TapjoyVideoStartEvent onVideoStart;

		[method: MethodImpl(32)]
		public event TapjoyVideoErrorEvent onVideoError;

		[method: MethodImpl(32)]
		public event TapjoyEarnedPointsEvent onEarnedPoints;

		[method: MethodImpl(32)]
		public event TapjoyGetPointsEvent onGetPoints;

		[method: MethodImpl(32)]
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
			if (this.onConnect != null)
			{
				this.onConnect(result);
			}
		}

		private void _callback_onGetFullScreenAdResponse(string result)
		{
			if (this.onGetFullScreenAdResponse != null)
			{
				this.onGetFullScreenAdResponse(result);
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

		private void _callback_onVideoAdCompleted()
		{
			if (this.onVideoComplete != null)
			{
				this.onVideoComplete();
			}
		}

		private void _callback_onVideoAdError(string error)
		{
			if (this.onVideoError != null)
			{
				this.onVideoError(error);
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
