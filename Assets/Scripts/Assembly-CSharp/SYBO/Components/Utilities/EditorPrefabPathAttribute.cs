using System;

namespace SYBO.Components.Utilities
{
	public class EditorPrefabPathAttribute : Attribute
	{
		public string Path { get; private set; }

		public EditorPrefabPathAttribute(string path)
		{
			Path = path;
		}
	}
}
