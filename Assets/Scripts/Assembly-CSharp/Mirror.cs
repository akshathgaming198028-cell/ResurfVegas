using UnityEngine;

public class Mirror : MonoBehaviour
{
	private Transform[] children;

	private TrackObject trackObject;

	private void Awake()
	{
		trackObject = GetComponent<TrackObject>() ?? gameObject.AddComponent<TrackObject>();
		trackObject.OnActivate += OnActivate;
		children = new Transform[transform.childCount];
		for (int i = 0; i < transform.childCount; i++)
		{
			children[i] = transform.GetChild(i);
		}
	}

	public void OnActivate()
	{
		int num = Random.Range(0, 2) * 2 - 1;
		for (int i = 0; i < children.Length; i++)
		{
			if (children[i] != null)
			{
				Vector3 localPosition = children[i].localPosition;
				localPosition.x *= num;
				children[i].localPosition = localPosition;
			}
		}
	}
}
