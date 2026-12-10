using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class Selector : MonoBehaviour
	{
		private bool _initialized;

		protected Transform _transform;

		public bool Initialized
		{
			get
			{
				return _initialized;
			}
		}

		[method: MethodImpl(32)]
		internal event Action<List<Selector>> PerformingSelection;

		protected virtual void Awake()
		{
			if (!_initialized)
			{
				Initialize();
			}
		}

		private void OnDisable()
		{
			for (int i = 0; i < _transform.childCount; i++)
			{
				if (_transform.GetChild(i) != null)
				{
					_transform.GetChild(i).gameObject.SetActive(false);
				}
			}
		}

		protected virtual void Start()
		{
		}

		protected virtual void Initialize()
		{
			_transform = base.transform;
			for (int i = 0; i < _transform.childCount; i++)
			{
				if (_transform.GetChild(i) != null)
				{
					_transform.GetChild(i).gameObject.SetActive(false);
				}
			}
			_initialized = true;
		}

		public virtual void PerformSelection(List<GameObject> objectsToVisit)
		{
			InitializeCheck();
		}

		public void PerformSelection(List<GameObject> objectsToVisit, List<Selector> subSelectors)
		{
			PerformSelection(objectsToVisit);
			if (this.PerformingSelection != null)
			{
				this.PerformingSelection(subSelectors);
			}
		}

		protected void InitializeCheck()
		{
			if (!_initialized)
			{
				Initialize();
			}
		}
	}
}
