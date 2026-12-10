using System;
using TopRun.Internal;

namespace TopRun
{
	public static class TopRunRoot
	{
		public static IManager manager { get; private set; }

		public static void Init(string defaultCountry, int multiplier, int highScore)
		{
			if (manager == null)
			{
				try
				{
					manager = new Manager(defaultCountry, multiplier, highScore);
				}
				catch (Exception ex)
				{
					SDebug.LogError("[TopRun.Manager] Init Failed: " + ex);
				}
			}
		}

		public static void ClearSavedData()
		{
			Manager.ClearSavedData();
		}
	}
}
