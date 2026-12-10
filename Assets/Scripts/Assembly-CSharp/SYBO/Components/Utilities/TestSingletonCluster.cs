using UnityEngine;

namespace SYBO.Components.Utilities
{
	public class TestSingletonCluster : MonoBehaviour
	{
		[SerializeField]
		private Singleton[] _singletons;

		private void Awake()
		{
			Singleton[] singletons = _singletons;
			foreach (Singleton singleton in singletons)
			{
				singleton.GetInstance();
			}
		}

		private void Start()
		{
		}
	}
}
