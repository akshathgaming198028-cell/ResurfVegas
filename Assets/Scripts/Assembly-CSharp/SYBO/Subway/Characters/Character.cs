using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Managers;
using SYBO.Common.Utilities;
using SYBO.Subway.Cameras;
using SYBO.Subway.Characters.States;
using SYBO.Subway.Coins;
using SYBO.Subway.Pickups;
using SYBO.Subway.Routes;
using SYBO.Subway.Utilities;
using UnityEngine;

namespace SYBO.Subway.Characters
{
	public class Character : MonoBehaviour
	{
		public enum ObstacleType
		{
			JumpHighBarrier = 0,
			JumpTrain = 1,
			RollBarrier = 2,
			JumpBarrier = 3,
			None = 4
		}

		public enum StumbleState
		{
			Standard = 0,
			Safe = 1,
			None = 2
		}

		public enum StumbleHorizontalHit
		{
			Left = 0,
			LeftCorner = 1,
			Center = 2,
			RightCorner = 3,
			Right = 4
		}

		public enum StumbleVerticalHit
		{
			Upper = 0,
			Middle = 1,
			Lower = 2
		}

		public enum StumbleType
		{
			Normal = 0,
			Bush = 1,
			Side = 2
		}

		public enum CriticalHitType
		{
			Train = 0,
			Barrier = 1,
			MovingTrain = 2,
			None = 3
		}

		public enum OnChangeTrackDirection
		{
			Left = 0,
			Right = 1
		}

		private struct SuperSneakersJump
		{
			public float z_start;

			public float z_length;

			public float z_end;

			public float y_start;
		}

		private enum ImpactX
		{
			Left = 0,
			Middle = 1,
			Right = 2
		}

		private enum ImpactY
		{
			Upper = 0,
			Middle = 1,
			Lower = 2
		}

		private enum ImpactZ
		{
			Before = 0,
			Middle = 1,
			After = 2
		}

		public delegate void OnStumbleDelegate(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName, bool safeStumble);

		public delegate void OnCriticalHitDelegate(CriticalHitType type);

		public delegate void OnReviveDelegate();

		public delegate void OnJumpDelegate(float jumpHeight, bool willPlaySound);

		public delegate void OnDoubleJumpDelegate();

		public delegate void OnJumpIfHitByTrainDelegate();

		public delegate void OnHangtimeDelegate();

		public delegate void OnRollDelegate();

		public delegate void OnRollGuardDelegate();

		public delegate void OnHitByTrainDelegate();

		public delegate void OnChangeTrackDelegate(OnChangeTrackDirection direction);

		public delegate void OnTutorialMoveBackToCheckPointDelegate(float duration);

		public delegate void OnTutorialStartFromCheckPointDelegate();

		public delegate void OnPassedObstacleDelegate(ObstacleType type);

		public delegate void OnJumpOverTrainDelegate();

		public delegate void OnTeleboardStartDelegate(float duration, Vector3 offset, float gameSpeed);

		public delegate void OnGliderEndDelegate();

		public delegate void OnResetTeleportFXDelegate();

		private const float DEBUG_JUMP_HEIGHT = 100f;

		private const float _HEIGHT_CONSIDERED_IS_ABOVE_ROUTES_GROUND = 20f;

		public const float TRACK_SWITCH_SPEED_CONSTANT_DEFAULT = 30f;

		public const float TRACK_SWITCH_SPEED_CONSTANT_TELEBORD = 20f;

		public static readonly string CharacterTriggerTag = "Player";

		private static Character _instance;

		[SerializeField]
		private float _glideTime = 1f;

		[SerializeField]
		private AnimationCurve _glideVerticalSpeed = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

		[HideInInspector]
		public CapsuleCollider CharacterTrigger;

		public CollisionNotifier CharacterTriggerNotifier;

		public CollisionNotifier CoinMagnetCollider;

		public CollisionNotifier CoinMagnetLongCollider;

		public ParticleSystem HoverboardCrashParticleSystem;

		public ParticleSystem MysteryPowerupParticleSystem;

		public ParticleSystem TurboHeadstartParticleSystem;

		public float ColliderTrackWidth = 17f;

		[OptionalField]
		public CharacterPickupParticles CharacterPickupParticleSystem;

		[HideInInspector]
		public bool ImmuneToCriticalHit;

		[HideInInspector]
		public float LastGroundedY;

		[HideInInspector]
		public float SubwayMaxY;

		[HideInInspector]
		public bool StopColliding;

		[HideInInspector]
		public float JumpHeight;

		[HideInInspector]
		public float x;

		public float z;

		public AnimationCurve superSneakersJumpCurve;

		public float hitPoistionDistance;

		public float superSneakersJumpApexRatio = 0.5f;

		public float gliderGravity = 0.01f;

		public float gravity = 200f;

		public float jumpHeightNormal = 20f;

		public float jumpHeightSuperSneakers = 40f;

		public float verticalFallSpeedLimit = -1f;

		public float stumbleCornerTolerance = 15f;

		public float stumbleDecayTime = 5f;

		public bool inAirJump;

		public Variable<bool> IsGrounded = new Variable<bool>(false);

		public float verticalSpeed;

		public float sameLaneTimeStamp;

		public float SetPieceForgivingJumpTime = -1f;

		public float SetPieceForgivingJumpHeight = -1f;

		public bool SetPieceForcedForgivingJump;

		public Action OnSetPieceForgivingJump;

		private bool _isStumbling;

		private bool _isFalling;

		private bool __isJumping;

		private bool _isRolling;

		private bool _isTucked;

		private bool _isInsideSubway;

		[HideInInspector]
		private int __trackIndex;

		private float _offsetFromFloorY;

		private int __trackIndexPrevious;

		private bool _isJumpingHigher;

		private bool _isTeleboard;

		private bool _isDoubleJumping;

		private bool _isGliderboard;

		private bool _isVTol;

		private CharacterController _characterController;

		private CharacterModel _characterModel;

		private CharacterCamera _characterCamera;

		private CharacterRendering _characterRendering;

		private Hoverboard _hoverboard;

		private LongMagnet _longMagnet;

		private SuperSneakers _superSneakers;

		private RunningState _runningState;

		private Transform _characterRoot;

		private VariableBool _squeezeCollider = new VariableBool();

		private float _characterAngle = 45f;

		private Vector3 __previousFixedUpdateTransformPosition;

		private Vector3 __previousPreviousFixedUpdateTransformPosition;

		private StumbleState _stumbleState;

		public Action<bool> OnRouteDone;

		public Action<bool> OnToggleDust;

		public Action OnEnterRoute;

		public Action OnEnterRouteEnd;

		public Action OnExitRoute;

		private bool __isInLipFlight;

		private float _lastZ;

		private int _killSwitchUpdates = 5;

		private Sound _currentlyPlayingGrindSound;

		private Vector3 _characterControllerCenter;

		private float _characterControllerHeight;

		private Vector3 _characterColliderCenter;

		private float _characterColliderHeight;

		private int _initialTrackIndex = 1;

		private int _trackMovement;

		private int _trackMovementNext;

		private int _ignoredMovement;

		private float _characterRotation;

		private int _trackIndexTarget;

		private float _trackIndexPosition;

		private bool _willSecondJump;

		private Game _game;

		private FollowingGuard _followingGuard;

		private RouteManager _routeManager;

		private float _originaljumpHeightSuperSneakers;

		private float _glideTimeLeft;

		private bool _vTolEnded;

		private bool _jumpUpperCollision;

		private float _jumpUpperCollisionColliderMinY;

		private bool _jumpUpperCollisionEvaded = true;

		private bool _movedSinceLastFixedUpdate = true;

		private Vector3 _posFixedUpdateLast = Vector3.zero;

		private Vector3 _posFixedUpdatePrevious = Vector3.zero;

		private HashSet<Collider> subwayColliders = new HashSet<Collider>();

		private SuperSneakersJump? _superSneakersJump;

		private string _lastHitTag;

		private bool _startedJumpFromGround;

		private float _trainJumpSampleZ;

		private float _trainJumpSampleLength = 10f;

		private bool _trainJump;

		private float _verticalSpeed_jumpTolerance = -30f;

		private Layers _layers;

		private ObstacleType _lastObstacleTriggerType;

		private int _lastObstacleTriggerTrackIndex;

		private float _lastCheckpointTime;

		public static Character Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = UnityEngine.Object.FindObjectOfType(typeof(Character)) as Character;
				}
				return _instance;
			}
		}

		public bool IsStumbling
		{
			get
			{
				return _isStumbling;
			}
			set
			{
				_isStumbling = value;
			}
		}

		public bool IsChangingTracks
		{
			get
			{
				return _trackMovement != 0;
			}
		}

		public int TrackMovement
		{
			get
			{
				return _trackMovement;
			}
		}

		public bool IsFalling
		{
			get
			{
				return _isFalling;
			}
			set
			{
				_isFalling = value;
			}
		}

		public bool IsJumping
		{
			get
			{
				return __isJumping;
			}
			set
			{
				__isJumping = value;
			}
		}

		public bool IsRolling
		{
			get
			{
				return _isRolling;
			}
		}

		public bool IsTucked
		{
			get
			{
				return _isTucked;
			}
		}

		public bool IsInsideSubway
		{
			get
			{
				return _isInsideSubway;
			}
		}

		public int TrackIndexCurrent
		{
			get
			{
				return __trackIndex;
			}
			set
			{
				if (__trackIndex != value)
				{
					TrackIndexPrevious = __trackIndex;
					__trackIndex = value;
				}
			}
		}

		public float OffsetFromFloorY
		{
			get
			{
				return _offsetFromFloorY;
			}
			private set
			{
				_offsetFromFloorY = value;
			}
		}

		public int TrackIndexPrevious
		{
			get
			{
				return __trackIndexPrevious;
			}
			private set
			{
				__trackIndexPrevious = value;
			}
		}

		public bool IsAboveGroundOfCharacterRoute
		{
			get
			{
				float y = base.transform.position.y;
				if (_routeManager.IsCharacterInAnyRoute)
				{
					y = _routeManager.CharacterRoute.GetRelativePosition(base.transform.position).y;
				}
				return y > 20f;
			}
		}

		public bool IsJumpingHigher
		{
			get
			{
				return _isJumpingHigher || (Hoverboard.isActive && Hoverboard.Instance.IsJumper);
			}
			set
			{
				_isJumpingHigher = value;
			}
		}

		public bool IsTeleboard
		{
			get
			{
				return _isTeleboard || (Hoverboard.isActive && Hoverboard.Instance.IsTeleporter);
			}
			set
			{
				_isTeleboard = value;
			}
		}

		public bool IsDoubleJumping
		{
			get
			{
				return _isDoubleJumping || DoubleJump.doubleJumpEnabled || Hoverboard.IsDoubleJump;
			}
			set
			{
				_isDoubleJumping = value;
			}
		}

		public bool IsGliderboard
		{
			get
			{
				return _isGliderboard || (Hoverboard.isActive && Hoverboard.Instance.IsGlider);
			}
			set
			{
				_isGliderboard = value;
			}
		}

		public bool IsVTol
		{
			get
			{
				return _isVTol || (Hoverboard.isActive && Hoverboard.Instance.IsVTol);
			}
			set
			{
				_isVTol = value;
			}
		}

		public CharacterController CharacterController
		{
			get
			{
				return _characterController;
			}
		}

		public CharacterModel CharacterModel
		{
			get
			{
				return _characterModel;
			}
		}

		public CharacterCamera CharacterCamera
		{
			get
			{
				return _characterCamera;
			}
		}

		public CharacterRendering CharacterRendering
		{
			get
			{
				return _characterRendering;
			}
		}

		public Hoverboard Hoverboard
		{
			get
			{
				return _hoverboard;
			}
		}

		public LongMagnet LongMagnet
		{
			get
			{
				return _longMagnet;
			}
		}

		public SuperSneakers SuperSneakers
		{
			get
			{
				return _superSneakers;
			}
		}

		public RunningState RunningState
		{
			get
			{
				return _runningState;
			}
		}

		public Transform CharacterRoot
		{
			get
			{
				return _characterRoot;
			}
		}

		public VariableBool SqueezeCollider
		{
			get
			{
				return _squeezeCollider;
			}
		}

		public float CharacterAngle
		{
			get
			{
				return _characterAngle;
			}
		}

		public Bounds Bounds
		{
			get
			{
				return CharacterTrigger.bounds;
			}
		}

		public StumbleState CurrentStumbleState
		{
			get
			{
				return _stumbleState;
			}
			set
			{
				_stumbleState = value;
			}
		}

		public Vector3 CurrentTransformPosition
		{
			get
			{
				return base.transform.position;
			}
			set
			{
				base.transform.position = value;
			}
		}

		public Vector3 PreviousFixedUpdateTransformPosition
		{
			get
			{
				return __previousFixedUpdateTransformPosition;
			}
			set
			{
				if (__previousFixedUpdateTransformPosition != value)
				{
					PreviousPreviousFixedUpdateTransformPosition = __previousFixedUpdateTransformPosition;
					__previousFixedUpdateTransformPosition = value;
				}
			}
		}

		public Vector3 PreviousPreviousFixedUpdateTransformPosition
		{
			get
			{
				return __previousPreviousFixedUpdateTransformPosition;
			}
			private set
			{
				__previousPreviousFixedUpdateTransformPosition = value;
			}
		}

		public int IgnoredMovement
		{
			set
			{
				_ignoredMovement = value;
			}
		}

		public float TrackIndexPosition
		{
			get
			{
				return _trackIndexPosition;
			}
		}

		public float CharacterColliderLeadingZ
		{
			get
			{
				return CharacterTrigger.bounds.max.z;
			}
		}

		public bool IsInLipFlight
		{
			get
			{
				return __isInLipFlight;
			}
			set
			{
				__isInLipFlight = value;
			}
		}

		public bool IsVisibleShadow
		{
			get
			{
				return CharacterModel.IsVisibleShadow;
			}
			set
			{
				CharacterModel.IsVisibleShadow = value;
			}
		}

		[method: MethodImpl(32)]
		public event OnStumbleDelegate OnStumble;

		[method: MethodImpl(32)]
		public event OnCriticalHitDelegate OnCriticalHit;

		[method: MethodImpl(32)]
		public event OnReviveDelegate OnRevive;

		[method: MethodImpl(32)]
		public event OnJumpDelegate OnJump;

		[method: MethodImpl(32)]
		public event OnDoubleJumpDelegate OnDoubleJump;

		[method: MethodImpl(32)]
		public event OnJumpIfHitByTrainDelegate OnJumpIfHitByTrain;

		[method: MethodImpl(32)]
		public event Action<Character> OnLanding;

		[method: MethodImpl(32)]
		public event OnHangtimeDelegate OnHangtime;

		[method: MethodImpl(32)]
		public event OnRollDelegate OnRoll;

		[method: MethodImpl(32)]
		public event OnRollGuardDelegate OnRollGuard;

		[method: MethodImpl(32)]
		public event OnHitByTrainDelegate OnHitByTrain;

		[method: MethodImpl(32)]
		public event OnChangeTrackDelegate OnChangeTrack;

		[method: MethodImpl(32)]
		public event OnTutorialMoveBackToCheckPointDelegate OnTutorialMoveBackToCheckPoint;

		[method: MethodImpl(32)]
		public event OnTutorialStartFromCheckPointDelegate OnTutorialStartFromCheckPoint;

		[method: MethodImpl(32)]
		public event OnPassedObstacleDelegate OnPassedObstacle;

		[method: MethodImpl(32)]
		public event OnJumpOverTrainDelegate OnJumpOverTrain;

		[method: MethodImpl(32)]
		public event OnTeleboardStartDelegate OnTeleboardStart;

		[method: MethodImpl(32)]
		public event OnGliderEndDelegate OnVTolEnd;

		[method: MethodImpl(32)]
		public event OnResetTeleportFXDelegate OnResetTeleportFX;

		public void Initialize()
		{
			_instance = this;
			_characterRendering = GetComponent<CharacterRendering>();
			_characterController = base.gameObject.GetComponent<CharacterController>();
			_layers = Layers.Instance;
			_game = Game.Instance;
			_characterController = Game.Charactercontroller;
			_hoverboard = Hoverboard.Instance;
			_longMagnet = _hoverboard.GetComponent<LongMagnet>();
			_runningState = RunningState.Instance;
			_routeManager = SingletonMonobehavior<RouteManager>.Instance;
			_routeManager.OnRouteCreated += RouteManager_OnRouteCreated;
			Variable<bool> isInGame2 = _game.IsInGame;
			isInGame2.OnChange = (Variable<bool>.OnChangeDelegate)Delegate.Combine(isInGame2.OnChange, (Variable<bool>.OnChangeDelegate)delegate(bool isInGame)
			{
				if (!isInGame)
				{
					StopAllCoroutines();
					ImmuneToCriticalHit = false;
					_characterController.enabled = true;
					StopColliding = false;
				}
			});
			VariableBool squeezeCollider = _squeezeCollider;
			squeezeCollider.OnChange = (VariableBool.OnChangeDelegate)Delegate.Combine(squeezeCollider.OnChange, (VariableBool.OnChangeDelegate)delegate(bool squeeze)
			{
				if (squeeze)
				{
					_characterController.height = 4f;
					_characterController.center = new Vector3(0f, 2f, _characterControllerCenter.z);
					CharacterTrigger.height = 4f;
					CharacterTrigger.center = new Vector3(0f, 4f, _characterColliderCenter.z);
				}
				else
				{
					_characterController.center = _characterControllerCenter;
					_characterController.height = _characterControllerHeight;
					CharacterTrigger.center = _characterColliderCenter;
					CharacterTrigger.height = _characterColliderHeight;
				}
			});
			_characterRendering.Initialize();
			_characterModel = GetComponentInChildren<CharacterModel>();
			_characterModel.InitializeCharacter();
			_characterRoot = CharacterModel.transform;
			_superSneakers = this.FindObject<SuperSneakers>();
			_characterCamera = CharacterCamera.Instance;
			_followingGuard = FollowingGuard.Instance;
			CharacterPickupParticleSystem = GetComponentInChildren<CharacterPickupParticles>();
			CharacterTrigger = (CapsuleCollider)CharacterTriggerNotifier.Collider;
			CharacterTriggerNotifier.TriggerEnter += OnCharacterTriggerEnter;
			CharacterTriggerNotifier.TriggerExit += OnCharacterTriggerExit;
			_characterControllerCenter = CharacterController.center;
			_characterControllerHeight = CharacterController.height;
			_characterColliderCenter = CharacterTrigger.center;
			_characterColliderHeight = CharacterTrigger.height;
			this.OnLanding = (Action<Character>)Delegate.Combine(this.OnLanding, new Action<Character>(MissionsManager.Instance.OnChangeIsCharacterOnGround));
			_originaljumpHeightSuperSneakers = jumpHeightSuperSneakers;
		}

		public void RecreateCharacterModel()
		{
			UnityEngine.Object.Destroy(CharacterModel.gameObject);
			_characterModel = _characterRendering.RecreateCharacterModel();
			_characterRoot = CharacterModel.transform;
		}

		protected void Awake()
		{
			_instance = this;
			_offsetFromFloorY = RouteChunk.GetBaseColliderOffsetY() + _characterController.skinWidth + _characterController.center.y - _characterController.height / 2f;
			Variable<bool> isGrounded = IsGrounded;
			isGrounded.OnChange = (Variable<bool>.OnChangeDelegate)Delegate.Combine(isGrounded.OnChange, new Variable<bool>.OnChangeDelegate(IsGrounded_OnChange));
		}

		protected void OnDestroy()
		{
			if (_routeManager != null)
			{
				_routeManager.OnRouteCreated -= RouteManager_OnRouteCreated;
			}
		}

		protected void FixedUpdate()
		{
			if (_movedSinceLastFixedUpdate)
			{
				_posFixedUpdatePrevious = _posFixedUpdateLast;
				_posFixedUpdateLast = base.transform.position;
				_movedSinceLastFixedUpdate = false;
			}
			PreviousFixedUpdateTransformPosition = base.transform.position;
			CharacterTriggerNotifier.ClearFrame();
		}

		protected void Update()
		{
			Vector3 position = base.transform.position;
			if (position.y < 0f)
			{
				position.y = 1f;
				base.transform.position = position;
			}
			if (_game.IsPaused || SingletonMonobehavior<TimeScaleManager>.Instance.TimeScale == 0f)
			{
				return;
			}
			bool flag = DebugSettings.IsAllowed && DebugSettings.CharacterInvincible;
			Quaternion characterModelLocalRotation = GetCharacterModelLocalRotation();
			Quaternion to = Quaternion.Euler(0f, characterModelLocalRotation.eulerAngles.y, characterModelLocalRotation.eulerAngles.z);
			SetCharacterModelLocalRotation(Quaternion.RotateTowards(characterModelLocalRotation, to, 90f * Time.deltaTime));
			bool flag2 = _game.Modifiers.Hoverboard.Stop != 0 && _game.Modifiers.IsActive(_game.Modifiers.Hoverboard);
			if (!flag)
			{
				if (z == _lastZ && _game.IsInGame.Value)
				{
					if (_killSwitchUpdates > 0)
					{
						_killSwitchUpdates--;
					}
					else if (!_game.IsPaused && !_game.isDead && !flag2 && z > 10f)
					{
						KillSwitchOn();
					}
				}
				else if (_killSwitchUpdates != 10)
				{
					_killSwitchUpdates = 10;
				}
			}
			_lastZ = z;
		}

		public void SetCharacterModelLocalRotation(Quaternion rotation)
		{
			_characterModel.transform.localRotation = rotation;
		}

		public Quaternion GetCharacterModelLocalRotation()
		{
			return _characterModel.transform.localRotation;
		}

		public void ResetCharacterModelLocalRotation()
		{
			_characterModel.transform.localRotation = Quaternion.identity;
		}

		public void Reset()
		{
			IsVisibleShadow = true;
			ResetCharacterModelLocalRotation();
			CurrentStumbleState = StumbleState.Standard;
			TrackIndexCurrent = _initialTrackIndex;
			_trackIndexTarget = _initialTrackIndex;
			x = Route.GetTrackX(TrackIndexCurrent);
			_trackIndexPosition = TrackIndexCurrent;
			z = 0f;
			_trackMovement = 0;
			_trackMovementNext = 0;
			_ignoredMovement = 0;
			_squeezeCollider.Clear();
			CharacterController.transform.position = Route.GetPosition(x, z) + Vector3.up * 5f;
			CharacterController.Move(-5f * Vector3.up);
			verticalSpeed = 0f;
			_superSneakersJump = null;
			JumpHeight = jumpHeightNormal;
			inAirJump = false;
			IsJumping = false;
			_isRolling = false;
			IsInLipFlight = false;
			_startedJumpFromGround = false;
			_jumpUpperCollision = false;
			_jumpUpperCollisionEvaded = true;
			LastGroundedY = 0f;
			__isInLipFlight = false;
			subwayColliders.Clear();
			_isInsideSubway = false;
		}

		public void InitForRun()
		{
			_followingGuard.Restart(true);
			StartStumble();
			sameLaneTimeStamp = Time.time;
		}

		public void Revive()
		{
			_characterRendering.ResetTeleportFx();
			if (this.OnRevive != null)
			{
				this.OnRevive();
			}
			if (_isStumbling)
			{
				StopStumble();
			}
			IsJumping = true;
			_isFalling = false;
			verticalSpeed = CalculateJumpVerticalSpeed(15f);
			_superSneakersJump = null;
			if (_jumpUpperCollision)
			{
				float num = CharacterController.bounds.min.y - _jumpUpperCollisionColliderMinY;
				if (num < 0f)
				{
					CharacterController.Move(num * Vector3.up);
				}
			}
			_jumpUpperCollision = false;
			_jumpUpperCollisionEvaded = true;
		}

		public bool IsDescending()
		{
			return CharacterController.velocity.y < 0f;
		}

		public void CreateExplosionAtCharactersFeet()
		{
			Vector3 positionVector = new Vector3(0f, 0f, -7f);
			RouteScoreChangeExplosion routeScoreChangeExplosion = RouteScoreChangeExplosion.CreateAtPosition(positionVector);
			HierarchyUtility.Reparent(routeScoreChangeExplosion.gameObject.transform, _characterModel.GetHoverboardGameObject().transform.parent);
		}

		public void ChangeTrackLeft1()
		{
			ChangeTrackBy(-1);
		}

		public void ChangeTrackLeft2()
		{
			ChangeTrackBy(-1);
		}

		public void ChangeTrackRight1()
		{
			ChangeTrackBy(1);
		}

		public void ChangeTrackRight2()
		{
			ChangeTrackBy(1);
		}

		public void ChangeTrackCenter()
		{
			if (TrackIndexCurrent == 2)
			{
				ChangeTrackLeft1();
			}
			else if (TrackIndexCurrent == 0)
			{
				ChangeTrackRight1();
			}
		}

		public void ChangeTrackBy(int trackDelta)
		{
			if (IsTeleboard)
			{
				ChangeTrackBy(trackDelta, 20f / Game.Instance.CurrentSpeed);
			}
			else
			{
				ChangeTrackBy(trackDelta, 30f / Game.Instance.CurrentSpeed);
			}
		}

		private void ChangeTrackTo(int newTrackIndex)
		{
			int trackDelta = newTrackIndex - TrackIndexCurrent;
			ChangeTrackBy(trackDelta);
		}

		public void ChangeTrackBy(int trackDelta, float duration)
		{
			MissionsManager.Instance.PlayerDidThis(MissionTarget.StayInOneLane, (int)(Time.time - sameLaneTimeStamp));
			MissionsManager.Instance.RemoveProgressForThis(MissionTarget.StayInOneLane);
			sameLaneTimeStamp = Time.time;
			if (_ignoredMovement == trackDelta)
			{
				return;
			}
			if (_trackMovement != trackDelta)
			{
				ForceChangeTrack(trackDelta, duration);
				if (IsTeleboard && !_game.IsInPogostickMode && !_game.IsInJetpackMode)
				{
					switch (trackDelta)
					{
					case 1:
						Teleboard(new Vector3(20f, 0f, 1f));
						break;
					case -1:
						Teleboard(new Vector3(-20f, 0f, 1f));
						break;
					}
				}
			}
			else
			{
				_trackMovementNext = trackDelta;
			}
		}

		public void ForceChangeTrack(int movement, float duration)
		{
			StopAllCoroutines();
			StartCoroutine(ChangeTrackCoroutine(movement, duration));
		}

		public void SetLastCheckpointTime(float t)
		{
			_lastCheckpointTime = t;
		}

		public void SetBackToCheckPoint(float zoomTime)
		{
			float lastCheckpointTime = _lastCheckpointTime;
			TrackIndexCurrent = _initialTrackIndex;
			_trackIndexTarget = _initialTrackIndex;
			float newX = Route.GetTrackX(TrackIndexCurrent);
			_trackIndexPosition = TrackIndexCurrent;
			_trackMovement = 0;
			_trackMovementNext = 0;
			_ignoredMovement = 0;
			StartCoroutine(MoveCharacterToPosition(newX, lastCheckpointTime, zoomTime));
		}

		public void ForceLeaveSubway()
		{
			subwayColliders.Clear();
			_isInsideSubway = false;
		}

		public float GetTrackX()
		{
			return Route.GetTrackX(TrackIndexCurrent);
		}

		public void DebugSuperJump()
		{
			float jumpHeight = JumpHeight;
			JumpHeight = 100f;
			Jump();
			JumpHeight = jumpHeight;
		}

		public void JumpAdvanced(float jumpHeight, bool willPlaySound = true, bool willPlayAnimation = true)
		{
			verticalSpeed = CalculateJumpVerticalSpeed(jumpHeight);
			if (_isRolling)
			{
				ExpandColliders();
			}
			IsJumping = true;
			_isFalling = false;
			IsGrounded.Value = false;
			if (willPlayAnimation)
			{
				NotifyOnJump(jumpHeight, willPlaySound);
			}
			StartCoroutine(ToggleDustWithDelay(0.5f));
		}

		private IEnumerator ToggleDustWithDelay(float delay)
		{
			yield return new WaitForSeconds(delay);
			if (OnToggleDust != null)
			{
				OnToggleDust(false);
			}
			_longMagnet.Deactivate();
			yield return null;
		}

		public void Jump()
		{
			bool flag = !IsJumping && verticalSpeed <= 0f && verticalSpeed > _verticalSpeed_jumpTolerance;
			bool flag2 = (flag || SetPieceForcedForgivingJump) && Time.timeSinceLevelLoad - SetPieceForgivingJumpTime < 0.15f && !IsGrounded.Value;
			SetPieceForcedForgivingJump = false;
			if (flag2 && OnSetPieceForgivingJump != null)
			{
				OnSetPieceForgivingJump();
			}
			OnSetPieceForgivingJump = null;
			if (_characterController.isGrounded || (flag && !_runningState.transitionFromHeight) || flag2)
			{
				if (IsJumping && _jumpUpperCollisionEvaded)
				{
					_jumpUpperCollision = false;
				}
				if (_isRolling)
				{
					ExpandColliders();
				}
				_glideTimeLeft = 0f;
				_vTolEnded = false;
				_willSecondJump = true;
				IsJumping = true;
				_isFalling = false;
				IsGrounded.Value = false;
				if (IsJumpingHigher)
				{
					Vector3 position = base.transform.position;
					jumpHeightSuperSneakers = _originaljumpHeightSuperSneakers;
					SuperSneakersJump value = default(SuperSneakersJump);
					value.z_start = position.z;
					value.z_length = JumpLength(_game.CurrentSpeed, jumpHeightSuperSneakers) * superSneakersJumpApexRatio;
					value.z_end = value.z_start + value.z_length;
					value.y_start = position.y;
					_superSneakersJump = value;
					verticalSpeed = 0f;
				}
				else
				{
					verticalSpeed = CalculateJumpVerticalSpeed((!flag2) ? JumpHeight : SetPieceForgivingJumpHeight);
				}
				NotifyOnJump((!IsJumpingHigher) ? jumpHeightNormal : jumpHeightSuperSneakers, false);
				_isTucked = false;
				if (IsRunningOnGround())
				{
					_startedJumpFromGround = true;
					_trainJump = false;
					_trainJumpSampleZ = z + _trainJumpSampleLength;
				}
			}
			else if (AllowDoubleJump())
			{
				if (IsJumping && _jumpUpperCollisionEvaded)
				{
					_jumpUpperCollision = false;
				}
				if (_isRolling)
				{
					ExpandColliders();
				}
				_glideTimeLeft = 0f;
				_vTolEnded = false;
				_willSecondJump = false;
				IsJumping = true;
				_isFalling = false;
				IsGrounded.Value = false;
				NotifyOnDoubleJump();
				_isTucked = false;
				if (IsJumpingHigher)
				{
					Vector3 position2 = base.transform.position;
					jumpHeightSuperSneakers = 18f;
					SuperSneakersJump value2 = default(SuperSneakersJump);
					value2.z_start = position2.z;
					value2.z_length = JumpLength(_game.CurrentSpeed, jumpHeightSuperSneakers) * superSneakersJumpApexRatio;
					value2.z_end = value2.z_start + value2.z_length;
					value2.y_start = position2.y;
					_superSneakersJump = value2;
					verticalSpeed = 0f;
				}
				else
				{
					verticalSpeed = CalculateJumpVerticalSpeed(JumpHeight);
				}
				if (IsRunningOnGround())
				{
					_startedJumpFromGround = true;
					_trainJump = false;
					_trainJumpSampleZ = z + _trainJumpSampleLength;
				}
			}
			else if (verticalSpeed < 0f)
			{
				inAirJump = true;
			}
		}

		public void CheckInAirJump()
		{
			if (CharacterController.isGrounded && inAirJump)
			{
				Jump();
				inAirJump = false;
			}
		}

		private void Teleboard(Vector3 offset)
		{
			float duration = 17f / _game.CurrentSpeed;
			if (this.OnTeleboardStart != null)
			{
				this.OnTeleboardStart(duration, offset, _game.CurrentSpeed);
			}
		}

		public void Roll()
		{
			if (!_isRolling)
			{
				_isTucked = false;
				_glideTimeLeft = _glideTime;
				SuperSneakersJump? superSneakersJump = _superSneakersJump;
				if (superSneakersJump.HasValue)
				{
					_superSneakersJump = null;
				}
				_squeezeCollider.Add(this);
				if (!_runningState.transitionFromHeight)
				{
					verticalSpeed = 0f - CalculateJumpVerticalSpeed(JumpHeight);
				}
				else
				{
					verticalSpeed = -250f;
				}
				_isRolling = true;
				inAirJump = false;
				NotifyOnRoll();
			}
		}

		public void EnterRoute()
		{
			RaiseOnEnterRoute();
		}

		public void EnterRouteEnd()
		{
			RaiseOnEnterRouteEnd();
		}

		public void ExitRoute()
		{
			RaiseExitRoute();
		}

		public void ApplyGravity()
		{
			if (verticalSpeed < 0f && CharacterController.isGrounded)
			{
				if (_startedJumpFromGround && _trainJump && IsRunningOnGround())
				{
					NotifyOnJumpOverTrain();
				}
				if (_runningState.currentRunPosition != RunningState.RunPositions.air)
				{
					_startedJumpFromGround = false;
				}
				IsGrounded.Value = true;
				if (IsJumping || _isFalling)
				{
					_jumpUpperCollision = false;
					_jumpUpperCollisionEvaded = true;
					IsJumping = false;
					_isFalling = false;
					_isTucked = false;
					NotifyOnLanding();
				}
				verticalSpeed = 0f;
			}
			else if (_startedJumpFromGround && _trainJumpSampleZ < z)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(new Ray(base.transform.position, -Vector3.up), out hitInfo) && (hitInfo.collider.CompareTag("HitMovingTrain") || hitInfo.collider.CompareTag("HitTrain")))
				{
					_trainJump = true;
				}
				_trainJumpSampleZ += _trainJumpSampleLength;
			}
			if (IsFalling && IsGliderboard)
			{
				if (_glideTimeLeft < _glideTime)
				{
					verticalSpeed = gliderGravity * _glideVerticalSpeed.Evaluate(_glideTimeLeft / _glideTime);
					_glideTimeLeft += Time.deltaTime;
				}
				else
				{
					verticalSpeed -= gliderGravity * Time.deltaTime;
				}
			}
			else if (IsFalling && IsVTol)
			{
				if (_glideTimeLeft < _glideTime)
				{
					verticalSpeed = 0f;
					_glideTimeLeft += Time.deltaTime;
				}
				else
				{
					if (!_vTolEnded)
					{
						if (this.OnVTolEnd != null)
						{
							this.OnVTolEnd();
						}
						_vTolEnded = true;
					}
					verticalSpeed -= gravity * Time.deltaTime;
				}
			}
			else
			{
				verticalSpeed -= gravity * Time.deltaTime;
			}
			if (!CharacterController.isGrounded && !_isFalling && verticalSpeed < verticalFallSpeedLimit && !_isRolling)
			{
				_isFalling = true;
				_isTucked = false;
				NotifyOnHangtime();
				IsGrounded.Value = false;
			}
		}

		public void MoveWithGravity()
		{
			if (CharacterController.enabled)
			{
				verticalSpeed -= gravity * Time.deltaTime;
				if (verticalSpeed > 0f)
				{
					verticalSpeed = 0f;
				}
				Vector3 motion = verticalSpeed * Time.deltaTime * Vector3.up;
				CharacterController.Move(motion);
			}
		}

		public void MoveForward()
		{
			Vector3 position = base.transform.position;
			float num = z + _game.CurrentSpeed * Time.deltaTime;
			Vector3 vector = Vector3.zero;
			bool flag = true;
			if (IsJumping && _jumpUpperCollision)
			{
				flag = false;
				if (!_jumpUpperCollisionEvaded && _jumpUpperCollisionColliderMinY < CharacterTrigger.bounds.max.y)
				{
					if (0f <= verticalSpeed)
					{
						vector = (0f - gravity) * Time.deltaTime * Time.deltaTime * Vector3.up;
					}
				}
				else
				{
					vector = Vector3.zero;
					_jumpUpperCollisionEvaded = true;
				}
			}
			if (verticalSpeed < 0f || flag)
			{
				vector = verticalSpeed * Time.deltaTime * Vector3.up;
			}
			if (IsJumping && _superSneakersJump.HasValue)
			{
				SuperSneakersJump value = _superSneakersJump.Value;
				if (z < value.z_end)
				{
					if (flag)
					{
						float num2 = superSneakersJumpCurve.Evaluate((num - value.z_start) / value.z_length) * jumpHeightSuperSneakers + value.y_start;
						float num3 = num2 - position.y;
						vector = Vector3.up * num3;
					}
					else
					{
						vector = Vector3.zero;
					}
				}
				else
				{
					_superSneakersJump = null;
					verticalSpeed = 0f;
					vector = Vector3.zero;
				}
			}
			Vector3 position2 = Route.GetPosition(x, num);
			Vector3 vector2 = new Vector3(position.x, 0f, position.z);
			Vector3 vector3 = position2 - vector2;
			if (CharacterController.enabled)
			{
				CharacterController.Move(vector + vector3);
			}
			else
			{
				CharacterController.transform.position = CharacterController.transform.position + vector3;
			}
			z = base.transform.position.z;
			if (CharacterController.isGrounded)
			{
				LastGroundedY = position.y;
			}
			_movedSinceLastFixedUpdate = true;
		}

		public void EndRoll()
		{
			ExpandColliders();
			_isRolling = false;
		}

		public float CalculateJumpVerticalSpeed(float jumpHeight)
		{
			if (jumpHeight < 0f)
			{
				SDebug.LogError("JumpHeight cannot be negative!", base.gameObject);
			}
			return Mathf.Sqrt(2f * jumpHeight * gravity);
		}

		public float CalculateJumpVerticalSpeed()
		{
			return CalculateJumpVerticalSpeed(JumpHeight);
		}

		public float JumpLength(float speed, float jumpHeight)
		{
			return speed * 2f * CalculateJumpVerticalSpeed(jumpHeight) / gravity;
		}

		public void StopStumble()
		{
			_followingGuard.ResetCatchUp();
			_isStumbling = false;
		}

		public void TimeOut()
		{
			NotifyCriticalHit();
		}

		private IEnumerator ChangeTrackCoroutine(int move, float duration)
		{
			if (_ignoredMovement == move)
			{
				yield break;
			}
			_trackMovement = move;
			_trackMovementNext = 0;
			int newTrackIndex = _trackIndexTarget + move;
			float trackChangeIndexDistance = Mathf.Abs((float)newTrackIndex - _trackIndexPosition);
			float trackIndexPositionBegin = _trackIndexPosition;
			float startX = x;
			float endX = Route.GetTrackX(newTrackIndex);
			float dir = Mathf.Sign(newTrackIndex - _trackIndexTarget);
			float startRotation = _characterRotation;
			OnChangeTrackDirection trackChangeDir = ((move >= 0) ? OnChangeTrackDirection.Right : OnChangeTrackDirection.Left);
			if (newTrackIndex < 0)
			{
				if (_stumbleState == StumbleState.Standard)
				{
					HandleStumble(StumbleType.Side, StumbleHorizontalHit.Left, StumbleVerticalHit.Middle, "side");
				}
				else if (_stumbleState == StumbleState.Safe)
				{
					RequestSafeStumble(StumbleType.Side, (move <= 0) ? StumbleHorizontalHit.Right : StumbleHorizontalHit.Left, StumbleVerticalHit.Middle, "setpiece_side");
				}
				yield break;
			}
			if (newTrackIndex >= 3)
			{
				if (_stumbleState == StumbleState.Standard)
				{
					HandleStumble(StumbleType.Side, StumbleHorizontalHit.Right, StumbleVerticalHit.Middle, "side");
				}
				else if (_stumbleState == StumbleState.Safe)
				{
					RequestSafeStumble(StumbleType.Side, (move <= 0) ? StumbleHorizontalHit.Right : StumbleHorizontalHit.Left, StumbleVerticalHit.Middle, "setpiece_side");
				}
				yield break;
			}
			if (this.OnChangeTrack != null)
			{
				this.OnChangeTrack(trackChangeDir);
			}
			_trackIndexTarget = newTrackIndex;
			yield return StartCoroutine(pTween.To(trackChangeIndexDistance * duration, delegate(float t)
			{
				_trackIndexPosition = Mathf.Lerp(trackIndexPositionBegin, newTrackIndex, t);
				x = Mathf.Lerp(startX, endX, t);
				_characterRotation = pMath.Bell(t) * dir * CharacterAngle + Mathf.Lerp(startRotation, 0f, t);
				CharacterRoot.localRotation = Quaternion.Euler(0f, _characterRotation, 0f);
			}));
			if (move != _ignoredMovement)
			{
				_ignoredMovement = 0;
			}
			TrackIndexCurrent = newTrackIndex;
			_trackMovement = 0;
			if (_trackMovementNext != 0)
			{
				StartCoroutine(ChangeTrackCoroutine(_trackMovementNext, duration));
			}
		}

		private IEnumerator MoveCharacterToPosition(float newX, float newZ, float time)
		{
			float oldX = x;
			float oldZ = z;
			_game.CharacterState = null;
			ImmuneToCriticalHit = true;
			StopColliding = true;
			CharacterController.enabled = false;
			NotifyOnTutorialMoveBackToCheckPoint(time);
			float newX2 = default(float);
			float newZ2 = default(float);
			yield return StartCoroutine(pTween.To(time, delegate(float t)
			{
				x = Mathf.SmoothStep(oldX, newX2, t);
				z = Mathf.SmoothStep(oldZ, newZ2, t);
			}));
			ImmuneToCriticalHit = false;
			CharacterController.enabled = true;
			NotifyOnTutorialStartFromCheckPoint();
			StopColliding = false;
			_game.CharacterState = _game.RunningState;
		}

		private ObstacleType ObstacleTagToType(string tag)
		{
			switch (tag)
			{
			case "JumpTrain":
				return ObstacleType.JumpTrain;
			case "RollBarrier":
				return ObstacleType.RollBarrier;
			case "JumpBarrier":
				return ObstacleType.JumpBarrier;
			case "JumpHighBarrier":
				return ObstacleType.JumpHighBarrier;
			default:
				return ObstacleType.None;
			}
		}

		private void OnCharacterTriggerExit(Collider collider)
		{
			if (collider.CompareTag("Subway"))
			{
				if (subwayColliders.Contains(collider))
				{
					subwayColliders.Remove(collider);
					_isInsideSubway = subwayColliders.Count > 0;
				}
				return;
			}
			ObstacleType obstacleType = ObstacleTagToType(collider.tag);
			if (obstacleType == _lastObstacleTriggerType && _lastObstacleTriggerTrackIndex == TrackIndexCurrent && this.OnPassedObstacle != null)
			{
				this.OnPassedObstacle(obstacleType);
			}
			if (obstacleType == ObstacleType.RollBarrier && this.OnRollGuard != null)
			{
				this.OnRollGuard();
			}
		}

		private void OnCharacterTriggerEnter(Collider collider)
		{
			hitPoistionDistance = base.transform.position.z;
			if (!_game.IsInGame.Value)
			{
				return;
			}
			if (collider.CompareTag("Subway"))
			{
				subwayColliders.Add(collider);
				_isInsideSubway = subwayColliders.Count > 0;
				SubwayMaxY = collider.bounds.max.y - 3f;
			}
			else
			{
				if (StopColliding || collider.gameObject.layer == _layers.Unremovable)
				{
					return;
				}
				if (collider.gameObject.layer == Layers.Instance.Pickup)
				{
					PickupSpawnPoint2 component = collider.GetComponent<PickupSpawnPoint2>();
					if (component != null && component.CanTriggerCollisionWithCharacter)
					{
						component.TriggerCollisionWithCharacter(CharacterPickupParticleSystem);
					}
				}
				Coin component2 = collider.GetComponent<Coin>();
				if (component2 != null)
				{
					component2.Pickup(CharacterPickupParticleSystem);
				}
				if (collider.gameObject.layer == _layers.Default)
				{
					if (collider.isTrigger && CharacterController.isGrounded)
					{
						IsGrounded.Value = true;
					}
					if (collider.isTrigger)
					{
						ObstacleType obstacleType = ObstacleTagToType(collider.tag);
						if (obstacleType != ObstacleType.None)
						{
							_lastObstacleTriggerType = obstacleType;
							_lastObstacleTriggerTrackIndex = TrackIndexCurrent;
						}
					}
				}
				else if (collider.isTrigger)
				{
					if (collider.gameObject.layer == _layers.Hit)
					{
						if (collider.CompareTag("BushStumble"))
						{
							HandleStumble(StumbleType.Bush, StumbleHorizontalHit.Center, StumbleVerticalHit.Lower, collider.name);
						}
						else
						{
							HandleStumble(StumbleType.Normal, StumbleHorizontalHit.Center, StumbleVerticalHit.Middle, collider.name);
						}
					}
				}
				else
				{
					if (DebugSettings.IsAllowed && DebugSettings.CharacterInvincible)
					{
						return;
					}
					_lastHitTag = collider.tag;
					ImpactX obstacleImpactX = GetObstacleImpactX(collider);
					ImpactY characterImpactY = GetCharacterImpactY(collider);
					ImpactZ obstacleImpactZ = GetObstacleImpactZ(collider);
					float num = (collider.bounds.min.x + collider.bounds.max.x) / 2f;
					float num2 = base.transform.position.x;
					int num3 = ((num2 < num) ? 1 : ((num2 > num) ? (-1) : 0));
					bool flag = num3 == 0 || _trackMovement == num3;
					bool flag2 = CharacterTrigger.bounds.center.z < collider.bounds.min.z;
					bool flag3 = obstacleImpactZ == ImpactZ.Before && !flag2 && flag;
					bool jumpUpperCollision = _jumpUpperCollision;
					if (IsJumping && characterImpactY == ImpactY.Upper && !CharacterController.isGrounded)
					{
						_jumpUpperCollision = true;
						_jumpUpperCollisionEvaded = false;
						verticalSpeed = 0f;
						if (!jumpUpperCollision)
						{
							_jumpUpperCollisionColliderMinY = collider.bounds.min.y;
						}
					}
					if (obstacleImpactZ == ImpactZ.Middle || flag3)
					{
						if (_trackMovement != 0)
						{
							float duration = 0.5f;
							if (_game.IsRunningOnTutorialTrack)
							{
								duration = 0.2f;
							}
							ChangeTrackBy(-_trackMovement, duration);
						}
						switch (obstacleImpactX)
						{
						case ImpactX.Left:
							HandleStumble(StumbleType.Normal, StumbleHorizontalHit.Left, StumbleVerticalHit.Middle, collider.name);
							break;
						case ImpactX.Right:
							HandleStumble(StumbleType.Normal, StumbleHorizontalHit.Right, StumbleVerticalHit.Middle, collider.name);
							break;
						}
						return;
					}
					if (obstacleImpactX == ImpactX.Middle || _trackMovement == 0)
					{
						if (obstacleImpactZ != 0)
						{
							return;
						}
						if (characterImpactY == ImpactY.Lower)
						{
							if (!IsGliderboard)
							{
								verticalSpeed = CalculateJumpVerticalSpeed(8f);
							}
							else
							{
								verticalSpeed = CalculateJumpVerticalSpeed(1.5f);
							}
							if (!IsTeleboard)
							{
								HandleStumble(StumbleType.Normal, StumbleHorizontalHit.Center, StumbleVerticalHit.Lower, collider.name);
							}
							else
							{
								this.OnResetTeleportFX();
							}
							return;
						}
						if (collider.gameObject.CompareTag("HitMovingTrain"))
						{
							HitByTrainSequence();
							NotifyCriticalHit();
							return;
						}
						if (characterImpactY == ImpactY.Middle)
						{
							if (!IsTeleboard)
							{
								HandleStumble(StumbleType.Normal, StumbleHorizontalHit.Center, StumbleVerticalHit.Middle, collider.name);
							}
							else
							{
								this.OnResetTeleportFX();
							}
							NotifyCriticalHit();
							return;
						}
						bool flag4 = jumpUpperCollision && _jumpUpperCollisionColliderMinY <= collider.bounds.min.y;
						bool flag5 = EnteredColliderFromBelow(collider, jumpUpperCollision);
						if (!IsJumping || ((!_jumpUpperCollision || !flag5) && !flag4))
						{
							if (!IsTeleboard)
							{
								HandleStumble(StumbleType.Normal, StumbleHorizontalHit.Center, StumbleVerticalHit.Upper, collider.name);
							}
							else
							{
								this.OnResetTeleportFX();
							}
							NotifyCriticalHit();
						}
						return;
					}
					if (obstacleImpactZ == ImpactZ.Before && flag)
					{
						if (collider.gameObject.CompareTag("HitMovingTrain"))
						{
							HitByTrainSequence();
							NotifyCriticalHit();
						}
						else if (collider.gameObject.layer == _layers.HitBounceOnly)
						{
							if (!IsTeleboard)
							{
								HandleStumble(StumbleType.Normal, StumbleHorizontalHit.Center, StumbleVerticalHit.Lower, collider.name);
							}
						}
						else
						{
							ForceChangeTrack(-_trackMovement, 0.5f);
						}
					}
					else if (collider.gameObject.layer == _layers.HitBounceOnly)
					{
						ForceChangeTrack(-_trackMovement, 0.5f);
					}
					switch (obstacleImpactX)
					{
					case ImpactX.Left:
						if (!IsTeleboard)
						{
							HandleStumble(StumbleType.Normal, StumbleHorizontalHit.LeftCorner, StumbleVerticalHit.Middle, collider.name);
						}
						break;
					case ImpactX.Right:
						if (!IsTeleboard)
						{
							HandleStumble(StumbleType.Normal, StumbleHorizontalHit.RightCorner, StumbleVerticalHit.Middle, collider.name);
						}
						break;
					}
				}
			}
		}

		private bool EnteredColliderFromBelow(Collider collider, bool jumpUpperCollisionRepeated)
		{
			Bounds bounds = CharacterTrigger.bounds;
			Vector3 vector = bounds.max - 0.5f * new Vector3(bounds.size.x, 0f, bounds.size.z);
			Vector3 normalized = (collider.bounds.min - vector).normalized;
			Vector3 lhs = Vector3.Cross(normalized, Vector3.left);
			Vector3 vector2 = _posFixedUpdateLast - _posFixedUpdatePrevious;
			float num = Vector3.Dot(lhs, -vector2);
			return num < 0f;
		}

		private void HitByTrainSequence()
		{
			if (Hoverboard.isActive)
			{
				NotifyOnJumpIfHitByTrain();
			}
			else
			{
				NotifyOnHitByTrain();
			}
		}

		private ImpactX GetObstacleImpactX(Collider collider)
		{
			Bounds bounds = CharacterTrigger.bounds;
			Bounds bounds2 = collider.bounds;
			float num = Mathf.Max(bounds.min.x, bounds2.min.x);
			float num2 = Mathf.Min(bounds.max.x, bounds2.max.x);
			float num3 = (num + num2) * 0.5f;
			float num4 = num3 - bounds2.min.x;
			if ((double)num4 > (double)bounds2.size.x - (double)ColliderTrackWidth * 0.33)
			{
				return ImpactX.Right;
			}
			if ((double)num4 < (double)ColliderTrackWidth * 0.33)
			{
				return ImpactX.Left;
			}
			return ImpactX.Middle;
		}

		private ImpactZ GetObstacleImpactZ(Collider collider)
		{
			Vector3 position = base.transform.position;
			Bounds bounds = collider.bounds;
			if (position.z > bounds.max.z - ((!(bounds.max.z - bounds.min.z > 30f)) ? ((bounds.max.z - bounds.min.z) * 0.5f) : stumbleCornerTolerance))
			{
				return ImpactZ.After;
			}
			if (position.z < bounds.min.z + stumbleCornerTolerance)
			{
				return ImpactZ.Before;
			}
			return ImpactZ.Middle;
		}

		private ImpactY GetCharacterImpactY(Collider collider)
		{
			Bounds bounds = CharacterTrigger.bounds;
			Bounds bounds2 = collider.bounds;
			float num = Mathf.Max(bounds.min.y, bounds2.min.y);
			float num2 = Mathf.Min(bounds.max.y, bounds2.max.y);
			float num3 = (num + num2) * 0.5f;
			float num4 = (num3 - bounds.min.y) / bounds.size.y;
			if (num4 < 0.33f)
			{
				return ImpactY.Lower;
			}
			if (num4 < 0.66f)
			{
				return ImpactY.Middle;
			}
			return ImpactY.Upper;
		}

		private void KillSwitchOn()
		{
			_game.Die();
		}

		private bool AllowDoubleJump()
		{
			if (IsDoubleJumping && _willSecondJump)
			{
				return true;
			}
			return false;
		}

		private bool IsRunningFromTrain()
		{
			return _runningState.currentRunPosition == RunningState.RunPositions.train || _runningState.currentRunPosition == RunningState.RunPositions.movingTrain;
		}

		private bool IsRunningOnGround()
		{
			return _runningState.currentRunPosition == RunningState.RunPositions.ground;
		}

		private void ExpandColliders()
		{
			if (CharacterController.enabled)
			{
				CharacterController.Move(Vector3.up * 2f);
			}
			_squeezeCollider.Remove(this);
			if (CharacterController.enabled)
			{
				CharacterController.Move(Vector3.down * 2f);
			}
		}

		private void StartStumble(bool safeStumble = false)
		{
			_isStumbling = !safeStumble;
			if (!_game.IsRunningOnTutorialTrack)
			{
				_followingGuard.CatchUp();
			}
			_followingGuard.StartCoroutine(StumbleDecay());
		}

		private IEnumerator StumbleDecay()
		{
			yield return new WaitForSeconds(stumbleDecayTime);
			StopStumble();
		}

		public void RequestStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName)
		{
			HandleStumble(stumbleType, horizontalHit, verticalHit, colliderName);
		}

		public void RequestSafeStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName)
		{
			HandleStumble(stumbleType, horizontalHit, verticalHit, colliderName, true);
			_isStumbling = false;
		}

		private void HandleStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName, bool safeStumble = false)
		{
			if (!_game.IsInJetpackMode && !_game.IsInPogostickMode)
			{
				NotifyOnStumble(stumbleType, horizontalHit, verticalHit, colliderName, safeStumble);
				StartStumble(safeStumble);
			}
		}

		private IEnumerator LaneSwitchJump(Vector3 start, Vector3 end, float jumpHeight, float jumpsPerLaneSwitch)
		{
			bool hasLanded = false;
			bool jumpDone = false;
			NotifyOnJump(jumpHeight, false);
			while (!jumpDone)
			{
				Vector3 p = _characterController.transform.position;
				float z = p.z;
				float t = (z - start.z) / (end.z - start.z);
				float yt = t / jumpsPerLaneSwitch;
				float y = start.y + 4f * yt * (1f - yt) * jumpHeight;
				p.y = y;
				_characterController.transform.position = p;
				if (t >= 1f)
				{
					jumpDone = true;
				}
				if (!hasLanded && t >= 0.8f)
				{
					NotifyOnLanding();
					hasLanded = true;
				}
				yield return null;
			}
		}

		private void NotifyCriticalHit()
		{
			if (this.OnCriticalHit != null)
			{
				CriticalHitType type;
				switch (_lastHitTag)
				{
				case "HitTrain":
					type = CriticalHitType.Train;
					break;
				case "HitBarrier":
					type = CriticalHitType.Barrier;
					break;
				case "HitMovingTrain":
					type = CriticalHitType.MovingTrain;
					break;
				default:
					type = CriticalHitType.None;
					break;
				}
				this.OnCriticalHit(type);
			}
		}

		private void NotifyOnStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
		{
			if (this.OnStumble != null)
			{
				this.OnStumble(stumbleType, horizontalHit, verticalHit, colliderName, safeStumble);
			}
		}

		private void NotifyOnCriticalHit(CriticalHitType type)
		{
			if (this.OnCriticalHit != null)
			{
				this.OnCriticalHit(type);
			}
		}

		private void NotifyOnJump(float jumpHeight, bool willPlaySound)
		{
			if (this.OnJump != null)
			{
				this.OnJump(jumpHeight, willPlaySound);
			}
		}

		private void NotifyOnDoubleJump()
		{
			if (this.OnDoubleJump != null)
			{
				this.OnDoubleJump();
			}
		}

		private void NotifyOnJumpIfHitByTrain()
		{
			if (this.OnJumpIfHitByTrain != null)
			{
				this.OnJumpIfHitByTrain();
			}
		}

		public void NotifyOnLanding()
		{
			if (this.OnLanding != null)
			{
				this.OnLanding(this);
			}
		}

		private void NotifyOnHangtime()
		{
			if (this.OnHangtime != null)
			{
				this.OnHangtime();
			}
		}

		private void NotifyOnRoll()
		{
			if (this.OnRoll != null)
			{
				this.OnRoll();
			}
		}

		private void NotifyOnHitByTrain()
		{
			if (this.OnHitByTrain != null)
			{
				this.OnHitByTrain();
			}
		}

		private void NotifyOnChangeTrack(OnChangeTrackDirection direction)
		{
			if (this.OnChangeTrack != null)
			{
				this.OnChangeTrack(direction);
			}
		}

		private void NotifyOnTutorialMoveBackToCheckPoint(float duration)
		{
			if (this.OnTutorialMoveBackToCheckPoint != null)
			{
				this.OnTutorialMoveBackToCheckPoint(duration);
			}
		}

		private void NotifyOnTutorialStartFromCheckPoint()
		{
			if (this.OnTutorialStartFromCheckPoint != null)
			{
				this.OnTutorialStartFromCheckPoint();
			}
		}

		private void NotifyOnJumpOverTrain()
		{
			if (this.OnJumpOverTrain != null)
			{
				this.OnJumpOverTrain();
			}
		}

		public void ToggleDust(bool active)
		{
			RaiseOnToggleDust(active);
		}

		private void RaiseOnToggleDust(bool active)
		{
			if (OnToggleDust != null)
			{
				OnToggleDust(active);
			}
		}

		public void RaiseOnEnterRoute()
		{
			if (OnEnterRoute != null)
			{
				OnEnterRoute();
			}
		}

		public void RaiseOnEnterRouteEnd()
		{
			if (OnEnterRouteEnd != null)
			{
				OnEnterRouteEnd();
			}
		}

		private void RaiseExitRoute()
		{
			if (OnExitRoute != null)
			{
				OnExitRoute();
			}
		}

		private void IsGrounded_OnChange(bool value)
		{
			if (IsInLipFlight)
			{
				IsInLipFlight = false;
			}
		}

		private void RouteManager_OnRouteCreated(object sender, RouteManager.RouteCreatedEventArgs args)
		{
			AlternateRoute alternateRoute = args.Route as AlternateRoute;
			if (alternateRoute != null)
			{
				SubscribeToAlternateRoute(alternateRoute);
			}
		}

		private void SubscribeToAlternateRoute(AlternateRoute alternateRoute)
		{
			alternateRoute.OnCharacterEntryStarted += AlternateRoute_OnCharacterEntryStarted;
			alternateRoute.OnCharacterEntrySkipped += AlternateRoute_OnCharacterEntrySkipped;
			alternateRoute.OnCharacterEntered += AlternateRoute_OnCharacterEntered;
			alternateRoute.OnDestructing += AlternateRoute_OnDestructing;
		}

		private void AlternateRoute_OnCharacterEntryStarted(object sender, EventArgs args)
		{
		}

		private void AlternateRoute_OnDestructing(object sender, EventArgs args)
		{
			if (!UIScreenController.Instance.GetTopScreenName().Equals("IngameUI"))
			{
				ResetAfterRoute(true);
			}
			AlternateRoute alternateRoute = sender as AlternateRoute;
			if (alternateRoute != null)
			{
				alternateRoute.OnCharacterEntered -= AlternateRoute_OnCharacterEntered;
				alternateRoute.OnDestructing -= AlternateRoute_OnDestructing;
				alternateRoute.OnCharacterEntrySkipped -= AlternateRoute_OnCharacterEntrySkipped;
			}
		}

		private void AlternateRoute_OnCharacterEntered(object sender, EventArgs args)
		{
			_characterModel.IsVisibleShadow = false;
			CurrentStumbleState = StumbleState.Safe;
		}

		private void AlternateRoute_OnCharacterEntrySkipped(object sender, Route.CharacterEntrySkippedEventArgs args)
		{
			if (args.HasCharacterStartedEntryTransition)
			{
				StartCoroutine(ResetAfterRouteDelayed(false));
			}
		}

		private IEnumerator ResetAfterRouteDelayed(bool isRouteDestructing)
		{
			yield return null;
			ResetAfterRoute(isRouteDestructing);
		}

		public void ResetAfterRoute(bool isRouteDestructing)
		{
			if (OnRouteDone != null)
			{
				OnRouteDone(isRouteDestructing);
			}
			if (!_game.Modifiers.Hoverboard.isActive)
			{
				_characterModel.RemoveCurrentHoverboard();
			}
			if (!isRouteDestructing)
			{
				_game.Modifiers.Resume();
				_game.EnableEnemy();
			}
			else
			{
				_game.Modifiers.Reset();
			}
		}
	}
}
