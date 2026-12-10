using System.IO;
using System.Text;
using UnityEngine;

namespace SYBO.Components.Json.Sample
{
	public class SampleGameData
	{
		public ItemGameData[] Items;

		public KpiGameData[] Kpis;

		public QuestGameData[] Quests;

		private JsonContext _context;

		public JsonContext GetDuplicateJsonContext()
		{
			return _context.Duplicate();
		}

		public ItemGameData GetItem(string id)
		{
			return _context.ObjectStore.Get<ItemGameData>(id);
		}

		public KpiGameData GetKpi(string id)
		{
			return _context.ObjectStore.Get<KpiGameData>(id);
		}

		public QuestGameData GetQuest(string id)
		{
			return _context.ObjectStore.Get<QuestGameData>(id);
		}

		public static string LoadText(string folder, string filename)
		{
			if (folder.StartsWith("res://"))
			{
				folder = folder.Substring(6);
				TextAsset textAsset = Resources.Load<TextAsset>(Path.Combine(folder, Path.GetFileNameWithoutExtension(filename)));
				return textAsset.text;
			}
			if (folder.StartsWith("file://"))
			{
				folder = folder.Substring(7);
			}
			using (FileStream fileStream = File.Open(Path.Combine(folder, filename), FileMode.Open))
			{
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, (int)fileStream.Length);
				return Encoding.UTF8.GetString(array, 0, array.Length);
			}
		}

		public static void SaveText(string folder, string filename, string text)
		{
			using (FileStream fileStream = File.Open(Path.Combine(folder, filename), FileMode.OpenOrCreate))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(text);
				fileStream.Write(bytes, 0, bytes.Length);
			}
		}

		public void LoadGameData(string folder)
		{
			_context = new JsonContext();
			Items = JsonApi.Deserialize<ItemGameData[]>(LoadText(folder, "Items.json"), _context);
			Kpis = JsonApi.Deserialize<KpiGameData[]>(LoadText(folder, "Kpis.json"), _context);
			Quests = JsonApi.Deserialize<QuestGameData[]>(LoadText(folder, "Quests.json"), _context);
		}

		public void SaveGameData(string folder)
		{
			JsonContext context = new JsonContext();
			SaveText(folder, "Items.json", JsonApi.Serialize(Items, context));
			SaveText(folder, "Kpis.json", JsonApi.Serialize(Kpis, context));
			SaveText(folder, "Quests.json", JsonApi.Serialize(Quests, context));
		}
	}
}
