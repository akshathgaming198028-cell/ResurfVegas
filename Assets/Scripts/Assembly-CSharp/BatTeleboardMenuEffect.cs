using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatTeleboardMenuEffect : ATeleboardMenuEffect
{
	[SerializeField]
	private EffectPlayer _poof1;

	[SerializeField]
	private EffectPlayer _poof2;

	private bool _lastWas1;

	private Renderer[] _cachedRenderers;

	private float _reappearDelay = 0.2f;

	[SerializeField]
	private float _offsetDistance = -1f;

	[SerializeField]
	private float _scale = 0.9f;

	private Camera _camera;

	private void OnEnable()
	{
		_poof1.gameObject.SetActive(false);
		_poof2.gameObject.SetActive(false);
		_camera = NGUITools.FindCameraForLayer(Layers.Instance._3DGUI);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
		if (_cachedRenderers != null && _cachedRenderers[0] != null)
		{
			SetRenderersActive(null, true);
		}
	}

	private void OnDestroy()
	{
		StopAllCoroutines();
	}

	public override void Initialize(Transform root)
	{
		base.Initialize(root);
		base.transform.parent = root;
		base.transform.localPosition = Vector3.zero;
		base.transform.localScale = Vector3.one * _scale;
		base.transform.rotation = Quaternion.identity;
		base.transform.parent = null;
	}

	private void SetRenderersActive(CharacterModel characterModel, bool state)
	{
		if (_cachedRenderers == null && characterModel != null)
		{
			List<Renderer> list = new List<Renderer>(characterModel.GetComponentsInChildren<Renderer>());
			int num = 0;
			while (num < list.Count)
			{
				if (!list[num].enabled)
				{
					list.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
			_cachedRenderers = list.ToArray();
		}
		if (_cachedRenderers != null && _cachedRenderers.Length > 0 && _cachedRenderers[0] != null)
		{
			for (int i = 0; i < _cachedRenderers.Length; i++)
			{
				_cachedRenderers[i].enabled = state;
			}
		}
	}

	public override void StartTeleboardEffect(float duration, CharacterModel characterModel)
	{
		SetRenderersActive(characterModel, false);
		_poof1.gameObject.SetActive(false);
		_poof2.gameObject.SetActive(false);
		Vector3 vector = (characterModel.CharacterRig.Hip.position - _camera.transform.position).normalized * _offsetDistance;
		if (_lastWas1)
		{
			_poof2.transform.position = characterModel.CharacterRig.Hip.position + vector;
			_poof2.gameObject.SetActive(true);
		}
		else
		{
			_poof1.transform.position = characterModel.CharacterRig.Hip.position + vector;
			_poof1.gameObject.SetActive(true);
		}
		_lastWas1 = !_lastWas1;
	}

	public override void EndTeleboardEffect(float duration, CharacterModel characterModel)
	{
		StartCoroutine(DelayEndPoof(duration, characterModel));
	}

	private IEnumerator DelayEndPoof(float duration, CharacterModel characterModel)
	{
		Vector3 offset = (characterModel.CharacterRig.Hip.position - _camera.transform.position).normalized * _offsetDistance;
		if (_lastWas1)
		{
			_poof2.transform.position = characterModel.CharacterRig.Hip.position + offset;
			_poof2.gameObject.SetActive(true);
		}
		else
		{
			_poof1.transform.position = characterModel.CharacterRig.Hip.position + offset;
			_poof1.gameObject.SetActive(true);
		}
		yield return new WaitForSeconds(_reappearDelay);
		SetRenderersActive(characterModel, true);
	}
}
