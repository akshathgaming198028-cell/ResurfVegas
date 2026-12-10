using UnityEngine;

namespace SYBO.Subway.Level.Placeholders
{
	public interface IPlaceholderInitializer
	{
		void Initialize(Placeholder parent, Transform spawnedObject);
	}
}
