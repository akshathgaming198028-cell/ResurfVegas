using System;
using SYBO.Components.BuildSizeMonitor;
using SYBO.Components.Logging;
using SYBO.Components.Manager;
using UnityEngine;

namespace SYBO.Components.Settings
{
	public static class StaticSettings
	{
		[DebugSetting]
		[SerializeFile("BuildSizeMonitor")]
		public static BuildSizeMonitorSettings BuildSizeMonitor;

		[Tooltip("Component Manager settings")]
		[SerializeFile("ComponentManager")]
		[DebugSetting]
		public static ComponentManagerSettings ComponentManager;

		[SerializeFile("LogSettings")]
		[Tooltip("Log specific settings")]
		public static LogSettings Log;

		[Tooltip("Runtime settings for the client")]
		public static RuntimeSettings Runtime;

		[NonSerialized]
		public static bool active;

		static StaticSettings()
		{
			ComponentManager = new ComponentManagerSettings();
			Runtime = new RuntimeSettings();
			BuildSizeMonitor = new BuildSizeMonitorSettings();
			SettingsEngine.Load();
		}
	}
}
