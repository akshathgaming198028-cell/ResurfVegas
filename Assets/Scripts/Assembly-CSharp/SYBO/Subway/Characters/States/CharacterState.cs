using System.Collections;
using SYBO.Subway.Cameras;
using SYBO.Subway.Inputs;
using UnityEngine;

namespace SYBO.Subway.Characters.States
{
	public abstract class CharacterState : MonoBehaviour
	{
		protected const float CharacterChangeTrackLength = 30f;

		protected const float CharacterChangeTrackLengthTelebord = 20f;

		[SerializeField]
		protected CameraData _cameraData;

		[SerializeField]
		protected bool _hasEnded;

		protected Game _game;

		protected Character _character;

		protected CharacterCamera _characterCamera;

		protected CharacterRendering _characterRendering;

		protected CharacterController _characterController;

		public CameraData CameraData
		{
			get
			{
				return _cameraData;
			}
		}

		public bool HasEnded
		{
			get
			{
				return _hasEnded;
			}
		}

		protected virtual float LaneChangeJumpHeight
		{
			get
			{
				return 0f;
			}
		}

		public virtual bool WillPauseActiveModifiers
		{
			get
			{
				return false;
			}
		}

		protected virtual void Awake()
		{
			_game = Game.Instance;
			_character = _game.Character;
			_characterCamera = _character.CharacterCamera;
			_characterRendering = _character.CharacterRendering;
			_characterController = _character.CharacterController;
		}

		protected virtual void Reset()
		{
			_cameraData = new CameraData();
		}

		public virtual void HandleSwipe(SwipeDir swipeDir)
		{
		}

		public virtual IEnumerator Begin()
		{
			yield break;
		}

		public virtual IEnumerator End()
		{
			yield break;
		}

		public virtual void HandleCriticalHit()
		{
		}

		public virtual void HandleDoubleTap()
		{
		}

		protected void MoveCharacterByGravity()
		{
			_character.ApplyGravity();
			_character.MoveForward();
		}

		protected void MoveCharacterBy(Vector2 positionDelta)
		{
			_character.MoveForward();
			Vector3 currentTransformPosition = _character.CurrentTransformPosition;
			_character.CurrentTransformPosition = new Vector3(currentTransformPosition.x + positionDelta.x, currentTransformPosition.y + positionDelta.y, currentTransformPosition.y);
			_character.LastGroundedY = _character.CurrentTransformPosition.y;
		}

		protected void ProcessInput_ChangeTrack(int trackDelta)
		{
			if (_character.IsTeleboard)
			{
				_character.ChangeTrackBy(trackDelta, 20f / _game.CurrentSpeed);
			}
			else
			{
				_character.ChangeTrackBy(trackDelta, 30f / _game.CurrentSpeed);
			}
			if (LaneChangeJumpHeight > 0f)
			{
				Character.Instance.JumpAdvanced(LaneChangeJumpHeight);
			}
		}

		protected void ProcessInput_Roll()
		{
			_character.Roll();
		}
	}
}
