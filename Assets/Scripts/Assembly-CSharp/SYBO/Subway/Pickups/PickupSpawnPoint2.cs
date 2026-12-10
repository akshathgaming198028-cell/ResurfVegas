using System.Runtime.CompilerServices;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Utilities;
using SYBO.Subway.Characters;
using SYBO.Subway.Pickups.Pickers;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Pickups
{
	[RequireComponent(typeof(SnapObject))]
	[RequireComponent(typeof(TrackObject))]
	[RequireComponent(typeof(Collider))]
	public class PickupSpawnPoint2 : MonoBehaviour
	{
		public delegate void OnPickupSpawnPointDelegate(PickupSpawnPoint2 pickupSpawnPoint);

		public delegate void OnPickupSpawnPointPickupDelegate(PickupSpawnPoint2 pickupSpawnPoint, PickerData2 pickerData2);

		private const string _PICKUP_SPAWN_POINT_PREFAB_RUNTIME_PATH = "Prefabs/Pickups/Refactored/PickupSpawnPoint";

		public const string PICKUP_SPAWN_POINT_PREFAB_EDITTIME_PATH = "Assets/Resources/Prefabs/Pickups/Refactored/PickupSpawnPoint.prefab";

		private PickupRotate _pickupRotate;

		[SerializeField]
		internal GameObject _pickupParent;

		[SerializeField]
		internal SpawnPointMode __spawnPointMode;

		private SpawnPointMode _spawnPointMode_Original;

		private bool _willIgnoreZPositionBeforeSpawn_Original;

		internal bool __willIgnoreZPositionBeforeSpawn;

		private PickupType _forceSpawnPickupType_Original;

		[SerializeField]
		internal PickupType __forceSpawnPickupType = PickupType.PogoStick;

		[HideInInspector]
		private SpawnPointState __spawnPointState;

		private SpawnPointDifficulty _spawnPointDifficulty_Original;

		[SerializeField]
		internal SpawnPointDifficulty _spawnPointDifficulty = SpawnPointDifficulty.Easy;

		private SpawnPointHeight _spawnPointHeight_Original;

		[SerializeField]
		internal SpawnPointHeight _spawnPointHeight = SpawnPointHeight.OnGround;

		private PickupData2 _pickupData;

		private GameObject _spawnedPickupIcon;

		private Collider _trigger;

		private TrackObject _trackObject;

		public SpawnPointMode SpawnPointMode
		{
			get
			{
				return __spawnPointMode;
			}
			internal set
			{
				__spawnPointMode = value;
			}
		}

		public bool WillIgnoreZPositionBeforeSpawn
		{
			get
			{
				return __willIgnoreZPositionBeforeSpawn;
			}
			internal set
			{
				__willIgnoreZPositionBeforeSpawn = value;
			}
		}

		public PickupType ForceSpawnPickupType
		{
			get
			{
				return __forceSpawnPickupType;
			}
			internal set
			{
				__forceSpawnPickupType = value;
			}
		}

		public SpawnPointState SpawnPointState
		{
			get
			{
				return __spawnPointState;
			}
			private set
			{
				if (__spawnPointState == SpawnPointState.Despawned)
				{
				}
				__spawnPointState = value;
			}
		}

		public SpawnPointDifficulty SpawnPointDifficulty
		{
			get
			{
				return _spawnPointDifficulty;
			}
		}

		public SpawnPointHeight SpawnPointHeight
		{
			get
			{
				return _spawnPointHeight;
			}
		}

		public bool CanTriggerCollisionWithCharacter
		{
			get
			{
				return SpawnPointState == SpawnPointState.Spawned;
			}
		}

		public Route ContainingRoute { get; private set; }

		public PickupData2 PickupData
		{
			get
			{
				return _pickupData;
			}
		}

		private bool _IsAvailableAsTrackObject
		{
			get
			{
				return _trackObject.Active;
			}
		}

		private bool _IsZPositionToWorldAcceptableBeforeSpawn
		{
			get
			{
				return base.gameObject != null && Game.ConvertUnityUnitsToGameMeters(base.transform.position.z - Character.Instance.z) > 0f;
			}
		}

		protected bool _IsZPositionToGameStartAcceptableBeforeSpawn
		{
			get
			{
				if (SingletonMonobehavior<PickupManager2>.Instance.SpawnDistanceMinToGameStart > 0f)
				{
					return Game.ConvertUnityUnitsToGameMeters(base.transform.position.z) >= SingletonMonobehavior<PickupManager2>.Instance.SpawnDistanceMinToGameStart;
				}
				return true;
			}
		}

		public GameObject SpawnedPickupIcon
		{
			get
			{
				return _spawnedPickupIcon;
			}
		}

		[method: MethodImpl(32)]
		public event OnPickupSpawnPointDelegate OnRegistered;

		[method: MethodImpl(32)]
		public event OnPickupSpawnPointDelegate OnDeregistered;

		[method: MethodImpl(32)]
		public event OnPickupSpawnPointDelegate OnPickupDespawned;

		[method: MethodImpl(32)]
		public event OnPickupSpawnPointDelegate OnPickupCollected;

		[method: MethodImpl(32)]
		public event OnPickupSpawnPointPickupDelegate OnPickupSpawned;

		private void SetSpawnPointDifficultyAndOriginalTo(SpawnPointDifficulty spawnPointDifficulty)
		{
			_spawnPointDifficulty = spawnPointDifficulty;
			_spawnPointDifficulty_Original = spawnPointDifficulty;
		}

		private void SetForceSpawnPickupTypeyAndOriginalTo(PickupType pickupType)
		{
			ForceSpawnPickupType = (_forceSpawnPickupType_Original = pickupType);
		}

		private void SetSpawnPointModeAndOriginalTo(SpawnPointMode spawnPointMode)
		{
			SpawnPointMode = (_spawnPointMode_Original = spawnPointMode);
		}

		private void SetWillIgnoreZPositionBeforeSpawnAndOriginalTo(bool willIgnoreZPositionBeforeSpawn)
		{
			WillIgnoreZPositionBeforeSpawn = (_willIgnoreZPositionBeforeSpawn_Original = willIgnoreZPositionBeforeSpawn);
		}

		public void SetContainingRoute()
		{
			ContainingRoute = GetComponentInParent<Route>();
		}

		public bool IsAvailableForSpawning(bool willShowDebugLog = false)
		{
			if (WillIgnoreZPositionBeforeSpawn)
			{
				return _IsAvailableForSpawning_State() && _IsAvailableAsTrackObject;
			}
			return _IsAvailableForSpawning_State(willShowDebugLog) && _IsAvailableAsTrackObject && _IsZPositionToWorldAcceptableBeforeSpawn && _IsZPositionToCharacterAcceptableBeforeSpawn(willShowDebugLog) && _IsZPositionToGameStartAcceptableBeforeSpawn;
		}

		private bool _IsAvailableForSpawning_State(bool willShowDebugLog = false)
		{
			if (!willShowDebugLog || !_IsAvailableForSpawning_State())
			{
			}
			return SpawnPointState == SpawnPointState.UnspawnedAndAvailable;
		}

		private bool _IsZPositionToCharacterAcceptableBeforeSpawn(bool willShowDebugLog = false)
		{
			if (PickupManager2.SpawnDistanceMinToCharacter > 0f)
			{
				if (base.transform.position.z >= Character.Instance.z)
				{
					if (willShowDebugLog)
					{
					}
					return Game.ConvertUnityUnitsToGameMeters(base.transform.position.z - Character.Instance.z) >= PickupManager2.SpawnDistanceMinToCharacter;
				}
				return false;
			}
			return true;
		}

		protected void Awake()
		{
			_trackObject = GetComponent<TrackObject>();
			_trackObject.OnActivate += TrackObject_OnActivate;
			_trackObject.OnDeactivate += TrackObject_OnDeactivate;
			_trigger = GetComponent<Collider>();
			_trigger.enabled = false;
			_spawnPointMode_Original = SpawnPointMode;
			_forceSpawnPickupType_Original = ForceSpawnPickupType;
			_spawnPointDifficulty_Original = _spawnPointDifficulty;
			_spawnPointHeight_Original = _spawnPointHeight;
			InitializeAllValues();
		}

		public void SetSpawnPointForced(PickupType pickupType, SpawnPointDifficulty spawnPointDifficulty, bool willOffsetYPosition, bool willIgnoreZPositionBeforeSpawn)
		{
			InitializeAllValues();
			SetWillIgnoreZPositionBeforeSpawnAndOriginalTo(willIgnoreZPositionBeforeSpawn);
			SetSpawnPointModeAndOriginalTo(SpawnPointMode.WillForcePickupType);
			SetForceSpawnPickupTypeyAndOriginalTo(pickupType);
			_trackObject.Activate();
		}

		public void DoRegister()
		{
			if (this.OnRegistered != null)
			{
				this.OnRegistered(this);
			}
		}

		public void DoDeregister()
		{
			DeactivateAndDespawnChild();
			if (this.OnDeregistered != null)
			{
				this.OnDeregistered(this);
			}
		}

		public void DoSpawnAPickup(PickupData2 pickupData, PickerData2 pickerData)
		{
			if (IsAvailableForSpawning())
			{
				_trigger.enabled = true;
				SpawnPointState = SpawnPointState.Spawned;
				_pickupData = pickupData;
				_spawnedPickupIcon = SingletonMonobehavior<PickupManager2>.Instance.Spawn(pickupData.PickupIconPrefab.transform, Vector3.zero, Quaternion.identity).gameObject;
				HierarchyUtility.Reparent(_spawnedPickupIcon.transform, _pickupParent.transform, Vector3.zero);
				_trackObject.Hack_PropagateActivationStateToChildrenImmediately();
				_pickupRotate = _spawnedPickupIcon.GetComponentInChildren<PickupRotate>(true);
				if (this.OnPickupSpawned != null)
				{
					this.OnPickupSpawned(this, pickerData);
				}
			}
		}

		private void InitializeAllValues()
		{
			DeactivateAndDespawnChild();
			SpawnPointState = SpawnPointState.UnspawnedAndAvailable;
			SpawnPointMode = _spawnPointMode_Original;
			ForceSpawnPickupType = _forceSpawnPickupType_Original;
			if (SpawnPointMode == SpawnPointMode.WillForcePickupType)
			{
				_willIgnoreZPositionBeforeSpawn_Original = true;
			}
			WillIgnoreZPositionBeforeSpawn = _willIgnoreZPositionBeforeSpawn_Original;
			_spawnPointDifficulty = _spawnPointDifficulty_Original;
			_spawnPointHeight = _spawnPointHeight_Original;
			_pickupData = null;
		}

		private void DeactivateAndDespawnChild()
		{
			DeactivateChild();
			DespawnChild();
		}

		private void DeactivateChild()
		{
			if (_spawnedPickupIcon != null)
			{
				_spawnedPickupIcon.GetComponent<TrackObject>().Deactivate();
			}
		}

		private void DespawnChild()
		{
			if (_spawnedPickupIcon != null)
			{
				SingletonMonobehavior<PickupManager2>.Instance.Despawn(_spawnedPickupIcon.transform);
				_spawnedPickupIcon = null;
			}
			SpawnPointState = SpawnPointState.Despawned;
			if (this.OnPickupDespawned != null)
			{
				this.OnPickupDespawned(this);
			}
		}

		public void DoMarkAsUnavailable()
		{
			if (SpawnPointState == SpawnPointState.UnspawnedAndAvailable)
			{
				SpawnPointState = SpawnPointState.UnspawnedAndUnavailable;
			}
			else
			{
				SDebug.LogError("New value not acceptable. Don't call method in this situation.");
			}
		}

		private void DebugLog(string message)
		{
			if (SingletonMonobehavior<PickupManager2>.IsInstantiated && !SingletonMonobehavior<PickupManager2>.Instance.WillDebugLogPickers)
			{
			}
		}

		private void TrackObject_OnActivate()
		{
			InitializeAllValues();
			if (SingletonMonobehavior<PickupManager2>.IsInstantiated)
			{
				SingletonMonobehavior<PickupManager2>.Instance.RegisterPickupSpawnPoint(this);
			}
		}

		private void TrackObject_OnDeactivate()
		{
			if (SingletonMonobehavior<PickupManager2>.IsInstantiated)
			{
				SingletonMonobehavior<PickupManager2>.Instance.DeregisterPickupSpawnPoint(this);
			}
		}

		public void TriggerCollisionWithCharacter(CharacterPickupParticles characterPickupParticles)
		{
			if (SpawnPointState != SpawnPointState.SpawnedAndCollected)
			{
				SpawnPointState = SpawnPointState.SpawnedAndCollected;
				_trigger.enabled = false;
				characterPickupParticles.PickedUpPowerUp();
				if (this.OnPickupCollected != null)
				{
					this.OnPickupCollected(this);
				}
				DeactivateAndDespawnChild();
			}
		}

		private void Update()
		{
			if (_pickupRotate != null && _pickupRotate.WillRotate)
			{
				_pickupRotate.PhasedRotate(Time.time);
			}
		}
	}
}
