using System.Collections.Generic;
using UnityEngine;

public class LetterPickup : MonoBehaviour
{
	public const char NO_LETTER = '\0';

	public Collider pickupCollider;

	public MeshRenderer meshRenderer;

	public Glow glow;

	public MeshFilter LetterMesh;

	public List<Mesh> Letters;

	public bool shouldSpawnParticles;

	protected char _letterChar;

	protected bool _canPickup;

	private void Awake()
	{
		TrackObject trackObject = GetComponent<TrackObject>() ?? base.gameObject.AddComponent<TrackObject>();
		trackObject.OnActivate += OnActivate;
		trackObject.OnDeactivate += OnDeactivate;
	}

	protected void SetVisible(bool visible)
	{
		if (pickupCollider != null)
		{
			pickupCollider.enabled = visible;
		}
		meshRenderer.enabled = visible;
		if (glow != null)
		{
			glow.SetVisible(visible);
		}
	}

	protected virtual void OnActivate()
	{
		_canPickup = false;
		SetVisible(false);
	}

	protected virtual void OnDeactivate()
	{
		SetVisible(false);
	}
}
