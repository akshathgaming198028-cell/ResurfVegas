using System;

namespace Kiloo.Plugins.Supersonic.Internal
{
	public interface ISupersonicPlatformBridge
	{
		event Action onRewardedVideoInitSuccess;

		event Action<string> onRewardedVideoInitFail;

		event Action<string> onRewardedVideoShowFail;

		event Action onRewardedVideoAdOpened;

		event Action onRewardedVideoAdClosed;

		event Action<bool> onVideoAvailabilityChanged;

		event Action onVideoStart;

		event Action onVideoEnd;

		event Action<string> onRewardedVideoAdRewarded;

		event Action onInterstitialInitSuccess;

		event Action<string> onInterstitialInitFailed;

		event Action onInterstitialReady;

		event Action<string> onInterstitialLoadFailed;

		event Action onInterstitialOpen;

		event Action onInterstitialClose;

		event Action onInterstitialShowSuccess;

		event Action<string> onInterstitialShowFailed;

		event Action onInterstitialClick;

		void Init();

		void ValidateIntegration();

		void ShouldTrackNetworkState(bool shouldTrack);

		void SetDebugLogsEnabled(bool enabled);

		void InitRewardedVideo(string appKey, string userId);

		bool IsRewardedVideoAvailable();

		void ShowRewardedVideo();

		void ShowRewardedVideo(string location);

		void InitInterstitial(string appKey, string userId);

		void LoadInterstitial();

		bool IsInterstitialReady();

		bool IsInterstitialPlacementCapped(string placementName);

		void ShowInterstitial();

		void ShowInterstitial(string placementName);
	}
}
