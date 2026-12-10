using System;

namespace SYBO.Subway.Level
{
	[Flags]
	public enum TrackLane
	{
		None = 0,
		Left = 1,
		Mid = 2,
		Right = 4,
		MidLeft = 3,
		MidRight = 6,
		Sides = 5,
		All = int.MaxValue
	}
}
