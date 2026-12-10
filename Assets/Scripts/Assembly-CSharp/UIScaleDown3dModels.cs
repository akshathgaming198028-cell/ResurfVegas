using UnityEngine;

public class UIScaleDown3dModels : MonoBehaviour
{
	public enum ScaleAnchorType
	{
		CharacterAnchor = 0,
		GameOverAnchor = 1,
		TutorialPupupAnchor = 2
	}

	public ScaleAnchorType anchorType;

	private void OnEnable()
	{
		if (DeviceInfo.Instance.formFactor == DeviceInfo.FormFactor.iPad)
		{
			transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
		}
		else if (DeviceInfo.Instance.formFactor == DeviceInfo.FormFactor.iPhone5)
		{
			transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
		}
		else if (DeviceInfo.Instance.formFactor == DeviceInfo.FormFactor.small)
		{
			if (anchorType == ScaleAnchorType.CharacterAnchor)
			{
				transform.localPosition = new Vector3(-80f, -39f, 20f);
			}
			else if (anchorType == ScaleAnchorType.TutorialPupupAnchor)
			{
				transform.localPosition = new Vector3(75f, 10f, 30f);
			}
			else if (anchorType == ScaleAnchorType.GameOverAnchor)
			{
				transform.localPosition = new Vector3(-75f, 10f, 30f);
			}
			transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
		}
		else if (DeviceInfo.Instance.formFactor == DeviceInfo.FormFactor.medium)
		{
			if (anchorType == ScaleAnchorType.CharacterAnchor)
			{
				transform.localPosition = new Vector3(-80f, -39f, 20f);
			}
			else if (anchorType == ScaleAnchorType.TutorialPupupAnchor)
			{
				transform.localPosition = new Vector3(75f, 10f, 30f);
			}
			else if (anchorType == ScaleAnchorType.GameOverAnchor)
			{
				transform.localPosition = new Vector3(-75f, 10f, 30f);
			}
			transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
		}
		else if (DeviceInfo.Instance.formFactor == DeviceInfo.FormFactor.large)
		{
			if (anchorType == ScaleAnchorType.CharacterAnchor)
			{
				transform.localPosition = new Vector3(-80f, -39f, 20f);
			}
			else if (anchorType == ScaleAnchorType.TutorialPupupAnchor)
			{
				transform.localPosition = new Vector3(75f, 10f, 30f);
			}
			else if (anchorType == ScaleAnchorType.GameOverAnchor)
			{
				transform.localPosition = new Vector3(-75f, 10f, 30f);
			}
			transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
		}
	}
}
