using System;

public abstract class ScreenAdProvider
{
	public abstract bool isInitialized { get; }

	public abstract bool HasCachedInterstials { get; }

	public abstract bool isScreenAdProviderSupported { get; }

	public abstract string id { get; }

	public event Action<ScreenAdProvider> onDidCacheInterstitial;

	public event Action<ScreenAdProvider> onDidFailToLoadInterstitial;

	public event Action<ScreenAdProvider> onDidDismissInterstitial;

	public event Action<ScreenAdProvider> onDidShowInterstitial;

	public event Action<ScreenAdProvider> onDidFailToShowInterstitial;

	public event Action<ScreenAdProvider> onDidClickInterstitial;

	public abstract void CacheNowInterstitials();

	public abstract void Init();

	public abstract void ShowInterstitial();

	public void OnDidCacheInterstitial(ScreenAdProvider provider)
	{
		Action<ScreenAdProvider> action = onDidCacheInterstitial;
		if (action != null)
		{
			action(provider);
		}
	}

	public void OnDidFailToLoadInterstitial(ScreenAdProvider provider)
	{
		Action<ScreenAdProvider> action = onDidFailToLoadInterstitial;
		if (action != null)
		{
			action(provider);
		}
	}

	public void OnDidDismissInterstitial(ScreenAdProvider provider)
	{
		Action<ScreenAdProvider> action = onDidDismissInterstitial;
		if (action != null)
		{
			action(provider);
		}
	}

	public void OnDidShowInterstitial(ScreenAdProvider provider)
	{
		Action<ScreenAdProvider> action = onDidShowInterstitial;
		if (action != null)
		{
			action(provider);
		}
	}

	public void OnDidClickInterstitial(ScreenAdProvider provider)
	{
		Action<ScreenAdProvider> action = onDidClickInterstitial;
		if (action != null)
		{
			action(provider);
		}
	}

	public void OnDidFailToShowInterstitial(ScreenAdProvider provider)
	{
		Action<ScreenAdProvider> action = onDidFailToShowInterstitial;
		if (action != null)
		{
			action(provider);
		}
	}
}
