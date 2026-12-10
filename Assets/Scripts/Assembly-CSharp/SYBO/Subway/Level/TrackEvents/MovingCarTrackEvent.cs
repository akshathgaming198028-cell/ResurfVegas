using System.Collections.Generic;
using SYBO.Components.Utilities;
using SYBO.Subway.Characters;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	[RequireComponent(typeof(TrackObject))]
	[RequireComponent(typeof(BoxCollider))]
	public class MovingCarTrackEvent : CharacterTriggeredTrackEvent, IActivityInitializer, IMoveObjectActivityInitializer
	{
		[SerializeField]
		private MovingCarActivity _activityPrefab;

		private Transform _activityPrefabTransform;

		[Range(0f, 1000f)]
		[SerializeField]
		private float _speed = 200f;

		[SerializeField]
		private bool _randomize;

		[Tooltip("Used as the max speed value when randomizing speed")]
		[Range(0f, 1000f)]
		[SerializeField]
		private float _speedMax = 400f;

		private List<Collider> _collidersInSpawnArea = new List<Collider>();

		private RouteChunk _routeChunk;

		Transform IMoveObjectActivityInitializer.Transform
		{
			get
			{
				return _transform;
			}
		}

		public RouteChunk RouteChunk
		{
			get
			{
				return _routeChunk;
			}
		}

		public float Speed
		{
			get
			{
				return (!_randomize) ? _speed : Random.Range(_speed, _speedMax);
			}
		}

		protected override void Initialize()
		{
			base.Initialize();
			_activityPrefabTransform = _activityPrefab.transform;
		}

		private void OnTriggerEnter(Collider otherCollider)
		{
			_collidersInSpawnArea.Add(otherCollider);
		}

		private void OnTriggerExit(Collider otherCollider)
		{
			_collidersInSpawnArea.Remove(otherCollider);
		}

		protected override void Launch()
		{
			if (!(0f < (float)_collidersInSpawnArea.Count))
			{
				Transform transform = PoolManager.Spawn(_activityPrefabTransform);
				MovingCarActivity component = transform.GetComponent<MovingCarActivity>();
				_routeChunk = GetComponentInParent<RouteChunk>();
				component.Prepare(this);
				component.Run();
			}
		}

		protected override void TrackObject_OnActivate()
		{
			_collidersInSpawnArea.Clear();
			Character instance = Character.Instance;
			if (instance != null && _trigger.EndPosition < instance.z && !_launched)
			{
				Launch();
			}
		}
	}
}
