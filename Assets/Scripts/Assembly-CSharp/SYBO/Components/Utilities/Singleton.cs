using System;
using System.Reflection;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	public abstract class Singleton : MonoBehaviour
	{
		public abstract Singleton GetInstance();
	}
	public abstract class Singleton<T> : Singleton, ISingleton where T : Singleton<T>
	{
		private static T _instance;

		public static T Instance
		{
			get
			{
				if (!Application.isPlaying)
				{
					return (T)null;
				}
				if (_instance == null)
				{
					Attribute customAttribute = ReflectionWrapper.GetCustomAttribute(typeof(T), typeof(PrefabPathAttribute));
					if (customAttribute != null)
					{
						string text = (customAttribute as PrefabPathAttribute).Path;
						if (text.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
						{
							text = text.Substring(0, text.Length - 7);
						}
						GameObject gameObject = Resources.Load<GameObject>(text);
						if (gameObject == null)
						{
							return (T)null;
						}
						gameObject = UnityEngine.Object.Instantiate(gameObject);
						Instance = gameObject.GetComponent<T>();
						return _instance;
					}
					MethodInfo method = ReflectionWrapper.GetMethod(typeof(T), "Construct", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
					Instance = method.Invoke(null, new object[1] { typeof(T) }) as T;
					return _instance;
				}
				return _instance;
			}
			protected set
			{
				if (Application.isPlaying && !(value == null) && !(_instance == value))
				{
					if (_instance != null)
					{
						throw new Exception(string.Format("Attempting to set the {0}.Instance it has already been set.", typeof(T).Name));
					}
					SingletonManager.Instance.RegisterSingleton(value);
					_instance = value;
				}
			}
		}

		void ISingleton.Register()
		{
			_instance = this as T;
		}

		public override Singleton GetInstance()
		{
			Instance = UnityEngine.Object.Instantiate(this) as T;
			return Instance;
		}

		protected virtual void Awake()
		{
			Instance = this as T;
		}

		protected static object Construct(Type type)
		{
			GameObject gameObject = new GameObject(type.Name, type);
			return gameObject.GetComponent(type) as T;
		}
	}
}
