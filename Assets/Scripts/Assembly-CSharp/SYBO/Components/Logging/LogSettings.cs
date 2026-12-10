using System;
using System.Collections.Generic;
using SYBO.Components.Settings;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Components.Logging
{
	public class LogSettings
	{
		[Tooltip("Memory budget in MB")]
		public float MemoryBudget = 0.1f;

		[Tooltip("Log Categories")]
		public Dictionary<string, LogCategorySettings> Categories;

		[DebugSetting]
		[Tooltip("The file path to the log destination")]
		public string LogsPathWin = "\\\\sybonas.sybogames.local\\Logs\\Brim\\UnityLogs\\{0}";

		[Tooltip("Ftp Settings")]
		[DebugSetting]
		public LogFTPSettings Ftp;

		[NonSerialized]
		public UnityEvent Changed;
	}
}
