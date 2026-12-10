using System;
using SYBO.Subway;
using SYBO.Subway.Cameras;
using SYBO.Subway.Characters;
using UnityEngine;

public class Tunnel : MonoBehaviour
{
	private Game _game;

	private float _tunnelLength;

	public AudioStateLoop audioStateLoop;

	private void Awake()
	{
		Game instance = Game.Instance;
		instance.OnStageMenuSequence = (Game.OnStageMenuSequenceDelegate)Delegate.Combine(instance.OnStageMenuSequence, (Game.OnStageMenuSequenceDelegate)delegate
		{
			CharacterCamera.Instance.ExitCameraModifierCollider();
		});
		_tunnelLength = GetComponent<Collider>().bounds.size.z;
	}

	private void OnTriggerEnter(Collider collider)
	{
		if (collider.CompareTag(Character.CharacterTriggerTag))
		{
			CharacterCamera.Instance.EnterCameraModifierCollider(_tunnelLength);
		}
	}
}
