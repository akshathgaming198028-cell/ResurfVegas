using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.Inmobi.Internal
{
	public class InmobiAndroid : MonoBehaviour, IInmobiPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "InmobiBridgeReceiver";

		private AndroidJavaObject _androidBridge;

		[method: MethodImpl(32)]
		public event InmobiCallback didCacheAd;

		[method: MethodImpl(32)]
		public event InmobiCallback didFailToLoadAd;

		[method: MethodImpl(32)]
		public event InmobiCallback didDismissAd;

		[method: MethodImpl(32)]
		public event InmobiCallback willShowAd;

		[method: MethodImpl(32)]
		public event InmobiCallback didCompleteIncentive;

		private static void LogError(string msg, Object context = null)
		{
			SDebug.LogError("[InmobiAndroid] " + msg, context);
		}

		private static void LogWarning(string msg, Object context = null)
		{
		}

		[Conditional("INMOBI_LOGS")]
		private static void Log(string msg, Object context = null)
		{
		}

		private void callback_didCacheAd(string msg)
		{
			TriggerEvent(this.didCacheAd, msg);
		}

		private void callback_didFailToLoadAd(string msg)
		{
			TriggerEvent(this.didFailToLoadAd, msg);
		}

		private void callback_didDismissAd(string msg)
		{
			TriggerEvent(this.didDismissAd, msg);
		}

		private void callback_willShowAd(string msg)
		{
			TriggerEvent(this.willShowAd, msg);
		}

		private void callback_didCompleteIncentive(string msg)
		{
			TriggerEvent(this.didCompleteIncentive, msg);
		}

		public void Init(string appId)
		{
			if (_androidBridge == null)
			{
				_androidBridge = new AndroidJavaObject("com.kiloo.inmobi.InmobiBridgeAndroid");
			}
			_androidBridge.Call("setDebugLogsEnabled", false);
			_androidBridge.Call("init", appId);
		}

		public void CacheAd(string key, string appId)
		{
			_androidBridge.Call("cacheAd", key, appId);
		}

		public void ShowAd(string key, string appId)
		{
			_androidBridge.Call("showAd", key, appId);
		}

		public bool HasCachedAd(string key, string appId)
		{
			return _androidBridge.Call<bool>("hasCachedAd", new object[2] { key, appId });
		}

		public static InmobiAndroid CreatePlugin()
		{
			GameObject gameObject = new GameObject("InmobiBridgeReceiver");
			Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<InmobiAndroid>();
		}

		private void TriggerEvent(InmobiCallback evt, string location)
		{
			if (evt != null)
			{
				evt(location);
			}
		}
	}
}
