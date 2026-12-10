using UnityEngine;

namespace SYBO.Components.Utilities.Examples
{
	public class PreloadExample : MonoBehaviour
	{
		private void Start()
		{
			StartBalancing();
		}

		private void Progress(float progress)
		{
		}

		public void StartBalancing()
		{
			PoolManager.BeginBalancing(Progress);
		}
	}
}
