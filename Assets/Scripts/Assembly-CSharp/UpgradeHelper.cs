using System;
using UnityEngine;

public class UpgradeHelper : MonoBehaviour
{
	private enum AnimState
	{
		Closed = 0,
		Opening = 1,
		Open = 2,
		Closing = 3
	}

	[SerializeField]
	private UISprite iconBG;

	public UISprite powerupIcon;

	public UILabel titleLabel;

	public UILabel descLabel;

	public UILabel priceLabel;

	[OptionalField]
	public UILabel amountLabel;

	public BuyButtonIngame buyButton;

	[OptionalField]
	public BoxCollider descriptionButtonCollider;

	public UILabel buyButtonTitle;

	public UISprite buyButtonBackground;

	public UITierHelper tierHelper;

	public UISprite coin;

	private PowerupType _type;

	private UpgradeScreen _upgradeScreen;

	private UISprite _fullBG;

	private bool _hasInited;

	private bool _fixCollider;

	private UIPanel _parentPanel;

	public ContentChange contentChanger;

	private AnimState _animState;

	private AnimState animState
	{
		get
		{
			return _animState;
		}
		set
		{
			_animState = value;
		}
	}

	private void OnEnable()
	{
		PlayerInfo instance = PlayerInfo.Instance;
		instance.onPowerupAmountChanged = (Action<PowerupType, int>)Delegate.Combine(instance.onPowerupAmountChanged, new Action<PowerupType, int>(RefreshUpgrade));
		PurchaseHandler.Instance.onUpgradePurchase += RefreshUpgrade;
		if (PlayerInfo.Instance.IsUpgradeStackable(_type))
		{
			RefreshUpgrade(_type, PlayerInfo.Instance.GetUpgradeAmount(_type));
		}
		else if (PlayerInfo.Instance.IsUpgradeTiered(_type))
		{
			RefreshUpgrade(_type, 0);
		}
	}

	private void OnDisable()
	{
		PlayerInfo instance = PlayerInfo.Instance;
		instance.onPowerupAmountChanged = (Action<PowerupType, int>)Delegate.Remove(instance.onPowerupAmountChanged, new Action<PowerupType, int>(RefreshUpgrade));
		PurchaseHandler.Instance.onUpgradePurchase -= RefreshUpgrade;
	}

	public void InitSingle(PowerupType type, UIPanel panel)
	{
		_type = type;
		_parentPanel = panel;
		powerupIcon.spriteName = Upgrades.upgrades[type].iconName;
		powerupIcon.MakePixelPerfect();
		Vector2 vector = new Vector2(iconBG.cachedTransform.localPosition.x, iconBG.cachedTransform.localPosition.y);
		Vector2 vector2 = new Vector2(iconBG.width, iconBG.height);
		Vector3 localPosition = new Vector3(vector.x + vector2.x / 2f, vector.y - vector2.y / 2f, powerupIcon.cachedTransform.localPosition.z);
		powerupIcon.cachedTransform.localPosition = localPosition;
		titleLabel.text = Strings.Get(Upgrades.upgrades[type].name);
		StringID description = Upgrades.upgrades[type].description;
		descLabel.text = ((description != StringID.NULL) ? Strings.Get(description) : string.Empty);
		priceLabel.text = string.Empty + Upgrades.upgrades[type].getPrice(0);
		animState = AnimState.Closed;
		switch (type)
		{
		case PowerupType.skipmission1:
		{
			MissionInfo missionInfo = MissionsManager.Instance.GetMissionInfo(0);
			string format = ((missionInfo.mission.goal != 1) ? Strings.Get(missionInfo.template.ultraShortDescription) : Strings.Get(missionInfo.template.ultraShortDescriptionSingle));
			amountLabel.text = string.Format(format, missionInfo.mission.goal);
			break;
		}
		case PowerupType.skipmission2:
		{
			MissionInfo missionInfo = MissionsManager.Instance.GetMissionInfo(1);
			string format = ((missionInfo.mission.goal != 1) ? Strings.Get(missionInfo.template.ultraShortDescription) : Strings.Get(missionInfo.template.ultraShortDescriptionSingle));
			amountLabel.text = string.Format(format, missionInfo.mission.goal);
			break;
		}
		case PowerupType.skipmission3:
		{
			MissionInfo missionInfo = MissionsManager.Instance.GetMissionInfo(2);
			string format = ((missionInfo.mission.goal != 1) ? Strings.Get(missionInfo.template.ultraShortDescription) : Strings.Get(missionInfo.template.ultraShortDescriptionSingle));
			amountLabel.text = string.Format(format, missionInfo.mission.goal);
			break;
		}
		case PowerupType.mysterybox:
			amountLabel.text = Strings.Get(StringID.UPGRADES_HELPER_MYSTERY_BOX);
			contentChanger.powerupType = PowerupType.mysterybox;
			break;
		default:
			amountLabel.text = Strings.Get(StringID.UPGRADES_HELPER_YOU_HAVE) + " " + PlayerInfo.Instance.GetUpgradeAmount(type);
			break;
		}
		buyButton.initBuyButton(type);
		if (type != PowerupType.mysterybox && contentChanger.descriptionButton != null)
		{
			UnityEngine.Object.Destroy(contentChanger.descriptionButton);
		}
		_hasInited = true;
		if (PlayerInfo.Instance.IsUpgradeStackable(_type))
		{
			RefreshUpgrade(_type, PlayerInfo.Instance.GetUpgradeAmount(_type));
		}
		else if (PlayerInfo.Instance.IsUpgradeTiered(_type))
		{
			RefreshUpgrade(_type, 0);
		}
		_fixCollider = true;
	}

	public void InitPermanent(PowerupType type, UIPanel panel)
	{
		_type = type;
		_parentPanel = panel;
		powerupIcon.spriteName = Upgrades.upgrades[type].iconName;
		powerupIcon.MakePixelPerfect();
		Vector2 vector = new Vector2(iconBG.cachedTransform.localPosition.x, iconBG.cachedTransform.localPosition.y);
		Vector2 vector2 = new Vector2(iconBG.width, iconBG.height);
		Vector3 localPosition = new Vector3(vector.x + vector2.x / 2f, vector.y - vector2.y / 2f, powerupIcon.cachedTransform.localPosition.z);
		powerupIcon.cachedTransform.localPosition = localPosition;
		titleLabel.text = Strings.Get(Upgrades.upgrades[type].name);
		StringID description = Upgrades.upgrades[type].description;
		descLabel.text = ((description != StringID.NULL) ? Strings.Get(description) : string.Empty);
		if (tierHelper != null)
		{
			tierHelper.SetupTiers(type);
		}
		animState = AnimState.Closed;
		if (PlayerInfo.Instance.GetCurrentTier(type) >= Upgrades.upgrades[type].numberOfTiers - 1)
		{
			if (_fullBG == null)
			{
				priceLabel.text = Strings.Get(StringID.UPGRADES_HELPER_FULL);
				priceLabel.color = new Color(69f / 255f, 67f / 255f, 67f / 255f, 1f);
				priceLabel.effectColor = new Color(218f / 255f, 218f / 255f, 218f / 255f, 1f);
				priceLabel.effectStyle = UILabel.Effect.Shadow;
				priceLabel.pivot = UIWidget.Pivot.Top;
				priceLabel.transform.localPosition = new Vector3(101f, priceLabel.transform.localPosition.y, priceLabel.transform.localPosition.z);
				UISprite uISprite = NGUITools.AddSprite(priceLabel.transform.parent.gameObject, coin.atlas, "background_buy_full");
				uISprite.depth = 5;
				uISprite.pivot = UIWidget.Pivot.Center;
				uISprite.transform.localPosition = new Vector3(101f, 28f, 0f);
				uISprite.width = 52;
				uISprite.height = 20;
				uISprite.color = new Color(156f / 255f, 156f / 255f, 156f / 255f, 1f);
				uISprite.name = "4FullBG";
				uISprite.centerType = UIBasicSprite.AdvancedType.Sliced;
				uISprite.MakePixelPerfect();
				_fullBG = uISprite;
				NGUITools.Destroy(coin);
				if (buyButton != null)
				{
					NGUITools.Destroy(buyButton.gameObject);
				}
			}
		}
		else
		{
			priceLabel.text = string.Empty + Upgrades.upgrades[type].getPrice(PlayerInfo.Instance.GetCurrentTier(type) + 1);
		}
		if (buyButton != null)
		{
			buyButton.initBuyButton(type);
		}
		_hasInited = true;
		if (PlayerInfo.Instance.IsUpgradeStackable(_type))
		{
			RefreshUpgrade(_type, PlayerInfo.Instance.GetUpgradeAmount(_type));
		}
		else if (PlayerInfo.Instance.IsUpgradeTiered(_type))
		{
			RefreshUpgrade(_type, 0);
		}
		_fixCollider = true;
	}

	public void UpgradePurchased(PowerupType type)
	{
		switch (type)
		{
		case PowerupType.hoverboard:
		case PowerupType.headstart500:
		case PowerupType.headstart2000:
			if (amountLabel != null)
			{
				amountLabel.text = Strings.Get(StringID.UPGRADES_HELPER_YOU_HAVE) + " " + PlayerInfo.Instance.GetUpgradeAmount(type);
			}
			break;
		case PowerupType.jetpack:
		case PowerupType.supersneakers:
		case PowerupType.coinmagnet:
		case PowerupType.letters:
		case PowerupType.doubleMultiplier:
			if (tierHelper != null && tierHelper.ResetTiers())
			{
				if (_fullBG == null)
				{
					priceLabel.text = Strings.Get(StringID.UPGRADES_HELPER_FULL);
					priceLabel.color = new Color(69f / 255f, 67f / 255f, 67f / 255f, 1f);
					priceLabel.effectColor = new Color(218f / 255f, 218f / 255f, 218f / 255f, 1f);
					priceLabel.effectStyle = UILabel.Effect.Shadow;
					priceLabel.pivot = UIWidget.Pivot.Top;
					priceLabel.transform.localPosition = new Vector3(101f, priceLabel.transform.localPosition.y, priceLabel.transform.localPosition.z);
					UISprite uISprite = NGUITools.AddSprite(priceLabel.transform.parent.gameObject, coin.atlas, "background_buy_full");
					uISprite.depth = 5;
					uISprite.transform.localPosition = new Vector3(101f, 28f, 0f);
					uISprite.width = 52;
					uISprite.height = 20;
					uISprite.pivot = UIWidget.Pivot.Center;
					uISprite.color = new Color(156f / 255f, 156f / 255f, 156f / 255f, 1f);
					uISprite.name = "4FullBG";
					uISprite.centerType = UIBasicSprite.AdvancedType.Sliced;
					uISprite.MakePixelPerfect();
					_fullBG = uISprite;
					NGUITools.Destroy(coin);
					if (buyButton != null)
					{
						UnityEngine.Object.Destroy(buyButton.gameObject);
					}
				}
			}
			else
			{
				priceLabel.text = string.Empty + Upgrades.upgrades[type].getPrice(PlayerInfo.Instance.GetCurrentTier(type) + 1);
			}
			break;
		case PowerupType.mysterybox:
			RewardManager.AddRewardToUnlock(CelebrationRewardOrigin.MysteryBox);
			UIScreenController.Instance.QueueMysteryBox();
			break;
		case PowerupType.skipmission1:
			Flurry.LogEventWithAParameter("Boost Mission Skip purchased", "Mission Set and Index", MissionsManager.Instance.currentMissionSet + "-0");
			MissionsManager.Instance.SkipMission(0);
			break;
		case PowerupType.skipmission2:
			Flurry.LogEventWithAParameter("Boost Mission Skip purchased", "Mission Set and Index", MissionsManager.Instance.currentMissionSet + "-1");
			MissionsManager.Instance.SkipMission(1);
			break;
		case PowerupType.skipmission3:
			Flurry.LogEventWithAParameter("Boost Mission Skip purchased", "Mission Set and Index", MissionsManager.Instance.currentMissionSet + "-2");
			MissionsManager.Instance.SkipMission(2);
			break;
		}
		switch (type)
		{
		case PowerupType.scorebooster:
			Flurry.LogEvent("Boost Scorebooster purchased");
			break;
		case PowerupType.headstart500:
			Flurry.LogEvent("Boost Headstart500 purchased");
			break;
		case PowerupType.headstart2000:
			Flurry.LogEvent("Boost Headstart2000 purchased");
			break;
		case PowerupType.hoverboard:
			Flurry.LogEvent("Boost Hoverboard purchased");
			break;
		case PowerupType.coinmagnet:
			Flurry.LogEventWithAParameter("Boost Coinmagnet purchased", "Tier", PlayerInfo.Instance.GetCurrentTier(type).ToString());
			break;
		case PowerupType.doubleMultiplier:
			Flurry.LogEventWithAParameter("Boost 2x multiplier purchased", "Tier", PlayerInfo.Instance.GetCurrentTier(type).ToString());
			break;
		case PowerupType.jetpack:
			Flurry.LogEventWithAParameter("Boost jetpack purchased", "Tier", PlayerInfo.Instance.GetCurrentTier(type).ToString());
			break;
		case PowerupType.letters:
			Flurry.LogEventWithAParameter("Boost letters purchased", "Tier", PlayerInfo.Instance.GetCurrentTier(type).ToString());
			break;
		case PowerupType.supersneakers:
			Flurry.LogEventWithAParameter("Boost supersneakers purchased", "Tier", PlayerInfo.Instance.GetCurrentTier(type).ToString());
			break;
		case PowerupType.mysterybox:
			Flurry.LogEvent("Boost MysteryBox purchased");
			break;
		case PowerupType.supermysterybox:
		case PowerupType.skipmission1:
		case PowerupType.skipmission2:
		case PowerupType.skipmission3:
		case PowerupType.doubleCoins:
			break;
		}
	}

	private void RefreshUpgrade(PowerupType type, int newAmount)
	{
		if (!_hasInited || _type != type)
		{
			return;
		}
		switch (_type)
		{
		case PowerupType.hoverboard:
		case PowerupType.headstart500:
		case PowerupType.headstart2000:
		case PowerupType.scorebooster:
			if (amountLabel != null)
			{
				amountLabel.text = Strings.Get(StringID.UPGRADES_HELPER_YOU_HAVE) + " " + newAmount;
			}
			break;
		case PowerupType.jetpack:
		case PowerupType.supersneakers:
		case PowerupType.coinmagnet:
		case PowerupType.letters:
		case PowerupType.doubleMultiplier:
			if (tierHelper != null && tierHelper.ResetTiers())
			{
				if (_fullBG == null)
				{
					priceLabel.text = Strings.Get(StringID.UPGRADES_HELPER_FULL);
					priceLabel.color = new Color(69f / 255f, 67f / 255f, 67f / 255f, 1f);
					priceLabel.effectColor = new Color(218f / 255f, 218f / 255f, 218f / 255f, 1f);
					priceLabel.effectStyle = UILabel.Effect.Shadow;
					priceLabel.pivot = UIWidget.Pivot.Top;
					priceLabel.transform.localPosition = new Vector3(101f, priceLabel.transform.localPosition.y, priceLabel.transform.localPosition.z);
					UISprite uISprite = NGUITools.AddSprite(priceLabel.transform.parent.gameObject, coin.atlas, "background_buy_full");
					uISprite.depth = 5;
					uISprite.transform.localPosition = new Vector3(101f, 28f, 0f);
					uISprite.width = 52;
					uISprite.height = 20;
					uISprite.pivot = UIWidget.Pivot.Center;
					uISprite.color = new Color(156f / 255f, 156f / 255f, 156f / 255f, 1f);
					uISprite.name = "4FullBG";
					uISprite.centerType = UIBasicSprite.AdvancedType.Sliced;
					uISprite.MakePixelPerfect();
					_fullBG = uISprite;
					NGUITools.Destroy(coin);
					if (buyButton != null)
					{
						NGUITools.Destroy(buyButton.gameObject);
					}
				}
			}
			else
			{
				priceLabel.text = string.Empty + Upgrades.upgrades[_type].getPrice(PlayerInfo.Instance.GetCurrentTier(_type) + 1);
			}
			break;
		}
		if (animState == AnimState.Closed)
		{
			if (buyButton != null && buyButton.GetComponent<Collider>() != null)
			{
				BoxCollider boxCollider = buyButton.GetComponent<Collider>() as BoxCollider;
				boxCollider.center = new Vector3(boxCollider.center.x, boxCollider.center.y, 15f);
			}
			if (descriptionButtonCollider != null)
			{
				descriptionButtonCollider.center = new Vector3(descriptionButtonCollider.center.x, descriptionButtonCollider.center.y, 15f);
			}
		}
	}

	private void OnClick()
	{
		AnimationStarted();
	}

	public void AnimationStarted()
	{
		if (animState == AnimState.Closed || animState == AnimState.Closing)
		{
			animState = AnimState.Opening;
			if (_upgradeScreen == null)
			{
				_upgradeScreen = NGUITools.FindInParents<UpgradeScreen>(gameObject);
			}
			foreach (UpgradeHelper cachedUpgradeHelper in _upgradeScreen.cachedUpgradeHelpers)
			{
				if (cachedUpgradeHelper != this && cachedUpgradeHelper.animState == AnimState.Open)
				{
					cachedUpgradeHelper.SendMessage("OnClick");
				}
			}
		}
		else
		{
			animState = AnimState.Closing;
		}
		contentChanger.FoldClicked();
		if (_parentPanel != null)
		{
			_parentPanel.Refresh();
		}
		Collider component = gameObject.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = false;
			UnityEngine.Object.Destroy(component);
		}
	}

	public void AnimationEnded()
	{
		if (animState == AnimState.Closing || animState == AnimState.Opening)
		{
			NGUITools.AddWidgetCollider(gameObject);
			animState = ((animState != AnimState.Closing) ? AnimState.Open : AnimState.Closed);
			contentChanger.TriggerContent();
		}
		else
		{
			SDebug.LogError("Unexpected anim state: " + animState, this);
		}
	}

	private void ColliderFixer()
	{
		NGUITools.AddWidgetCollider(gameObject);
	}

	private void Update()
	{
		if (_fixCollider)
		{
			ColliderFixer();
			_fixCollider = false;
		}
	}
}
