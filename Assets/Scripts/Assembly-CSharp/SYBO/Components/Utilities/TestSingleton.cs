using UnityEngine;

namespace SYBO.Components.Utilities
{
	[EditorPrefabPath("Assets/SYBO/Components/Utilities/Test/TestSingletonPrefab")]
	[AddComponentMenu("")]
	public class TestSingleton : Singleton<TestSingleton>
	{
	}
}
