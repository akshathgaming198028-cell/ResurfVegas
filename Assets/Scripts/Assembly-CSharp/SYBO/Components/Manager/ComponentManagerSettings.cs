using SYBO.Components.Settings;

namespace SYBO.Components.Manager
{
	public class ComponentManagerSettings
	{
		[DebugSetting]
		public string[] _componentZipPath = new string[1] { "/Unity/Assets/SYBO/Components/{0}/" };

		[DebugSetting]
		public string[] _gitlabGetTagsURIFormat = new string[1] { "http://git.sybogames.local/api/v3/projects/sybo%2Fcomponents/repository/tags?private_token={0}" };

		[DebugSetting]
		public string[] _gitlabDownloadURIFormat = new string[1] { "http://git.sybogames.local/sybo/components/repository/archive.tar?ref={0}-{1}&private_token={2}" };
	}
}
