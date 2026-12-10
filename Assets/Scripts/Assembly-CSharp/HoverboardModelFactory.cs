using System.Collections.Generic;
using SYBO.Common.Components.Singleton;
using UnityEngine;

public class HoverboardModelFactory : SingletonMonobehavior<HoverboardModelFactory>
{
	internal HoverboardManager hoverboardManager;

	private void Awake()
	{
		hoverboardManager = HoverboardManager.Instance;
	}

	public HoverboardBundle RequestHoverboardInstance(string name)
	{
		string text = "Prefabs/HoverboardAssets/" + name;
		Object @object = Resources.Load(text);
		if (@object == null)
		{
			SDebug.LogErrorFormat("Failed to load board bundle from: {0} for name:{1}", text, name);
			return null;
		}
		GameObject gameObject = Object.Instantiate(@object) as GameObject;
		return gameObject.GetComponent<HoverboardBundle>();
	}

	public HoverboardBundle RequestEquippedHoverboardInstance()
	{
		return RequestHoverboardInstance(PlayerInfo.Instance.currentHoverboard.ToString());
	}

	public HoverboardBundle RequestRandomHoverboardInstance()
	{
		List<Hoverboards.BoardType> randomBoardList = MysteryPowerup.GetRandomBoardList();
		int index = Random.Range(0, randomBoardList.Count);
		if (randomBoardList.Count > 0)
		{
			return RequestHoverboardInstance(randomBoardList[index].ToString());
		}
		SDebug.LogError("The eligible board list is empty.");
		return null;
	}
}
