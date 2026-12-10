namespace com.kiloo.awards
{
	public class AwardStatGoal : AwardGoal
	{
		public Stat stat { get; set; }

		public AwardStatGoal()
		{
			hasIcon = false;
		}
	}
}
