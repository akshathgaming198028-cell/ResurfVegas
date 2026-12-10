using System.Collections.Generic;

namespace SYBO.Components.Json.Sample
{
	public static class GenerateGameState
	{
		public static string GetJsonString()
		{
			SampleGameState sampleGameState = new SampleGameState();
			sampleGameState.Inventory = new Dictionary<ItemGameData, int>();
			sampleGameState.Inventory.Add(new ItemGameData
			{
				Id = "Gold"
			}, 10);
			sampleGameState.Inventory.Add(new ItemGameData
			{
				Id = "Crystals"
			}, 10);
			return JsonApi.Serialize(sampleGameState);
		}
	}
}
