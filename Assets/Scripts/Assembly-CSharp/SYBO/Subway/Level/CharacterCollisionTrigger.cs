using System;
using SYBO.Subway.Characters;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[RequireComponent(typeof(Collider))]
	public class CharacterCollisionTrigger : MonoBehaviour
	{
		public event EventHandler OnCharacterEnter;

		private void OnTriggerEnter(Collider other)
		{
			if (OnCharacterEnter != null && other.CompareTag(Character.CharacterTriggerTag))
			{
				OnCharacterEnter(this, EventArgs.Empty);
			}
		}
	}
}
