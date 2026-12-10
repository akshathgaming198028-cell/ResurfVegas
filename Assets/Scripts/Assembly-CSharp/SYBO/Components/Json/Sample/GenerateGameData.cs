namespace SYBO.Components.Json.Sample
{
	public static class GenerateGameData
	{
		public static string GetJsonString()
		{
			SampleGameData sampleGameData = new SampleGameData();
			sampleGameData.Kpis = new KpiGameData[4]
			{
				new KpiGameData
				{
					Id = "Score"
				},
				new KpiGameData
				{
					Id = "Kills"
				},
				new KpiGameData
				{
					Id = "Gold"
				},
				new KpiGameData
				{
					Id = "Deaths"
				}
			};
			sampleGameData.Items = new ItemGameData[4]
			{
				new ItemGameData
				{
					Id = "Gold"
				},
				new ItemGameData
				{
					Id = "Crystals"
				},
				new ItemGameData
				{
					Id = "Wings"
				},
				new ItemGameData
				{
					Id = "PoisonArrows"
				}
			};
			sampleGameData.Quests = new QuestGameData[2]
			{
				new QuestGameData
				{
					Id = "10001",
					Kpi = new KpiGameData
					{
						Id = "Kills"
					},
					Target = 3,
					Reward = new ItemAmountGameData[1]
					{
						new ItemAmountGameData
						{
							Item = new ItemGameData
							{
								Id = "Gold"
							},
							Amount = 5
						}
					}
				},
				new QuestGameData
				{
					Id = "10002",
					Kpi = new KpiGameData
					{
						Id = "Kills"
					},
					Target = 10,
					Reward = new ItemAmountGameData[1]
					{
						new ItemAmountGameData
						{
							Item = new ItemGameData
							{
								Id = "Wings"
							},
							Amount = 1
						}
					}
				}
			};
			SampleGameData obj = sampleGameData;
			return JsonApi.Serialize(obj);
		}
	}
}
