using System;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public struct EnvironmentSegmentSequence
	{
		[SerializeField]
		public EnvironmentSegmentParts Start;

		[SerializeField]
		public EnvironmentSegmentParts Mid;

		[SerializeField]
		public EnvironmentSegmentParts End;
	}
}
