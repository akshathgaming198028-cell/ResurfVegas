namespace SYBO.Components.Json.Sample
{
	public class QuestGameData
	{
		[JsonKey]
		public string Id;

		[JsonSerializeKeyOnly]
		public KpiGameData Kpi;

		public int Target;

		public ItemAmountGameData[] Reward;
	}
}
