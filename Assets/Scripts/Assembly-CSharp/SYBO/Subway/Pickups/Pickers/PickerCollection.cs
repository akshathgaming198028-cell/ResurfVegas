using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SYBO.Subway.Pickups.Pickers
{
	public class PickerCollection
	{
		private List<IPicker> _iPickerList;

		private PickupManager2 _pickupManager;

		[method: MethodImpl(32)]
		public event Action<PickerRemoveRequestEvent> OnPickerRemoveRequest;

		public PickerCollection(PickupManager2 pickupManager)
		{
			_pickupManager = pickupManager;
			_iPickerList = new List<IPicker>();
		}

		public void Add(IPicker iPicker)
		{
			if (!_iPickerList.Contains(iPicker))
			{
				_iPickerList.Add(iPicker);
				iPicker.OnRemoveRequest += _IPicker_OnRemoveRequest;
				iPicker.Add(_pickupManager);
			}
		}

		public int Count()
		{
			return _iPickerList.Count;
		}

		public bool HasPickerOfType<T>()
		{
			for (int i = 0; i < _iPickerList.Count; i++)
			{
				if (_iPickerList[i].GetType() == typeof(T))
				{
					return true;
				}
			}
			return false;
		}

		public IPicker GetItemAtIndex(int i)
		{
			return _iPickerList[i];
		}

		public void Remove(IPicker iPicker)
		{
			if (_iPickerList.Contains(iPicker))
			{
				iPicker.OnRemoveRequest -= _IPicker_OnRemoveRequest;
				_iPickerList.Remove(iPicker);
			}
		}

		public void DoUpdate()
		{
			_iPickerList.Sort((IPicker a, IPicker b) => b.ExecutionOrder.CompareTo(a.ExecutionOrder));
			bool flag = true;
			int num = _iPickerList.Count - 1;
			while (num >= 0 && _iPickerList[num].UpdatePicker())
			{
				num--;
			}
		}

		protected void _TriggerOnPickerRemove(PickerRemoveRequestEvent pickerRemoveRequestEvent)
		{
			if (this.OnPickerRemoveRequest != null)
			{
				this.OnPickerRemoveRequest(pickerRemoveRequestEvent);
			}
		}

		private void _IPicker_OnRemoveRequest(PickerRemoveRequestEvent pickerRemoveRequestEvent)
		{
			_TriggerOnPickerRemove(pickerRemoveRequestEvent);
		}
	}
}
