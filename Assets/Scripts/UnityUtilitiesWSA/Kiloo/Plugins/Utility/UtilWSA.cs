using System;

namespace Kiloo.Plugins.Utility
{
	public static class UtilWSA
	{
		public static void ShowOKMessageBox(string title, string message)
		{
		}

		public static void ShowOKMessageBoxWithCallback(string title, string message, Action<string> callback)
		{
		}

		public static void ShowOKCancelMessageBoxWithCallback(string title, string message, Action<string> callback)
		{
		}

		public static string GetVersion()
		{
			return string.Empty;
		}

		public static long GetCurrentMemoryUsage()
		{
			return -1L;
		}

		public static long GetPeakMemoryUsage()
		{
			return -1L;
		}

		public static long GetMemoryUsageLimit()
		{
			return -1L;
		}

		public static int GetBatteryPercentage()
		{
			return -1;
		}

		public static void RateTheApp(string uri)
		{
		}
	}
}
