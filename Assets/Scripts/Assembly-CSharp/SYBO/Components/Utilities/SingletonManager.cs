using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	[Serializable]
	public class SingletonManager : ScriptableObject
	{
		public List<Singleton> singletons = new List<Singleton>();

		private static SingletonManager _instance;

		public static SingletonManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = UnityEngine.Object.FindObjectOfType<SingletonManager>();
					if (_instance == null)
					{
						_instance = ScriptableObject.CreateInstance<SingletonManager>();
					}
				}
				return _instance;
			}
		}

		private void OnEnable()
		{
			_instance = this;
			for (int i = 0; i < singletons.Count; i++)
			{
				(singletons[i] as ISingleton).Register();
			}
		}

		public void RegisterSingleton(Singleton singleton)
		{
			singletons.Add(singleton);
		}
	}
}
