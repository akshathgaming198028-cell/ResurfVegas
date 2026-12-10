using UnityEngine;

namespace Kiloo.Common.Utility
{
	public class UnityManager<T> : MonoBehaviour where T : UnityManager<T>
	{
		private static T _instance;

		public static T instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new GameObject(typeof(T).Name).AddComponent<T>();
					Object.DontDestroyOnLoad(_instance);
				}
				return _instance;
			}
		}
	}
}
