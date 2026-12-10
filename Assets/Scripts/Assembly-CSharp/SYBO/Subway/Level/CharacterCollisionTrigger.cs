using System;
using System.Runtime.CompilerServices;
using SYBO.Subway.Characters;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[RequireComponent(typeof(Collider))]
	public class CharacterCollisionTrigger : MonoBehaviour
	{
		[method: MethodImpl(32)]
		public event EventHandler OnCharacterEnter;

		private void OnTriggerEnter(Collider other)
		{
			if (this.OnCharacterEnter != null && other.CompareTag(Character.CharacterTriggerTag))
			{
				this.OnCharacterEnter(this, EventArgs.Empty);
			}
		}
	}
}
