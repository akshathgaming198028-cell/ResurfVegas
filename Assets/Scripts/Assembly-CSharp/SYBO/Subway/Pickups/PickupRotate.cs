using System;
using UnityEngine;

namespace SYBO.Subway.Pickups
{
	public class PickupRotate : MonoBehaviour
	{
		public Transform target;

		public float speed = 180f;

		public float rotatePhase = 0.9f;

		private bool _willRotate = true;

		private float z;

		public bool WillRotate
		{
			get
			{
				return _willRotate;
			}
		}

		public void Awake()
		{
			TrackObject component = base.gameObject.GetComponent<TrackObject>();
			if (component != null)
			{
				component.OnActivate += TrackObject_OnActivate;
				component.OnDeactivate += TrackObject_OnDeactivate;
			}
			PickupController component2 = base.gameObject.GetComponent<PickupController>();
			if (component2 != null)
			{
				component2.OnActivate = (PickupController.OnActivateDelegate)Delegate.Combine(component2.OnActivate, new PickupController.OnActivateDelegate(PickupController_OnActivate));
			}
			VisibleObject componentInChildren = GetComponentInChildren<VisibleObject>();
			if (componentInChildren != null)
			{
				componentInChildren.OnVisibleChange = (VisibleObject.OnVisibleChangeDelegate)Delegate.Combine(componentInChildren.OnVisibleChange, new VisibleObject.OnVisibleChangeDelegate(VisibleObject_OnVisibleChange));
			}
			_willRotate = false;
		}

		protected void OnDestroy()
		{
			StopRotating();
		}

		public void PhasedRotate(float time)
		{
			target.localRotation = Quaternion.AngleAxis(time * speed + z * rotatePhase, Vector3.up);
		}

		private void Activate()
		{
			z = base.transform.position.z;
			_willRotate = true;
		}

		private void StopRotating()
		{
			_willRotate = false;
		}

		private void VisibleObject_OnVisibleChange(bool isVisible)
		{
		}

		private void PickupController_OnActivate()
		{
			Activate();
		}

		private void TrackObject_OnActivate()
		{
			Activate();
		}

		private void TrackObject_OnDeactivate()
		{
			StopRotating();
		}
	}
}
