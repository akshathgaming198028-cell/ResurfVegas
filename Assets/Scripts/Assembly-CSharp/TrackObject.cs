using System;
using UnityEngine;

public class TrackObject : MonoBehaviour
{
	[SerializeField]
	private bool _debugActivateOnStart;

	private bool _initialized;

	private Transform _transform;

	private bool _active;

	private TrackObject[] _childTrackObjects;

	private bool _propagateActivationStateToChildren;

	public Transform Transform
	{
		get
		{
			InitializeCheck();
			return _transform;
		}
	}

	public bool Active
	{
		get
		{
			return _active;
		}
	}

	public bool PropagateActivationStateToChildren
	{
		get
		{
			return _propagateActivationStateToChildren;
		}
		set
		{
			if (_propagateActivationStateToChildren != value)
			{
				_propagateActivationStateToChildren = value;
				if (_active && _propagateActivationStateToChildren)
				{
					ActivateChildren();
				}
			}
		}
	}

	public event Action OnActivate;

	public event Action OnDeactivate;

	public event Action<TrackObject> OnDestroying;

	public void Hack_PropagateActivationStateToChildrenImmediately()
	{
		PropagateActivationStateToChildren = false;
		PropagateActivationStateToChildren = true;
	}

	private void Awake()
	{
		InitializeCheck();
	}

	private void Start()
	{
		if ((Debug.isDebugBuild || Application.isEditor) && _debugActivateOnStart)
		{
			_propagateActivationStateToChildren = true;
			if (gameObject.activeInHierarchy && !_active)
			{
				Activate();
			}
		}
	}

	private void InitializeCheck()
	{
		if (!_initialized)
		{
			_transform = transform;
			_initialized = true;
		}
	}

	private void OnDestroy()
	{
		if (OnDestroying != null)
		{
			OnDestroying(this);
		}
	}

	private void ActivateChildren()
	{
		_childTrackObjects = GetComponentsInChildren<TrackObject>(true);
		for (int i = 0; i < _childTrackObjects.Length; i++)
		{
			if (_childTrackObjects[i] != this)
			{
				_childTrackObjects[i].Activate();
			}
		}
	}

	private void DeactivateChildren()
	{
		_childTrackObjects = GetComponentsInChildren<TrackObject>(true);
		for (int i = 0; i < _childTrackObjects.Length; i++)
		{
			if (_childTrackObjects[i] != this)
			{
				_childTrackObjects[i].Deactivate();
			}
		}
	}

	public void Activate()
	{
		if (!_active)
		{
			if (OnActivate != null)
			{
				OnActivate();
			}
			if (_propagateActivationStateToChildren)
			{
				ActivateChildren();
			}
			_active = true;
		}
	}

	public void Deactivate()
	{
		if (_active)
		{
			_active = false;
			if (OnDeactivate != null)
			{
				OnDeactivate();
			}
			if (_propagateActivationStateToChildren)
			{
				DeactivateChildren();
			}
		}
	}
}
