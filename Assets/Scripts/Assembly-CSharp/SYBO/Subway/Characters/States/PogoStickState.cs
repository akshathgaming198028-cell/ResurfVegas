using System;
using System.Collections;
using System.Linq;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Utilities;
using SYBO.Subway.Coins;
using SYBO.Subway.Inputs;
using SYBO.Subway.Pickups;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Characters.States
{
	public class PogoStickState : CharacterState
	{
		[Serializable]
		public class PickupWeight
		{
			public PowerupType PowerupType;

			public PickupType PickupType;
		}

		[Serializable]
		public class MovementCurve
		{
			public AnimationCurve curve;
		}

		public delegate void OnStartDelegate();

		public delegate void OnReachedTopDelegate();

		public delegate void OnStopDelegate();

		[SerializeField]
		private int rows = 5;

		[SerializeField]
		private int startRowPosition = 1;

		[SerializeField]
		private int endRowPosition = 1;

		[SerializeField]
		private PickupWeight[] _pickupList;

		public bool isActive;

		public AudioClipInfo powerDownSound;

		public float cameraAimOffset = 20f;

		public float jumpHeight = 95f;

		public float jumpDistance = 800f;

		public float characterChangeTrackLength = 60f;

		public PowerupType powerType = PowerupType.pogostick;

		public ActivePowerup Powerup;

		public MovementCurve jumpCurve;

		public MovementCurve cameraCurve;

		public MovementCurve cameraAimFollowCurve;

		public float smoothCameraXDuration = 0.05f;

		public float topPosition = 0.5f;

		public float fadeInPosition = 0.1f;

		public float hangtimePosition = 0.5f;

		public float finalJumpSpeed;

		public OnStartDelegate OnStart;

		public OnStartDelegate OnHangtime;

		public OnStopDelegate OnStop;

		private int _dynamicCoinsSpawned;

		private Transform _characterTransform;

		private Transform _characterCameraTransform;

		private Animation _characterAnimation;

		private PickupType[] _pickupWeightedList;

		private float _characterAimOffset;

		private bool _reachedHangtime;

		private GameObject _pickupSpawnPointPrefabInstance;

		private static PogoStickState instance;

		public override bool WillPauseActiveModifiers
		{
			get
			{
				return true;
			}
		}

		public static PogoStickState Instance
		{
			get
			{
				return instance ?? (instance = UnityEngine.Object.FindObjectOfType(typeof(PogoStickState)) as PogoStickState);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Game game = _game;
			game.OnStageMenuSequence = (Game.OnStageMenuSequenceDelegate)Delegate.Combine(game.OnStageMenuSequence, new Game.OnStageMenuSequenceDelegate(HandleOnStageMenu));
			_game.OnCharacterModelRecreated += Game_OnCharacterModelRecreated;
			_characterTransform = _characterController.transform;
			_characterCameraTransform = _characterCamera.transform;
			int num = 0;
			PickupWeight[] pickupList = _pickupList;
			foreach (PickupWeight pickupWeight in pickupList)
			{
				num += Upgrades.upgrades[pickupWeight.PowerupType].spawnProbability;
			}
			_pickupWeightedList = new PickupType[num];
			int num2 = 0;
			for (int j = 0; j < _pickupList.Length; j++)
			{
				for (int k = 0; k < Upgrades.upgrades[_pickupList[j].PowerupType].spawnProbability; k++)
				{
					_pickupWeightedList[num2] = _pickupList[j].PickupType;
					num2++;
				}
			}
		}

		private void Game_OnCharacterModelRecreated()
		{
		}

		public override IEnumerator Begin()
		{
			isActive = true;
			_game.ResetEnemy();
			_character.inAirJump = false;
			_character.IsGrounded.Value = false;
			GameStats.Instance.pickedUpPowerups++;
			Powerup = GameStats.Instance.TriggerPowerup(powerType);
			NotifyOnStart();
			_game.Modifiers.PauseInJetpackMode();
			if (_character.IsStumbling)
			{
				_character.StopStumble();
			}
			_characterController.detectCollisions = false;
			Vector3 startPosition = _characterTransform.position;
			Vector3 endPosition = startPosition + Vector3.forward * jumpDistance;
			StartCoroutine(RemovePickups(endPosition.z));
			float speed = _game.CurrentSpeed;
			Vector3 cameraPositionStart = _characterCamera.Position;
			Vector3 CameraTargetStartOffset = _characterCamera.Position - _characterCamera.Target;
			Vector3 cameraOffset = new Vector3(0f, 33f, -33f);
			Vector3 startCameraOffset = _characterCameraTransform.position - _characterTransform.position;
			SmoothDampFloat smoothCameraX = new SmoothDampFloat(_characterCameraTransform.position.x, smoothCameraXDuration);
			float coinOffsetZPosition = jumpDistance / (float)rows;
			for (int i = 0; i < endRowPosition; i++)
			{
				if (i > startRowPosition)
				{
					Vector3 rowPlacement = new Vector3(0f, jumpCurve.curve.Evaluate((float)i / (float)rows) * jumpHeight, _character.z + (float)i * coinOffsetZPosition);
					SpawnCoinRow(rowPlacement.z, rowPlacement.y);
				}
			}
			int randomX = UnityEngine.Random.Range(0, 3);
			float xPosition2 = 0f;
			switch (randomX)
			{
			case 0:
				xPosition2 = -20f;
				break;
			case 1:
				xPosition2 = 0f;
				break;
			default:
				xPosition2 = 20f;
				break;
			}
			PickupType nextPickup = Enumerable.ElementAt(index: UnityEngine.Random.Range(0, _pickupWeightedList.Length), source: _pickupWeightedList);
			Vector3 pickupPosition = new Vector3(xPosition2, jumpCurve.curve.Evaluate(1f) * jumpHeight, endPosition.z + 20f) + new Vector3(0f, 10f, 0f);
			if (_pickupSpawnPointPrefabInstance != null && SingletonMonobehavior<PickupManager2>.Instance.IsSpawned(_pickupSpawnPointPrefabInstance.transform))
			{
				SingletonMonobehavior<PickupManager2>.Instance.Despawn(_pickupSpawnPointPrefabInstance.transform);
				_pickupSpawnPointPrefabInstance = null;
			}
			_pickupSpawnPointPrefabInstance = SingletonMonobehavior<PickupManager2>.Instance.SpawnPickupSpawnPoint();
			HierarchyUtility.ReparentByHierarchyPathType(_pickupSpawnPointPrefabInstance.transform, HierarchyPathType.Dynamic, pickupPosition);
			_pickupSpawnPointPrefabInstance.GetComponent<PickupSpawnPoint2>().SetSpawnPointForced(nextPickup, SpawnPointDifficulty.Easy, false, true);
			SingletonMonobehavior<PickupManager2>.Instance.CallPickerCollectionUpdate();
			SetActiveForPickupPrefabInstance(true);
			while (_character.z < endPosition.z)
			{
				_character.z += speed * Time.deltaTime;
				float normalizedPosition = (_character.z - startPosition.z) / jumpDistance;
				Vector3 pivot = Route.GetPosition(_character.x, _character.z) + Vector3.up * jumpCurve.curve.Evaluate(normalizedPosition) * jumpHeight;
				if (normalizedPosition <= fadeInPosition)
				{
					pivot.y = Mathf.Lerp(startPosition.y, pivot.y, normalizedPosition / fadeInPosition);
				}
				if (normalizedPosition > hangtimePosition && !_reachedHangtime)
				{
					NotifyHangtime();
					_reachedHangtime = true;
				}
				_characterTransform.position = pivot;
				_characterCamera.Target = pivot;
				_characterCamera.Position = pivot + cameraOffset;
				Vector3 position = _character.transform.position;
				smoothCameraX.Update();
				smoothCameraX.Target = position.x * 0.75f;
				float warpedCameraRatio = cameraCurve.curve.Evaluate(normalizedPosition);
				Vector3 currentCameraOffset = Vector3.Lerp(startCameraOffset, cameraOffset, Mathf.SmoothStep(0f, 1f, normalizedPosition));
				Vector3 cameraPositionEnd = new Vector3(smoothCameraX.Value, pivot.y, _character.z) + currentCameraOffset;
				Vector3 cameraPositionNew = new Vector3(cameraPositionEnd.x, Mathf.Lerp(cameraPositionStart.y, cameraPositionEnd.y, warpedCameraRatio), cameraPositionEnd.z)
				{
					x = smoothCameraX.Value
				};
				Vector3 cameraTargetNew = Vector3.Lerp(cameraPositionNew - CameraTargetStartOffset, _character.transform.position + Vector3.up * cameraAimOffset, cameraAimFollowCurve.curve.Evaluate(normalizedPosition));
				cameraTargetNew.x = smoothCameraX.Value;
				_characterCamera.Position = cameraPositionNew;
				_characterCamera.Target = cameraTargetNew;
				_game.UpdateMeters();
				yield return null;
			}
			EndPogo();
		}

		public override void HandleSwipe(SwipeDir swipeDir)
		{
			switch (swipeDir)
			{
			case SwipeDir.None:
				break;
			case SwipeDir.Left:
				_character.ChangeTrackBy(-1, characterChangeTrackLength / _game.CurrentSpeed);
				break;
			case SwipeDir.Right:
				_character.ChangeTrackBy(1, characterChangeTrackLength / _game.CurrentSpeed);
				break;
			case SwipeDir.Down:
				EndPogo();
				_character.Roll();
				break;
			}
		}

		public void StopHack()
		{
			isActive = false;
			NotifyOnStop();
		}

		private void EndPogo()
		{
			isActive = false;
			_characterController.detectCollisions = true;
			RunningState.Instance.transitionFromPogostick = true;
			_game.CharacterState = _game.RunningState;
			if (!_character.IsGliderboard)
			{
				_character.verticalSpeed = _character.CalculateJumpVerticalSpeed(finalJumpSpeed);
			}
			_game.Modifiers.Resume();
			NotifyOnStop();
			_reachedHangtime = false;
		}

		private IEnumerator RemovePickups(float endPosition)
		{
			while (_character.z < endPosition + 100f)
			{
				yield return null;
			}
			if (_pickupSpawnPointPrefabInstance != null && SingletonMonobehavior<PickupManager2>.Instance.IsSpawned(_pickupSpawnPointPrefabInstance.transform))
			{
				SingletonMonobehavior<PickupManager2>.Instance.Despawn(_pickupSpawnPointPrefabInstance.transform);
				_pickupSpawnPointPrefabInstance = null;
			}
			CoinStats.New.NotifyDynamicCoinsDespawned(_dynamicCoinsSpawned);
			_dynamicCoinsSpawned = 0;
		}

		private void HandleOnStageMenu()
		{
			SetActiveForPickupPrefabInstance(false);
		}

		private void SetActiveForPickupPrefabInstance(bool isActive)
		{
			if (_pickupSpawnPointPrefabInstance != null)
			{
				_pickupSpawnPointPrefabInstance.SetActive(isActive);
			}
		}

		private void SpawnCoinRow(float z, float height)
		{
			CoinManager coinManager = SingletonMonobehavior<CoinManager>.Instance;
			for (int i = 0; i < 3; i++)
			{
				Vector3 position = new Vector3(Route.GetTrackX(i - 1), height, z);
				coinManager.SpawnCoin(position);
				CoinStats.New.NotifyDynamicCoinSpawned();
				_dynamicCoinsSpawned++;
			}
		}

		private void NotifyOnStart()
		{
			if (OnStart != null)
			{
				OnStart();
			}
		}

		private void NotifyHangtime()
		{
			if (OnHangtime != null)
			{
				OnHangtime();
			}
		}

		private void NotifyOnStop()
		{
			if (OnStop != null)
			{
				OnStop();
			}
		}

		public static bool IsAPogoStickPickup(GameObject go)
		{
			return go.name.ToLower().Contains("pogo");
		}
	}
}
