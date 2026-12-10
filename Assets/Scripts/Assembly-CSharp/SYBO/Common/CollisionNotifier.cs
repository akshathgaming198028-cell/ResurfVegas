using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

		[method: MethodImpl(32)]
		public event Action<Collider> TriggerEnter;

		[method: MethodImpl(32)]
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
			if (this.TriggerEnter != null)
			{
				this.TriggerEnter(other);
			}
		}

		private void OnTriggerExit(Collider other)
		{
			CollisionsExitThisFrame.Add(other);
			if (this.TriggerExit != null)
			{
				this.TriggerExit(other);
			}
		}

		public void ClearFrame()
		{
			CollisionsEnterThisFrame.Clear();
			CollisionsExitThisFrame.Clear();
		}
	}
}
