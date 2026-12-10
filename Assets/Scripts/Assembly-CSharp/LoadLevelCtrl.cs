using System.Collections;
using System.Diagnostics;
using Kiloo.Common.Extensions;
using SYBO.Components.Utilities;
using SYBO.Subway.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLevelCtrl : MonoBehaviour
{
	private const string ONLINESETTINGS_ALLOW_LOADSCREEN_USERTIPS_KEY = "loadscreen_allow_usertips";

	private const bool DEFAULT_ALLOW_LOADSCREEN_USERTIP = false;

	private const string ONLINESETTINGS_USERTIP_LIST = "loadscreen_usertip_list";

	private const int DEFAULT_TITLE_POSTION_Y = 133;

	private const int PLAYERTIP_TITLE_POSTION_Y = 141;

	[SerializeField]
	private GameObject backrender;

	private AsyncOperation asyncMerge;

	private GameObject notebook;

	[SerializeField]
	private UILabel titleTipLabel;

	[SerializeField]
	private UILabel tipLabel;

	[SerializeField]
	private UILabel userNameLabel;

	[SerializeField]
	private UISlider slider;

	[SerializeField]
	private UISprite foreground;

	[SerializeField]
	private UITexture splash;

	[SerializeField]
	private Transform backgroundAnchor;

	private float sliderSteps;

	private bool sliderStepsIsSet;

	private string[] standardTipArray = new string[37]
	{
		"Stay on top of trains\nto get a better view\nof what's coming!", "Pick up the 2X Multiplier\nto double the score you earn!", "Jump barriers, dodge trains\n- and don't let\nthe Inspector catch you!", "Surf the trains\nas far as possible\nto set a new highscore!", "Get the Double Coins Booster\nto increase every coin pickup!", "Find your favorite\ncharacters in the Me menu!", "Complete Daily Challenges\neach day and\nincrease your reward!", "Upgrade your preferred\npowerups in the Shop\nto make them last longer!", "Join your friends on Facebook\nand show off your skills!", "Complete missions\nto increase your Multiplier\nup to x30!",
		"Reached Multiplier 30?\nComplete extra missions\nfor Super Mystery Boxes!", "Earn coins for your friends\nby making multiple runs!", "Go to the Friends screen\nto get coin bonuses\nfrom your friends!", "Switch lanes in mid-air\nto dodge trains\nat the last minute!", "Double tap the screen\nto grab a Hoverboard!", "Use Hoverboards\nto avoid crashing!", "Discover secret Trophies\nin Mystery Boxes!", "Reach the top of\nthe leaderboard by\nincreasing your Multiplier!", "Open Mystery Boxes\n- go for the Jackpot!", "Catch those letters\nto complete the Daily Challenge!",
		"Surf the trains\nfor a better view!", "Put on your\npaint powered Jetpack\nto glide with style!", "The 2X Multiplier\ndoubles your Multiplier\ntemporarily!", "Skip Missions in the Shop!", "Use the bouncy\nSuper Sneakers\nto jump over trains!", "Swipe down in mid-air\nto master the Super Sneakers!", "Use Headstarts\nfor a helping hand!", "Unlock Tricky\nby collecting specific\nCharacter Tokens!", "Unlock Fresh\nby collecting specific\nCharacter Tokens!", "Unlock Spike\nby collecting specific\nCharacter Tokens!",
		"Unlock Yutani\nby collecting specific\nCharacter Tokens!", "Reach goals to win\nBronze, Silver and\nGold Awards", "Collect rare Trophies\nfrom Mystery Boxes\nand Super Mystery Boxes", "Swipe down at any time\nduring a Power Jump\nto land immediately", "Join the Wild Wednesday fun\nevery week", "Collect surprising\nSuper Mysterizers\non Mystery Mondays", "Find Awards\nin the Me menu"
	};

	private float loadingBarBundlesPercentage = 0.2f;

	private float sceneLoadPercentage = 0.4f;

	private float prepoolingPercentage = 0.4f;

	private float progress;

	private bool sendDebug;

	public static float continueTime = 99999f;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.transform.gameObject);
	}

	private void Update()
	{
		LoadBar();
	}

	private void SetLabels()
	{
		if (OnlineSettings.instance.GetValue("loadscreen_allow_usertips", false) && OnlineSettings.instance.HasValue("loadscreen_usertip_list"))
		{
			SetUserTip();
		}
		else
		{
			SetDefaultTip();
		}
	}

	private void SetUserTip()
	{
		userNameLabel.enabled = true;
		titleTipLabel.text = Strings.Get(StringID.LOAD_LEVEL_CTRL_USERTIP_MESSAGE);
		titleTipLabel.transform.localPosition = new Vector3(titleTipLabel.transform.localPosition.x, 141f, titleTipLabel.transform.localPosition.z);
		string value = OnlineSettings.instance.GetValue("loadscreen_usertip_list", null);
		if (value.IsNullOrEmpty())
		{
			SetDefaultTip();
			return;
		}
		string[] array = value.Split('/');
		string text = array[Random.Range(0, array.Length)];
		if (text.IsNullOrEmpty())
		{
			SetDefaultTip();
			return;
		}
		string[] array2 = text.Split(';');
		string text2 = array2[0];
		string text3 = string.Empty;
		if (array2.Length > 1)
		{
			text3 = array2[1];
		}
		if (text2.IsNullOrEmpty() || text3.IsNullOrEmpty())
		{
			SetDefaultTip();
			return;
		}
		userNameLabel.text = "- " + text2 + " -";
		tipLabel.text = "\"" + text3 + "\"";
	}

	private void SetDefaultTip()
	{
		userNameLabel.enabled = false;
		titleTipLabel.text = Strings.Get(StringID.LOAD_LEVEL_CTRL_TIP_MESSAGE);
		titleTipLabel.transform.localPosition = new Vector3(titleTipLabel.transform.localPosition.x, 133f, titleTipLabel.transform.localPosition.z);
		tipLabel.text = standardTipArray[Random.Range(0, standardTipArray.Length)];
	}

	private IEnumerator Start()
	{
		SetLabels();
		if (tipLabel.panel != null)
		{
			tipLabel.panel.Refresh();
		}
		AssetBundleManager assetBundleManager = AssetBundleManager.Instance;
		IEnumerator cacheCoroutine = assetBundleManager.CacheNeededAssetBundles();
		progress = 0f;
		while (cacheCoroutine.MoveNext())
		{
			progress = (float)cacheCoroutine.Current * loadingBarBundlesPercentage;
			yield return null;
		}
		progress = loadingBarBundlesPercentage;
		asyncMerge = SceneManager.LoadSceneAsync(MergeLevelStartHelp.MERGE_SCENE_NAME_FOR_BUILDS, LoadSceneMode.Additive);
		StartCoroutine(Progress());
		yield return asyncMerge;
	}

	private IEnumerator Progress()
	{
		while (!asyncMerge.isDone)
		{
			if (asyncMerge != null)
			{
				progress = loadingBarBundlesPercentage + asyncMerge.progress * 1.11f * sceneLoadPercentage;
			}
			if (progress > 0.89f && !sendDebug)
			{
				sendDebug = true;
			}
			yield return null;
		}
		yield return null;
		PoolManager.BalancingBudgetMS = 50;
		PoolManager.BeginBalancing(PoolManager_onProgress);
		while (PoolManager.Working)
		{
			yield return null;
		}
		PoolManager.BalancingBudgetMS = 5;
		continueTime = 0f;
		yield return null;
		Object.Destroy(base.gameObject);
		UnloadAssets();
	}

	private void PoolManager_onProgress(float balancingProgress)
	{
		progress = loadingBarBundlesPercentage + sceneLoadPercentage + balancingProgress * prepoolingPercentage;
	}

	public float LoadBar()
	{
		if (!sliderStepsIsSet)
		{
			sliderSteps = slider.backgroundWidget.width;
			sliderStepsIsSet = true;
		}
		slider.value = progress * sliderSteps / sliderSteps;
		return slider.value;
	}

	private void UnloadAssets()
	{
		Resources.UnloadAsset(splash.mainTexture);
		Object.Destroy(splash);
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	public static void LogError(string msg, Object context = null)
	{
		SDebug.LogError(msg, context);
	}

	[Conditional("ENABLE_ERROR_LOGS")]
	public static void LogWarning(string msg, Object context = null)
	{
	}

	[Conditional("ENABLE_LOADLEVEL_LOGS")]
	public static void Log(string msg, Object context = null)
	{
	}
}
