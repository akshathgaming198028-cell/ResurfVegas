using System;
using System.Runtime.CompilerServices;
using SYBO.Common.Utilities;
using SYBO.Subway.Characters;
using SYBO.Subway.Routes.Builders;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public abstract class Route : MonoBehaviour
	{
		public class CharacterEntryStartedEventArgs : EventArgs
		{
			public readonly Route FromRoute;

			public readonly Route ToRoute;

			public CharacterEntryStartedEventArgs(Route fromRoute, Route toRoute)
			{
				FromRoute = fromRoute;
				ToRoute = toRoute;
			}
		}

		public class CharacterEntrySkippedEventArgs : EventArgs
		{
			public readonly bool HasCharacterStartedEntryTransition;

			public CharacterEntrySkippedEventArgs(bool hasCharacterStartedEntryTransition)
			{
				HasCharacterStartedEntryTransition = hasCharacterStartedEntryTransition;
			}
		}

		public class CharacterEnteredEventArgs : EventArgs
		{
			public readonly Route FromRoute;

			public CharacterEnteredEventArgs(Route fromRoute)
			{
				FromRoute = fromRoute;
			}
		}

		public class CharacterExitedEventArgs : EventArgs
		{
			public readonly Route ToRoute;

			public CharacterExitedEventArgs(Route toRoute)
			{
				ToRoute = toRoute;
			}
		}

		protected RouteManager _routeManager;

		protected Transform _transform;

		private Character _character;

		private bool _characterEnteredAndLanded;

		private float _characterEnterTimeStamp;

		private float _characterExitedTimeStamp;

		public abstract RouteBuilder Builder { get; }

		public abstract RouteType Type { get; }

		public Transform OriginTransform
		{
			get
			{
				return _transform;
			}
		}

		public bool CharacterSkippedEntry { get; private set; }

		public bool CharacterEntered { get; private set; }

		public bool HasCharacterStartedEntryTransition { get; private set; }

		public bool IsCharacterInThisRoute
		{
			get
			{
				return _routeManager != null && _routeManager.CharacterRoute == this;
			}
		}

		public float TimeCharacterInRoute
		{
			get
			{
				return _characterExitedTimeStamp - _characterEnterTimeStamp;
			}
		}

		public float TimeCharacterEnterTimeStamp
		{
			get
			{
				return _characterEnterTimeStamp;
			}
		}

		[method: MethodImpl(32)]
		public event EventHandler<CharacterEntryStartedEventArgs> OnCharacterEntryStarted;

		[method: MethodImpl(32)]
		public event EventHandler<CharacterEntrySkippedEventArgs> OnCharacterEntrySkipped;

		[method: MethodImpl(32)]
		public event EventHandler<CharacterEnteredEventArgs> OnCharacterEntered;

		[method: MethodImpl(32)]
		public event EventHandler OnCharacterEnteredLanded;

		[method: MethodImpl(32)]
		public event EventHandler<CharacterExitedEventArgs> OnCharacterExited;

		[method: MethodImpl(32)]
		public event EventHandler OnDestructing;

		public virtual void Initialize(RouteManager routeManager, Vector3 originPosition, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, RouteType previousRouteType, SyboRandom randomGenerator)
		{
			_routeManager = routeManager;
			_transform = GetComponent<Transform>();
			_transform.parent = _routeManager.transform;
			_transform.position = originPosition;
			_transform.SetAsLastSibling();
			Builder.Initialize(routeManager, this, sectionSpawnMode, chunkBuildMode, previousRouteType, randomGenerator);
			CharacterEntered = false;
			HasCharacterStartedEntryTransition = false;
		}

		protected virtual void OnDestroy()
		{
			if (this.OnDestructing != null)
			{
				this.OnDestructing(this, EventArgs.Empty);
			}
			if (_character != null)
			{
				_character.OnLanding -= Character_OnLanding;
			}
		}

		protected void OnEnable()
		{
		}

		protected void OnValidate()
		{
			Builder.Validate(this);
		}

		public static Vector3 GetPosition(float x, float z)
		{
			return Vector3.forward * z + Vector3.right * (x - 20f);
		}

		public static int GetTrackX(int trackIndex)
		{
			return trackIndex * 20;
		}

		public void UpdateRoute(float characterWorldZ, SyboRandom random)
		{
			Builder.UpdateBuilder(characterWorldZ);
		}

		public virtual void CharacterStartEntryTransition(Route fromRoute, Route toRoute)
		{
			HasCharacterStartedEntryTransition = true;
			if (this.OnCharacterEntryStarted != null)
			{
				this.OnCharacterEntryStarted(this, new CharacterEntryStartedEventArgs(fromRoute, toRoute));
			}
		}

		public virtual void NotifyCharacterEntrySkipped()
		{
			CharacterSkippedEntry = true;
			if (this.OnCharacterEntrySkipped != null)
			{
				this.OnCharacterEntrySkipped(this, new CharacterEntrySkippedEventArgs(HasCharacterStartedEntryTransition));
			}
		}

		public void NotifyCharacterEntered(Character character, Route previousRoute)
		{
			_character = character;
			_characterEnterTimeStamp = Game.Instance.ElapsedGameTime;
			_character.OnLanding += Character_OnLanding;
			CharacterEntered = true;
			RaiseOnCharacterEntered(new CharacterEnteredEventArgs(previousRoute));
		}

		public virtual void CharacterEnteredLanded()
		{
		}

		public virtual void NotifyCharacterExited(Route nextRoute)
		{
			if (_character != null)
			{
				_character.OnLanding -= Character_OnLanding;
			}
			_characterExitedTimeStamp = Game.Instance.ElapsedGameTime;
			Builder.SetBuildMode(SectionSpawnMode.All, ChunkBuildMode.VisualsOnly);
			RaiseOnCharacterExited(new CharacterExitedEventArgs(nextRoute));
		}

		public virtual void CharacterStartExitTransition(Route nextRoute)
		{
		}

		public Vector3 GetRelativePosition(Vector3 worldPosition)
		{
			return _transform.InverseTransformPoint(worldPosition);
		}

		public override string ToString()
		{
			return base.name;
		}

		protected virtual void RaiseOnCharacterEntered(CharacterEnteredEventArgs args)
		{
			if (this.OnCharacterEntered != null)
			{
				this.OnCharacterEntered(this, args);
			}
		}

		protected virtual void RaiseOnCharacterExited(CharacterExitedEventArgs args)
		{
			if (this.OnCharacterExited != null)
			{
				this.OnCharacterExited(this, args);
			}
		}

		private void Character_OnLanding(Character character)
		{
			if (!_characterEnteredAndLanded)
			{
				CharacterEnteredLanded();
			}
			_characterEnteredAndLanded = true;
			_character.OnLanding -= Character_OnLanding;
			if (this.OnCharacterEnteredLanded != null)
			{
				this.OnCharacterEnteredLanded(this, EventArgs.Empty);
			}
		}
	}
}
