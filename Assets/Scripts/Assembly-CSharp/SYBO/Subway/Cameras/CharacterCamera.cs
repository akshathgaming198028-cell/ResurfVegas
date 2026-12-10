using System.Collections;
using SYBO.Common.Data;
using SYBO.Common.Exceptions;
using SYBO.Subway.Characters;
using SYBO.Subway.Characters.States;
using UnityEngine;

namespace SYBO.Subway.Cameras
{
	public class CharacterCamera : MonoBehaviour
	{
		private const float _HIGH_SPEED_1_FOV = 5f;

		private const float _HIGH_SPEED_1_FOV_SMOOTH_DURATION = 1f;

		private const float _HIGH_SPEED_2_FOV = 10f;

		private const float _HIGH_SPEED_2_FOV_SMOOTH_DURATION = 1f;

		private const float _SMOOTH_DAMP_THRESHHOLD = 0.5f;

		[SerializeField]
		private EnvironmentBackground _environmentBackground;

		[SerializeField]
		private float tunnelDelta = -20f;

		private Vector3 _position;

		private Vector3 _target;

		public float _speed;

		private float _previousCameraEndYPosition;

		private float _previousCameraEndXRotation;

		private CameraData _currentCameraData;

		private CameraSpeedType _cameraSpeedType;

		private float _customhighSpeedFOV;

		private CharacterState _currentCharacterState;

		private float _lastZ;

		private Vector3 _shake = Vector3.zero;

		private Vector3 _diff = Vector3.zero;

		private bool _fovGipping;

		private Camera _camera;

		private SmoothDampVector3B _cameraTarget;

		private Vector3 _lastCameraTransformPosition;

		private Vector3 _lastCameraTarget;

		private SmoothDampVector3B _cameraPosition;

		private Character _character;

		private SmoothDampFloat _fieldOfViewSmoothDampFloat;

		private Transform _characterTransform;

		private bool _hasSuperSneakers;

		private float _cameraModifierColliderStartZ;

		private Curve offsetDeltaCurve;

		private float _cameraModifierColliderEndZ;

		private float _cameraModifierY = 0.5f;

		private float _cameraModifierX = 0.75f;

		private Vector3 _previousCameraEndPosition;

		private Vector3 _previousTargetEndPosition;

		private float _tweenTimeTransform;

		private static CharacterCamera instance;

		public Vector3 Position
		{
			get
			{
				return _position;
			}
			set
			{
				_position = value;
			}
		}

		public Vector3 Target
		{
			get
			{
				return _target;
			}
			set
			{
				_target = value;
			}
		}

		public float Speed
		{
			get
			{
				return _speed;
			}
		}

		public CameraData CameraData
		{
			get
			{
				return _currentCameraData;
			}
			private set
			{
				_currentCameraData = value;
				_cameraTarget = new SmoothDampVector3B(_target, _currentCameraData.CameraTargetOffsetSmoothTime);
				_cameraPosition = new SmoothDampVector3B(_position, _currentCameraData.CameraPositionOffsetSmoothTime);
				_fieldOfViewSmoothDampFloat.Target = _currentCameraData.FieldOfView.Target / _camera.aspect;
				_fieldOfViewSmoothDampFloat.SmoothTime = _currentCameraData.FieldOfView.SmoothTime;
				_previousCameraEndYPosition = base.transform.position.y;
				_previousCameraEndXRotation = base.transform.rotation.eulerAngles.x;
				_tweenTimeTransform = 0f;
			}
		}

		public CameraSpeedType CameraSpeedType
		{
			get
			{
				return _cameraSpeedType;
			}
			private set
			{
				_cameraSpeedType = value;
				switch (_cameraSpeedType)
				{
				case CameraSpeedType.Normal:
					if (_currentCameraData != null)
					{
						_fieldOfViewSmoothDampFloat = _currentCameraData.FieldOfView;
					}
					else
					{
						SDebug.LogError("We are missing a _cameraData when _cameraSpeedType: " + _cameraSpeedType);
					}
					break;
				case CameraSpeedType.HighSpeed1:
					_fieldOfViewSmoothDampFloat.Target = 5f;
					_fieldOfViewSmoothDampFloat.SmoothTime = 1f;
					break;
				case CameraSpeedType.HighSpeed2:
					_fieldOfViewSmoothDampFloat.Target = 10f;
					_fieldOfViewSmoothDampFloat.SmoothTime = 1f;
					break;
				case CameraSpeedType.CustomSpeed:
					_fieldOfViewSmoothDampFloat.Target = _customhighSpeedFOV;
					_fieldOfViewSmoothDampFloat.SmoothTime = 1f;
					break;
				default:
					SwitchDefaultException.Throw(_cameraSpeedType.ToString());
					break;
				}
			}
		}

		public Camera Camera
		{
			get
			{
				return _camera;
			}
		}

		public static CharacterCamera Instance
		{
			get
			{
				return instance ?? (instance = Object.FindObjectOfType(typeof(CharacterCamera)) as CharacterCamera);
			}
		}

		public Vector3 CameraPositionValue
		{
			get
			{
				return _cameraPosition.Value;
			}
		}

		public void SetCameraDataForcefully(CameraData cameraData)
		{
			SetCameraDataForcefully(cameraData, _camera.transform.localPosition, _camera.transform.localRotation);
		}

		public void SetCameraDataForcefully(CameraData cameraData, Vector3 cameraLocalPosition, Quaternion cameraLocalRotation)
		{
			CameraData = cameraData;
			_camera.transform.localPosition = cameraLocalPosition;
			_camera.transform.localRotation = cameraLocalRotation;
			_camera.fieldOfView = cameraData.FieldOfView.Target;
			_cameraTarget = new SmoothDampVector3B(_characterTransform.position + _currentCameraData.CameraTargetOffset, _currentCameraData.CameraTargetOffsetSmoothTime);
			_cameraPosition = new SmoothDampVector3B(_characterTransform.position + _currentCameraData.CameraPositionOffset, _currentCameraData.CameraPositionOffsetSmoothTime);
		}

		public void SetCurrentCharacterState(CharacterState nextCharacterState)
		{
			CharacterState currentCharacterState = _currentCharacterState;
			_currentCharacterState = nextCharacterState;
			if (_currentCharacterState != null)
			{
				CameraData = _currentCharacterState.CameraData;
				if (currentCharacterState == null)
				{
					_cameraTarget = new SmoothDampVector3B(_currentCameraData.CameraTargetOffset + _characterTransform.position, _currentCameraData.CameraTargetOffsetSmoothTime);
					_cameraPosition = new SmoothDampVector3B(_currentCameraData.CameraPositionOffset + _characterTransform.position, _currentCameraData.CameraPositionOffsetSmoothTime);
				}
				else
				{
					_cameraTarget.SmoothTime = _currentCameraData.CameraTargetOffsetSmoothTime;
					_cameraPosition.SmoothTime = _currentCameraData.CameraPositionOffsetSmoothTime;
				}
			}
			else
			{
				SetCameraDataForcefully(GetDefaultCameraDataForMenu());
			}
		}

		protected void Awake()
		{
			_lastZ = base.transform.position.z;
			_camera = GetComponent<Camera>();
			if (instance == null)
			{
				instance = this;
			}
			_fieldOfViewSmoothDampFloat = new SmoothDampFloat(CameraData.FIELD_OF_VIEW_DEFAULT / _camera.aspect, CameraData.FIELD_OF_VIEW_SMOOTH_TIME_DEFAULT);
			_cameraTarget = new SmoothDampVector3B(CameraData.CAMERA_POSITION_OFFSET_DEFAULT, CameraData.CAMERA_POSITION_OFFSET_SMOOTH_TIME_DEFAULT);
			_cameraPosition = new SmoothDampVector3B(CameraData.CAMERA_TARGET_OFFSET_DEFAULT, CameraData.CAMERA_TARGET_OFFSET_SMOOTH_TIME_DEFAULT);
		}

		protected void Start()
		{
			_character = Game.Instance.Character;
			_characterTransform = Game.Instance.Character.transform;
		}

		protected void LateUpdate()
		{
			if (_currentCameraData == null || _currentCameraData.CameraDataMode == CameraDataMode.CameraUpdateDisabled)
			{
				return;
			}
			if (_currentCameraData.CameraDataMode == CameraDataMode.CameraUpdateEnabled_UseMyCameraData)
			{
				Vector3 zero = Vector3.zero;
				zero = ((offsetDeltaCurve == null || !(_character.z < _cameraModifierColliderEndZ)) ? Vector3.zero : offsetDeltaCurve.Evaluate(_character.z - _cameraModifierColliderStartZ));
				Vector3 position = _characterTransform.position;
				Vector3 target = default(Vector3);
				target.x = (position.x + _currentCameraData.CameraTargetOffset.x) * _cameraModifierX;
				if (_currentCameraData.DontMoveInY)
				{
					target.y = _cameraTarget.TargetY;
				}
				else if (_character.IsDoubleJumping)
				{
					if (_character.IsJumpingHigher)
					{
						target.y = 0.8f * position.y + _currentCameraData.CameraTargetOffset.y;
					}
					else
					{
						target.y = 0.5f * (position.y + _character.LastGroundedY) + _currentCameraData.CameraTargetOffset.y;
					}
				}
				else if (!_currentCameraData.UseLastGroundedY || _hasSuperSneakers || _character.IsInLipFlight)
				{
					target.y = 0.5f * (position.y + _character.LastGroundedY) + _currentCameraData.CameraTargetOffset.y;
				}
				else if (_character.Hoverboard.isActive && _character.Hoverboard.IsJumper)
				{
					target.y = 0.5f * (position.y + _character.LastGroundedY) + _currentCameraData.CameraTargetOffset.y;
				}
				else
				{
					if (position.y < _character.LastGroundedY)
					{
						target.y = position.y;
					}
					else
					{
						target.y = _character.LastGroundedY;
					}
					target.y += _currentCameraData.CameraTargetOffset.y;
				}
				target.z = position.z + _currentCameraData.CameraTargetOffset.z;
				_cameraTarget.Target = target;
				_cameraTarget.Update();
				target.y = Mathf.Clamp(_cameraTarget.Value.y, position.y - 5f, position.y + 30f);
				_target = new Vector3(_cameraTarget.Value.x, target.y + zero.y * _cameraModifierY, _cameraTarget.Value.z);
				Vector3 target2 = default(Vector3);
				target2.x = ((_currentCameraData.CameraPositionOffset.x != 0f) ? (position.x + _currentCameraData.CameraPositionOffset.x) : _target.x);
				target2.y = _target.y + _currentCameraData.CameraPositionOffset.y - _currentCameraData.CameraTargetOffset.y;
				target2.z = position.z + _currentCameraData.CameraPositionOffset.z;
				_cameraPosition.Target = target2;
				_cameraPosition.Update();
				_position = new Vector3(_cameraPosition.Value.x, _cameraPosition.Value.y + zero.y, _cameraPosition.Value.z);
				if (_character.IsInsideSubway)
				{
					float subwayMaxY = _character.SubwayMaxY;
					_position.y = Mathf.Min(subwayMaxY, _position.y);
					_target = _position - _currentCameraData.CameraPositionOffset + _currentCameraData.CameraTargetOffset;
				}
				base.transform.position = _position;
				base.transform.LookAt(_target);
				if (_tweenTimeTransform / _currentCameraData.TransformTweenDuration < 1f)
				{
					Vector3 eulerAngles = base.transform.rotation.eulerAngles;
					Vector3 position2 = base.transform.position;
					position2.y = Mathf.SmoothStep(_previousCameraEndYPosition, _position.y, _tweenTimeTransform / _currentCameraData.TransformTweenDuration);
					eulerAngles.x = Mathf.LerpAngle(_previousCameraEndXRotation, base.transform.rotation.eulerAngles.x, _tweenTimeTransform / _currentCameraData.TransformTweenDuration);
					base.transform.position = position2;
					base.transform.rotation = Quaternion.Euler(eulerAngles);
					_tweenTimeTransform += Time.deltaTime;
				}
				base.transform.position = base.transform.position + _shake;
				if (Mathf.Abs(_camera.fieldOfView - _fieldOfViewSmoothDampFloat.Target) > 0.5f)
				{
					_fieldOfViewSmoothDampFloat.Update();
				}
				_speed = (_position.z - _lastZ) / Time.deltaTime;
				if (float.IsNaN(Speed))
				{
					_speed = 0f;
				}
				_lastZ = _position.z;
			}
			else if (CameraData.CameraDataMode == CameraDataMode.CameraUpdateEnabled_DoNotUseMyCameraData)
			{
				base.transform.position = _position;
				base.transform.LookAt(_target);
				_cameraTarget.Value = _target;
				_cameraTarget.Update();
				_cameraPosition.Target = _position;
				_cameraPosition.Update();
			}
		}

		private void DebugLogCameraDetails()
		{
			if (base.transform.position != _lastCameraTransformPosition || _target != _lastCameraTarget)
			{
				_lastCameraTransformPosition = base.transform.position;
				_lastCameraTarget = _target;
			}
		}

		protected void OnDrawGizmos()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawLine(_position, _target);
		}

		public void Shake()
		{
			_diff = Vector3.zero;
			float amplitude = 100f;
			StartCoroutine(pTween.To(0.3f, delegate(float t)
			{
				_diff += Random.insideUnitSphere;
				_shake = (1f - t) * _diff * amplitude * Time.deltaTime;
			}));
		}

		public void ResetShake()
		{
			_shake = Vector3.zero;
		}

		public void Shake(float intensity)
		{
			_shake = Random.insideUnitSphere * intensity * Time.deltaTime;
		}

		public void FOVGip(float time, float multiplier)
		{
			if (_fovGipping)
			{
				return;
			}
			_fovGipping = true;
			float startFOV = _camera.fieldOfView;
			StartCoroutine(pTween.To(time, delegate(float t)
			{
				if ((double)t < 0.5)
				{
					_camera.fieldOfView = Mathf.Lerp(startFOV, startFOV * multiplier, t * 2f);
				}
				else
				{
					_camera.fieldOfView = Mathf.Lerp(startFOV * multiplier, startFOV, t * 2f - 1f);
				}
				if (t == 1f)
				{
					_fovGipping = false;
				}
			}));
		}

		public void SetFOV(float addedFOV)
		{
			_customhighSpeedFOV = addedFOV;
			StopCoroutine("FOVTarget_Coroutine");
			StartCoroutine("FOVTarget_Coroutine");
		}

		private IEnumerator FOVTarget_Coroutine()
		{
			while (true)
			{
				yield return null;
			}
		}

		public void RevertFOV()
		{
			StopCoroutine("FOVTarget_Coroutine");
		}

		public void EnterCameraModifierCollider(float colliderLength)
		{
			_cameraModifierColliderStartZ = _character.z;
			_cameraModifierColliderEndZ = _cameraModifierColliderStartZ + colliderLength;
			offsetDeltaCurve = new Curve();
			offsetDeltaCurve.AddKey(0f, Vector3.zero, -Vector3.up, -Vector3.up);
			offsetDeltaCurve.AddKey(colliderLength / 2f, Vector3.up * tunnelDelta);
			offsetDeltaCurve.AddKey(colliderLength, Vector3.zero, Vector3.up * 0.001f, Vector3.up * 0.001f);
		}

		public void ExitCameraModifierCollider()
		{
			offsetDeltaCurve = null;
		}

		public void Game_OnCharacterStateChanged(object sender, CharacterStateChangedEventArgs characterStateChangedEventArgs)
		{
			if (_characterTransform == null)
			{
				_characterTransform = Game.Instance.Character.transform;
			}
			if (_currentCharacterState == null || (_currentCharacterState != characterStateChangedEventArgs.NewCharacterState && characterStateChangedEventArgs.NewCharacterState != null && characterStateChangedEventArgs.NewCharacterState.CameraData.CameraDataMode != 0 && characterStateChangedEventArgs.NewCharacterState != characterStateChangedEventArgs.OldCharacterState))
			{
				SetCurrentCharacterState(characterStateChangedEventArgs.NewCharacterState);
			}
		}

		public void CharacterModifierCollection_OnChanged(object sender, CharacterModifierCollectionChangedEventArgs characterModifierCollectionChangedEventArgs)
		{
			CharacterModifierCollectionChangeType characterModifierCollectionChangeType = characterModifierCollectionChangedEventArgs.CharacterModifierCollectionChangeType;
			CharacterModifier characterModifier = characterModifierCollectionChangedEventArgs.CharacterModifier;
			switch (characterModifierCollectionChangeType)
			{
			case CharacterModifierCollectionChangeType.Added:
				if (characterModifier.GetType() == typeof(SuperSneakers))
				{
					_hasSuperSneakers = true;
					_previousCameraEndYPosition = base.transform.position.y;
					_previousCameraEndXRotation = base.transform.rotation.eulerAngles.x;
					_tweenTimeTransform = 0f;
				}
				break;
			case CharacterModifierCollectionChangeType.Removed:
				if (characterModifier.GetType() == typeof(SuperSneakers))
				{
					_hasSuperSneakers = false;
					_previousCameraEndYPosition = base.transform.position.y;
					_previousCameraEndXRotation = base.transform.rotation.eulerAngles.x;
					_tweenTimeTransform = 0f;
				}
				break;
			}
		}

		public CameraData GetDefaultCameraDataForMenu()
		{
			CameraData defaultCameraData = GetDefaultCameraData();
			defaultCameraData.CameraDataMode = CameraDataMode.CameraUpdateDisabled;
			defaultCameraData.FieldOfView.Target = 43f / _camera.aspect;
			defaultCameraData.FieldOfView.SmoothTime = 1f;
			return defaultCameraData;
		}

		public CameraData GetDefaultCameraData()
		{
			return new CameraData();
		}
	}
}
