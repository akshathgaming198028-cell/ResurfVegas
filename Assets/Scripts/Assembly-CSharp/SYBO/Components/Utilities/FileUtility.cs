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
				catch (Exception message)
				{
					SDebug.LogError(message);
				}
				string[] files = null;
				try
				{
					files = Directory.GetFiles(directoryPath, fileSearchPattern);
				}
				catch (Exception message2)
				{
					SDebug.LogError(message2);
				}
				if (files != null)
				{
					for (int j = 0; j < files.Length; j++)
					{
						yield return files[j];
					}
				}
			}
		}
	}
}
