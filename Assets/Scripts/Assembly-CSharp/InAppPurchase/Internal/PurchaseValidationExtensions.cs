using System;
using JetBrains.Annotations;
using Kiloo.Common.Backend.PurchaseValidation;

namespace InAppPurchase.Internal
{
	internal static class PurchaseValidationExtensions
	{
		public static void ValidateTransaction(this IPurchaseValidationServer purchaseValidationServer, string productId, string transactionReceiptBase64, [NotNull] Action<IPurchaseValidationResult> completeHandler)
		{
			if (purchaseValidationServer != null)
			{
				PurchaseValidationRequest purchaseValidationRequest = new PurchaseValidationRequest
				{
					productId = productId,
					receipt = transactionReceiptBase64
				};
				string itemRequested = InAppManager.instance.itemRequested;
				purchaseValidationServer.ValidatePurchase(purchaseValidationRequest, delegate(PurchaseValidationRequest request)
				{
					completeHandler(purchaseValidationRequest.result);
					if (request.result.receiptStatus == ReceiptStatus.Valid)
					{
						Flurry.LogInAppPurchase(productId, itemRequested, true);
					}
				});
			}
			else
			{
				completeHandler(null);
			}
		}

		private static void LogError(string msg)
		{
			SDebug.LogError("[PurchaseValidationExtensions] " + msg);
		}
	}
}
