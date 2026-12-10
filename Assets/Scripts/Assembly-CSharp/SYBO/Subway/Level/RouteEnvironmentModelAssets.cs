using System;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class RouteEnvironmentModelAssets
	{
		[SerializeField]
		public RouteCategory RouteCategory;

		[SerializeField]
		public EnvironmentModelAssets[] EnvironmentAssets;
	}
}
