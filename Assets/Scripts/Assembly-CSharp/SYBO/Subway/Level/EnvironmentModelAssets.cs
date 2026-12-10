using System;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class EnvironmentModelAssets
	{
		[SerializeField]
		public EnvironmentKind Environment;

		[SerializeField]
		public EnvironmentSegmentSequence[] SequenceVariations;
	}
}
