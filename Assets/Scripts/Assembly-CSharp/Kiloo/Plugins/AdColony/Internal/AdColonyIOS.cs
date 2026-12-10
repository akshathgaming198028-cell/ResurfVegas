using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Plugins.AdColony.Internal
{
	public class AdColonyIOS : MonoBehaviour, IAdColonyPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "AdColonyBridgeReceiver";

		[method: MethodImpl(32)]
		public event AdColonyV4VCRewardEvent onV4VCReward;

		[method: MethodImpl(32)]
		public event AdColonyAdAttemptFinishEvent onAdAttemptFinished;

		[method: MethodImpl(32)]
		public event AdColonyAdStartEvent onAdStarted;

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogError(string msg, Object context = null)
		{
			SDebug.LogError("AdColonyIOS: " + msg, context);
		}

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogWarning(string msg, Object context = null)
		{
		}

		[Conditional("ENABLE_ADCOLONY_LOGS")]
		private static void Log(string msg, Object context = null)
		{
		}

		private static void _adcolonyplugin_configure(string appID, int zoneIDcount, string[] zoneIDs, bool debug)
		{
		}

		private static void _adcolonyplugin_playVideoAdForZoneWithPopups(string zoneID, bool prePopupV4VC, bool postPopupV4VC)
		{
		}

		private static bool _adcolonyplugin_isVirtualCurrencyRewardAvailableForZone(string zoneID)
		{
			return false;
		}

		public void Configure(string appID, string[] zoneIDs)
		{
			bool debug = false;
			_adcolonyplugin_configure(appID, zoneIDs.Length, zoneIDs, debug);
		}

		public void PlayVideoAdForZoneWithPopups(string zoneID, bool prePopupV4VC, bool postPopupV4VC)
		{
			_adcolonyplugin_playVideoAdForZoneWithPopups(zoneID, prePopupV4VC, postPopupV4VC);
		}

		public bool IsVirtualCurrencyRewardAvailable(string zoneID)
		{
			return _adcolonyplugin_isVirtualCurrencyRewardAvailableForZone(zoneID);
		}

		private void _callback_onAdAttemptFinished(string empty)
		{
			if (this.onAdAttemptFinished != null)
			{
				this.onAdAttemptFinished();
			}
		}

		private void _callback_onAdStartedInZone(string empty)
		{
			if (this.onAdStarted != null)
			{
				this.onAdStarted();
			}
		}

		private void _callback_onV4VCReward(string msg)
		{
			if (this.onV4VCReward != null)
			{
				this.onV4VCReward(msg == "1");
			}
		}

		public static AdColonyIOS CreatePlugin()
		{
			GameObject gameObject = new GameObject("AdColonyBridgeReceiver");
			Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<AdColonyIOS>();
		}
	}
}
