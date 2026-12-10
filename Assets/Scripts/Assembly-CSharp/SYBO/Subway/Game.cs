using System;
using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Exceptions;
using SYBO.Common.Managers;
using SYBO.Common.Utilities;
using SYBO.Subway.Cameras;
using SYBO.Subway.Characters;
using SYBO.Subway.Characters.States;
using SYBO.Subway.Coins;
using SYBO.Subway.Info;
using SYBO.Subway.Inputs;
using SYBO.Subway.Managers;
using SYBO.Subway.Pickups;
using SYBO.Subway.Routes;
using SYBO.Subway.Utilities;
using UnityEngine;

namespace SYBO.Subway
{
	public class Game : MonoBehaviour
	{
		public enum GameStateCoroutineType
		{
			None = 0,
			Intro = 1,
			GameIntro = 2,
			TopMenu = 3,
			DieSequence = 4,
			SwitchToDieStateWhenGrounded = 5
		}

		public enum SpeedBoostType
		{
			Normal = 0,
			High = 1
		}

		[Serializable]
		public class SwipeInfo
		{
			public float distanceMin = 0.1f;

			public float doubleTapDuration = 0.3f;
		}

		[Serializable]
		public class SpeedInfo
		{
			public float min = 110f;

			public float max = 220f;

			public float rampUpDuration = 200f;
		}

		public delegate void OnTurboHeadstartInputDelegate(int version);

		public delegate void OnGameOverDelegate(GameStats gameStats);

		public delegate void OnPauseChangeDelegate(bool pause);

		public delegate void OnStageMenuSequenceDelegate();

		public delegate void OnTopMenuDelegate();

		public delegate void OnIntroRunDelegate();

		public const float Z_OFFSET_BACKGROUND_TO_CHARACTER_CAMERA = 900f;

		public const float DISTANCE_PER_METER = 8f;

		private static CharacterController _characterController;

		private static int _DEBUG_CAMERA_DATA_INDEX = 2;

		public static float GAME_DEFAULT_GAME_SPEED = 110f;

		public static bool HasLoaded;

		public static Action OnGameAwake;

		public static Action OnGameStarted;

		public static Action OnRunStarted;

		public static Action OnRunRevived;

		public static Action OnRunEnded;

		public static Action OnGameEnded;

		public static Action OnMenuScreenShown;

		public static Action OnGameDestroyed;

		public static Action OnGameEndedLegacy;

		public OnGameOverDelegate OnGameOverLegacy;

		public OnPauseChangeDelegate OnPauseChange;

		public OnStageMenuSequenceDelegate OnStageMenuSequence;

		public OnTopMenuDelegate OnTopMenu;

		public OnIntroRunDelegate OnIntroRun;

		[SerializeField]
		private float highSpeedFOV = 10f;

		[SerializeField]
		private SpeedInfo hotrodSpeedInfo;

		[SerializeField]
		private GameObject characterModelPreviewFactoryPrefab;

		[SerializeField]
		private GameObject hoverboardFactoryPrefab;

		[SerializeField]
		private SpeedInfo highSpeedInfo;

		[SerializeField]
		private float _speedChangeTransitionTime = 0.5f;

		[SerializeField]
		private float speedFOV = 5f;

		[HideInInspector]
		public bool isDead;

		public bool ingameTouchDetection = true;

		public bool canRevive;

		public float reviveWaitTime = 3f;

		private float __currentSpeed;

		private float __currentLevelSpeed = 30f;

		private bool _isLockedGameSpeed;

		public SwipeInfo swipe;

		public SpeedInfo speed;

		public float backToCheckpointDelayTime = 0.7f;

		public float backToCheckpointZoomTime = 1f;

		private float _elapsedGameTime;

		[OptionalField]
		public AudioStateLoop audioStateLoop;

		public Variable<bool> IsInGame;

		public Variable<bool> IsInTopMenu;

		public AudioClipInfo DieSound;

		public bool awakeDone;

		public bool isReadyForSlideinPowerups;

		public DateTime runStartTime;

		[HideInInspector]
		public string startCharacterName;

		[HideInInspector]
		public int startCharacterTheme;

		public int pogoLevel;

		public int pogoJumpsLeft;

		[OptionalField]
		public Transform introAnimation;

		[OptionalField]
		private Character _character;

		private CharacterState __characterState;

		[HideInInspector]
		private CharacterModifierCollection _modifiers;

		private RunningState _runningState;

		private JetpackState _jetpackState;

		private PogoStickState _pogoStickState;

		private SpeedInfo _selectedBoardSpeedInfo;

		private float _selectedBoardSpeedFOV;

		private SpeedInfo _currentSpeedInfo = new SpeedInfo();

		private bool goingBackToCheckpoint;

		private SpeedInfo _originalSpeed;

		private IEnumerator _gameStateCoroutine;

		private GameStateCoroutineType _gameStateCoroutineType;

		private Swipe _currentSwipe;

		private CharacterRendering _characterRendering;

		private CharacterCamera _characterCamera;

		private FollowingGuard _followingGuard;

		private GameObject[] _menuFactories = new GameObject[2];

		private GameStats _gameStats;

		private int _debugCameraDataIndex = -1;

		private float _runStartTime;

		private float _offsetRunStartTime;

		private bool _isPaused;

		private float _waitTimeBeforeScreen = 3f;

		private PickupManagerController _pickupManagerController;

		private SyboRandom _randomGenerator = new SyboRandom();

		private static Game instance;

		private bool _isPausedPowerups;

		private IEnumerator _debugRepeatedlySwipeLeftRightCoroutine;

		private bool _isInStumbleDeathSequence;

		public static CharacterController Charactercontroller
		{
			get
			{
				return _characterController ?? (_characterController = UnityEngine.Object.FindObjectOfType(typeof(CharacterController)) as CharacterController);
			}
		}

		public float HighSpeedFOV
		{
			get
			{
				return highSpeedFOV;
			}
		}

		public float SpeedFOV
		{
			get
			{
				return speedFOV;
			}
		}

		public bool IsRunningOnTutorialTrack { get; set; }

		public float CurrentSpeed
		{
			get
			{
				return __currentSpeed;
			}
		}

		public float CurrentLevelSpeed
		{
			get
			{
				return __currentLevelSpeed;
			}
		}

		public bool IsLockedGameSpeed
		{
			get
			{
				return _isLockedGameSpeed;
			}
			set
			{
				_isLockedGameSpeed = value;
			}
		}

		public float ElapsedGameTime
		{
			get
			{
				return _elapsedGameTime;
			}
		}

		public Character Character
		{
			get
			{
				return _character;
			}
		}

		public CharacterState CharacterState
		{
			get
			{
				return __characterState;
			}
			set
			{
				CharacterState _characterState = __characterState;
				__characterState = value;
				if (__characterState != null)
				{
					_gameStateCoroutine = __characterState.Begin();
				}
				RaiseOnCharacterStateChanged(new CharacterStateChangedEventArgs(_characterState, __characterState));
			}
		}

		public CharacterModifierCollection Modifiers
		{
			get
			{
				return _modifiers;
			}
		}

		public RunningState RunningState
		{
			get
			{
				if (_runningState == null)
				{
					_runningState = GetComponentInChildren<RunningState>();
				}
				return _runningState;
			}
		}

		public JetpackState JetpackState
		{
			get
			{
				return _jetpackState;
			}
		}

		public PogoStickState PogoStickState
		{
			get
			{
				return _pogoStickState;
			}
		}

		public bool IsInJetpackMode
		{
			get
			{
				return CharacterState == JetpackState;
			}
		}

		public bool IsInPogostickMode
		{
			get
			{
				return CharacterState == PogoStickState;
			}
		}

		public bool HasSuperSneakers
		{
			get
			{
				return _modifiers.SuperSneakes.isActive;
			}
		}

		public float CurrentSpeedNormalized
		{
			get
			{
				return CurrentSpeed / speed.min;
			}
		}

		public SyboRandom RandomGenerator
		{
			get
			{
				return _randomGenerator;
			}
		}

		public float OffsetRunTime
		{
			get
			{
				return Time.time - _offsetRunStartTime;
			}
		}

		public bool IsPaused
		{
			get
			{
				return _isPaused;
			}
		}

		public static Game Instance
		{
			get
			{
				return instance ?? (instance = Utils.FindObject<Game>(false));
			}
		}

		public static bool IsInstantiated
		{
			get
			{
				return instance != null;
			}
		}

		public bool IsPausedPowerups
		{
			get
			{
				return _isPausedPowerups;
			}
			set
			{
				_isPausedPowerups = value;
				if (_isPausedPowerups)
				{
					GameStats.Instance.IsPausedPowerups = true;
					Modifiers.Pause();
				}
				else
				{
					GameStats.Instance.IsPausedPowerups = false;
					Modifiers.Resume();
				}
			}
		}

		public bool isInStumbleDeathSequence
		{
			get
			{
				return _isInStumbleDeathSequence;
			}
		}

		[method: MethodImpl(32)]
		public event EventHandler<CharacterStateChangedEventArgs> OnCharacterStateChanged;

		[method: MethodImpl(32)]
		public event Action<float> OnSpeedChanged;

		[method: MethodImpl(32)]
		public event OnTurboHeadstartInputDelegate OnTurboHeadstartInput;

		[method: MethodImpl(32)]
		public event Action OnEndStumbleDeathSequence;

		[method: MethodImpl(32)]
		public event Action OnCharacterModelRecreated;

		public Game()
		{
			IsInGame = new Variable<bool>(false);
			IsInTopMenu = new Variable<bool>(false);
		}

		public static float ConvertUnityUnitsToGameMeters(float unityUnits)
		{
			return unityUnits / 8f;
		}

		public static float ConvertGameMetersToUnityUnits(float meters)
		{
			return meters * 8f;
		}

		public void SetCurrentSpeed(float speed)
		{
			__currentSpeed = speed;
		}

		public void SetCurrentLevelSpeed(float levelSpeed)
		{
			__currentLevelSpeed = levelSpeed;
		}

		public float GetDuration()
		{
			return Time.time - _runStartTime;
		}

		protected void Awake()
		{
			_character = Character.Instance;
			SingletonMonobehavior<TimeScaleManager>.Instantiate();
			SingletonMonobehavior<CoinManager>.Instantiate();
			_originalSpeed = speed;
			LoadFactories();
			HasLoaded = true;
			Character.Initialize();
			_characterRendering = CharacterRendering.Instance;
			_characterCamera = CharacterCamera.Instance;
			_runningState = RunningState.Instance;
			_jetpackState = JetpackState.Instance;
			_pogoStickState = PogoStickState.Instance;
			_followingGuard = FollowingGuard.Instance;
			_followingGuard.Initialize();
			FollowingGuard followingGuard = _followingGuard;
			followingGuard.OnCatchPlayer = (FollowingGuard.OnCatchPlayerDelegate)Delegate.Combine(followingGuard.OnCatchPlayer, new FollowingGuard.OnCatchPlayerDelegate(OnCatchPlayer));
			_modifiers = new CharacterModifierCollection();
			this.OnCharacterStateChanged = (EventHandler<CharacterStateChangedEventArgs>)Delegate.Combine(this.OnCharacterStateChanged, new EventHandler<CharacterStateChangedEventArgs>(_characterCamera.Game_OnCharacterStateChanged));
			_modifiers.OnChanged += _characterCamera.CharacterModifierCollection_OnChanged;
			Character.OnStumble += OnStumble;
			Character.OnCriticalHit += OnCriticalHit;
			SetGameSpeed(Speed(0f, _currentSpeedInfo));
			_gameStats = GameStats.Instance;
			awakeDone = true;
			Variable<bool> isInTopMenu = IsInTopMenu;
			isInTopMenu.OnChange = (Variable<bool>.OnChangeDelegate)Delegate.Combine(isInTopMenu.OnChange, (Variable<bool>.OnChangeDelegate)delegate(bool value)
			{
				if (value)
				{
					_characterRendering.CharacterModel.StartEyeAnimations(UIModelController.ModelScreen.Character);
				}
				else
				{
					_characterRendering.CharacterModel.StartEyeAnimations(UIModelController.ModelScreen.Character);
				}
			});
			SingletonMonobehavior<PickupManager2>.Instantiate();
			OnRunStarted = (Action)Delegate.Combine(OnRunStarted, new Action(SingletonMonobehavior<PickupManager2>.Instance.Game_OnRunStarted));
			OnRunRevived = (Action)Delegate.Combine(OnRunRevived, new Action(SingletonMonobehavior<PickupManager2>.Instance.Game_OnRunStarted));
			OnGameStarted = (Action)Delegate.Combine(OnGameStarted, new Action(SingletonMonobehavior<PickupManager2>.Instance.Game_OnGameStarted));
			_pickupManagerController = new PickupManagerController(SingletonMonobehavior<PickupManager2>.Instance);
			SingletonMonobehavior<HoverboardModelFactory>.Instantiate();
			SingletonMonobehavior<InputManager>.Instantiate();
			SingletonMonobehavior<InputManager>.Instance.OnInputEvent += InputManager_OnInputEvent;
			SingletonMonobehavior<RouteManager>.Instantiate();
			SingletonMonobehavior<SceneViewWindowManager>.Instantiate();
			if (DebugSettings.IsAllowed && !DebugSettings.UnlockedSceneCamera)
			{
				SingletonMonobehavior<SceneViewWindowManager>.Instance.IsEnabled = false;
				if (SingletonMonobehavior<SceneViewWindowManager>.Instance.IsEnabled)
				{
					SingletonMonobehavior<SceneViewWindowManager>.Instance.Character = _character;
					SingletonMonobehavior<SceneViewWindowManager>.Instance.SceneViewCameraTargetType = SceneViewCameraTargetType.Character;
					SingletonMonobehavior<SceneViewWindowManager>.Instance.SceneViewCameraZoomType = SceneViewCameraZoomType.Default;
				}
			}
			if (OnGameAwake != null)
			{
				OnGameAwake();
			}
		}

		protected void Start()
		{
			ChangeGameStateCoroutine(GameStateCoroutineType.GameIntro);
			_gameStateCoroutine.MoveNext();
		}

		protected void OnDestroy()
		{
			if (_pickupManagerController != null)
			{
				_pickupManagerController.Destroy();
			}
			if (SingletonMonobehavior<InputManager>.IsInstantiated)
			{
				SingletonMonobehavior<InputManager>.Instance.OnInputEvent -= InputManager_OnInputEvent;
			}
			if (SingletonMonobehavior<CoinManager>.IsInstantiated)
			{
				SingletonMonobehavior<CoinManager>.Instance.OnCoinCollected -= CoinManager_OnCoinCollected;
			}
			if (_characterCamera != null)
			{
				this.OnCharacterStateChanged = (EventHandler<CharacterStateChangedEventArgs>)Delegate.Remove(this.OnCharacterStateChanged, new EventHandler<CharacterStateChangedEventArgs>(_characterCamera.Game_OnCharacterStateChanged));
				if (_modifiers != null)
				{
					_modifiers.OnChanged -= _characterCamera.CharacterModifierCollection_OnChanged;
				}
			}
			if (SingletonMonobehavior<PickupManager2>.IsInstantiated)
			{
				SingletonMonobehavior<PickupManager2>.Destroy();
			}
			if (OnGameDestroyed != null)
			{
				OnGameDestroyed();
			}
		}

		public float EvaluatePlayerDistanceTravelTime(float distanceFromCharacter)
		{
			return distanceFromCharacter / CurrentSpeed;
		}

		public void RecreateCharacterModel()
		{
			Character.RecreateCharacterModel();
			if (this.OnCharacterModelRecreated != null)
			{
				this.OnCharacterModelRecreated();
			}
		}

		public void ChangeCurrentSpeed(float timeOffset)
		{
			_offsetRunStartTime -= timeOffset;
		}

		public void StartNewRun(bool duel)
		{
			runStartTime = DateTime.UtcNow;
			_isInStumbleDeathSequence = false;
			IsRunningOnTutorialTrack = !PlayerInfo.Instance.IsTutorialCompleted;
			if (IsRunningOnTutorialTrack)
			{
				_character.SetLastCheckpointTime(0f);
			}
			startCharacterName = SYBO.Subway.Info.Characters.characterData[(SYBO.Subway.Info.Characters.CharacterType)PlayerInfo.Instance.currentCharacter].modelName;
			startCharacterTheme = PlayerInfo.Instance.currentThemeIndex;
			SaveMeManager.IS_PURCHASE_RUNNING_INGAME = false;
			IsInTopMenu.Value = false;
			IsInGame.Value = true;
			Hoverboard.Instance.HardReset();
			ChangeState(null, GameStateCoroutineType.Intro);
			if (OnGameStarted != null)
			{
				OnGameStarted();
			}
			if (OnRunStarted != null)
			{
				OnRunStarted();
			}
			GameStats.Instance.characterDayEventActivated = false;
			IEventManager activeEventManager = SSEventsManagerController.instance.GetActiveEventManager(SSEventType.CharacterDay);
			if (PlayerInfo.Instance.IsTutorialCompleted && activeEventManager != null)
			{
				SYBO.Subway.Info.Characters.CharacterType currentCharacter = (SYBO.Subway.Info.Characters.CharacterType)PlayerInfo.Instance.currentCharacter;
				bool found = false;
				SYBO.Subway.Info.Characters.CharacterType eventValue = activeEventManager.GetEventValue<SYBO.Subway.Info.Characters.CharacterType>(out found);
				if (found && currentCharacter == eventValue)
				{
					StartCoroutine(EnableCharacterDayEventAnimation());
				}
			}
			VideoAdsManager videoAdsManager = VideoAdsManager.instance;
			if (videoAdsManager.isInitialized)
			{
				videoAdsManager.StopProvider();
			}
		}

		public void Update()
		{
			if (IsInGame.Value)
			{
				_elapsedGameTime += Time.deltaTime;
			}
			if (!SaveMeManager.IS_PURCHASE_RUNNING_INGAME && !IsInTopMenu.Value && !IsRunningOnTutorialTrack && !IsLockedGameSpeed)
			{
				SetCurrentLevelSpeed(Speed(OffsetRunTime, _currentSpeedInfo));
			}
			else
			{
				_runStartTime += Time.deltaTime;
				_offsetRunStartTime += Time.deltaTime;
			}
			if (_gameStateCoroutine != null)
			{
				_gameStateCoroutine.MoveNext();
			}
			if (CharacterState != null && _modifiers != null)
			{
				_modifiers.Update();
			}
			GameStats.Instance.UpdatePowerupTimes(Time.deltaTime);
			if (_pickupManagerController != null)
			{
				_pickupManagerController.DoUpdate();
			}
		}

		public void UpdateMeters()
		{
			_gameStats.MetersInCurrentGame = Mathf.RoundToInt(Character.z / 8f);
		}

		public void ChangeState(CharacterState newCharacterState, GameStateCoroutineType gameStateCoroutineType)
		{
			CharacterState characterState = CharacterState;
			CharacterState = newCharacterState;
			ChangeGameStateCoroutine(gameStateCoroutineType);
			RaiseOnCharacterStateChanged(new CharacterStateChangedEventArgs(characterState, CharacterState));
		}

		private void ChangeGameStateCoroutine(GameStateCoroutineType gameStateCoroutineType)
		{
			if (_gameStateCoroutineType != gameStateCoroutineType)
			{
				_gameStateCoroutineType = gameStateCoroutineType;
				switch (gameStateCoroutineType)
				{
				case GameStateCoroutineType.Intro:
					_gameStateCoroutine = Intro();
					break;
				case GameStateCoroutineType.GameIntro:
					_gameStateCoroutine = GameIntro();
					break;
				case GameStateCoroutineType.TopMenu:
					_gameStateCoroutine = TopMenu();
					break;
				case GameStateCoroutineType.DieSequence:
					_gameStateCoroutine = DieSequence();
					break;
				case GameStateCoroutineType.SwitchToDieStateWhenGrounded:
					_gameStateCoroutine = SwitchToDieStateWhenGrounded();
					break;
				case GameStateCoroutineType.None:
					_gameStateCoroutine = null;
					break;
				}
			}
		}

		public void ActivateJetpack()
		{
			if (CharacterState != _jetpackState)
			{
				CharacterState = _jetpackState;
			}
		}

		public void ActivateHighSpeed(SpeedBoostType speedBoostType)
		{
			switch (speedBoostType)
			{
			case SpeedBoostType.High:
				_selectedBoardSpeedInfo = highSpeedInfo;
				_selectedBoardSpeedFOV = highSpeedFOV;
				break;
			case SpeedBoostType.Normal:
				_selectedBoardSpeedInfo = hotrodSpeedInfo;
				_selectedBoardSpeedFOV = speedFOV;
				break;
			}
			float fov_start = _characterCamera.Camera.fieldOfView;
			float fov_end = (RunningState.cameraFOV + _selectedBoardSpeedFOV) / _characterCamera.Camera.aspect;
			StartCoroutine(pTween.To(_speedChangeTransitionTime, delegate(float t)
			{
				_currentSpeedInfo.min = Mathf.Lerp(speed.min, _selectedBoardSpeedInfo.min, t);
				_currentSpeedInfo.max = Mathf.Lerp(speed.max, _selectedBoardSpeedInfo.max, t);
				if (this.OnSpeedChanged != null)
				{
					this.OnSpeedChanged(Speed(OffsetRunTime, _currentSpeedInfo));
				}
				_characterCamera.Camera.fieldOfView = Mathf.Lerp(fov_start, fov_end, t);
			}));
		}

		public void DeactivateHighSpeed()
		{
			float fov_start = _characterCamera.Camera.fieldOfView;
			float fov_end = RunningState.cameraFOV / _characterCamera.Camera.aspect;
			StartCoroutine(pTween.To(_speedChangeTransitionTime, delegate(float t)
			{
				if (CharacterState == RunningState || CharacterState == JetpackState)
				{
					_currentSpeedInfo.min = Mathf.Lerp(_selectedBoardSpeedInfo.min, speed.min, t);
					_currentSpeedInfo.max = Mathf.Lerp(_selectedBoardSpeedInfo.max, speed.max, t);
					if (this.OnSpeedChanged != null)
					{
						this.OnSpeedChanged(Speed(OffsetRunTime, _currentSpeedInfo));
					}
					_characterCamera.Camera.fieldOfView = Mathf.Lerp(fov_start, fov_end, t);
				}
				else
				{
					_currentSpeedInfo.min = speed.min;
					_currentSpeedInfo.max = speed.max;
					if (this.OnSpeedChanged != null)
					{
						this.OnSpeedChanged(Speed(0f, _currentSpeedInfo));
					}
					_characterCamera.Camera.fieldOfView = RunningState.cameraFOV / _characterCamera.Camera.aspect;
				}
			}));
		}

		public void PickupJetpack()
		{
			Instance.StartJetpack();
			GameStats.Instance.jetpackPickups++;
		}

		public void StartJetpack()
		{
			_jetpackState.IsHeadStart = false;
			_jetpackState.PowerupType = PowerupType.jetpack;
			CharacterState = _jetpackState;
		}

		public void PickupPogostick()
		{
			pogoJumpsLeft = pogoLevel;
			StartPogostick();
			GameStats.Instance.powerJumperPickups++;
		}

		public void StartPogostick()
		{
			PogoStickState.powerType = PowerupType.pogostick;
			CharacterState = PogoStickState;
		}

		public void StartTopMenu()
		{
			ChangeState(null, GameStateCoroutineType.TopMenu);
		}

		public void Megaheadstart()
		{
			if (_jetpackState.CanActivateLongHeadstart && _jetpackState.TurboHeadstart < 2)
			{
				JetpackState.ActivateLongHeadstart();
				if (_jetpackState.TurboHeadstart == 1)
				{
					JetpackState.PowerupType = PowerupType.turboHeadstart1;
				}
				if (_jetpackState.TurboHeadstart == 2)
				{
					JetpackState.PowerupType = PowerupType.turboHeadstart2;
				}
			}
			else if (_jetpackState.TurboHeadstart == 0)
			{
				if (isDead)
				{
					return;
				}
				JetpackState.IsHeadStart = true;
				JetpackState.PowerupType = PowerupType.headstart;
				CharacterState = JetpackState;
			}
			if (this.OnTurboHeadstartInput != null)
			{
				this.OnTurboHeadstartInput(_jetpackState.TurboHeadstart);
			}
		}

		public void Die()
		{
			if (_modifiers.IsActive(_modifiers.Hoverboard))
			{
				if (_modifiers.Hoverboard.IsTeleporter)
				{
					CharacterRendering.Instance.ResetTeleportFx();
				}
				_followingGuard.Restart(true);
				_modifiers.Hoverboard.Stop = CharacterModifier.StopSignal.STOP;
				_followingGuard.MuteProximityLoop();
				_followingGuard.ResetCatchUp();
				if (_character.IsStumbling)
				{
					_character.StopStumble();
				}
				GameStats.Instance.RemoveHoverBoardPowerup();
				return;
			}
			if (IsRunningOnTutorialTrack)
			{
				if (!goingBackToCheckpoint)
				{
					StartCoroutine(BackToCheckPointSequence());
				}
				return;
			}
			canRevive = true;
			GameStats.Instance.IsPausedPowerups = true;
			isDead = true;
			MovingTrain.ActivateAutoPilot();
			if (_followingGuard.isShowing)
			{
				if (_characterRendering.CharacterAnimation["death_movingTrain"].enabled)
				{
					_followingGuard.HitByTrainSequence();
				}
				else
				{
					_followingGuard.CatchPlayer(Character.x - Character.GetTrackX());
				}
			}
			_gameStats.duration = GetDuration();
			_followingGuard.enabled = false;
			if (OnGameOverLegacy != null)
			{
				OnGameOverLegacy(_gameStats);
			}
			Action onGameEndedLegacy = OnGameEndedLegacy;
			if (onGameEndedLegacy != null)
			{
				onGameEndedLegacy();
			}
			StopAllCoroutines();
			ChangeState(null, GameStateCoroutineType.SwitchToDieStateWhenGrounded);
		}

		public void Revive()
		{
			ResetEnemy();
			Character.Revive();
			GameStats.Instance.IsPausedPowerups = false;
			IsInGame.Value = true;
			StopAllCoroutines();
			SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale = SingletonMonobehavior<TimeScaleManager>.Instance.TimeScaleInGameDefault;
			CharacterState = RunningState;
			canRevive = false;
			isDead = false;
			_isInStumbleDeathSequence = false;
			if (OnRunRevived != null)
			{
				OnRunRevived();
			}
		}

		public void ResetEnemy()
		{
			if (_followingGuard != null)
			{
				_followingGuard.enabled = true;
				_followingGuard.MuteProximityLoop();
				_followingGuard.ResetCatchUp();
				_followingGuard.ResetModelRootPosition();
				_followingGuard.ShowEnemies(false);
			}
		}

		public void DisableEnemy()
		{
			_followingGuard.StopAllCoroutines();
			_followingGuard.ResetCatchUp();
			_followingGuard.MuteProximityLoop();
			_followingGuard.enabled = false;
			_followingGuard.ShowEnemies(false);
		}

		public void EnableEnemy()
		{
			ResetEnemy();
		}

		public void LockGameSpeedTo(float gameSpeed = -1f)
		{
			Instance.IsLockedGameSpeed = true;
			SetGameSpeed(gameSpeed);
		}

		public void UnlockGameSpeed()
		{
			Instance.IsLockedGameSpeed = false;
		}

		public void SetGameSpeed(float gameSpeed)
		{
			SetCurrentSpeed(gameSpeed);
			SetCurrentLevelSpeed(gameSpeed);
			if (this.OnSpeedChanged != null)
			{
				this.OnSpeedChanged(gameSpeed);
			}
		}

		public IEnumerator SkipRevive()
		{
			ingameTouchDetection = false;
			canRevive = false;
			yield return new WaitForSeconds(0.1f);
			ChangeState(null, GameStateCoroutineType.TopMenu);
			StartCoroutine("DelayGameOverScreen");
		}

		private void LoadFactories()
		{
			if (_menuFactories[0] == null)
			{
				_menuFactories[0] = UnityEngine.Object.Instantiate(characterModelPreviewFactoryPrefab);
				_menuFactories[1] = UnityEngine.Object.Instantiate(hoverboardFactoryPrefab);
				HierarchyUtility.ReparentByHierarchyPathType(_menuFactories[0].transform, HierarchyPathType.DynamicManagers);
				HierarchyUtility.ReparentByHierarchyPathType(_menuFactories[1].transform, HierarchyPathType.DynamicManagers);
			}
		}

		public void TriggerPause(bool pauseGame)
		{
			_isPaused = pauseGame;
			if (pauseGame)
			{
				ingameTouchDetection = false;
				SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale = 0f;
			}
			else
			{
				ingameTouchDetection = true;
				SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale = SingletonMonobehavior<TimeScaleManager>.Instance.TimeScaleInGameDefault;
			}
			if (OnPauseChange != null)
			{
				OnPauseChange(_isPaused);
			}
		}

		public void RewardCoin()
		{
			_gameStats.Coins += _gameStats.CoinMultiplier;
			if (_character.IsAboveGroundOfCharacterRoute)
			{
				_gameStats.coinsInAir++;
			}
			if (JetpackState.Instance.isActive)
			{
				_gameStats.coinsWithJetpack++;
			}
			if (PogoStickState.Instance.isActive)
			{
				_gameStats.coinsWithPogoStick++;
			}
			if (_character.TrackIndexCurrent == 0)
			{
				_gameStats.coinsCollectedOnLeftTrack++;
			}
			else if (_character.TrackIndexCurrent == 1)
			{
				_gameStats.coinsCollectedOnCenterTrack++;
			}
			else if (_character.TrackIndexCurrent == 2)
			{
				_gameStats.coinsCollectedOnRightTrack++;
			}
		}

		private IEnumerator BackToCheckPointSequence()
		{
			goingBackToCheckpoint = true;
			CharacterState = null;
			yield return new WaitForSeconds(backToCheckpointDelayTime);
			if (!IsInGame.Value)
			{
				goingBackToCheckpoint = false;
				yield break;
			}
			Character.SetBackToCheckPoint(backToCheckpointZoomTime);
			yield return new WaitForSeconds(backToCheckpointZoomTime);
			goingBackToCheckpoint = false;
		}

		private IEnumerator EnableCharacterDayEventAnimation()
		{
			yield return new WaitForEndOfFrame();
			GameStats.Instance.characterDayEventActivated = true;
		}

		private void HandleDebugControls()
		{
			if (Input.GetKeyUp(KeyCode.N) && !JetpackState.isActive)
			{
				Megaheadstart();
			}
			if (Input.GetKeyUp(KeyCode.J) && !JetpackState.isActive)
			{
				StartJetpack();
			}
			if (Input.GetKeyDown(KeyCode.S) && !JetpackState.isActive && !PogoStickState.isActive)
			{
				GameStats.Instance.superSneakerPickups++;
				Modifiers.Add(Modifiers.SuperSneakes);
			}
			if (Input.GetKeyDown(KeyCode.M))
			{
				GameStats.Instance.coinMagnetsPickups++;
				Modifiers.Add(Modifiers.CoinMagnet);
			}
			if (Input.GetKeyDown(KeyCode.X))
			{
				if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
				{
					Modifiers.ExpireSoon();
				}
				else
				{
					Modifiers.Stop();
				}
			}
			if (Input.GetKeyDown(KeyCode.O))
			{
				if (_debugRepeatedlySwipeLeftRightCoroutine != null)
				{
					StopCoroutine(_debugRepeatedlySwipeLeftRightCoroutine);
					_debugRepeatedlySwipeLeftRightCoroutine = null;
				}
				else
				{
					_debugRepeatedlySwipeLeftRightCoroutine = DebugRepeatedlySwipeLeftRightCoroutine();
					StartCoroutine(_debugRepeatedlySwipeLeftRightCoroutine);
				}
			}
			if (Input.GetKeyDown(KeyCode.P) && UIScreenController.IsInstanced)
			{
				UIScreenController.Instance.DebugSetApplicationPause(!UIScreenController.Instance.IsApplicationPaused);
			}
			if (Input.GetKeyDown(KeyCode.F) && UIScreenController.IsInstanced)
			{
				UIScreenController.Instance.DebugSetApplicationFocus(!UIScreenController.Instance.IsApplicationFocused);
			}
			if (!(CharacterState != null))
			{
				return;
			}
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				if (Input.GetKeyDown(KeyCode.UpArrow) && CharacterState == RunningState)
				{
					(CharacterState as RunningState).DebugSuperJump();
				}
				return;
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				CharacterState.HandleSwipe(SwipeDir.Up);
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				CharacterState.HandleSwipe(SwipeDir.Down);
			}
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				CharacterState.HandleSwipe(SwipeDir.Left);
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				CharacterState.HandleSwipe(SwipeDir.Right);
			}
		}

		private IEnumerator DebugRepeatedlySwipeLeftRightCoroutine()
		{
			while (true)
			{
				yield return new WaitForSeconds(0.05f);
				CharacterState.HandleSwipe(SwipeDir.Left);
				yield return new WaitForSeconds(0.05f);
				CharacterState.HandleSwipe(SwipeDir.Right);
			}
		}

		private float Speed(float time, SpeedInfo speedInfo)
		{
			if (time < speed.rampUpDuration)
			{
				float num = time / speed.rampUpDuration;
				return speedInfo.min + (speedInfo.max - speedInfo.min) * num;
			}
			return speedInfo.max;
		}

		public float GetSpeedAtTime(float t)
		{
			return Speed(t, _currentSpeedInfo);
		}

		private IEnumerator StumbleDeathSequence()
		{
			_isInStumbleDeathSequence = true;
			SetCurrentSpeed(speed.min);
			yield return new WaitForSeconds(0.2f);
			if (!IsInJetpackMode && IsInGame.Value && !IsInPogostickMode)
			{
				if (this.OnEndStumbleDeathSequence != null)
				{
					this.OnEndStumbleDeathSequence();
				}
				if (CharacterState != null)
				{
					CharacterState.HandleCriticalHit();
				}
			}
			_isInStumbleDeathSequence = false;
		}

		private void OnCatchPlayer(string currentCharacterCaught, float catchUpTime, float waitTime)
		{
			_waitTimeBeforeScreen = reviveWaitTime;
		}

		private IEnumerator SwitchToDieStateWhenGrounded()
		{
			while (!Character.CharacterController.isGrounded)
			{
				Character.MoveWithGravity();
				yield return null;
			}
			ChangeState(null, GameStateCoroutineType.DieSequence);
		}

		private IEnumerator DieSequence()
		{
			SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale = SingletonMonobehavior<TimeScaleManager>.Instance.TimeScaleInMenuDefault;
			if (OnRunEnded != null)
			{
				OnRunEnded();
			}
			float wait = Time.time + _waitTimeBeforeScreen;
			float skipTime = Time.time + 0.5f;
			while (Time.time < skipTime)
			{
				yield return null;
			}
			MissionsManager.Instance.PlayerDidThis(MissionTarget.TimeDeath, Mathf.FloorToInt(GetDuration()));
			if (SaveMeManager.IsSaveMePopupEnabled())
			{
				UIScreenController.Instance.QueuePopup("SaveMePopup");
			}
			while (Time.time < wait && !Input.GetMouseButtonUp(0))
			{
				if (Input.touchCount > 0)
				{
					Touch touch = Input.touches[0];
					if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
					{
						break;
					}
				}
				yield return null;
			}
			ingameTouchDetection = false;
			LoadFactories();
			if (!SaveMeManager.IsSaveMePopupEnabled())
			{
				ChangeState(null, GameStateCoroutineType.TopMenu);
				StartCoroutine("DelayGameOverScreen");
				canRevive = false;
			}
		}

		private IEnumerator DelayGameOverScreen()
		{
			yield return null;
			UIScreenController.Instance.GameOverTriggered();
			if (SwapCharacter.swapCharacterEnabled)
			{
				SwapCharacter.Instance.StopSwapCharacter();
				GameStats.Instance.RemoveSwapCharacter();
			}
			if (OnGameEnded != null)
			{
				OnGameEnded();
			}
		}

		private void SetMenuCamera()
		{
			_characterCamera.SetCurrentCharacterState(null);
			Vector3 cameraLocalPosition = Character.CurrentTransformPosition + RunningState.cameraOffset + Vector3.up * 0.8f;
			Quaternion cameraLocalRotation = Quaternion.Euler(21.50143f, 0f, 0f);
			CameraData defaultCameraDataForMenu = _characterCamera.GetDefaultCameraDataForMenu();
			_characterCamera.SetCameraDataForcefully(defaultCameraDataForMenu, cameraLocalPosition, cameraLocalRotation);
		}

		private void StageMenuSequence()
		{
			LoadFactories();
			_modifiers.Reset();
			_followingGuard.enabled = false;
			_followingGuard.ShowEnemies(false);
			_followingGuard.StopAllCoroutines();
			Character.StopAllCoroutines();
			Character.Reset();
			Character.CurrentTransformPosition = Vector3.zero;
			SetMenuCamera();
			if (OnStageMenuSequence != null)
			{
				OnStageMenuSequence();
			}
			if (Character.SuperSneakers.isActive)
			{
				Character.SuperSneakers.StopHack();
				Character.IsJumpingHigher = false;
			}
			JetpackState.ResetTurboHeadstart();
			GameStats.Instance.ClearPowerups();
			GameStats.Instance.IsPausedPowerups = false;
			IsLockedGameSpeed = false;
		}

		private IEnumerator GameIntro()
		{
			LoadFactories();
			if (UIScreenController.IsInstanced)
			{
				UIScreenController.Instance.ShowMainMenu();
			}
			ChangeState(null, GameStateCoroutineType.TopMenu);
			yield break;
		}

		private IEnumerator TopMenu()
		{
			SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale = SingletonMonobehavior<TimeScaleManager>.Instance.TimeScaleInMenuDefault;
			SetGameSpeed(Speed(0f, _currentSpeedInfo));
			LoadFactories();
			IsInGame.Value = false;
			IsInTopMenu.Value = true;
			if (audioStateLoop != null)
			{
				audioStateLoop.ChangeLoop(AudioState.Menu);
			}
			_followingGuard.MuteProximityLoop();
			_modifiers.StopWithNoEnding();
			_modifiers.Update();
			GameStats.Instance.ClearPowerups();
			SingletonMonobehavior<CoinManager>.Instance.ResetCoins();
			SingletonMonobehavior<RouteManager>.Instance.Reset();
			_followingGuard.ShowEnemies(false);
			StageMenuSequence();
			_characterCamera.transform.parent.GetComponent<Animation>().Play("menuIdle");
			_characterCamera.transform.parent.GetComponent<Animation>().Sample();
			_characterCamera.transform.parent.GetComponent<Animation>().enabled = false;
			TrackPrepare();
			Action handler = OnMenuScreenShown;
			if (handler != null)
			{
				handler();
			}
			if (OnTopMenu != null)
			{
				OnTopMenu();
			}
			yield return null;
		}

		private IEnumerator Intro()
		{
			SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale = SingletonMonobehavior<TimeScaleManager>.Instance.TimeScaleInGameDefault;
			_gameStats.Reset();
			_modifiers.Stop();
			_modifiers.Update();
			audioStateLoop.ChangeLoop(AudioState.Ingame);
			_followingGuard.MuteProximityLoop();
			isDead = false;
			ingameTouchDetection = true;
			Character.CharacterPickupParticleSystem.CoinEFX.transform.localPosition = CharacterPickupParticles.coinEfxOffset;
			StageMenuSequence();
			_followingGuard.ShowEnemies(true);
			_followingGuard.PlayIntro();
			speed.min = _originalSpeed.min;
			speed.max = _originalSpeed.max;
			speed.rampUpDuration = _originalSpeed.rampUpDuration;
			SetCurrentLevelSpeed(Speed(0f, _currentSpeedInfo));
			_runStartTime = Time.time;
			_offsetRunStartTime = Time.time;
			Character.InitForRun();
			_characterCamera.transform.parent.GetComponent<Animation>().enabled = true;
			_characterCamera.transform.parent.GetComponent<Animation>().CrossFade("startPan", 0.2f);
			_characterRendering.CharacterAnimation.CrossFade("introRun", 0.2f);
			if (OnIntroRun != null)
			{
				OnIntroRun();
			}
			IEnumerator cameraMovement = pTween.To(_characterRendering.CharacterAnimation["introRun"].length, delegate
			{
			});
			float time = Time.time;
			float fov_start = _characterCamera.Camera.fieldOfView;
			float fov_end = RunningState.cameraFOV / _characterCamera.Camera.aspect;
			while (cameraMovement.MoveNext())
			{
				_characterCamera.Camera.fieldOfView = Mathf.Lerp(fov_start, fov_end, (Time.time - time) * 0.75f);
				yield return null;
			}
			_characterCamera.Camera.fieldOfView = fov_end;
			_gameStats.Reset();
			_followingGuard.enabled = true;
			if (IsRunningOnTutorialTrack)
			{
				_followingGuard.ResetCatchUp();
			}
			if (IsRunningOnTutorialTrack)
			{
				isReadyForSlideinPowerups = false;
			}
			else
			{
				isReadyForSlideinPowerups = true;
			}
			CharacterState = RunningState;
			yield return null;
		}

		private void TrackPrepare()
		{
			SpawnPointManager.Instance.Restart();
		}

		private void HandleProductionInput(InputType inputType)
		{
			if (CharacterState != null)
			{
				switch (inputType)
				{
				case InputType.SwipeUp:
					CharacterState.HandleSwipe(SwipeDir.Up);
					break;
				case InputType.SwipeDown:
					CharacterState.HandleSwipe(SwipeDir.Down);
					break;
				case InputType.SwipeLeft:
					CharacterState.HandleSwipe(SwipeDir.Left);
					break;
				case InputType.SwipeRight:
					CharacterState.HandleSwipe(SwipeDir.Right);
					break;
				case InputType.FingerDoubleTap:
					CharacterState.HandleDoubleTap();
					break;
				case InputType.FingerTap:
					break;
				}
			}
		}

		private void DebugSuperJump()
		{
			if (CharacterState == RunningState)
			{
				(CharacterState as RunningState).DebugSuperJump();
			}
		}

		private void ToggleSwipeLeftRight()
		{
			if (_debugRepeatedlySwipeLeftRightCoroutine != null)
			{
				StopCoroutine(_debugRepeatedlySwipeLeftRightCoroutine);
				_debugRepeatedlySwipeLeftRightCoroutine = null;
			}
			else
			{
				_debugRepeatedlySwipeLeftRightCoroutine = DebugRepeatedlySwipeLeftRightCoroutine();
				StartCoroutine(_debugRepeatedlySwipeLeftRightCoroutine);
			}
		}

		private void SimulateOnApplicationPause()
		{
			if (UIScreenController.IsInstanced)
			{
				UIScreenController.Instance.DebugSetApplicationPause(!UIScreenController.Instance.IsApplicationPaused);
			}
		}

		private void SimulateOnApplicationFocus()
		{
			if (UIScreenController.IsInstanced)
			{
				UIScreenController.Instance.DebugSetApplicationFocus(!UIScreenController.Instance.IsApplicationFocused);
			}
		}

		public void ShowNextSceneViewCameraTargetType()
		{
			if (SingletonMonobehavior<SceneViewWindowManager>.Instance.IsEnabled)
			{
				SingletonMonobehavior<SceneViewWindowManager>.Instance.ShowNextSceneViewCameraTargetType();
			}
		}

		public void ShowNextSceneViewZoomType()
		{
			if (SingletonMonobehavior<SceneViewWindowManager>.Instance.IsEnabled)
			{
				SingletonMonobehavior<SceneViewWindowManager>.Instance.ShowNextSceneViewZoomType();
			}
		}

		private void HandleDebugInput(KeyCode keyCode)
		{
			if (!(CharacterState != null))
			{
				return;
			}
			switch (keyCode)
			{
			case KeyCode.C:
				if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
				{
					DebugSetNextCameraData();
				}
				else
				{
					RewardCoin();
				}
				break;
			case KeyCode.N:
				if (!JetpackState.isActive)
				{
					Megaheadstart();
				}
				break;
			case KeyCode.J:
				if (!JetpackState.isActive)
				{
					StartJetpack();
				}
				break;
			case KeyCode.Q:
				if (pogoJumpsLeft == 0 && Character.IsGrounded.Value)
				{
					PickupPogostick();
				}
				break;
			case KeyCode.H:
				AddModifierSafe(Modifiers.Hoverboard);
				break;
			case KeyCode.A:
				AddModifierSafe(MysteryPowerup.GetRandomModifier());
				break;
			case KeyCode.E:
				AddModifierSafe(Modifiers.DoubleScoreMultiplier);
				break;
			case KeyCode.M:
				AddModifierSafe(Modifiers.CoinMagnet);
				break;
			case KeyCode.X:
				if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
				{
					_modifiers.ExpireSoon();
				}
				else
				{
					_modifiers.Stop();
				}
				break;
			case KeyCode.D:
				AddModifierSafe(Modifiers.DoubleJump);
				break;
			case KeyCode.S:
				AddModifierSafe(Modifiers.SuperSneakes);
				break;
			case KeyCode.V:
				DebugSuperJump();
				break;
			case KeyCode.O:
				ToggleSwipeLeftRight();
				break;
			case KeyCode.P:
				SimulateOnApplicationPause();
				break;
			case KeyCode.F:
				SimulateOnApplicationFocus();
				break;
			case KeyCode.W:
				Character.CharacterCamera.Shake();
				break;
			case KeyCode.Comma:
			case KeyCode.Less:
				ShowNextSceneViewCameraTargetType();
				break;
			case KeyCode.Period:
			case KeyCode.Greater:
				ShowNextSceneViewZoomType();
				break;
			}
		}

		private void AddModifierSafe(CharacterModifier characterModifier)
		{
			bool flag = false;
			if (!SingletonMonobehavior<RouteManager>.Instance.IsModifierAllowedInCurrentRoute(characterModifier))
			{
				return;
			}
			if (characterModifier == Modifiers.Hoverboard && !Globals.DEBUG_DISABLE_HOVERBOARD)
			{
				if (!Modifiers.Hoverboard.isActive)
				{
					Modifiers.Add(characterModifier);
					flag = true;
				}
			}
			else if (characterModifier == Modifiers.SuperSneakes)
			{
				if (!JetpackState.isActive && !PogoStickState.isActive)
				{
					GameStats.Instance.superSneakerPickups++;
					_modifiers.Add(characterModifier);
					flag = true;
				}
			}
			else if (characterModifier == Modifiers.DoubleScoreMultiplier)
			{
				GameStats.Instance.doubleMultiplierPickups++;
				Modifiers.Add(characterModifier);
				flag = true;
			}
			else if (characterModifier == Modifiers.DoubleCoins)
			{
				Modifiers.Add(characterModifier);
				flag = true;
			}
			else if (characterModifier == Modifiers.PlusMultiplier)
			{
				Modifiers.Add(characterModifier);
				flag = true;
			}
			else if (characterModifier == Modifiers.CoinMagnet)
			{
				GameStats.Instance.coinMagnetsPickups++;
				_modifiers.Add(characterModifier);
				flag = true;
			}
			else if (characterModifier == Modifiers.DoubleJump)
			{
				_modifiers.Add(characterModifier);
				flag = true;
			}
			else if (characterModifier == Modifiers.SwapCharacter)
			{
				_modifiers.Add(characterModifier);
				flag = true;
			}
			else
			{
				SDebug.LogError("Add an 'if-else' for : " + characterModifier);
			}
		}

		private void DebugSetNextCameraData()
		{
			if (++_debugCameraDataIndex >= _DEBUG_CAMERA_DATA_INDEX)
			{
				_debugCameraDataIndex = 0;
			}
			switch (_debugCameraDataIndex)
			{
			case 0:
			{
				Vector3 cameraLocalPosition = Character.CurrentTransformPosition + RunningState.cameraOffset + Vector3.up * 0.8f;
				Quaternion cameraLocalRotation = Quaternion.Euler(21.50143f, 0f, 0f);
				CameraData defaultCameraData = _characterCamera.GetDefaultCameraData();
				_characterCamera.SetCameraDataForcefully(defaultCameraData, cameraLocalPosition, cameraLocalRotation);
				break;
			}
			case 1:
				_characterCamera.SetCurrentCharacterState(CharacterState);
				break;
			default:
				SwitchDefaultException.Throw(_debugCameraDataIndex.ToString());
				break;
			}
		}

		private void InputManager_OnInputEvent(object sender, InputEventArgs inputEventArgs)
		{
			if (!IsPaused)
			{
				switch (inputEventArgs.InputType)
				{
				case InputType.SwipeUp:
				case InputType.SwipeDown:
				case InputType.SwipeLeft:
				case InputType.SwipeRight:
				case InputType.FingerTap:
				case InputType.FingerDoubleTap:
					HandleProductionInput(inputEventArgs.InputType);
					break;
				}
			}
		}

		private void CoinManager_OnCoinCollected(object sender, EventArgs args)
		{
			RewardCoin();
		}

		private void RaiseOnCharacterStateChanged(CharacterStateChangedEventArgs characterStateChangedEventArgs)
		{
			if (this.OnCharacterStateChanged != null)
			{
				this.OnCharacterStateChanged(this, characterStateChangedEventArgs);
			}
		}

		public void OnStumble(Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
		{
			if (Character.IsStumbling && !safeStumble && CharacterState != null)
			{
				StartCoroutine(StumbleDeathSequence());
			}
		}

		public void OnCriticalHit(Character.CriticalHitType type)
		{
			if (CharacterState != null)
			{
				So.Instance.playSound(DieSound);
				CharacterState.HandleCriticalHit();
			}
		}
	}
}
