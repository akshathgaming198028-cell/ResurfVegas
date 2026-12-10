using System.Collections;
using UnityEngine;

namespace SYBO.Components.Utilities.Examples
{
	public class ReallySimpleAudioSpawner : MonoBehaviour
	{
		public AudioSource prefab;

		public AudioSource musicPrefab;

		public float spawnInterval = 2f;

		private SpawnPool pool;

		private void Start()
		{
			pool = GetComponent<SpawnPool>();
			StartCoroutine(Spawner());
			if (musicPrefab != null)
			{
				StartCoroutine(MusicSpawner());
			}
		}

		private IEnumerator MusicSpawner()
		{
			AudioSource music3 = pool.Spawn(musicPrefab);
			yield return new WaitForSeconds(2f);
			pool.Despawn(music3.transform);
			yield return new WaitForSeconds(1f);
			music3 = pool.Spawn(musicPrefab);
			yield return new WaitForSeconds(2f);
			music3.Stop();
			yield return new WaitForSeconds(1f);
			music3 = pool.Spawn(musicPrefab);
			yield return new WaitForSeconds(2f);
			music3.Stop();
		}

		private IEnumerator Spawner()
		{
			while (true)
			{
				AudioSource current = pool.Spawn(prefab, base.transform.position, base.transform.rotation);
				current.pitch = Random.Range(0.7f, 1.4f);
				yield return new WaitForSeconds(spawnInterval);
			}
		}
	}
}
