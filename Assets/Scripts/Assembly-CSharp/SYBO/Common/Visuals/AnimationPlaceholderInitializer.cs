using SYBO.Subway.Level.Placeholders;
using SYBO.Subway.Level.Placeholders.PrefabProviders;
using UnityEngine;

namespace SYBO.Common.Visuals
{
	[RequireComponent(typeof(PlaceholderPrefabProviderBase))]
	[RequireComponent(typeof(Placeholder))]
	public class AnimationPlaceholderInitializer : MonoBehaviour, IPlaceholderInitializer
	{
		[SerializeField]
		[Tooltip("Min and max value of randomized animation start time. Clamped based on default animation clip length on target prefab.")]
		private AnimationInitializer.Config _config;

		public void Initialize(Placeholder parent, Transform spawnedObject)
		{
			AnimationInitializer component = spawnedObject.GetComponent<AnimationInitializer>();
			component.InitializeAnimation(_config);
		}

		private void OnValidate()
		{
			PlaceholderPrefabProviderBase component = GetComponent<PlaceholderPrefabProviderBase>();
			for (int i = 0; i < component.PrefabCount; i++)
			{
				Transform prefab = component.GetPrefab(i);
				AnimationInitializer component2 = prefab.GetComponent<AnimationInitializer>();
				if (!(component2 == null))
				{
					_config = component2.ClampToDefaultAnimationLength(_config);
				}
			}
		}
	}
}
