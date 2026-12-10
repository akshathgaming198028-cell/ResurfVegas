#define ENABLE_ERROR_LOGS
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Kiloo.Common.Backend.PurchaseValidation;
using Kiloo.Plugins.InappPurchase;
using UnityEngine;

namespace InAppPurchase.Internal
{
	public class WSAPurchaseProvider : MonoBehaviour, IPurchaseProvider
	{
		private const string CALLBACK_RECEIVER_NAME = "WSAPurchaseBridgeReceiver";

		private IInAppManager _inAppManager;

		private PurchaseDelegate _purchaseDelegate;

		private ItemRestoredDelegate _itemRestoredDelegate;

		private ItemRefundedDelegate _itemRefundedDelegate;

		private ProductInfoRequestDelegate _productRequestDelegate;

		private RestorePurchaseFinishedDelegate _restorePurchaseFinishedDelegate;

		private ValidationMode _validationMode;

		private GameObject _callbackGameObject;

		public GameObject CreateCallbackGameObject()
		{
			GameObject gameObject = new GameObject("WSAPurchaseBridgeReceiver");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<WSAPurchaseProvider>();
			return gameObject;
		}

		public void Init(IInAppManager inAppManager, IPurchaseValidationServer purchaseValidationServer)
		{
			_inAppManager = inAppManager;
			_purchaseDelegate = inAppManager.PurchaseRequestCallback;
			_productRequestDelegate = inAppManager.ProductInfoRequestCallback;
			_itemRestoredDelegate = inAppManager.ItemRestoredCallback;
			_itemRefundedDelegate = inAppManager.ItemRefundedCallback;
			_restorePurchaseFinishedDelegate = inAppManager.RestoreRequestFinishedCallback;
			if (_callbackGameObject == null)
			{
				_callbackGameObject = CreateCallbackGameObject();
			}
			InappPurchaseManagerWSA.Instance.SetDebugLogsEnabled(false);
			InappPurchaseManagerWSA.OnWSAConsumablePurchaseSuccessful += callback_onWSAConsumablePurchaseSuccessful;
			InappPurchaseManagerWSA.OnWSAPurchaseLicenseActive += callback_onWSAPurchaseLicenseActive;
			InappPurchaseManagerWSA.OnWSAPurchaseLicenseInactive += callback_onWSAPurchaseLicenseInactive;
			InappPurchaseManagerWSA.OnWSAPurchaseCancelled += callback_onWSAPurchaseCancelled;
			InappPurchaseManagerWSA.OnWSAPurchaseFailed += callback_onWSAPurchaseFailed;
			InappPurchaseManagerWSA.OnWSAPurchaseFinished += callback_onWSAPurchaseFinished;
			InappPurchaseManagerWSA.OnWSAQuerySuccessful += callback_onWSAQuerySuccessful;
			InappPurchaseManagerWSA.OnWSAQueryFailed += callback_onWSAQueryFailed;
			InappPurchaseManagerWSA.Instance.Init();
			_inAppManager.InitFinishedCallback(true);
		}

		public bool CanMakePurchases()
		{
			return InappPurchaseManagerWSA.Instance.IsInitialized;
		}

		public void RequestProductInfo(string[] productIds)
		{
			InappPurchaseManagerWSA.Instance.QueryListProducts(null);
		}

		public bool StartPurchase(string productId)
		{
			return StartPurchase(productId, null);
		}

		public bool StartPurchase(string productId, string cookie)
		{
			if (string.IsNullOrEmpty(cookie))
			{
				LogWarning("Cookies for the purchase is not supported for WSA.");
			}
			InappPurchaseManagerWSA.Instance.BuyItem(productId);
			return true;
		}

		public void FinishPurchase(string productId, string transactionId, string purchaseToken)
		{
		}

		public void FinishPurchase(PurchasableProductWSA product)
		{
			if (_inAppManager.IsProductConsumable(product.ProductId) == IsIAPConsumableValue.Consumable)
			{
				InappPurchaseManagerWSA.Instance.ReportProductFulfillment(product);
			}
		}

		public bool RestoreNonConsumablePurchases(string[] productIds)
		{
			RestoreLicenses(RestoreLicensesFinished);
			return true;
		}

		private void RestoreLicenses(Action<bool> onFinishHandler)
		{
			InappPurchaseManagerWSA.Instance.RestoreProductLicenses(onFinishHandler);
		}

		private void callback_onWSAConsumablePurchaseSuccessful(PurchasableProductWSA product)
		{
			HandlePurchaseEnded(product, InternalPurchaseResult.Completed);
		}

		private void callback_onWSAPurchaseLicenseActive(PurchasableProductWSA product)
		{
			HandlePurchaseEnded(product, InternalPurchaseResult.Restored);
		}

		private void callback_onWSAPurchaseLicenseInactive(PurchasableProductWSA product)
		{
			HandlePurchaseEnded(product, InternalPurchaseResult.Refunded);
		}

		private void callback_onWSAPurchaseCancelled(string productId, string error)
		{
			PurchasableProductWSA product = new PurchasableProductWSA(productId, null, null, null, null, PurchasableProductWSA.PurchasableProductType.Unknown, false);
			HandlePurchaseEnded(product, InternalPurchaseResult.Canceled);
		}

		private void callback_onWSAPurchaseFailed(string productId, string error)
		{
			PurchasableProductWSA product = new PurchasableProductWSA(productId, null, null, null, null, PurchasableProductWSA.PurchasableProductType.Unknown, false);
			HandlePurchaseEnded(product, InternalPurchaseResult.Failed);
		}

		private void callback_onWSAPurchaseFinished()
		{
			RestoreLicenses(RestoreLicensesFinished);
		}

		private void callback_onWSAQuerySuccessful(List<PurchasableProductWSA> listProducts)
		{
			ProductRequestResultInfo[] array = new ProductRequestResultInfo[listProducts.Count];
			for (int i = 0; i < listProducts.Count; i++)
			{
				PurchasableProductWSA purchasableProductWSA = listProducts[i];
				array[i].Init(purchasableProductWSA.ProductId, purchasableProductWSA.FormattedPrice, purchasableProductWSA.Name, purchasableProductWSA.Description);
			}
			StringBuilder stringBuilder = new StringBuilder("WSAPurchaseProvider ProductInfo:\n");
			ProductRequestResultInfo[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				ProductRequestResultInfo productRequestResultInfo = array2[j];
				stringBuilder.AppendLine("    productId: " + productRequestResultInfo.productId + "  localized price: " + productRequestResultInfo.localizedPrice);
			}
			ProductInfoRequestDelegate productRequestDelegate = _productRequestDelegate;
			if (productRequestDelegate != null)
			{
				productRequestDelegate(true, array);
			}
		}

		private void callback_onWSAQueryFailed(string error)
		{
			ProductInfoRequestDelegate productRequestDelegate = _productRequestDelegate;
			if (productRequestDelegate != null)
			{
				productRequestDelegate(false, new ProductRequestResultInfo[0]);
			}
		}

		private void FireEventWithMessage(Action<string> handler, string message)
		{
			if (handler != null)
			{
				handler(message);
			}
		}

		private void FireEmptyEvent(Action handler)
		{
			if (handler != null)
			{
				handler();
			}
		}

		private void HandlePurchaseEnded(PurchasableProductWSA product, InternalPurchaseResult internalPurchaseResult)
		{
			string productId = product.ProductId;
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (_validationMode == ValidationMode.Validate && internalPurchaseResult == InternalPurchaseResult.Completed)
			{
				ValidateTransaction(productId, empty, empty2, internalPurchaseResult);
				return;
			}
			switch (internalPurchaseResult)
			{
			case InternalPurchaseResult.Restored:
			{
				ItemRestoredDelegate itemRestoredDelegate = _itemRestoredDelegate;
				if (itemRestoredDelegate != null)
				{
					itemRestoredDelegate(productId, empty, null, null);
				}
				return;
			}
			case InternalPurchaseResult.Refunded:
			{
				ItemRefundedDelegate itemRefundedDelegate = _itemRefundedDelegate;
				if (itemRefundedDelegate != null)
				{
					itemRefundedDelegate(productId, empty, null, null);
				}
				return;
			}
			}
			PurchaseDelegate purchaseDelegate = _purchaseDelegate;
			if (purchaseDelegate != null)
			{
				purchaseDelegate(productId, empty, empty2, null, internalPurchaseResult.ToPurchaseResult(), null);
			}
			if (_inAppManager.IsProductConsumable(productId) == IsIAPConsumableValue.Consumable && internalPurchaseResult == InternalPurchaseResult.Completed)
			{
				FinishPurchase(product);
			}
		}

		private void RestoreLicensesFinished(bool success)
		{
			RestoreFinishedResult restoreFinishedResult = RestoreFinishedResult.Failed;
			restoreFinishedResult = (success ? RestoreFinishedResult.Completed : RestoreFinishedResult.Failed);
			RestorePurchaseFinishedDelegate restorePurchaseFinishedDelegate = _restorePurchaseFinishedDelegate;
			if (restorePurchaseFinishedDelegate != null)
			{
				restorePurchaseFinishedDelegate(restoreFinishedResult);
			}
		}

		private void ValidateTransaction(string productId, string transactionId, string transactionRecieptBase64, InternalPurchaseResult purchaseResult)
		{
		}

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogError(string msg, UnityEngine.Object context = null)
		{
			SDebug.LogError("WSAPurchaseProvider: " + msg, context);
		}

		[Conditional("ENABLE_ERROR_LOGS")]
		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		[Conditional("ENABLE_PURCHASE_PROVIDER_LOGS")]
		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
