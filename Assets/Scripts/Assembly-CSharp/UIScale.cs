using UnityEngine;

public class UIScale : MonoBehaviour
{
	private Vector2 iPadSize = new Vector2(390f, 520f);

	private void Start()
	{
		if (DeviceInfo.Instance.formFactor == DeviceInfo.FormFactor.iPad)
		{
			transform.localScale = new Vector3(iPadSize.x, iPadSize.y, transform.localScale.z);
		}
	}
}
