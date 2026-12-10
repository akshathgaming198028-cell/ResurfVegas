using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Exceptions;
using SYBO.Common.Utilities;
using SYBO.Common.Utilities.Flags;
using SYBO.Components.Utilities;
using SYBO.Subway.Pickups.Picker.Pickers;
using SYBO.Subway.Pickups.Pickers;
using UnityEngine;

namespace SYBO.Subway.Pickups
{
	[SYBO.Common.Components.Singleton.PrefabPath("Prefabs/Managers/PickupManager")]
	public class PickupManager2 : SingletonMonobehavior<PickupManager2>
	{
		private enum ReasonToResetHistory
		{
			SESSION_STARTED = 0,
			GAME_STARTED = 1,
			RUN_STARTED = 2
		}

		public class PickupEventArgs : EventArgs
		{
			public readonly PickupSpawnPoint2 SpawnPoint;

			public readonly PickupData2 PickupData;

			public readonly SpawnPointMode SpawnPointMode;

			public PickupEventArgs(PickupSpawnPoint2 spawnPoint, PickupData2 pickupData, SpawnPointMode spawnPointMode)
			{
				SpawnPoint = spawnPoint;
				PickupData = pickupData;
				SpawnPointMode = spawnPointMode;
			}
		}

		public delegate void OnPickupSpawnPointDelegate(PickupSpawnPoint2 pickupSpawnPoint);

		private const int _PICKER_TYPE_SHORT_NAME_LENGTH = 8;

		private const int _PICKUP_TYPE_SHORT_NAME_LENGTH = 9;

		private const int _DELAY_BEFORE_UPDATING_PICKER_COLLECTION_COUNT_MAX = 60;

		[Tooltip("Show Gizmos in SceneView for PickupSpawnPoint - NOT USED")]
		[SerializeField]
		private bool _willShowPickupSpawnPointGizmos;

		[Tooltip("Show SDebug.Logs to Console")]
		[SerializeField]
		private bool _willDebugLogPickers;

		[Tooltip("Show SDebug.Logs to Console")]
		[SerializeField]
		private bool _willDebugLogPickupManager;

		[SerializeField]
		[Tooltip("Show SDebug.Logs to Console")]
		private bool _willDebugLogPickupData;

		[Tooltip("Show SDebug.Logs to Console")]
		[SerializeField]
		private bool _willDebugLogPickerData;

		[SerializeField]
		[Tooltip("Show SDebug.LogError to Console")]
		private bool _willDebugLogBadCollisions;

		[SerializeField]
		[Tooltip("True for production. Remove property for production")]
		private bool _willRewardUponPickupCollected;

		[SerializeField]
		internal GameObject _pickupSpawnPointPrefab;

		public static float SpawnDistanceMinToCharacter = 112.5f;

		[Tooltip("Spawning: Minimum distance between ex. CoinMagnet and the start of the game. 0 = Spawn more closely. 900 = spawn only further than the skyline plane.")]
		[Range(0f, 10000f)]
		[SerializeField]
		private float _spawnDistanceMinToGameStart = 360f;

		private Dictionary<int, float> _shortHistoryOfLastZPositionPerPickupTypeDictionary;

		private Dictionary<int, float> _shortHistoryOfLastZPositionPerPickerTypeDictionary;

		[SerializeField]
		[Tooltip("The list of all possible pickup items.")]
		internal List<PickupData2> _pickupDataList;

		[SerializeField]
		[Tooltip("The list of pickers which choose the items to spawn.")]
		public List<PickerData2> _pickerDataList;

		private List<PickupSpawnPoint2> _pickupSpawnPointList;

		internal PickerCollection _pickerCollection;

		private int _delayBeforeUpdatingPickerCollectionCount;

		public bool WillShowPickupSpawnPointGizmos
		{
			get
			{
				return _willShowPickupSpawnPointGizmos;
			}
		}

		public bool WillDebugLogPickers
		{
			get
			{
				return _willDebugLogPickers;
			}
		}

		public bool WillDebugLogPickupManager
		{
			get
			{
				return _willDebugLogPickupManager;
			}
		}

		public bool WillDebugLogPickupData
		{
			get
			{
				return _willDebugLogPickupData;
			}
		}

		public bool WillDebugLogPickerData
		{
			get
			{
				return _willDebugLogPickerData;
			}
		}

		public bool WillDebugLogBadCollisions
		{
			get
			{
				return _willDebugLogBadCollisions;
			}
		}

		public bool WillRewardUponPickupCollected
		{
			get
			{
				return _willRewardUponPickupCollected;
			}
		}

		public float SpawnDistanceMinToGameStart
		{
			get
			{
				return _spawnDistanceMinToGameStart;
			}
		}

		public Dictionary<int, float> ShortHistoryOfLastZPositionPerPickupTypeDictionary
		{
			get
			{
				return _shortHistoryOfLastZPositionPerPickupTypeDictionary;
			}
		}

		public Dictionary<int, float> ShortHistoryOfLastZPositionPerPickerTypeDictionary
		{
			get
			{
				return _shortHistoryOfLastZPositionPerPickerTypeDictionary;
			}
		}

		internal List<PickupSpawnPoint2> PickupSpawnPointList
		{
			get
			{
				return _pickupSpawnPointList;
			}
		}

		public PickerCollection PickerCollection
		{
			get
			{
				return _pickerCollection;
			}
		}

		[method: MethodImpl(32)]
		public event EventHandler<PickupEventArgs> OnPickupSpawned;

		[method: MethodImpl(32)]
		public event EventHandler<PickupEventArgs> OnPickupDespawned;

		[method: MethodImpl(32)]
		public event EventHandler<PickupEventArgs> OnPickupCollected;

		[method: MethodImpl(32)]
		public event OnPickupSpawnPointDelegate OnPickupSpawnPointRegistered;

		[method: MethodImpl(32)]
		public event OnPickupSpawnPointDelegate OnPickupSpawnPointDeregistered;

		[method: MethodImpl(32)]
		public event Action<PickerRemovedEvent> OnPickerRemoved;

		public bool HasShortHistoryOfLastZPositionForPickupType(PickupType pickupType)
		{
			return _shortHistoryOfLastZPositionPerPickupTypeDictionary != null && _shortHistoryOfLastZPositionPerPickupTypeDictionary.ContainsKey((int)pickupType);
		}

		public float GetShortHistoryOfLastZPositionForPickupType(PickupType pickupType)
		{
			return _shortHistoryOfLastZPositionPerPickupTypeDictionary[(int)pickupType];
		}

		public void SetShortHistoryOfLastZPositionForPickupType(PickupType pickupType, float value)
		{
			_shortHistoryOfLastZPositionPerPickupTypeDictionary[(int)pickupType] = value;
		}

		public void AddShortHistoryOfLastZPositionForPickupType(PickupType pickupType, float value)
		{
			_shortHistoryOfLastZPositionPerPickupTypeDictionary.Add((int)pickupType, value);
		}

		public static float GetCurrentTimestamp()
		{
			return Time.timeSinceLevelLoad;
		}

		public bool HasShortHistoryOfLastZPositionForPickerType(PickerType pickerType)
		{
			return _shortHistoryOfLastZPositionPerPickerTypeDictionary != null && _shortHistoryOfLastZPositionPerPickerTypeDictionary.ContainsKey((int)pickerType);
		}

		public float GetShortHistoryOfLastZPositionForPickerType(PickerType pickerType)
		{
			return _shortHistoryOfLastZPositionPerPickerTypeDictionary[(int)pickerType];
		}

		public void SetShortHistoryOfLastZPositionForPickerType(PickerType pickerType, float value)
		{
			_shortHistoryOfLastZPositionPerPickerTypeDictionary[(int)pickerType] = value;
		}

		public void AddShortHistoryOfLastZPositionForPickerType(PickerType pickerType, float value)
		{
			_shortHistoryOfLastZPositionPerPickerTypeDictionary.Add((int)pickerType, value);
		}

		public PickupData2 GetPickupDataForPickupType(PickupType pickupType)
		{
			if (_pickupDataList != null)
			{
				for (int i = 0; i < _pickupDataList.Count; i++)
				{
					if (_pickupDataList[i].PickupType == pickupType)
					{
						return _pickupDataList[i];
					}
				}
			}
			return null;
		}

		public bool HasPickupDataForPickupType(PickupType pickupType)
		{
			return GetPickupDataForPickupType(pickupType) != null;
		}

		internal PickerData2 GetPickerDataForPickerType(PickerType pickerType)
		{
			PickerData2 result = null;
			for (int i = 0; i < _pickerDataList.Count; i++)
			{
				PickerData2 pickerData = _pickerDataList[i];
				if (pickerData.PickerType == pickerType)
				{
					result = pickerData;
					break;
				}
			}
			return result;
		}

		protected void FixedUpdate()
		{
			if (Game.IsInstantiated && Game.Instance.IsInGame.Value && !Game.Instance.IsPaused)
			{
				CallPickerCollectionUpdate(false);
			}
		}

		private void CallPickerCollectionUpdate(bool willForceUpdate)
		{
			if (willForceUpdate)
			{
				_delayBeforeUpdatingPickerCollectionCount = 60;
			}
			if (++_delayBeforeUpdatingPickerCollectionCount < 60)
			{
				return;
			}
			_delayBeforeUpdatingPickerCollectionCount = 0;
			_pickerCollection.DoUpdate();
			foreach (PickupSpawnPoint2 pickupSpawnPoint in _pickupSpawnPointList)
			{
				if (pickupSpawnPoint.IsAvailableForSpawning())
				{
					pickupSpawnPoint.DoMarkAsUnavailable();
				}
			}
		}

		protected void OnDestroy()
		{
			if (_pickerCollection != null)
			{
				_pickerCollection.OnPickerRemoveRequest -= _PickerCollection_OnPickerRemoveRequest;
			}
		}

		private static int SortAfterAdd(PickupSpawnPoint2 pickupSpawnPoint1, PickupSpawnPoint2 pickupSpawnPoint2)
		{
			if (pickupSpawnPoint1 != null && pickupSpawnPoint2 != null)
			{
				return pickupSpawnPoint1.transform.position.z.CompareTo(pickupSpawnPoint2.transform.position.z);
			}
			return 0;
		}

		public static object ConvertPickupTypeFlagsToString(PickupType pickupType)
		{
			string empty = string.Empty;
			empty += "[";
			string text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.CoinMagnet) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.CoinMagnet)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.JetPack) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.JetPack)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.Key) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.Key)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.LetterHuntDaily) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.LetterHuntDaily)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.MultiplierScore2x) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.MultiplierScore2x)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.MysteryBox) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.MysteryBox)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.MysteryPowerup) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.MysteryBox)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.PogoStick) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.PogoStick)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.SuperMysteryBox) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.SuperMysteryBox)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.SuperSneakers) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.SuperSneakers)) + ",";
			text = empty;
			empty = text + ConvertPickupTypeToShortString(PickupType.TokenHunt) + "=" + ConvertBoolTo01String(FlagsHelper.IsSet(pickupType, PickupType.TokenHunt)) + ",";
			return empty + "]";
		}

		public static string ConvertPickupTypeToShortString(PickupType pickupType)
		{
			string text = string.Empty;
			switch (pickupType)
			{
			case PickupType.CoinMagnet:
				text = "CoinM";
				break;
			case PickupType.JetPack:
				text = "JetP";
				break;
			case PickupType.Key:
				text = "Key";
				break;
			case PickupType.LetterHuntDaily:
				text = "LettD";
				break;
			case PickupType.LetterHuntCharacter:
				text = "LettC";
				break;
			case PickupType.MultiplierScore2x:
				text = "Mult2x";
				break;
			case PickupType.MysteryBox:
				text = "MystB";
				break;
			case PickupType.MysteryPowerup:
				text = "MystP";
				break;
			case PickupType.PogoStick:
				text = "PogoSt";
				break;
			case PickupType.SuperMysteryBox:
				text = "SMystB";
				break;
			case PickupType.SuperSneakers:
				text = "SSneaks";
				break;
			case PickupType.TokenHunt:
				text = "TokenH";
				break;
			}
			if (text.Length > 9)
			{
				text = text.Substring(0, 9);
			}
			return text.PadRight(9, '_');
		}

		public static string ConvertPickerTypeToShortString(PickerType pickerType)
		{
			string text = string.Empty;
			switch (pickerType)
			{
			case PickerType.Default:
				text = "Default";
				break;
			case PickerType.LetterHuntDaily:
				text = "LetterHuntD";
				break;
			case PickerType.SuperMysteryBox:
				text = "SMBox";
				break;
			case PickerType.MysteryPowerUp:
				text = "MystPow";
				break;
			case PickerType.TokenHunt:
				text = "TokenHunt";
				break;
			case PickerType.XTest:
				text = "XTest";
				break;
			}
			if (text.Length > 8)
			{
				text = text.Substring(0, 8);
			}
			return text.PadRight(8, '_');
		}

		public static string ConvertBoolTo01String(bool b)
		{
			if (b)
			{
				return "1";
			}
			return "0";
		}

		public void CallPickerCollectionUpdate()
		{
			CallPickerCollectionUpdate(true);
		}

		public void RegisterPickupSpawnPoint(PickupSpawnPoint2 pickupSpawnPoint)
		{
			if (!_pickupSpawnPointList.Contains(pickupSpawnPoint))
			{
				pickupSpawnPoint.SetContainingRoute();
				_pickupSpawnPointList.Add(pickupSpawnPoint);
				_pickupSpawnPointList.Sort(SortAfterAdd);
				pickupSpawnPoint.OnPickupSpawned += _PickupSpawnPoint_OnPickupSpawned;
				pickupSpawnPoint.OnPickupCollected += _PickupSpawnPoint_OnPickupCollected;
				pickupSpawnPoint.OnPickupDespawned += _PickupSpawnPoint_OnPickupDespawned;
				pickupSpawnPoint.OnRegistered += _PickupSpawnPoint_OnRegistered;
				pickupSpawnPoint.OnDeregistered += _PickupSpawnPoint_OnDeregistered;
				pickupSpawnPoint.DoRegister();
			}
		}

		public void DeregisterPickupSpawnPoint(PickupSpawnPoint2 pickupSpawnPoint)
		{
			if (_pickupSpawnPointList.Contains(pickupSpawnPoint))
			{
				_pickupSpawnPointList.Remove(pickupSpawnPoint);
			}
			pickupSpawnPoint.DoDeregister();
		}

		public GameObject SpawnPickupSpawnPoint()
		{
			return Spawn(_pickupSpawnPointPrefab.transform, new Vector3(0f, 0f, 0f), Quaternion.identity);
		}

		public void Despawn(Transform transformToDespawn)
		{
			PoolManager.Despawn(transformToDespawn);
		}

		public bool IsSpawned(Transform transformToDespawn)
		{
			PooledInstanceData instanceData = PoolManager.GetInstanceData(transformToDespawn);
			return instanceData != null && instanceData.inUse;
		}

		public GameObject Spawn(Transform transformToSpawn, Vector3 position, Quaternion rotation)
		{
			return PoolManager.Spawn(transformToSpawn).gameObject;
		}

		private void _ResetShortHistoryOfLastZPositionForBoth(ReasonToResetHistory reasonToResetHistory)
		{
			_ResetShortHistoryOfLastZPositionPerPickupTypeDictionary(reasonToResetHistory);
			_ResetShortHistoryOfLastZPositionPerPickerTypeDictionary(reasonToResetHistory);
		}

		private void _ResetShortHistoryOfLastZPositionPerPickupTypeDictionary(ReasonToResetHistory reasonToResetHistory)
		{
			if (_shortHistoryOfLastZPositionPerPickupTypeDictionary == null)
			{
				_shortHistoryOfLastZPositionPerPickupTypeDictionary = new Dictionary<int, float>();
			}
			switch (reasonToResetHistory)
			{
			case ReasonToResetHistory.SESSION_STARTED:
			{
				foreach (PickupData2 pickupData in _pickupDataList)
				{
					if (pickupData.SpawnDistanceMinToPreviousMode == SpawnDistanceMinToPreviousMode.ResetAtSessionStart)
					{
						if (HasShortHistoryOfLastZPositionForPickupType(pickupData.PickupType))
						{
							SetShortHistoryOfLastZPositionForPickupType(pickupData.PickupType, 0f);
						}
						else
						{
							AddShortHistoryOfLastZPositionForPickupType(pickupData.PickupType, 0f);
						}
					}
				}
				break;
			}
			case ReasonToResetHistory.RUN_STARTED:
			{
				foreach (PickupData2 pickupData2 in _pickupDataList)
				{
					if (pickupData2.SpawnDistanceMinToPreviousMode == SpawnDistanceMinToPreviousMode.ResetAtRunStart)
					{
						if (HasShortHistoryOfLastZPositionForPickupType(pickupData2.PickupType))
						{
							SetShortHistoryOfLastZPositionForPickupType(pickupData2.PickupType, 0f);
						}
						else
						{
							AddShortHistoryOfLastZPositionForPickupType(pickupData2.PickupType, 0f);
						}
					}
				}
				break;
			}
			}
		}

		private void _ResetShortHistoryOfLastZPositionPerPickerTypeDictionary(ReasonToResetHistory reasonToResetHistory)
		{
			if (_shortHistoryOfLastZPositionPerPickerTypeDictionary == null)
			{
				_shortHistoryOfLastZPositionPerPickerTypeDictionary = new Dictionary<int, float>();
			}
			switch (reasonToResetHistory)
			{
			case ReasonToResetHistory.SESSION_STARTED:
			{
				foreach (PickerData2 pickerData in _pickerDataList)
				{
					if (pickerData.SpawnDistanceMinToPreviousMode == SpawnDistanceMinToPreviousMode.ResetAtSessionStart)
					{
						if (HasShortHistoryOfLastZPositionForPickerType(pickerData.PickerType))
						{
							SetShortHistoryOfLastZPositionForPickerType(pickerData.PickerType, 0f);
						}
						else
						{
							AddShortHistoryOfLastZPositionForPickerType(pickerData.PickerType, 0f);
						}
					}
				}
				break;
			}
			case ReasonToResetHistory.RUN_STARTED:
			{
				foreach (PickerData2 pickerData2 in _pickerDataList)
				{
					if (pickerData2.SpawnDistanceMinToPreviousMode == SpawnDistanceMinToPreviousMode.ResetAtRunStart)
					{
						if (HasShortHistoryOfLastZPositionForPickerType(pickerData2.PickerType))
						{
							SetShortHistoryOfLastZPositionForPickerType(pickerData2.PickerType, 0f);
						}
						else
						{
							AddShortHistoryOfLastZPositionForPickerType(pickerData2.PickerType, 0f);
						}
					}
				}
				break;
			}
			}
		}

		protected override void Initialize()
		{
			HierarchyUtility.ReparentByHierarchyPathType(base.transform, HierarchyPathType.DynamicManagers);
			_ResetShortHistoryOfLastZPositionForBoth(ReasonToResetHistory.SESSION_STARTED);
			_pickupSpawnPointList = new List<PickupSpawnPoint2>();
			_pickerCollection = new PickerCollection(this);
			_pickerCollection.OnPickerRemoveRequest += _PickerCollection_OnPickerRemoveRequest;
			foreach (PickerData2 pickerData in _pickerDataList)
			{
				if (pickerData.PickerEnabledState == PickerEnabledState.Enabled)
				{
					switch (pickerData.PickerType)
					{
					case PickerType.Default:
						_pickerCollection.Add(new DefaultPicker());
						break;
					case PickerType.LetterHuntDaily:
						_pickerCollection.Add(new LetterHuntDailyPicker());
						break;
					case PickerType.TokenHunt:
						_pickerCollection.Add(new TokenHuntPicker());
						break;
					case PickerType.SuperMysteryBox:
						_pickerCollection.Add(new SuperMysteryBoxPicker());
						break;
					case PickerType.MysteryPowerUp:
						_pickerCollection.Add(new MysteryPowerupPicker());
						break;
					case PickerType.XTest:
						_pickerCollection.Add(new XTestPicker());
						break;
					default:
						SwitchDefaultException.Throw(pickerData.PickerType.ToString());
						break;
					}
				}
			}
		}

		public void Game_OnGameStarted()
		{
			_ResetShortHistoryOfLastZPositionForBoth(ReasonToResetHistory.GAME_STARTED);
		}

		public void Game_OnRunStarted()
		{
			_ResetShortHistoryOfLastZPositionForBoth(ReasonToResetHistory.RUN_STARTED);
		}

		private void _PickerCollection_OnPickerRemoveRequest(PickerRemoveRequestEvent pickerRemoveRequestEvent)
		{
			_pickerCollection.Remove(pickerRemoveRequestEvent.IPicker);
			if (this.OnPickerRemoved != null)
			{
				this.OnPickerRemoved(new PickerRemovedEvent(pickerRemoveRequestEvent.IPicker));
			}
		}

		private void _PickupSpawnPoint_OnPickupSpawned(PickupSpawnPoint2 pickupSpawnPoint, PickerData2 pickerData)
		{
			if (pickupSpawnPoint.SpawnPointMode != SpawnPointMode.WillForcePickupType)
			{
				PickupType pickupType = pickupSpawnPoint.PickupData.PickupType;
				if (pickupSpawnPoint.PickupData.SpawnDistanceMinToPrevious > 0f)
				{
					if (_shortHistoryOfLastZPositionPerPickupTypeDictionary.ContainsKey((int)pickupType))
					{
						_shortHistoryOfLastZPositionPerPickupTypeDictionary.Remove((int)pickupType);
					}
					AddShortHistoryOfLastZPositionForPickupType(pickupType, pickupSpawnPoint.transform.position.z);
				}
				if (pickerData.SpawnDistanceMinToPrevious > 0f)
				{
					if (_shortHistoryOfLastZPositionPerPickerTypeDictionary.ContainsKey((int)pickerData.PickerType))
					{
						_shortHistoryOfLastZPositionPerPickerTypeDictionary.Remove((int)pickerData.PickerType);
					}
					AddShortHistoryOfLastZPositionForPickerType(pickerData.PickerType, pickupSpawnPoint.transform.position.z);
				}
			}
			if (this.OnPickupSpawned != null)
			{
				this.OnPickupSpawned(this, new PickupEventArgs(pickupSpawnPoint, pickupSpawnPoint.PickupData, pickupSpawnPoint.SpawnPointMode));
			}
		}

		private void _PickupSpawnPoint_OnPickupCollected(PickupSpawnPoint2 pickupSpawnPoint)
		{
			if (this.OnPickupCollected != null)
			{
				this.OnPickupCollected(this, new PickupEventArgs(pickupSpawnPoint, pickupSpawnPoint.PickupData, pickupSpawnPoint.SpawnPointMode));
			}
		}

		private void _PickupSpawnPoint_OnPickupDespawned(PickupSpawnPoint2 pickupSpawnPoint)
		{
			if (this.OnPickupDespawned != null)
			{
				this.OnPickupDespawned(this, new PickupEventArgs(pickupSpawnPoint, pickupSpawnPoint.PickupData, pickupSpawnPoint.SpawnPointMode));
			}
		}

		private void _PickupSpawnPoint_OnRegistered(PickupSpawnPoint2 pickupSpawnPoint)
		{
			if (pickupSpawnPoint.SpawnPointMode == SpawnPointMode.WillForcePickupType)
			{
			}
			if (this.OnPickupSpawnPointRegistered != null)
			{
				this.OnPickupSpawnPointRegistered(pickupSpawnPoint);
			}
		}

		private void _PickupSpawnPoint_OnDeregistered(PickupSpawnPoint2 pickupSpawnPoint)
		{
			if (pickupSpawnPoint.SpawnPointMode == SpawnPointMode.WillForcePickupType)
			{
			}
			pickupSpawnPoint.OnPickupSpawned -= _PickupSpawnPoint_OnPickupSpawned;
			pickupSpawnPoint.OnPickupCollected -= _PickupSpawnPoint_OnPickupCollected;
			pickupSpawnPoint.OnPickupDespawned -= _PickupSpawnPoint_OnPickupDespawned;
			pickupSpawnPoint.OnRegistered -= _PickupSpawnPoint_OnRegistered;
			pickupSpawnPoint.OnDeregistered -= _PickupSpawnPoint_OnDeregistered;
			if (this.OnPickupSpawnPointDeregistered != null)
			{
				this.OnPickupSpawnPointDeregistered(pickupSpawnPoint);
			}
		}
	}
}
