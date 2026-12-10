using System;
using Kiloo.Plugins.DeviceUtility;
using SYBO.Subway.Info;
using UnityEngine;

public class CodeVoucherPopup : CharacterPopup
{
	private const string COUNTRY_CODE_INDONESIA = "ID";

	private const string MAXIMUM_ALLOWED_BUNDLEVERSION = "1.58.0";

	[SerializeField]
	private UILabel firstLabel;

	[SerializeField]
	private UILabel secondLabel;

	[SerializeField]
	private UILabel thirdLabel;

	[SerializeField]
	private UILabel messageTitleLabel;

	[SerializeField]
	private UILabel messageContentLabel;

	[SerializeField]
	private UILabel messageContentLabel2;

	private void Awake()
	{
		if (firstLabel != null && secondLabel != null && thirdLabel != null && (bool)messageContentLabel && messageContentLabel2 != null && messageTitleLabel != null)
		{
			firstLabel.text = "Kode";
			secondLabel.text = "Voucher";
			thirdLabel.text = "sedia!";
			messageTitleLabel.text = "Sekarang Bisa Bayar Pakai Kode Voucher Lho!";
			messageContentLabel.text = "Beli Subway Surfers dengan kode voucher Google Play.";
			messageContentLabel2.text = "Dapatkan di toko-toko Indomaret terdekat sekarang juga!";
		}
	}

	public override void Show()
	{
		base.Show();
		SetCharacter(Characters.CharacterType.slick, null, null, 19f);
	}

	private void CloseClicked()
	{
		UIScreenController.Instance.CloseActivePopups(screenName);
	}

	private void OkClicked()
	{
		UIScreenController.Instance.CloseActivePopups(screenName);
	}

	private static bool IsIndonesian()
	{
		string defaultCountryCodeFromDevice = CountryManager.instance.GetDefaultCountryCodeFromDevice();
		string text = CountryManager.instance.GetCurrentTournamentCountry().countryCode.ToUpper();
		return defaultCountryCodeFromDevice == "ID" || text == "ID";
	}

	private static bool IsAllowedInBundleVersion()
	{
		try
		{
			string s = "1.58.0".Substring(2, 2);
			string s2 = DeviceUtility.GetBundleVersion().Substring(2, 2);
			int num = int.Parse(s);
			int num2 = int.Parse(s2);
			return num2 <= num;
		}
		catch (Exception ex)
		{
			SDebug.LogError("CodeVoucherPopup: Failed at parsing bundleversion! Probably due to incorrect formatting of bundleversion. Error: " + ex);
			return false;
		}
	}

	private static bool IsAndroidDevice()
	{
		return Application.platform == RuntimePlatform.Android;
	}

	public static void ShowOnFrontScreenIfNeeded()
	{
		if (IsAndroidDevice() && IsIndonesian() && IsAllowedInBundleVersion() && !PlayerInfo.Instance.hasShownVoucherPopupOnFrontScreen && UIScreenController.Instance.GetCurrentPopupName() != "EventsPopup")
		{
			UIScreenController.Instance.QueuePopup("CodeVoucherPopup");
			PlayerInfo.Instance.hasShownVoucherPopupOnFrontScreen = true;
		}
	}

	public static void ShowInShopScreenIfNeeded()
	{
		if (IsAndroidDevice() && IsIndonesian() && IsAllowedInBundleVersion() && !PlayerInfo.Instance.hasShownVoucherPopupInShop && UIScreenController.Instance.GetCurrentPopupName() != "EventsPopup")
		{
			UIScreenController.Instance.QueuePopup("CodeVoucherPopup");
			PlayerInfo.Instance.hasShownVoucherPopupInShop = true;
		}
	}
}
