using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common
{
	[RequireComponent(typeof(Collider))]
	public class CollisionNotifier : MonoBehaviour
	{
		private bool _initialized;

		private Collider _collider;

		public List<Collider> CollisionsEnterThisFrame = new List<Collider>();

		public List<Collider> CollisionsExitThisFrame = new List<Collider>();

		public Collider Collider
		{
			get
			{
				Initialize();
				return _collider;
			}
		}

		public event Action<Collider> TriggerEnter;

		public event Action<Collider> TriggerExit;

		private void Awake()
		{
			Initialize();
		}

		private void Initialize()
		{
			if (!_initialized)
			{
				_collider = GetComponent<Collider>();
				_initialized = true;
			}
		}

		private void OnTriggerEnter(Collider other)
		{
			CollisionsEnterThisFrame.Add(other);
			if (TriggerEnter != null)
			{
				TriggerEnter(other);
			}
		}

		private void OnTriggerExit(Collider other)
		{
			CollisionsExitThisFrame.Add(other);
			if (TriggerExit != null)
			{
				TriggerExit(other);
			}
		}

		public void ClearFrame()
		{
			CollisionsEnterThisFrame.Clear();
			CollisionsExitThisFrame.Clear();
		}
	}
}
