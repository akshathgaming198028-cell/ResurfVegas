using System;
using System.Collections.Generic;
using SYBO.Common.Components.Singleton;
using UnityEngine;

public class AssetBundleFactory<T> where T : UnityEngine.Object
{
	private Dictionary<string, int> _requests = new Dictionary<string, int>();

	private Dictionary<string, List<Disposable<T>>> _disposableReferences = new Dictionary<string, List<Disposable<T>>>();

	private bool _isComponent;

	private List<string> _toRemove = new List<string>();

	public AssetBundleFactory()
	{
		_isComponent = typeof(Component).IsAssignableFrom(typeof(T));
		Factories instance = SingletonMonobehavior<Factories>.Instance;
		instance.OnLateUpdate = (Action)Delegate.Combine(instance.OnLateUpdate, new Action(HandleOnLateUpdate));
	}

	public void RequestItemInstance(string name, Action<T> onSuccess)
	{
		name = name.ToLower();
		if (!_requests.ContainsKey(name))
		{
			_requests.Add(name, 0);
		}
		Dictionary<string, int> requests;
		Dictionary<string, int> dictionary = (requests = _requests);
		string key2;
		string key = (key2 = name);
		int num = requests[key2];
		dictionary[key] = num + 1;
		AssetBundle assetBundle = AssetBundleManager.Instance.GetAssetBundle(name);
		if (assetBundle == null)
		{
			onSuccess((T)null);
		}
		else
		{
			LoadAssetFromBundles(assetBundle, name, onSuccess);
		}
	}

	public void LoadAssetFromBundles(AssetBundle bundle, string name, Action<T> onSucces)
	{
		T original = ((!_isComponent) ? bundle.LoadAsset<T>(name) : bundle.LoadAsset<GameObject>(name).GetComponent<T>());
		Disposable<T> disposable = new Disposable<T>(UnityEngine.Object.Instantiate(original));
		if (!_disposableReferences.ContainsKey(name))
		{
			_disposableReferences.Add(name, new List<Disposable<T>>());
		}
		_disposableReferences[name].Add(disposable);
		Dictionary<string, int> requests;
		Dictionary<string, int> dictionary = (requests = _requests);
		string key2;
		string key = (key2 = name);
		int num = requests[key2];
		dictionary[key] = num - 1;
		if (onSucces != null)
		{
			onSucces(disposable.ReferencedObject);
		}
	}

	private void HandleOnLateUpdate()
	{
		_toRemove.Clear();
		Dictionary<string, List<Disposable<T>>>.Enumerator enumerator = _disposableReferences.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string key = enumerator.Current.Key;
			List<Disposable<T>> list = _disposableReferences[key];
			int num = 0;
			while (num < list.Count)
			{
				if (list[num].ReferencedObject == null)
				{
					list.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
			if (list.Count == 0 && _requests[key] == 0)
			{
				_toRemove.Add(key);
			}
		}
		for (int i = 0; i < _toRemove.Count; i++)
		{
			_disposableReferences.Remove(_toRemove[i]);
			AssetBundleManager.Instance.UnloadAssetBundle(_toRemove[i], true);
		}
	}
}
