using SYBO.Subway.Characters;
using SYBO.Subway.Pickups;
using UnityEngine;

namespace SYBO.Subway.Coins
{
	[RequireComponent(typeof(PickupRotate))]
	[RequireComponent(typeof(Coin))]
	public class CoinRenderer : MonoBehaviour
	{
		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private Glow _glow;

		private PickupRotate _pickupRotate;

		private bool ActualRendering { get; set; }

		public bool RenderersEnabled { get; private set; }

		private void Update()
		{
			if (RenderersEnabled && !ActualRendering && (DeviceInfo.Instance.performanceLevel > DeviceInfo.PerformanceLevel.Low || base.transform.position.z <= Character.Instance.z + 750f))
			{
				ActualRendering = true;
				_renderer.enabled = true;
				_glow.SetVisible(true);
			}
		}

		public void ToggleRenderers(bool enabled)
		{
			_renderer.enabled = false;
			_glow.SetVisible(false);
			ActualRendering = false;
			RenderersEnabled = enabled;
		}
	}
}
