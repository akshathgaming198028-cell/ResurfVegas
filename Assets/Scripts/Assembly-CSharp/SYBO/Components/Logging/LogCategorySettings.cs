using UnityEngine;

namespace SYBO.Components.Logging
{
	public class LogCategorySettings
	{
		[HideInInspector]
		public string categoryText;

		[HideInInspector]
		public string categoryClassName;

		[Tooltip("Pause the Unity Editor on errors in this category")]
		public bool pauseOnError;

		[Tooltip("Pause the Unity Editor on warnings in this category")]
		public bool pauseOnWarning;

		[Tooltip("The Logging level for this category")]
		public int logLevel;

		[Tooltip("The Logging level for this category")]
		public int hideStackLevel;
	}
}
