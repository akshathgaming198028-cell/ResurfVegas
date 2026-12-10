using System;

namespace SYBO.Components.Settings
{
	public class SerializeFileAttribute : Attribute
	{
		public string SettingFile;

		public SerializeFileAttribute(string settingFile)
		{
			SettingFile = settingFile;
		}
	}
}
