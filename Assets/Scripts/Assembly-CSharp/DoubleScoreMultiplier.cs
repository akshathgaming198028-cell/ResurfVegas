using System.Collections;

public class DoubleScoreMultiplier : CharacterModifier
{
	public float ratio;

	public AudioClipInfo powerDownSound;

	public override IEnumerator Begin()
	{
		GameStats.Instance.pickedUpPowerups++;
		base.Paused = false;
		stop = StopSignal.DONT_STOP;
		base.Powerup = GameStats.Instance.TriggerPowerup(PowerupType.doubleMultiplier);
		float duration = base.Powerup.timeLeft;
		PlayerInfo.Instance.doubleScore = true;
		while (base.Powerup.timeLeft > 0f && stop == StopSignal.DONT_STOP)
		{
			ratio = base.Powerup.timeLeft / duration;
			yield return null;
		}
		PlayerInfo.Instance.doubleScore = false;
		if (base.Powerup.timeLeft <= 0f)
		{
			So.Instance.playSound(powerDownSound);
		}
	}

	public override void Reset()
	{
		base.Reset();
		PlayerInfo.Instance.doubleScore = false;
	}
}
