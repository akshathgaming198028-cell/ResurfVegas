using System;
using System.Collections.Generic;
using System.Reflection;
using SYBO.Subway;
using UnityEngine;

public class KeyboardMenuNavigator : MonoBehaviour
{
	private struct Candidate
	{
		public GameObject go;

		public UIWidget widget;

		public UIPanel root;

		public Vector2 center;
	}

	private const float HIGHLIGHT_MARGIN = 6f;

	private const float HIGHLIGHT_THICKNESS = 4f;

	private const float HIGHLIGHT_CORNER_RADIUS = 14f;

	private const float LAYER_RECHECK_INTERVAL = 0.25f;

	private const int HIGHLIGHT_CACHE_LIMIT = 48;

	private static readonly Color HIGHLIGHT_COLOR = new Color(1f, 0.82f, 0.25f, 1f);

	private static KeyboardMenuNavigator _instance;

	private static readonly Dictionary<Type, bool> _hasOnClickCache = new Dictionary<Type, bool>();

	private readonly List<Candidate> _all = new List<Candidate>();

	private readonly List<Candidate> _layer = new List<Candidate>();

	private readonly Dictionary<int, GameObject> _rememberedFocus = new Dictionary<int, GameObject>();

	private readonly Dictionary<long, Texture2D> _highlightCache = new Dictionary<long, Texture2D>();

	private GameObject _focused;

	private UIWidget _focusedWidget;

	private bool _highlightVisible;

	private float _nextLayerCheck;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
		if (_instance != null)
		{
			return;
		}
		GameObject gameObject = new GameObject("KeyboardMenuNavigator");
		DontDestroyOnLoad(gameObject);
		_instance = gameObject.AddComponent<KeyboardMenuNavigator>();
	}

	private void Update()
	{
		if (!MenuKeysAllowed())
		{
			ClearFocus();
			_highlightVisible = false;
			return;
		}
		if (Input.touchCount > 0 || Input.GetMouseButtonDown(0))
		{
			_highlightVisible = false;
		}
		if (_focused == null || !_focused.activeInHierarchy || _focusedWidget == null || !_focusedWidget.enabled)
		{
			ClearFocus();
		}
		Vector2 direction = ReadDirection();
		bool submit = ReadSubmit();
		if (direction == Vector2.zero && !submit)
		{
			if (_highlightVisible && _focused != null && Time.unscaledTime >= _nextLayerCheck)
			{
				_nextLayerCheck = Time.unscaledTime + LAYER_RECHECK_INTERVAL;
				CollectTopLayer(_layer);
				if (IndexOf(_layer, _focused) < 0)
				{
					ClearFocus();
				}
			}
			return;
		}
		CollectTopLayer(_layer);
		_nextLayerCheck = Time.unscaledTime + LAYER_RECHECK_INTERVAL;
		if (_layer.Count == 0)
		{
			ClearFocus();
			return;
		}
		int focusIndex = IndexOf(_layer, _focused);
		if (direction != Vector2.zero)
		{
			_highlightVisible = true;
			if (focusIndex < 0)
			{
				SetFocus(FirstOrRemembered());
			}
			else
			{
				int next = FindNeighbour(_layer, focusIndex, direction);
				if (next >= 0)
				{
					SetFocus(_layer[next]);
				}
			}
		}
		else if (submit && _highlightVisible && focusIndex >= 0)
		{
			Press(_focused);
		}
	}

	private void OnGUI()
	{
		if (!_highlightVisible || _focused == null || _focusedWidget == null || Event.current.type != EventType.Repaint)
		{
			return;
		}
		Camera camera = NGUITools.FindCameraForLayer(_focused.layer);
		if (camera == null)
		{
			return;
		}
		Vector3[] corners = _focusedWidget.worldCorners;
		float minX = float.MaxValue;
		float minY = float.MaxValue;
		float maxX = float.MinValue;
		float maxY = float.MinValue;
		for (int i = 0; i < corners.Length; i++)
		{
			Vector3 screen = camera.WorldToScreenPoint(corners[i]);
			minX = Mathf.Min(minX, screen.x);
			minY = Mathf.Min(minY, screen.y);
			maxX = Mathf.Max(maxX, screen.x);
			maxY = Mathf.Max(maxY, screen.y);
		}
		int width = Mathf.Max(1, Mathf.RoundToInt(maxX - minX + HIGHLIGHT_MARGIN * 2f));
		int height = Mathf.Max(1, Mathf.RoundToInt(maxY - minY + HIGHLIGHT_MARGIN * 2f));
		Rect rect = new Rect(minX - HIGHLIGHT_MARGIN, Screen.height - maxY - HIGHLIGHT_MARGIN, width, height);
		Color previous = GUI.color;
		GUI.color = HIGHLIGHT_COLOR;
		GUI.DrawTexture(rect, GetHighlightTexture(width, height));
		GUI.color = previous;
	}

	private static bool MenuKeysAllowed()
	{
		if (UIInput.selection != null)
		{
			return false;
		}
		bool inRunWithoutPopup = Game.Instance != null && Game.Instance.IsInGame.Value && !Game.Instance.IsPaused && !IsPopupOpen();
		return !inRunWithoutPopup;
	}

	private static bool IsPopupOpen()
	{
		return UIScreenController.IsInstanced && !string.IsNullOrEmpty(UIScreenController.Instance.GetCurrentPopupName());
	}

	private static Vector2 ReadDirection()
	{
		if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
		{
			return Vector2.up;
		}
		if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
		{
			return Vector2.down;
		}
		if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
		{
			return Vector2.left;
		}
		if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
		{
			return Vector2.right;
		}
		return Vector2.zero;
	}

	private static bool ReadSubmit()
	{
		return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0);
	}

	private void CollectTopLayer(List<Candidate> result)
	{
		result.Clear();
		_all.Clear();
		CollectAll(_all);
		bool found = false;
		UIPanel topRoot = null;
		int topDepth = int.MinValue;
		for (int i = 0; i < _all.Count; i++)
		{
			int depth = (_all[i].root != null) ? _all[i].root.depth : int.MinValue;
			if (!found || depth > topDepth)
			{
				found = true;
				topRoot = _all[i].root;
				topDepth = depth;
			}
		}
		for (int j = 0; j < _all.Count; j++)
		{
			if (_all[j].root == topRoot)
			{
				result.Add(_all[j]);
			}
		}
		result.Sort(CompareReadingOrder);
	}

	private static void CollectAll(List<Candidate> result)
	{
		MonoBehaviour[] behaviours = FindObjectsOfType<MonoBehaviour>();
		HashSet<GameObject> seen = new HashSet<GameObject>();
		for (int i = 0; i < behaviours.Length; i++)
		{
			MonoBehaviour behaviour = behaviours[i];
			if (!behaviour.enabled || !HasOnClick(behaviour.GetType()))
			{
				continue;
			}
			GameObject go = behaviour.gameObject;
			if (!seen.Add(go))
			{
				continue;
			}
			Candidate candidate;
			if (TryMakeCandidate(go, out candidate))
			{
				result.Add(candidate);
			}
		}
	}

	private static bool TryMakeCandidate(GameObject go, out Candidate candidate)
	{
		candidate = default(Candidate);
		UIWidget widget = go.GetComponent<UIWidget>();
		if (widget == null || !widget.enabled || widget.finalAlpha < 0.01f || !HasEnabledCollider(go))
		{
			return false;
		}
		UIButtonColor buttonColor = go.GetComponent<UIButtonColor>();
		if (buttonColor != null && !buttonColor.isEnabled)
		{
			return false;
		}
		Camera camera = NGUITools.FindCameraForLayer(go.layer);
		if (camera == null)
		{
			return false;
		}
		UIPanel panel = (widget.panel != null) ? widget.panel : NGUITools.FindInParents<UIPanel>(go);
		if (panel != null && !panel.IsVisible(widget))
		{
			return false;
		}
		UIPanel root = panel;
		while (root != null && root.parentPanel != null)
		{
			root = root.parentPanel;
		}
		Vector3[] corners = widget.worldCorners;
		Vector3 screen = camera.WorldToScreenPoint((corners[0] + corners[2]) * 0.5f);
		candidate.go = go;
		candidate.widget = widget;
		candidate.root = root;
		candidate.center = new Vector2(screen.x, screen.y);
		return true;
	}

	private static bool HasEnabledCollider(GameObject go)
	{
		Collider collider = go.GetComponent<Collider>();
		if (collider != null && collider.enabled)
		{
			return true;
		}
		Collider2D collider2D = go.GetComponent<Collider2D>();
		return collider2D != null && collider2D.enabled;
	}

	private static bool HasOnClick(Type type)
	{
		bool result;
		if (_hasOnClickCache.TryGetValue(type, out result))
		{
			return result;
		}
		result = false;
		MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < methods.Length; i++)
		{
			if (methods[i].Name == "OnClick" && methods[i].GetParameters().Length == 0)
			{
				result = true;
				break;
			}
		}
		_hasOnClickCache[type] = result;
		return result;
	}

	private static void Press(GameObject go)
	{
		UICamera.Notify(go, "OnPress", true);
		UICamera.Notify(go, "OnPress", false);
		UICamera.Notify(go, "OnClick", null);
	}

	private static int IndexOf(List<Candidate> list, GameObject go)
	{
		if (go == null)
		{
			return -1;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].go == go)
			{
				return i;
			}
		}
		return -1;
	}

	private Candidate FirstOrRemembered()
	{
		int rootId = (_layer.Count > 0 && _layer[0].root != null) ? _layer[0].root.GetInstanceID() : 0;
		GameObject remembered;
		if (_rememberedFocus.TryGetValue(rootId, out remembered))
		{
			int index = IndexOf(_layer, remembered);
			if (index >= 0)
			{
				return _layer[index];
			}
		}
		return _layer[0];
	}

	private static int FindNeighbour(List<Candidate> layer, int from, Vector2 direction)
	{
		Vector2 origin = layer[from].center;
		Vector2 perpendicular = new Vector2(-direction.y, direction.x);
		int best = -1;
		float bestScore = float.MaxValue;
		for (int i = 0; i < layer.Count; i++)
		{
			if (i == from)
			{
				continue;
			}
			Vector2 delta = layer[i].center - origin;
			float along = Vector2.Dot(delta, direction);
			if (along <= 1f)
			{
				continue;
			}
			float across = Mathf.Abs(Vector2.Dot(delta, perpendicular));
			float score = along + across * 2f;
			if (score < bestScore)
			{
				bestScore = score;
				best = i;
			}
		}
		return best;
	}

	private static int CompareReadingOrder(Candidate a, Candidate b)
	{
		int rowA = Mathf.RoundToInt(-a.center.y / 20f);
		int rowB = Mathf.RoundToInt(-b.center.y / 20f);
		if (rowA != rowB)
		{
			return rowA.CompareTo(rowB);
		}
		return a.center.x.CompareTo(b.center.x);
	}

	private void SetFocus(Candidate candidate)
	{
		_focused = candidate.go;
		_focusedWidget = candidate.widget;
		int rootId = (candidate.root != null) ? candidate.root.GetInstanceID() : 0;
		_rememberedFocus[rootId] = candidate.go;
	}

	private void ClearFocus()
	{
		_focused = null;
		_focusedWidget = null;
	}

	private Texture2D GetHighlightTexture(int width, int height)
	{
		long key = ((long)width << 32) | (uint)height;
		Texture2D texture;
		if (_highlightCache.TryGetValue(key, out texture) && texture != null)
		{
			return texture;
		}
		if (_highlightCache.Count >= HIGHLIGHT_CACHE_LIMIT)
		{
			foreach (Texture2D cached in _highlightCache.Values)
			{
				Destroy(cached);
			}
			_highlightCache.Clear();
		}
		texture = BuildRingTexture(width, height);
		_highlightCache[key] = texture;
		return texture;
	}

	private static Texture2D BuildRingTexture(int width, int height)
	{
		Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
		texture.hideFlags = HideFlags.HideAndDontSave;
		texture.wrapMode = TextureWrapMode.Clamp;
		Color32[] pixels = new Color32[width * height];
		float halfWidth = width * 0.5f - 0.5f;
		float halfHeight = height * 0.5f - 0.5f;
		float radius = Mathf.Min(HIGHLIGHT_CORNER_RADIUS, Mathf.Min(halfWidth, halfHeight));
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				float px = x - halfWidth;
				float py = y - halfHeight;
				float distance = RoundedRectDistance(px, py, halfWidth, halfHeight, radius);
				float band = Mathf.Abs(distance + HIGHLIGHT_THICKNESS * 0.5f) - HIGHLIGHT_THICKNESS * 0.5f;
				byte alpha = (byte)(Mathf.Clamp01(0.5f - band) * 255f);
				pixels[y * width + x] = new Color32(255, 255, 255, alpha);
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply();
		return texture;
	}

	private static float RoundedRectDistance(float px, float py, float halfWidth, float halfHeight, float radius)
	{
		float qx = Mathf.Abs(px) - (halfWidth - radius);
		float qy = Mathf.Abs(py) - (halfHeight - radius);
		float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
		float inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
		return outside + inside - radius;
	}
}
