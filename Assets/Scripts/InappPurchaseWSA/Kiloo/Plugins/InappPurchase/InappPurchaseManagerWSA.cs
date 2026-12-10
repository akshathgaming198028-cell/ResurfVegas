using System;
using System.Collections.Generic;

namespace Kiloo.Plugins.InappPurchase
{
	public class InappPurchaseManagerWSA
	{
		private static InappPurchaseManagerWSA _instance;

		private static readonly object _sync = new object();

		private static bool _isInitialized = false;

		private static bool _debug = false;

		public bool IsInitialized
		{
			get
			{
				return _isInitialized;
			}
		}

		public static InappPurchaseManagerWSA Instance
		{
			get
			{
				lock (_sync)
				{
					if (_instance == null)
					{
						_instance = new InappPurchaseManagerWSA();
					}
				}
				return _instance;
			}
		}

		public static event Action<PurchasableProductWSA> OnWSAConsumablePurchaseSuccessful;

		public static event Action<PurchasableProductWSA> OnWSAPurchaseLicenseActive;

		public static event Action<PurchasableProductWSA> OnWSAPurchaseLicenseInactive;

		public static event Action OnWSAPurchaseFinished;

		public static event Action<string, string> OnWSAPurchaseFailed;

		public static event Action<string, string> OnWSAPurchaseCancelled;

		public static event Action<List<PurchasableProductWSA>> OnWSAQuerySuccessful;

		public static event Action<string> OnWSAQueryFailed;

		private InappPurchaseManagerWSA()
		{
		}

		public void QueryListProducts(List<string> listIds)
		{
			Log("QueryListProducts");
		}

		public void BuyItem(string productId)
		{
			Log("BuyItem: " + productId);
		}

		public void RestoreProductLicenses(Action<bool> onFinishHandler)
		{
			Log("RestoreProductLicenses");
		}

		public void ReportProductFulfillment(PurchasableProductWSA product)
		{
		}

		public void Init()
		{
			_isInitialized = true;
		}

		public void SetDebugLogsEnabled(bool flag)
		{
			_debug = flag;
		}

		private void Log(string msg)
		{
			bool debug = _debug;
		}
	}
}
