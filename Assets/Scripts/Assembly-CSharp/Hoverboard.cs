using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Managers;
using SYBO.Subway;
using SYBO.Subway.Characters;
using SYBO.Subway.Routes;
using UnityEngine;

public class Hoverboard : CharacterModifier
{
	public enum BoardAbility
	{
		None = 0,
		Jumper = 1,
		Lowrider = 2,
		HighSpeed = 3,
		Speed = 4,
		DoubleJump = 5,
		Glider = 6,
		Teleport = 7,
		Vanity = 8
	}

	public delegate void OnSwitchToHoverboardDelegate(HoverboardBundle hoverbooardBundle, BoardAbility[] abilities);

	public delegate void OnEndHoverboardDelegate();

	public delegate void OnHoverboardJumpDelegate();

	public delegate void OnRunDelegate();

	public delegate void OnSpeedStartDelegate();

	public delegate void OnSpeedEndDelegate();

	private bool isJumper;

	private bool isLowrider;

	private bool isHighSpeedBoard;

	private bool isSpeedBoard;

	private bool isGlider;

	private bool isVTol;

	private bool isTeleporter;

	private bool isDoubleJump;

	private bool isVanity;

	[OptionalField]
	public GameObject currentHoverboard;

	public AudioClipInfo powerDownSound;

	public float cooldownDstance = 50f;

	public float slowMotionDistance = 90f;

	public float slowDownToScale = 0.3f;

	private GameObject hoverboardRoot;

	public float WaitForParticlesDelay;

	public float RemoveObstaclesDistance = 250f;

	private LongMagnet longMagnet;

	private Character character;

	private CharacterModel characterModel;

	[HideInInspector]
	public bool isActive;

	public bool _isInCooldown;

	private bool __isAllowed = true;

	[HideInInspector]
	private bool _isARewardFromMysteryPowerup;

	public AudioClipInfo CrashSound;

	public AudioClipInfo StartSound;

	private static Hoverboard instance;

	private Hoverboards.BoardType _currentRandomBoard;

	public bool IsJumper
	{
		get
		{
			return isJumper;
		}
	}

	public bool IsLowrider
	{
		get
		{
			return isLowrider;
		}
	}

	public bool IsHighSpeedBoard
	{
		get
		{
			return isHighSpeedBoard;
		}
	}

	public bool IsSpeedBoard
	{
		get
		{
			return isSpeedBoard;
		}
	}

	public bool IsGlider
	{
		get
		{
			return isGlider;
		}
	}

	public bool IsVTol
	{
		get
		{
			return isVTol;
		}
	}

	public bool IsTeleporter
	{
		get
		{
			return isTeleporter;
		}
	}

	public bool IsDoubleJump
	{
		get
		{
			return isDoubleJump;
		}
	}

	public bool IsVanity
	{
		get
		{
			return isVanity;
		}
	}

	public bool IsInCooldown
	{
		get
		{
			return _isInCooldown;
		}
	}

	public bool IsAllowed
	{
		get
		{
			return __isAllowed;
		}
		set
		{
			__isAllowed = value;
		}
	}

	public bool IsARewardFromMysteryPowerup
	{
		get
		{
			return _isARewardFromMysteryPowerup;
		}
		set
		{
			_isARewardFromMysteryPowerup = value;
		}
	}

	public override bool ShouldPauseInJetpack
	{
		get
		{
			return true;
		}
	}

	public override bool ShouldPauseInAlternateRoutes
	{
		get
		{
			return true;
		}
	}

	public static Hoverboard Instance
	{
		get
		{
			return instance ?? (instance = Object.FindObjectOfType(typeof(Hoverboard)) as Hoverboard);
		}
	}

	[method: MethodImpl(32)]
	public event OnSwitchToHoverboardDelegate OnSwitchToHoverboard;

	[method: MethodImpl(32)]
	public event OnEndHoverboardDelegate OnEndHoverboard;

	[method: MethodImpl(32)]
	public event OnHoverboardJumpDelegate OnJump;

	[method: MethodImpl(32)]
	public event OnRunDelegate OnRun;

	[method: MethodImpl(32)]
	public event OnSpeedStartDelegate OnSpeedStart;

	[method: MethodImpl(32)]
	public event OnSpeedEndDelegate OnSpeedEnd;

	public void Awake()
	{
		instance = this;
	}

	public void intialize()
	{
		Game.Instance.OnCharacterModelRecreated += Game_OnCharacterModelRecreated;
		character = Character.Instance;
		characterModel = character.CharacterModel;
		hoverboardRoot = characterModel.AttachPoint1.gameObject;
		longMagnet = base.gameObject.GetComponent<LongMagnet>();
	}

	private void Game_OnCharacterModelRecreated()
	{
		hoverboardRoot = character.CharacterModel.AttachPoint1.gameObject;
	}

	public override void Reset()
	{
		base.Reset();
		character.ImmuneToCriticalHit = false;
		character.CharacterController.enabled = true;
		character.CharacterTrigger.enabled = true;
		hoverboardRoot.SetActive(false);
		isActive = false;
		SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale = SingletonMonobehavior<TimeScaleManager>.Instance.TimeScaleInGameDefault;
		character.HoverboardCrashParticleSystem.gameObject.SetActive(false);
	}

	public void SetupAbilitiesAndVisuals(HoverboardBundle hoverboardBundle)
	{
		List<BoardAbility> list = new List<BoardAbility>();
		Renderer[] componentsInChildren = hoverboardBundle.GetComponentsInChildren<Renderer>();
		HoverboardBundle.CustomSet[] customSets = hoverboardBundle.CustomSets;
		if (customSets.Length > 0)
		{
			bool flag = true;
			if (customSets.Length > 1 && HoverboardManager.Instance.IsCustomSetEquippedForBoard(PlayerInfo.Instance.currentHoverboard, 0) && !customSets[1].useDefaultmodel)
			{
				flag = false;
			}
			if (customSets.Length > 2 && HoverboardManager.Instance.IsCustomSetEquippedForBoard(PlayerInfo.Instance.currentHoverboard, 1) && !customSets[2].useDefaultmodel)
			{
				flag = false;
			}
			for (int i = 0; i < customSets.Length; i++)
			{
				if ((i != 0 || !flag) && (i != 1 || !HoverboardManager.Instance.IsCustomSetEquippedForBoard(PlayerInfo.Instance.currentHoverboard, 0)) && (i != 2 || !HoverboardManager.Instance.IsCustomSetEquippedForBoard(PlayerInfo.Instance.currentHoverboard, 1)))
				{
					continue;
				}
				list.Add(customSets[i].ability);
				if (customSets[i].baseModelPrefab != null)
				{
					hoverboardBundle.AddCustomBaseModel(i, false);
					Renderer[] array = componentsInChildren;
					foreach (Renderer renderer in array)
					{
						renderer.enabled = false;
					}
				}
				hoverboardBundle.AddCustomSetModelAndEffect(i, false, true);
				if (customSets[i].ability == BoardAbility.Jumper)
				{
					isJumper = true;
					if (customSets[i].useSuperSneakers)
					{
						character.CharacterModel.MeshSuperSneaker.enabled = true;
					}
					longMagnet.Activate();
					playThruster componentInChildren = hoverboardBundle.gameObject.GetComponentInChildren<playThruster>();
					if (componentInChildren != null && componentInChildren.jumpStyle == playThruster.JumpStyle.Super)
					{
						componentInChildren.Initialize();
					}
				}
				else if (customSets[i].ability == BoardAbility.Lowrider)
				{
					isLowrider = true;
					character.SqueezeCollider.Add(this);
				}
				else if (customSets[i].ability == BoardAbility.HighSpeed)
				{
					if (this.OnSpeedStart != null)
					{
						this.OnSpeedStart();
					}
					isHighSpeedBoard = true;
					Game.Instance.ActivateHighSpeed(Game.SpeedBoostType.High);
				}
				else if (customSets[i].ability == BoardAbility.Speed)
				{
					if (this.OnSpeedStart != null)
					{
						this.OnSpeedStart();
					}
					isSpeedBoard = true;
					Game.Instance.ActivateHighSpeed(Game.SpeedBoostType.Normal);
				}
				else if (customSets[i].ability == BoardAbility.Glider)
				{
					isGlider = true;
					longMagnet.Activate();
					GliderAnimation componentInChildren2 = hoverboardBundle.gameObject.GetComponentInChildren<GliderAnimation>();
					if (componentInChildren2 != null)
					{
						componentInChildren2.AddEvents();
					}
				}
				else if (customSets[i].ability == BoardAbility.Teleport)
				{
					isTeleporter = true;
				}
				else if (customSets[i].ability == BoardAbility.DoubleJump)
				{
					isDoubleJump = true;
					playThruster componentInChildren3 = hoverboardBundle.gameObject.GetComponentInChildren<playThruster>();
					if (componentInChildren3 != null && componentInChildren3.jumpStyle == playThruster.JumpStyle.Double)
					{
						componentInChildren3.Initialize();
					}
				}
				else if (customSets[i].ability == BoardAbility.Vanity)
				{
					isVanity = true;
				}
			}
		}
		if (this.OnSwitchToHoverboard != null)
		{
			this.OnSwitchToHoverboard(hoverboardBundle, list.ToArray());
		}
	}

	public void ResetBoardAndAbilitys()
	{
		characterModel.RemoveCurrentHoverboard();
		if (isJumper)
		{
			if (!longMagnet.ShouldBeActive)
			{
				longMagnet.Deactivate();
			}
			if (!SuperSneakers.Instance.isActive)
			{
				character.CharacterModel.MeshSuperSneaker.enabled = false;
			}
			else
			{
				SuperSneakers.Instance.Resume();
			}
			isJumper = false;
		}
		if (isLowrider)
		{
			character.SqueezeCollider.Remove(this);
			isLowrider = false;
		}
		if (isHighSpeedBoard)
		{
			if (this.OnSpeedEnd != null)
			{
				this.OnSpeedEnd();
			}
			Game.Instance.DeactivateHighSpeed();
			isHighSpeedBoard = false;
		}
		if (isSpeedBoard)
		{
			if (this.OnSpeedEnd != null)
			{
				this.OnSpeedEnd();
			}
			Game.Instance.DeactivateHighSpeed();
			isSpeedBoard = false;
		}
		if (isGlider)
		{
			isGlider = false;
			if (!longMagnet.ShouldBeActive)
			{
				longMagnet.Deactivate();
			}
		}
		if (isTeleporter)
		{
			isTeleporter = false;
		}
		if (isDoubleJump)
		{
			isDoubleJump = false;
		}
	}

	public override IEnumerator Begin()
	{
		if (!IsAllowed || _isInCooldown)
		{
			yield break;
		}
		hoverboardRoot.SetActive(true);
		HoverboardBundle newBoard2 = null;
		if (!_isARewardFromMysteryPowerup)
		{
			PlayerInfo.Instance.UseUpgrade(PowerupType.hoverboard);
			newBoard2 = character.CharacterModel.AddEquippedHoverboard();
		}
		else
		{
			ResetBoardAndAbilitys();
			newBoard2 = character.CharacterModel.AddRandomHoverboard();
			_currentRandomBoard = newBoard2.GetComponent<HoverboardBundle>().BoardType;
			UIScreenController.Instance.messageHelper.ShowMessage(Strings.Get(Hoverboards.boardData[_currentRandomBoard].name) + " " + Strings.Get(StringID.MYSTERY_POWERUP_RANDOM_HOVERBOARD_TEXT), true);
		}
		SetupAbilitiesAndVisuals(newBoard2);
		MissionsManager.Instance.PlayerDidThis(MissionTarget.HoverBoard);
		base.Powerup = GameStats.Instance.TriggerPowerup(PowerupType.hoverboard);
		base.Paused = false;
		if (character.IsStumbling)
		{
			character.StopStumble();
		}
		isActive = true;
		So.Instance.playSound(StartSound);
		character.CharacterPickupParticleSystem.PickedUpDefaultPowerUp();
		character.ImmuneToCriticalHit = true;
		stop = StopSignal.DONT_STOP;
		while (base.Powerup.timeLeft > 0f && stop == StopSignal.DONT_STOP)
		{
			yield return null;
		}
		character.ImmuneToCriticalHit = false;
		isActive = false;
		ResetBoardAndAbilitys();
		if (stop == StopSignal.DONT_STOP)
		{
			MissionsManager.Instance.PlayerDidThis(MissionTarget.HoverBoardExpire);
			So.Instance.playSound(powerDownSound);
			_isInCooldown = true;
			RaiseOnEndHoverboard();
			if (character.IsFalling || character.IsJumping)
			{
				if (this.OnJump != null)
				{
					this.OnJump();
				}
			}
			else if (this.OnRun != null)
			{
				this.OnRun();
			}
			Object.Destroy(newBoard2);
		}
		if (stop != StopSignal.STOP)
		{
			yield break;
		}
		isActive = false;
		character.ImmuneToCriticalHit = false;
		_isInCooldown = true;
		character.HoverboardCrashParticleSystem.gameObject.SetActive(true);
		character.HoverboardCrashParticleSystem.Play();
		PlayCrashSound();
		RaiseOnEndHoverboard();
		if (this.OnJump != null)
		{
			this.OnJump();
		}
		Object.Destroy(newBoard2);
		float timeLeft = WaitForParticlesDelay;
		while (timeLeft > 0f)
		{
			timeLeft -= Time.deltaTime;
			yield return null;
		}
		SingletonMonobehavior<RouteManager>.Instance.CharacterRoute.Builder.HideLogic(character.z, RemoveObstaclesDistance * Game.Instance.CurrentSpeedNormalized);
		character.Revive();
		if (character.IsRolling)
		{
			character.EndRoll();
		}
		float newSlowMotionDistance = slowMotionDistance * Game.Instance.CurrentSpeedNormalized;
		float newCoolDownDist = cooldownDstance * Game.Instance.CurrentSpeedNormalized;
		float distanceLeft = newSlowMotionDistance;
		bool didStopCooldown = false;
		while (distanceLeft > 0f)
		{
			distanceLeft -= Game.Instance.CurrentLevelSpeed * Time.deltaTime;
			newCoolDownDist -= Game.Instance.CurrentLevelSpeed * Time.deltaTime;
			if (newCoolDownDist < 0f && !didStopCooldown)
			{
				character.ImmuneToCriticalHit = false;
				didStopCooldown = true;
			}
			FinishRandomBoard();
			yield return null;
		}
		character.HoverboardCrashParticleSystem.gameObject.SetActive(false);
	}

	public void PlayCrashSound()
	{
		So.Instance.playSound(CrashSound);
	}

	public override void Pause()
	{
		base.Pause();
		ResetBoardAndAbilitys();
		bool flag = PlayerInfo.Instance.currentHoverboard == Hoverboards.BoardType.speedboard;
		bool flag2 = PlayerInfo.Instance.currentHoverboard == Hoverboards.BoardType.hotrod;
		if (flag || flag2)
		{
			Game.Instance.DeactivateHighSpeed();
		}
	}

	public override void Resume()
	{
		base.Resume();
		HoverboardBundle hoverboardBundle = characterModel.AddEquippedHoverboard();
		SetupAbilitiesAndVisuals(hoverboardBundle);
	}

	private void FinishRandomBoard()
	{
		_currentRandomBoard = Hoverboards.BoardType.normal;
	}

	public override void ExpireSoon()
	{
		base.Powerup.timeLeft = CharacterModifierCollection.TIME_LEFT_FOR_EXPIRE_SOON;
	}

	public void HardReset()
	{
		isActive = false;
		_isInCooldown = false;
		if (PlayerInfo.Instance.IsTutorialCompleted)
		{
			IsAllowed = true;
		}
		else
		{
			IsAllowed = false;
		}
		_isARewardFromMysteryPowerup = false;
		FinishRandomBoard();
	}

	private void RaiseOnEndHoverboard()
	{
		if (this.OnEndHoverboard != null)
		{
			this.OnEndHoverboard();
		}
	}
}
