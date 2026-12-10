using System;
using System.Runtime.CompilerServices;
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

	[method: MethodImpl(32)]
	public event Action OnActivate;

	[method: MethodImpl(32)]
	public event Action OnDeactivate;

	[method: MethodImpl(32)]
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
			if (base.gameObject.activeInHierarchy && !_active)
			{
				Activate();
			}
		}
	}

	private void InitializeCheck()
	{
		if (!_initialized)
		{
			_transform = base.transform;
			_initialized = true;
		}
	}

	private void OnDestroy()
	{
		if (this.OnDestroying != null)
		{
			this.OnDestroying(this);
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
			if (this.OnActivate != null)
			{
				this.OnActivate();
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
			if (this.OnDeactivate != null)
			{
				this.OnDeactivate();
			}
			if (_propagateActivationStateToChildren)
			{
				DeactivateChildren();
			}
		}
	}
}
