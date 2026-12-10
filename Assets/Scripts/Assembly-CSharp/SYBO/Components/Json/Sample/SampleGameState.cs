using System.Collections.Generic;

namespace SYBO.Components.Json.Sample
{
	public class SampleGameState
	{
		public Dictionary<ItemGameData, int> Inventory;

		public List<QuestGameState> ActiveQuests;

		private JsonContext _context;

		public SampleGameData GameData { get; private set; }

		public void AddItem(ItemGameData item, int amount = 1)
		{
			int value;
			if (Inventory.TryGetValue(item, out value))
			{
				if (amount + value == 0)
				{
					Inventory.Remove(item);
				}
				else
				{
					Inventory[item] = amount + value;
				}
			}
			else
			{
				Inventory.Add(item, amount);
			}
		}

		public static SampleGameState DecodeGameState(SampleGameData gameData, string jsonData)
		{
			SampleGameState sampleGameState = JsonApi.Deserialize<SampleGameState>(jsonData, gameData.GetDuplicateJsonContext());
			sampleGameState.GameData = gameData;
			return sampleGameState;
		}
	}
}
