using System;
using System.Collections;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using Kiloo.HTTP;
using UnityEngine;

namespace Kiloo.Common.Backend.PurchaseValidation
{
	public sealed class PurchaseValidationServer : IPurchaseValidationServer
	{
		[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
		private class PurchaseValidationResult : IPurchaseValidationResult
		{
			public ReceiptStatus receiptStatus { get; set; }

			public string purchaseToken { get; set; }

			public Error error { get; set; }
		}

		[Serializable]
		[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
		private class ApiPurchaseValidationResponse
		{
			public string receiptStatus;

			public string purchaseToken;

			public Error error;
		}

		[Serializable]
		[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
		private class ApiPurchaseValidationRequest
		{
			public string productId;

			public string receipt;
		}

		private const string API_POST_VALIDATE_PURCHASE = "api/v1/purchasevalidation";

		[NotNull]
		public Uri baseUri { get; set; }

		public bool debug { get; set; }

		public float timeout { get; set; }

		public PurchaseValidationServer([NotNull] Uri baseUri)
		{
			this.baseUri = baseUri;
		}

		public Coroutine ValidatePurchase(PurchaseValidationRequest purchaseValidationRequest, Action<PurchaseValidationRequest> completeHandler)
		{
			return CoroutineUtil.StartCoroutine(ValidatePurchaseCoroutine(purchaseValidationRequest, completeHandler));
		}

		private IEnumerator ValidatePurchaseCoroutine(PurchaseValidationRequest purchaseValidationRequest, Action<PurchaseValidationRequest> completeHandler)
		{
			purchaseValidationRequest.result = null;
			IRequest request = RequestExtensions.WithContent(content: JsonUtility.ToJson(new ApiPurchaseValidationRequest
			{
				productId = purchaseValidationRequest.productId,
				receipt = purchaseValidationRequest.receipt
			}, true), request: KilooWebClient.CreatePost(new Uri(baseUri, "api/v1/purchasevalidation")).WithTimeout(timeout), contentType: "application/json");
			if (debug)
			{
				request.headers.Set("Kiloo-Debug", "true");
			}
			yield return request.SendAsync();
			PurchaseValidationResult purchaseValidationResult;
			if (request.response != null && TryParseResponse(request.response, out purchaseValidationResult))
			{
				purchaseValidationRequest.result = purchaseValidationResult;
			}
			else
			{
				purchaseValidationRequest.result = new PurchaseValidationResult
				{
					error = new Error
					{
						category = ErrorCategory.HTTP.ToString(),
						code = ((request.response != null) ? request.response.status : 0),
						message = "Purchase validation request failed: " + request.statusMessage
					}
				};
			}
			if (completeHandler != null)
			{
				completeHandler(purchaseValidationRequest);
			}
		}

		private bool TryParseResponse(IResponse response, out PurchaseValidationResult responseData)
		{
			try
			{
				string json = response.AsString();
				ApiPurchaseValidationResponse apiPurchaseValidationResponse = JsonUtility.FromJson<ApiPurchaseValidationResponse>(json);
				responseData = new PurchaseValidationResult
				{
					error = apiPurchaseValidationResponse.error,
					purchaseToken = apiPurchaseValidationResponse.purchaseToken,
					receiptStatus = (ReceiptStatus)(int)Enum.Parse(typeof(ReceiptStatus), apiPurchaseValidationResponse.receiptStatus)
				};
				return true;
			}
			catch (Exception)
			{
				responseData = null;
				return false;
			}
		}
	}
}
