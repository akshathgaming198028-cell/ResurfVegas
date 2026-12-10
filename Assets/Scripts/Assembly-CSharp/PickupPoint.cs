using UnityEngine;

public class PickupPoint : MonoBehaviour
{
	private TrackObject _trackObject;

	private void Awake()
	{
		_trackObject = base.gameObject.GetComponent<TrackObject>();
		_trackObject.OnActivate += OnActivate;
		_trackObject.OnDeactivate += OnDeactivate;
	}

	private void OnActivate()
	{
	}

	private void OnDeactivate()
	{
	}

	private void OnDestroy()
	{
		OnDeactivate();
	}
}
