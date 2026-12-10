using System.Collections;
using System.Collections.Generic;
using SYBO.Common.Components.Singleton;
using SYBO.Subway.Inputs;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Characters.States
{
	public class RunningState : CharacterState
	{
		public enum RunPositions
		{
			ground = 0,
			station = 1,
			train = 2,
			movingTrain = 3,
			air = 4
		}

		public const float CHARACTER_CHANGE_TRACK_LENGTH = 30f;

		public float slowDownDuration = 0.625f;

		public float slowDownRatio = 1f;

		public float tunnelDelta = -20f;

		public Vector3 cameraOffset = new Vector3(0f, 33f, -33f);

		public float cameraAimOffset = 20f;

		public float cameraFOV = 60f;

		public float smoothCameraXDuration = 0.05f;

		public float ySmoothDuration = 0.1f;

		public float ySmoothDurationPogostick = 0.1f;

		public float transitionTimeMax = 1f;

		public float speedupTransitionTime = 5f;

		public float speedupTransitionTimeLow = 10f;

		public AnimationCurve transitionFromJetpackY;

		public AnimationCurve transitionFromJetpackZ;

		public float transitionTimeJetpack = 1f;

		public bool transitionFromHeight;

		public bool transitionFromPogostick;

		private Transform _characterTransform;

		public RunPositions currentRunPosition;

		private Queue<Collider> GrindedTrains = new Queue<Collider>();

		private int GrindedTrainsBufferSize = 5;

		private static RunningState instance;

		public static RunningState Instance
		{
			get
			{
				return instance ?? (instance = Object.FindObjectOfType(typeof(RunningState)) as RunningState);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_characterTransform = _character.transform;
			_character.OnStumble += (Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble) =>
			{
				_character.CharacterCamera.Shake();
			};
			_character.OnLanding += UpdateGroundTag;
		}

		public override IEnumerator Begin()
		{
			transitionFromHeight = false;
			bool transitionWithRoll = false;
			if (_characterTransform.position.y > 70f && _characterTransform.position.y < 125f)
			{
				transitionFromHeight = true;
			}
			if (transitionFromPogostick)
			{
				transitionFromHeight = true;
				if (_characterTransform.position.y < 155f)
				{
					transitionWithRoll = true;
				}
			}
			_character.CharacterTrigger.enabled = true;
			_character.LastGroundedY = _character.CurrentTransformPosition.y;
			AnimationEvent setAnimationSpeedEvent = new AnimationEvent
			{
				functionName = "SetAnimationSpeedEvent",
				time = 0.1f,
				messageOptions = SendMessageOptions.RequireReceiver
			};
			_characterRendering.SafeTryAddAnimationEvent(_characterRendering.CharacterSafeAnimation.Animation, "run", setAnimationSpeedEvent);
			_characterRendering.SafeTryAddAnimationEvent(_characterRendering.CharacterSafeAnimation.Animation, "run2", setAnimationSpeedEvent);
			_characterRendering.SafeTryAddAnimationEvent(_characterRendering.CharacterSafeAnimation.Animation, "run3", setAnimationSpeedEvent);
			_characterRendering.SafeTryAddAnimationEvent(_characterRendering.CharacterSafeAnimation.Animation, "run4_long", setAnimationSpeedEvent);
			ParticleSystem[] componentsInChildren = _characterRendering.CharacterModel.SprayCanModel.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem ps in componentsInChildren)
			{
				ps.enableEmission = false;
			}
			while (true)
			{
				if (!_game.IsLockedGameSpeed)
				{
					_game.SetCurrentSpeed(_game.CurrentLevelSpeed);
				}
				_character.ApplyGravity();
				_character.MoveForward();
				if (_character.IsGrounded.Value && transitionFromHeight && !transitionWithRoll)
				{
					if (_game.pogoJumpsLeft > 0)
					{
						_game.pogoJumpsLeft--;
						_game.StartPogostick();
					}
				}
				else if (transitionWithRoll && _game.pogoJumpsLeft == 0)
				{
					transitionFromPogostick = false;
				}
				if (transitionFromHeight && (_character.IsGrounded.Value || (_character.inAirJump && _characterController.isGrounded)))
				{
					transitionFromHeight = false;
					transitionFromPogostick = false;
					transitionWithRoll = false;
					_character.ForceLeaveSubway();
				}
				_character.CheckInAirJump();
				_game.UpdateMeters();
				UpdateInAirRunPosition();
				UpdateRunStateMeters();
				yield return null;
			}
		}

		private void UpdateRunStateMeters()
		{
			float num = _game.CurrentSpeed * Time.deltaTime;
			GameStats gameStats = GameStats.Instance;
			if (currentRunPosition != RunPositions.air)
			{
				if (_character.TrackIndexCurrent == 0)
				{
					gameStats.metersRunLeftTrack += num;
				}
				if (_character.TrackIndexCurrent == 1)
				{
					gameStats.metersRunCenterTrack += num;
				}
				if (_character.TrackIndexCurrent == 2)
				{
					gameStats.metersRunRightTrack += num;
				}
			}
			if (currentRunPosition == RunPositions.ground)
			{
				GameStats.Instance.metersRunGround += num;
			}
			if (currentRunPosition == RunPositions.air)
			{
				GameStats.Instance.metersFly += num;
			}
			if (currentRunPosition == RunPositions.station)
			{
				GameStats.Instance.metersRunStation += num;
			}
			if (currentRunPosition == RunPositions.train)
			{
				GameStats.Instance.metersRunTrain += num;
			}
			if (currentRunPosition == RunPositions.movingTrain)
			{
				GameStats.Instance.metersRunTrain += num;
			}
		}

		private void UpdateInAirRunPosition()
		{
			if (!_characterController.isGrounded)
			{
				currentRunPosition = RunPositions.air;
			}
		}

		private void LandedOnTrain(Collider trainCollider)
		{
			if (_character.Hoverboard.enabled && !GrindedTrains.Contains(trainCollider))
			{
				if (GrindedTrains.Count > GrindedTrainsBufferSize)
				{
					GrindedTrains.Dequeue();
				}
				GrindedTrains.Enqueue(trainCollider);
				GameStats.Instance.grindedTrains++;
			}
			MissionsManager.Instance.PlayerDidThis(MissionTarget.LandOnTrainInRow);
		}

		private void UpdateGroundTag(Character character)
		{
			Ray ray = new Ray(character.CharacterRoot.position, -Vector3.up);
			RaycastHit hitInfo;
			if (Physics.Raycast(ray, out hitInfo))
			{
				switch (hitInfo.collider.tag)
				{
				case "Ground":
					currentRunPosition = RunPositions.ground;
					MissionsManager.Instance.RemoveProgressForThis(MissionTarget.LandOnTrainInRow);
					break;
				case "HitTrain":
					currentRunPosition = RunPositions.train;
					LandedOnTrain(hitInfo.collider);
					break;
				case "HitMovingTrain":
					currentRunPosition = RunPositions.movingTrain;
					LandedOnTrain(hitInfo.collider);
					break;
				case "Station":
					currentRunPosition = RunPositions.station;
					break;
				}
			}
		}

		public override void HandleCriticalHit()
		{
			_character.CharacterCamera.Shake();
			_game.Die();
		}

		public override void HandleSwipe(SwipeDir swipeDir)
		{
			switch (swipeDir)
			{
			case SwipeDir.None:
				break;
			case SwipeDir.Left:
				if (_character.IsTeleboard)
				{
					_character.ChangeTrackBy(-1, 20f / _game.CurrentSpeed);
				}
				else
				{
					_character.ChangeTrackBy(-1, 30f / _game.CurrentSpeed);
				}
				break;
			case SwipeDir.Right:
				if (_character.IsTeleboard)
				{
					_character.ChangeTrackBy(1, 20f / _game.CurrentSpeed);
				}
				else
				{
					_character.ChangeTrackBy(1, 30f / _game.CurrentSpeed);
				}
				break;
			case SwipeDir.Up:
				Jump();
				break;
			case SwipeDir.Down:
				_character.Roll();
				if (SingletonMonobehavior<RouteManager>.Instance.IsCharacterInAnyRoute)
				{
					Vector3 relativePosition = SingletonMonobehavior<RouteManager>.Instance.CharacterRoute.GetRelativePosition(_character.CurrentTransformPosition);
					if (relativePosition.y > 200f)
					{
						_character.verticalSpeed = 0f - _character.CalculateJumpVerticalSpeed(relativePosition.y);
					}
				}
				break;
			}
		}

		private void Jump()
		{
			_character.Jump();
		}

		public void DebugSuperJump()
		{
			_character.DebugSuperJump();
		}

		public override void HandleDoubleTap()
		{
			if (!Globals.DEBUG_DISABLE_HOVERBOARD)
			{
				int upgradeAmount = PlayerInfo.Instance.GetUpgradeAmount(PowerupType.hoverboard);
				if (upgradeAmount > 0 && !_game.Modifiers.IsActive(_game.Modifiers.Hoverboard))
				{
					_game.Modifiers.Add(_game.Modifiers.Hoverboard);
				}
				if (!_game.Modifiers.Hoverboard.IsInCooldown)
				{
					LogEventForHoverboardStartAttempt(upgradeAmount > 0);
				}
			}
		}

		private void LogEventForHoverboardStartAttempt(bool successful)
		{
			if (successful)
			{
				Flurry.LogEventWithAParameter("Boost hoverboard activated", "successfully", "yes");
			}
			else
			{
				Flurry.LogEventWithAParameter("Boost hoverboard activated", "successfully", "no");
			}
		}
	}
}
