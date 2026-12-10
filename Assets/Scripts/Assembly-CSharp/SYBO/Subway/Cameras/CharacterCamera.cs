using UnityEngine;

namespace SYBO.Subway.Cameras
{
	public class CharacterCamera : MonoBehaviour
	{
		[SerializeField]
		private EnvironmentBackground _environmentBackground;

		public Vector3 Position;

		public Vector3 Target;

		public float Speed;

		private Camera _camera;

		private float _lastZ;

		private Vector3 _shake = Vector3.zero;

		private Vector3 _diff = Vector3.zero;

		private bool _fovGipping;

		// Last designed FOV passed to GetRunFOV, re-applied after a screen rotation.
		private float _lastDesignedFOV = -1f;

		private float _fovReapplyUntil = -1f;

		private const float FOVReapplySeconds = 2f;

		private static CharacterCamera instance;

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

		protected void Awake()
		{
			_lastZ = base.transform.position.z;
			_camera = GetComponent<Camera>();
		}

		protected void Start()
		{
		}

		protected void LateUpdate()
		{
			base.transform.position = Position + _shake;
			base.transform.LookAt(Target + _shake);
			Speed = (Position.z - _lastZ) / Time.deltaTime;
			if (float.IsNaN(Speed))
			{
				Speed = 0f;
			}
			_lastZ = Position.z;
			// After a rotation, keep the FOV at the current orientation's value for a short
			// time, so a state transition still running from before the rotation cannot leave a stale FOV.
			if (_lastDesignedFOV > 0f && Time.realtimeSinceStartup < _fovReapplyUntil)
			{
				_camera.fieldOfView = GetRunFOV(_lastDesignedFOV);
			}
		}

		// Called by RootScaler when Screen.width/height change (rotation).
		public void RefreshForScreenChange()
		{
			if (_camera == null)
			{
				return;
			}
			_fovReapplyUntil = Time.realtimeSinceStartup + FOVReapplySeconds;
			if (_lastDesignedFOV > 0f)
			{
				_camera.fieldOfView = GetRunFOV(_lastDesignedFOV);
			}
		}

		protected void OnDrawGizmos()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawLine(Position, Target);
		}

		// Landscape vertical FOV = designed value x 4/3 (60 -> 80 degrees), measured from the wanted landscape look.
		private const float LandscapeRunFOVScale = 4f / 3f;

		// Vertical FOV for a designed run FOV value.
		// Portrait (not landscape): the original designed / aspect formula, unchanged.
		// Landscape: the designed value is used directly as the vertical FOV (PC-style wide view).
		public float GetRunFOV(float designedFOV)
		{
			_lastDesignedFOV = designedFOV;
			if (Screen.width > Screen.height)
			{
				return designedFOV * LandscapeRunFOVScale;
			}
			return designedFOV / _camera.aspect;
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

		public void Game_OnCharacterStateChanged(object sender, CharacterStateChangedEventArgs characterStateChangedEventArgs)
		{
		}
	}
}
