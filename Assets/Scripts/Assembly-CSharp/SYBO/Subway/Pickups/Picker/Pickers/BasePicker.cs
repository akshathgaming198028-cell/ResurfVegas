using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Utilities.Flags;
using SYBO.Subway.Pickups.Pickers;
using UnityEngine;

namespace SYBO.Subway.Pickups.Picker.Pickers
{
	public abstract class BasePicker : IPicker
	{
		protected PickupManager2 _pickupManager;

		protected PickerData2 _pickerData;

		public int ExecutionOrder
		{
			get
			{
				return _pickerData.ExecutionOrder;
			}
		}

		public float SpawnDistanceMinToPrevious
		{
			get
			{
				return _pickerData.SpawnDistanceMinToPrevious;
			}
		}

		public float ProbabilityToSpawn
		{
			get
			{
				return _pickerData.ProbabilityToSpawn;
			}
		}

		public string Name
		{
			get
			{
				return PickupManager2.ConvertPickerTypeToShortString(_pickerData.PickerType);
			}
		}

		[method: MethodImpl(32)]
		protected event Action<PickerRemoveRequestEvent> _OnRemoveRequest;

		event Action<PickerRemoveRequestEvent> IPicker.OnRemoveRequest
		{
			add
			{
				this._OnRemoveRequest = (Action<PickerRemoveRequestEvent>)Delegate.Combine(this._OnRemoveRequest, value);
			}
			remove
			{
				this._OnRemoveRequest = (Action<PickerRemoveRequestEvent>)Delegate.Remove(this._OnRemoveRequest, value);
			}
		}

		public BasePicker()
		{
		}

		public void Add(PickupManager2 pickupManager)
		{
		}

		public bool UpdatePicker()
		{
			return true;
		}

		protected void AddProtected(PickupManager2 pickupManager, PickerType pickerType)
		{
			_pickupManager = pickupManager;
			_pickerData = _pickupManager.GetPickerDataForPickerType(pickerType);
			if (_pickerData == null)
			{
				throw new UnityException(GetType().Name + ".pickerData must be not-null. Fix immediately");
			}
		}

		protected List<PickupSpawnPoint2> UpdatePickerProtected()
		{
			List<PickupSpawnPoint2> list = new List<PickupSpawnPoint2>();
			return MaybeChooseSpawnPoint();
		}

		protected List<PickupSpawnPoint2> MaybeChooseSpawnPoint()
		{
			List<PickupSpawnPoint2> list = new List<PickupSpawnPoint2>();
			PickupData2 pickupData = null;
			for (int i = 0; i < _pickupManager.PickupSpawnPointList.Count; i++)
			{
				PickupSpawnPoint2 pickupSpawnPoint = _pickupManager.PickupSpawnPointList[i];
				if (pickupSpawnPoint.IsAvailableForSpawning())
				{
					pickupData = ((pickupSpawnPoint.SpawnPointMode != SpawnPointMode.WillForcePickupType) ? MaybeChoosePickupDataForSpawnPoint(pickupSpawnPoint) : _pickupManager.GetPickupDataForPickupType(pickupSpawnPoint.ForceSpawnPickupType));
					if (pickupData != null)
					{
						pickupSpawnPoint.DoSpawnAPickup(pickupData, _pickerData);
						list.Add(pickupSpawnPoint);
					}
				}
			}
			return list;
		}

		private PickupData2 MaybeChoosePickupDataForSpawnPoint(PickupSpawnPoint2 pickupSpawnPoint)
		{
			PickupData2 result = null;
			float value = UnityEngine.Random.value;
			if (value < _pickerData.ProbabilityToSpawn)
			{
				List<PickupData2> list = new List<PickupData2>();
				if (_pickerData.IsCompatibleWithSpawnPoint(pickupSpawnPoint))
				{
					foreach (PickupData2 pickupData in _pickupManager._pickupDataList)
					{
						if (FlagsHelper.IsSet(_pickerData.PickupType, pickupData.PickupType) && pickupData.SpawnWeight > 0f && pickupData.PickupEnabledState == PickupEnabledState.Enabled && pickupData.IsCompatibleWithSpawnPoint(pickupSpawnPoint) && (!Globals.DEBUG_DISABLE_JETPACK || pickupData.PickupType != PickupType.JetPack))
						{
							list.Add(pickupData);
						}
					}
				}
				if (list.Count > 0)
				{
					result = ChoosePickupDataBasedUponWeight(list);
				}
			}
			return result;
		}

		protected PickupData2 ChoosePickupDataBasedUponWeight(List<PickupData2> pickupDataList)
		{
			PickupData2 result = null;
			float num = 0f;
			foreach (PickupData2 pickupData in pickupDataList)
			{
				num += pickupData.SpawnWeight;
			}
			float num2 = UnityEngine.Random.value * num;
			float num3 = 0f;
			foreach (PickupData2 pickupData2 in pickupDataList)
			{
				num3 += pickupData2.SpawnWeight;
				if (num2 <= num3)
				{
					result = pickupData2;
					break;
				}
			}
			return result;
		}

		protected void _TriggerOnRequestRemoval(PickerRemoveRequestEvent requestRemovalEvent)
		{
			if (this._OnRemoveRequest != null)
			{
				this._OnRemoveRequest(requestRemovalEvent);
			}
		}
	}
}
