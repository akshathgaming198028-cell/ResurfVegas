using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Extensions;
using UnityEngine;

namespace Kiloo.Common.Utility
{
	public class StaticUpdater : MonoBehaviour
	{
		private static StaticUpdater _instance;

		public static StaticUpdater instance
		{
			get
			{
				if (_instance == null)
				{
					GameObject gameObject = new GameObject("StaticUpdater");
					_instance = gameObject.GetOrAdd<StaticUpdater>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
				return _instance;
			}
		}

		[method: MethodImpl(32)]
		public event Action<float> onUpdate;

		[method: MethodImpl(32)]
		public event Action<float> onLateUpdate;

		[UsedImplicitly]
		private void Update()
		{
			this.onUpdate.SafeInvoke(Time.unscaledDeltaTime);
		}

		private void LateUpdate()
		{
			this.onLateUpdate.SafeInvoke(Time.unscaledDeltaTime);
		}
	}
}
