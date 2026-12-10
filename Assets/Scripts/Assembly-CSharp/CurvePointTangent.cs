using UnityEngine;

public class CurvePointTangent : MonoBehaviour
{
	public void OnDrawGizmosSelected()
	{
		if (transform.parent != null)
		{
			CurvePoint component = transform.parent.GetComponent<CurvePoint>();
			component.OnDrawGizmosSelected();
		}
	}
}
