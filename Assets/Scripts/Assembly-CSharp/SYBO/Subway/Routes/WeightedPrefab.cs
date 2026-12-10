using System;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	[Serializable]
	public class WeightedPrefab<T> where T : MonoBehaviour
	{
		public int Weight = 1;

		public T Prefab;

		public WeightedPrefab()
		{
			Weight = 1;
		}

		public WeightedPrefab(T prefab, int weight)
		{
			Prefab = prefab;
			Weight = weight;
		}
	}
}
