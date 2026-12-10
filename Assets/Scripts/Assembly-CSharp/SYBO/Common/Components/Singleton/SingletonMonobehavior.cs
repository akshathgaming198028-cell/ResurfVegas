using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Common.Components.Singleton
{
	public abstract class SingletonMonobehavior<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T _instance;

		private static bool _initialized;

		private static bool _initializing;

		public static T Instance
		{
			get
			{
				if (!IsInstantiated)
				{
					CreateInstance();
				}
				if (_instance != null)
				{
					InitializeInstance();
				}
				return _instance;
			}
		}

		public static bool IsInstantiated
		{
			get
			{
				if (_instance == null && Application.isEditor && !Application.isPlaying)
				{
					_instance = UnityEngine.Object.FindObjectOfType<T>();
				}
				return _instance != null;
			}
		}

		[method: MethodImpl(32)]
		public static event Action<T> OnInitialized;

		public static T Instantiate()
		{
			return Instance;
		}

		private static T CreateInstance()
		{
			if (!IsInstantiated)
			{
				_instance = Utils.FindObject<T>(false);
				if (_instance == null)
				{
					GameObject gameObject = null;
					Type typeFromHandle = typeof(T);
					if (typeFromHandle.IsDefined(typeof(PrefabPathAttribute), true))
					{
						PrefabPathAttribute prefabPathAttribute = (PrefabPathAttribute)Utils.GetCustomAttribute(typeFromHandle, typeof(PrefabPathAttribute));
						string text = prefabPathAttribute.Name;
						try
						{
							gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(text, typeof(GameObject)));
						}
						catch (Exception ex)
						{
							SDebug.LogError("Could not instantiate prefab of " + text + ": " + ex.Message + "\n" + ex.StackTrace);
						}
					}
					else
					{
						gameObject = new GameObject();
					}
					_instance = gameObject.GetComponent<T>();
					if (_instance == null)
					{
						_instance = gameObject.AddComponent<T>();
					}
					gameObject.name = _instance.GetType().Name;
					if (Application.isEditor && !Application.isPlaying)
					{
						gameObject.hideFlags = HideFlags.DontSave;
					}
					if (Application.isPlaying)
					{
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
					}
				}
			}
			return _instance;
		}

		private static void InitializeInstance()
		{
			if (!_initialized && !_initializing)
			{
				_initializing = true;
				typeof(SingletonMonobehavior<T>).GetMethod("Initialize", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_instance, null);
				_initialized = true;
				_initializing = false;
				RaiseOnInitialized();
			}
		}

		private static void RaiseOnInitialized()
		{
			if (SingletonMonobehavior<T>.OnInitialized != null)
			{
				SingletonMonobehavior<T>.OnInitialized(_instance);
			}
		}

		public static void Destroy()
		{
			if (IsInstantiated)
			{
				if (_instance.gameObject != null)
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(_instance.gameObject);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(_instance.gameObject);
					}
				}
				_instance = (T)null;
			}
			_initialized = false;
		}

		protected virtual void Initialize()
		{
		}

		private void Awake()
		{
			if (_instance == null)
			{
				_instance = this as T;
			}
		}

		private void OnDestroy()
		{
			_instance = (T)null;
			_initialized = false;
		}
	}
}
