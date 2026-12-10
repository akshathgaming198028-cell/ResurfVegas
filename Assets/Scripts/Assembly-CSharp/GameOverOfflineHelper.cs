using System.Collections;
using JetBrains.Annotations;
using Kiloo.Plugins.GameCenter;
using UnityEngine;

public class GameOverOfflineHelper : MonoBehaviour
{
	public GameObject FacebookLoginButton;

	public GameObject GameCenterLoginButton;

	public UISprite FacebookIcon;

	public UISprite GameCenterIcon;

	[UsedImplicitly]
	private void Start()
	{
		if (!GameCenter.IsSupported() && GameCenterLoginButton != null && FacebookLoginButton != null)
		{
			GameCenterLoginButton.SetActive(false);
			Object.Destroy(GameCenterLoginButton);
			Vector3 localPosition = FacebookLoginButton.transform.localPosition;
			localPosition.x = 0f;
			FacebookLoginButton.transform.localPosition = localPosition;
		}
	}

	public void EnableButtons()
	{
	}

	public void DisableButtons()
	{
	}

	private IEnumerator AnimateAlpha(UISprite sprite1, UISprite sprite2, float duration, float toAlpha)
	{
		float fromAlpha = sprite1.alpha;
		float factor2 = 0f;
		while (factor2 < 1f)
		{
			factor2 += Time.deltaTime / duration;
			factor2 = Mathf.Clamp01(factor2);
			sprite1.alpha = Mathf.Lerp(fromAlpha, toAlpha, factor2);
			sprite2.alpha = Mathf.Lerp(fromAlpha, toAlpha, factor2);
			yield return null;
		}
		sprite1.alpha = toAlpha;
		sprite2.alpha = toAlpha;
		HandleColliders(true);
	}

	private void HandleColliders(bool AddNow)
	{
		if (AddNow)
		{
			NGUITools.AddWidgetCollider(FacebookLoginButton);
		}
		else if (FacebookLoginButton.GetComponent<Collider>() != null)
		{
			Object.Destroy(FacebookLoginButton.GetComponent<Collider>());
		}
	}
}
