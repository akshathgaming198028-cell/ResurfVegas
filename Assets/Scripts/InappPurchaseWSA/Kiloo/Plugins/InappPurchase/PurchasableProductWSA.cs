namespace Kiloo.Plugins.InappPurchase
{
	public class PurchasableProductWSA
	{
		public enum PurchasableProductType
		{
			Consumable = 0,
			Durable = 1,
			Unknown = 2
		}

		private string _productId;

		private string _description;

		private string _formattedPrice;

		private string _imageUri;

		private string _name;

		private PurchasableProductType _productType = PurchasableProductType.Unknown;

		private bool _isActive;

		public string ProductId
		{
			get
			{
				return _productId;
			}
		}

		public string Description
		{
			get
			{
				return _description;
			}
		}

		public string FormattedPrice
		{
			get
			{
				return _formattedPrice;
			}
		}

		public string Name
		{
			get
			{
				return _name;
			}
		}

		public PurchasableProductWSA(string productId, string description, string formattedPrice, string imageUri, string name, PurchasableProductType productType, bool isActive)
		{
			_productId = productId;
			_description = description;
			_formattedPrice = formattedPrice;
			_imageUri = imageUri;
			_name = name;
			_productType = productType;
			_isActive = isActive;
		}
	}
}
