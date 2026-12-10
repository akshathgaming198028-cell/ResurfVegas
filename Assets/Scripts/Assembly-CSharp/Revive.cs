using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Common.Components.Singleton;
using SYBO.Subway;
using SYBO.Subway.Characters;
using SYBO.Subway.Routes;
using UnityEngine;

public class Revive : MonoBehaviour
{
	public delegate void OnSwitchToRunningDelegate();

	public delegate void OnReviveDelegate();

	private Game game;

	private Character character;

	[OptionalField]
	public AudioStateLoop audioStateLoop;

	public float WaitForParticlesDelay = 0.144f;

	public float RemoveObstaclesDistance = 250f;

	[SerializeField]
	[OptionalField]
	private ParticleSystem reviveParticle;

	[OptionalField]
	[SerializeField]
	private GameObject ReviveFX;

	[OptionalField]
	[SerializeField]
	private Animation ReviveAnimation;

	[SerializeField]
	private AnimationClip ReviveAnimationClip;

	private static Revive instance;

	public static Revive Instance
	{
		get
		{
			return instance ?? (instance = Utils.FindObject<Revive>());
		}
	}

	[method: MethodImpl(32)]
	public event OnSwitchToRunningDelegate OnSwitchToRunning;

	[method: MethodImpl(32)]
	public event OnReviveDelegate OnRevive;

	private void Awake()
	{
		game = Game.Instance;
		character = Character.Instance;
		ReviveFX.SetActive(false);
	}

	public void SendRevive()
	{
		StartCoroutine(ReviveNow());
	}

	public void SendSkipRevive()
	{
		StartCoroutine(game.SkipRevive());
	}

	private IEnumerator ReviveNow()
	{
		reviveParticle.gameObject.SetActive(true);
		reviveParticle.Play();
		audioStateLoop.PlayReviveSound();
		float timeLeft = WaitForParticlesDelay;
		while (timeLeft > 0f)
		{
			timeLeft -= Time.deltaTime;
			yield return null;
		}
		SingletonMonobehavior<RouteManager>.Instance.CharacterRoute.Builder.HideLogic(character.z, RemoveObstaclesDistance * Game.Instance.CurrentSpeedNormalized);
		if (this.OnRevive != null)
		{
			this.OnRevive();
		}
		game.Revive();
		if (this.OnSwitchToRunning != null)
		{
			this.OnSwitchToRunning();
		}
		ReviveFX.SetActive(true);
		ReviveAnimation.Play();
		float timeLeftFX = ReviveAnimationClip.length;
		while (timeLeftFX > 0f)
		{
			timeLeftFX -= Time.deltaTime;
			yield return null;
		}
		ReviveFX.SetActive(false);
		reviveParticle.gameObject.SetActive(false);
	}
}
