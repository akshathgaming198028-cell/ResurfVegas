using System;
using System.Collections.Generic;
using System.IO;

namespace SYBO.Components.Utilities
{
	public static class FileUtility
	{
		public static IEnumerable<string> GetFiles(string directoryPath, string fileSearchPattern)
		{
			Queue<string> queue = new Queue<string>();
			queue.Enqueue(directoryPath);
			while (queue.Count > 0)
			{
				directoryPath = queue.Dequeue();
				try
				{
					string[] directories = Directory.GetDirectories(directoryPath);
					foreach (string subDir in directories)
					{
						queue.Enqueue(subDir);
					}
				}
				catch (Exception ex2)
				{
					SDebug.LogError(ex2);
				}
				string[] files = null;
				try
				{
					files = Directory.GetFiles(directoryPath, fileSearchPattern);
				}
				catch (Exception ex)
				{
					SDebug.LogError(ex);
				}
				if (files != null)
				{
					for (int i = 0; i < files.Length; i++)
					{
						yield return files[i];
					}
				}
			}
		}
	}
}
