using UnityEngine;

public class ParticleSystemSizeScaler : MonoBehaviour
{
	private void Start()
	{
		ParticleSystem component = GetComponent<ParticleSystem>();
		component.startSize *= transform.lossyScale.x;
		component.Stop();
		component.Play(true);
	}
}
