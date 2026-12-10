namespace SYBO.Components.Json.Sample
{
	public class ItemAmountGameData
	{
		[JsonSerializeKeyOnly]
		public ItemGameData Item;

		public int Amount;
	}
}
