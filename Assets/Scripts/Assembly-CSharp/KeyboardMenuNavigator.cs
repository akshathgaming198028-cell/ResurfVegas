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

		// Where a press lands on screen. Normally the centre; a sampled point when the centre is covered.
		public Vector2 pressPoint;

		public Vector3[] corners;

		public int cameraLayer;

		// Character/board card: a child of a CenterOnChild swipe grid. Pressed by sending ScrollClicked to the
		// screen that owns the swipe bar, exactly as UIScrollClick does on a tap.
		public bool isCard;

		public Transform card;

		public GameObject scrollTarget;

		// Large target pressed through its label: the mouse must be inside 'corners', not anywhere on the collider.
		public bool textBound;
	}

	private const float HIGHLIGHT_MARGIN = 8f;

	private const float HIGHLIGHT_THICKNESS = 7f;

	private const float HIGHLIGHT_SHADOW = 3f;

	private const float HIGHLIGHT_CORNER_RADIUS = 16f;

	private const float HIGHLIGHT_PULSE_SPEED = 5f;

	private const float LAYER_RECHECK_INTERVAL = 0.25f;

	private const int HIGHLIGHT_CACHE_LIMIT = 48;

	// A target whose screen area is larger than this share of the screen is a tap-anywhere area, not a button.
	private const float LARGE_TARGET_FRACTION = 0.4f;

	// Mouse wheel and PageUp/PageDown notches. UIScrollView.Scroll multiplies each notch by scrollWheelFactor.
	private const float PAGE_SCROLL_NOTCHES = 4f;

	private static readonly Color HIGHLIGHT_COLOR = new Color(1f, 0.86f, 0.22f, 1f);

	private static readonly Color HIGHLIGHT_SHADOW_COLOR = new Color(0.16f, 0.09f, 0f, 1f);

	private static readonly UICamera.MouseOrTouch _probe = new UICamera.MouseOrTouch();

	private static KeyboardMenuNavigator _instance;

	private static readonly Dictionary<Type, bool> _hasOnClickCache = new Dictionary<Type, bool>();

	private static FieldInfo _swipeTargetField;

	private readonly List<Candidate> _all = new List<Candidate>();

	private readonly List<Candidate> _layer = new List<Candidate>();

	private readonly Dictionary<int, GameObject> _rememberedFocus = new Dictionary<int, GameObject>();

	private readonly Dictionary<long, Texture2D> _highlightCache = new Dictionary<long, Texture2D>();

	private Candidate _focus;

	private bool _hasFocus;

	private bool _highlightVisible;

	private float _nextLayerCheck;

	private int _lastPressFrame = -1;

	// Mouse press held from button down until release. The target is fixed for the whole hold.
	private bool _mouseHeld;

	private Candidate _mouseCandidate;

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
		bool allowed = MenuKeysAllowed();
		if (_mouseHeld)
		{
			UpdateMouseHold(allowed);
		}
		if (!allowed)
		{
			ClearFocus();
			_highlightVisible = false;
			return;
		}
		bool touching = Input.touchCount > 0;
		bool mouseDown = !touching && Input.GetMouseButtonDown(0);
		if (touching || Input.GetMouseButtonDown(0))
		{
			_highlightVisible = false;
		}
		if (_hasFocus && (_focus.go == null || !_focus.go.activeInHierarchy))
		{
			ClearFocus();
		}
		if (mouseDown)
		{
			HandleMouseDown();
		}
		// Button pressed and released within one frame: UpdateMouseHold has not seen the hold yet.
		if (_mouseHeld && Input.GetMouseButtonUp(0))
		{
			ReleaseMouse(true);
		}
		HandleScrollInput(touching);
		Vector2 direction = ReadDirection();
		bool submit = ReadSubmit();
		if (direction == Vector2.zero && !submit)
		{
			if (_highlightVisible && _hasFocus)
			{
				RefreshFocus();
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
		int focusIndex = _hasFocus ? IndexOf(_layer, _focus.go) : -1;
		if (direction != Vector2.zero)
		{
			_highlightVisible = true;
			if (focusIndex < 0)
			{
				FocusCandidate(FirstOrRemembered(), true);
			}
			else
			{
				int next = FindNeighbour(_layer, focusIndex, direction);
				if (next >= 0)
				{
					FocusCandidate(_layer[next], true);
				}
			}
		}
		else if (submit && _highlightVisible && focusIndex >= 0 && _lastPressFrame != Time.frameCount)
		{
			Press(_focus, _focus.pressPoint);
		}
	}

	private void OnGUI()
	{
		if (!_highlightVisible || !_hasFocus || _focus.corners == null || Event.current.type != EventType.Repaint)
		{
			return;
		}
		Camera camera = NGUITools.FindCameraForLayer(_focus.cameraLayer);
		if (camera == null)
		{
			return;
		}
		Vector3[] corners = _focus.corners;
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
		float pulse = 0.8f + 0.2f * Mathf.Sin(Time.unscaledTime * HIGHLIGHT_PULSE_SPEED);
		float margin = HIGHLIGHT_MARGIN;
		float shadow = HIGHLIGHT_SHADOW;
		int width = Mathf.Max(1, Mathf.RoundToInt(maxX - minX + margin * 2f));
		int height = Mathf.Max(1, Mathf.RoundToInt(maxY - minY + margin * 2f));
		Rect rect = new Rect(minX - margin, Screen.height - maxY - margin, width, height);
		Rect shadowRect = new Rect(rect.x - shadow, rect.y - shadow, width + shadow * 2f, height + shadow * 2f);
		Color previous = GUI.color;
		// Dark rim outside the gold ring, so the highlight reads on both light and dark card art.
		GUI.color = new Color(HIGHLIGHT_SHADOW_COLOR.r, HIGHLIGHT_SHADOW_COLOR.g, HIGHLIGHT_SHADOW_COLOR.b, 0.85f * pulse);
		GUI.DrawTexture(shadowRect, GetHighlightTexture(width + (int)(shadow * 2f), height + (int)(shadow * 2f)));
		GUI.color = new Color(HIGHLIGHT_COLOR.r, HIGHLIGHT_COLOR.g, HIGHLIGHT_COLOR.b, pulse);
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

	// Mouse button down. UICamera's mouse path does not reliably press on Android, so the navigator does it: the
	// candidate under the cursor gets focus and receives OnPress(true). The press is held until the button comes up
	// (UpdateMouseHold / ReleaseMouse), so press-and-hold buttons keep working. Cards keep the tap behaviour.
	// Touch is never handled here (the caller skips it), and nothing happens when no candidate is under the cursor.
	private void HandleMouseDown()
	{
		if (_lastPressFrame == Time.frameCount)
		{
			return;
		}
		Vector2 mouse = Input.mousePosition;
		CollectTopLayer(_layer);
		Candidate best = default(Candidate);
		bool found = false;
		int bestScore = int.MinValue;
		for (int i = 0; i < _layer.Count; i++)
		{
			Candidate c = _layer[i];
			bool hit = c.isCard ? ContainsScreenPoint(c.corners, c.cameraLayer, mouse) : IsPointOnCandidate(c, mouse);
			if (!hit)
			{
				continue;
			}
			// Real buttons beat swipe cards; among buttons the deepest hit wins.
			int score = (c.isCard ? 0 : 100000) + DepthInHierarchy(c.go.transform);
			if (score > bestScore)
			{
				bestScore = score;
				best = c;
				found = true;
			}
		}
		if (!found)
		{
			return;
		}
		FocusCandidate(best, false);
		_highlightVisible = false;
		if (best.isCard)
		{
			Press(best, mouse);
			return;
		}
		_lastPressFrame = Time.frameCount;
		_mouseCandidate = best;
		_mouseHeld = true;
		SendPressState(best.go, mouse, true, false);
	}

	// While the button is held the press stays on its target. A release ends it with OnClick only if the cursor is
	// still over that target. A destroyed or disabled target, or a menu that closed, ends the hold without a click.
	private void UpdateMouseHold(bool allowed)
	{
		if (Input.GetMouseButtonUp(0))
		{
			ReleaseMouse(allowed);
			return;
		}
		bool targetValid = _mouseCandidate.go != null && _mouseCandidate.go.activeInHierarchy;
		if (!allowed || !targetValid || !Input.GetMouseButton(0))
		{
			ReleaseMouse(false);
		}
	}

	private void ReleaseMouse(bool allowClick)
	{
		Candidate held = _mouseCandidate;
		GameObject target = held.go;
		_mouseHeld = false;
		_mouseCandidate = default(Candidate);
		if (target == null || !target.activeInHierarchy)
		{
			return;
		}
		Vector2 mouse = Input.mousePosition;
		bool click = allowClick && IsPointOnCandidate(held, mouse);
		SendPressState(target, mouse, false, click);
	}

	// Mouse form of the press sequence. OnPress(true) on button down, OnPress(false) on release, and OnClick only
	// when the release is over the same target. A temporary touch at 'screen' is set for handlers that read
	// UICamera.currentTouch.
	private void SendPressState(GameObject go, Vector2 screen, bool pressed, bool click)
	{
		UICamera.MouseOrTouch previous = UICamera.currentTouch;
		_probe.pos = screen;
		_probe.current = go;
		UICamera.currentTouch = _probe;
		UICamera.Notify(go, "OnPress", pressed);
		if (click)
		{
			UICamera.Notify(go, "OnClick", null);
		}
		UICamera.currentTouch = previous;
		_probe.current = null;
	}

	// Mouse wheel scrolls the UIScrollView under the cursor. PageUp/PageDown scroll the focused or first
	// navigable scroll view; Home/End jump to its start or end. Touch input does not reach the wheel path.
	private void HandleScrollInput(bool touching)
	{
		if (!touching)
		{
			float wheel = Input.GetAxis("Mouse ScrollWheel");
			if (wheel != 0f)
			{
				UIScrollView underCursor = ScrollViewAtScreen(Input.mousePosition);
				if (underCursor != null)
				{
					underCursor.Scroll(wheel);
				}
			}
		}
		bool pageUp = Input.GetKeyDown(KeyCode.PageUp);
		bool pageDown = Input.GetKeyDown(KeyCode.PageDown);
		bool home = Input.GetKeyDown(KeyCode.Home);
		bool end = Input.GetKeyDown(KeyCode.End);
		if (!pageUp && !pageDown && !home && !end)
		{
			return;
		}
		UIScrollView keyed = ScrollViewForKeys();
		if (keyed == null)
		{
			return;
		}
		if (pageUp)
		{
			keyed.Scroll(PAGE_SCROLL_NOTCHES);
		}
		else if (pageDown)
		{
			keyed.Scroll(-PAGE_SCROLL_NOTCHES);
		}
		else
		{
			bool toStart = home;
			float x = keyed.canMoveHorizontally ? (toStart ? 0f : 1f) : 0f;
			float y = keyed.canMoveVertically ? (toStart ? 0f : 1f) : 0f;
			keyed.DisableSpring();
			keyed.SetDragAmount(x, y, true);
		}
	}

	private UIScrollView ScrollViewForKeys()
	{
		if (_hasFocus && _focus.go != null)
		{
			UIScrollView focused = NGUITools.FindInParents<UIScrollView>(_focus.go);
			if (focused != null)
			{
				return focused;
			}
		}
		CollectTopLayer(_layer);
		for (int i = 0; i < _layer.Count; i++)
		{
			UIScrollView found = NGUITools.FindInParents<UIScrollView>(_layer[i].go);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	private static UIScrollView ScrollViewAtScreen(Vector2 screen)
	{
		GameObject hit = RaycastAt(screen);
		return hit != null ? NGUITools.FindInParents<UIScrollView>(hit) : null;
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
		HashSet<GameObject> seen = new HashSet<GameObject>();
		HashSet<UIScrollClick> swipeBars = new HashSet<UIScrollClick>();
		CollectCards(result, seen, swipeBars);
		MonoBehaviour[] behaviours = FindObjectsOfType<MonoBehaviour>();
		for (int i = 0; i < behaviours.Length; i++)
		{
			MonoBehaviour behaviour = behaviours[i];
			if (!behaviour.enabled || !HasOnClick(behaviour.GetType()))
			{
				continue;
			}
			// A swipe bar is replaced by its cards; selecting the whole bar is what made the highlight jump to it.
			if (behaviour is UIScrollClick && swipeBars.Contains((UIScrollClick)behaviour))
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

	// Character and board screens: a CenterOnChild grid whose parent swipe bar is a UIScrollClick. Each child of
	// the grid is one card. The swipe bar itself is not a candidate.
	private static void CollectCards(List<Candidate> result, HashSet<GameObject> seen, HashSet<UIScrollClick> swipeBars)
	{
		CenterOnChild[] grids = FindObjectsOfType<CenterOnChild>();
		if (grids.Length == 0)
		{
			return;
		}
		UIScrollClick[] swipes = FindObjectsOfType<UIScrollClick>();
		for (int g = 0; g < grids.Length; g++)
		{
			CenterOnChild grid = grids[g];
			if (!grid.enabled || !grid.gameObject.activeInHierarchy)
			{
				continue;
			}
			UIScrollView scrollView = NGUITools.FindInParents<UIScrollView>(grid.gameObject);
			if (scrollView == null || scrollView.panel == null)
			{
				continue;
			}
			UIScrollClick swipe = FindSwipeBarFor(grid.transform.root, swipes);
			if (swipe == null)
			{
				continue;
			}
			swipeBars.Add(swipe);
			GameObject scrollTarget = SwipeBarTarget(swipe);
			if (scrollTarget == null)
			{
				continue;
			}
			Transform t = grid.transform;
			for (int i = 0; i < t.childCount; i++)
			{
				Transform card = t.GetChild(i);
				if (!card.gameObject.activeInHierarchy || !seen.Add(card.gameObject))
				{
					continue;
				}
				Candidate candidate;
				if (TryMakeCardCandidate(card, out candidate))
				{
					candidate.scrollTarget = scrollTarget;
					result.Add(candidate);
				}
			}
		}
	}

	private static UIScrollClick FindSwipeBarFor(Transform root, UIScrollClick[] swipes)
	{
		for (int i = 0; i < swipes.Length; i++)
		{
			UIScrollClick swipe = swipes[i];
			if (swipe != null && swipe.enabled && swipe.gameObject.activeInHierarchy && swipe.transform.root == root)
			{
				return swipe;
			}
		}
		return null;
	}

	// UIScrollClick sends ScrollClicked(pos) to its private 'target'. The navigator sends the same message.
	private static GameObject SwipeBarTarget(UIScrollClick swipe)
	{
		if (_swipeTargetField == null)
		{
			_swipeTargetField = typeof(UIScrollClick).GetField("target", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
		}
		return _swipeTargetField != null ? _swipeTargetField.GetValue(swipe) as GameObject : null;
	}

	// A card's rectangle is one grid cell wide and as tall as the scroll panel's clip region. Cards outside the
	// clip are still candidates: moving onto one centres it, the same as a swipe.
	private static bool TryMakeCardCandidate(Transform card, out Candidate candidate)
	{
		candidate = default(Candidate);
		if (card == null || card.parent == null || !card.gameObject.activeInHierarchy)
		{
			return false;
		}
		CenterOnChild grid = card.parent.GetComponent<CenterOnChild>();
		if (grid == null || !grid.enabled)
		{
			return false;
		}
		UIScrollView scrollView = NGUITools.FindInParents<UIScrollView>(grid.gameObject);
		if (scrollView == null || scrollView.panel == null)
		{
			return false;
		}
		UIPanel panel = scrollView.panel;
		Vector3[] clip = panel.worldCorners;
		float bottom = float.MaxValue;
		float top = float.MinValue;
		for (int i = 0; i < clip.Length; i++)
		{
			bottom = Mathf.Min(bottom, clip[i].y);
			top = Mathf.Max(top, clip[i].y);
		}
		int layer = scrollView.gameObject.layer;
		Camera camera = NGUITools.FindCameraForLayer(layer);
		if (camera == null)
		{
			return false;
		}
		Vector3 p = card.position;
		float halfWidth = CardHalfWidth(grid);
		Vector3[] corners = new Vector3[]
		{
			new Vector3(p.x - halfWidth, bottom, p.z),
			new Vector3(p.x + halfWidth, bottom, p.z),
			new Vector3(p.x + halfWidth, top, p.z),
			new Vector3(p.x - halfWidth, top, p.z)
		};
		Vector3 screen3 = camera.WorldToScreenPoint(new Vector3(p.x, (top + bottom) * 0.5f, p.z));
		Vector2 screen = new Vector2(screen3.x, screen3.y);
		candidate.go = card.gameObject;
		candidate.widget = null;
		candidate.root = RootOf(panel);
		candidate.center = screen;
		candidate.pressPoint = screen;
		candidate.corners = corners;
		candidate.cameraLayer = layer;
		candidate.isCard = true;
		candidate.card = card;
		return true;
	}

	private static float CardHalfWidth(CenterOnChild grid)
	{
		UIGrid uiGrid = grid.GetComponent<UIGrid>();
		float cell = (uiGrid != null) ? uiGrid.cellWidth : 200f;
		return cell * 0.5f * Mathf.Abs(grid.transform.lossyScale.x);
	}

	// A candidate must be something UICamera would actually deliver a click to: active, enabled, not clipped by
	// its panel, not faded out, not disabled, and reachable by the same hit test the mouse/touch path uses
	// (so popups and other panels occlude it). The centre is tried first, then sample points across the area,
	// so a large tap-anywhere target still counts when its middle is covered by something drawn on top.
	private static bool TryMakeCandidate(GameObject go, out Candidate candidate)
	{
		candidate = default(Candidate);
		if (go == null || !go.activeInHierarchy)
		{
			return false;
		}
		UIWidget widget = go.GetComponent<UIWidget>();
		if (widget != null && (!widget.enabled || widget.finalAlpha < 0.01f))
		{
			return false;
		}
		Bounds bounds;
		if (!TryGetWorldBounds(go, out bounds))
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
		UIPanel panel = (widget != null && widget.panel != null) ? widget.panel : NGUITools.FindInParents<UIPanel>(go);
		Vector3[] corners;
		Vector3 worldCenter;
		if (widget != null)
		{
			if (panel != null && !panel.IsVisible(widget))
			{
				return false;
			}
			corners = widget.worldCorners;
			worldCenter = (corners[0] + corners[2]) * 0.5f;
		}
		else
		{
			UIRect rect = NGUITools.FindInParents<UIRect>(go);
			if (rect != null && rect.finalAlpha < 0.01f)
			{
				return false;
			}
			worldCenter = bounds.center;
			if (panel != null && !panel.IsVisible(worldCenter))
			{
				return false;
			}
			corners = BoundsCorners(bounds);
		}
		if (IsLargeTarget(corners, camera))
		{
			return TryMakeLabelCandidate(go, widget, panel, camera, out candidate);
		}
		Vector3 screen3 = camera.WorldToScreenPoint(worldCenter);
		Vector2 screen = new Vector2(screen3.x, screen3.y);
		Vector2 hitPoint;
		if (!FindHitPoint(go, screen, corners, camera, out hitPoint))
		{
			return false;
		}
		candidate.go = go;
		candidate.widget = widget;
		candidate.root = RootOf(panel);
		candidate.center = screen;
		candidate.pressPoint = hitPoint;
		candidate.corners = corners;
		candidate.cameraLayer = go.layer;
		return true;
	}

	// Screen-space bounding box of the corners covers more than LARGE_TARGET_FRACTION of the screen.
	private static bool IsLargeTarget(Vector3[] corners, Camera camera)
	{
		float minX = float.MaxValue;
		float minY = float.MaxValue;
		float maxX = float.MinValue;
		float maxY = float.MinValue;
		for (int i = 0; i < corners.Length; i++)
		{
			Vector3 s = camera.WorldToScreenPoint(corners[i]);
			minX = Mathf.Min(minX, s.x);
			minY = Mathf.Min(minY, s.y);
			maxX = Mathf.Max(maxX, s.x);
			maxY = Mathf.Max(maxY, s.y);
		}
		float area = (maxX - minX) * (maxY - minY);
		return area > LARGE_TARGET_FRACTION * Screen.width * Screen.height;
	}

	// A large target (a collider or big sprite that covers the screen, e.g. 'Tap to begin') is highlighted and pressed
	// on its own text: the printed text rectangle, with the press point at its centre. A large target with no label of
	// its own is skipped, so the whole screen is never highlighted.
	private static bool TryMakeLabelCandidate(GameObject go, UIWidget widget, UIPanel panel, Camera camera, out Candidate candidate)
	{
		candidate = default(Candidate);
		UILabel label = FindOwnLabel(go);
		if (label == null)
		{
			return false;
		}
		Vector3[] corners = TextCorners(label);
		Vector3 worldCentre = (corners[0] + corners[2]) * 0.5f;
		if (panel != null && !panel.IsVisible(worldCentre))
		{
			return false;
		}
		Vector3 screen3 = camera.WorldToScreenPoint(worldCentre);
		Vector2 screen = new Vector2(screen3.x, screen3.y);
		Vector2 hitPoint;
		if (!FindHitPoint(go, screen, corners, camera, out hitPoint))
		{
			return false;
		}
		candidate.go = go;
		candidate.widget = widget;
		candidate.root = RootOf(panel);
		candidate.center = screen;
		candidate.pressPoint = hitPoint;
		candidate.corners = corners;
		candidate.cameraLayer = go.layer;
		candidate.textBound = true;
		return true;
	}

	// Mouse test for a candidate: the cursor must be over the candidate's own area (its text, for a text-bound target)
	// and UICamera's raycast must land on it, so an overlapping or covering object does not take the press.
	private static bool IsPointOnCandidate(Candidate c, Vector2 screen)
	{
		if (c.textBound && !ContainsScreenPoint(c.corners, c.cameraLayer, screen))
		{
			return false;
		}
		return IsHitAt(screen, c.go);
	}

	// The label a large target owns: a visible, non-empty UILabel on the target or below it, with no other clickable
	// object between them (so a label that belongs to a nested button is not used for the big area). The largest wins.
	private static UILabel FindOwnLabel(GameObject go)
	{
		UILabel[] labels = go.GetComponentsInChildren<UILabel>(false);
		UILabel best = null;
		float bestArea = 0f;
		for (int i = 0; i < labels.Length; i++)
		{
			UILabel label = labels[i];
			if (!label.enabled || label.finalAlpha < 0.01f || string.IsNullOrEmpty(label.text) || !IsOwnedBy(label.transform, go.transform))
			{
				continue;
			}
			Vector2 printed = label.printedSize;
			float area = printed.x * printed.y;
			if (area > bestArea)
			{
				bestArea = area;
				best = label;
			}
		}
		return best;
	}

	private static bool IsOwnedBy(Transform label, Transform owner)
	{
		for (Transform t = label; t != null && t != owner; t = t.parent)
		{
			MonoBehaviour[] behaviours = t.GetComponents<MonoBehaviour>();
			for (int i = 0; i < behaviours.Length; i++)
			{
				if (behaviours[i].enabled && HasOnClick(behaviours[i].GetType()))
				{
					return false;
				}
			}
		}
		return true;
	}

	// The printed text rectangle inside the label's box. Its size is the printed size, placed by the alignment
	// (horizontal) and the pivot (vertical, and horizontal for Automatic and Justified). Returned as world corners in
	// the same order as UIWidget.worldCorners: bottom-left, top-left, top-right, bottom-right.
	private static Vector3[] TextCorners(UILabel label)
	{
		Vector2 printed = label.printedSize;
		Vector2 pivot = label.pivotOffset;
		float horizontal;
		switch (label.alignment)
		{
		case NGUIText.Alignment.Left:
			horizontal = 0f;
			break;
		case NGUIText.Alignment.Right:
			horizontal = 1f;
			break;
		case NGUIText.Alignment.Center:
			horizontal = 0.5f;
			break;
		default:
			horizontal = pivot.x;
			break;
		}
		float boxLeft = -pivot.x * label.width;
		float boxBottom = -pivot.y * label.height;
		float x0 = boxLeft + (label.width - printed.x) * horizontal;
		float y0 = boxBottom + (label.height - printed.y) * pivot.y;
		float x1 = x0 + printed.x;
		float y1 = y0 + printed.y;
		Transform t = label.cachedTransform;
		return new Vector3[]
		{
			t.TransformPoint(x0, y0, 0f),
			t.TransformPoint(x0, y1, 0f),
			t.TransformPoint(x1, y1, 0f),
			t.TransformPoint(x1, y0, 0f)
		};
	}

	private static UIPanel RootOf(UIPanel panel)
	{
		UIPanel root = panel;
		while (root != null && root.parentPanel != null)
		{
			root = root.parentPanel;
		}
		return root;
	}

	// Centre first; if that is covered, a 3x3 grid of points inside the screen-space bounds of the target.
	private static bool FindHitPoint(GameObject go, Vector2 centre, Vector3[] corners, Camera camera, out Vector2 hitPoint)
	{
		if (IsHitAt(centre, go))
		{
			hitPoint = centre;
			return true;
		}
		float minX = float.MaxValue;
		float minY = float.MaxValue;
		float maxX = float.MinValue;
		float maxY = float.MinValue;
		for (int i = 0; i < corners.Length; i++)
		{
			Vector3 s = camera.WorldToScreenPoint(corners[i]);
			minX = Mathf.Min(minX, s.x);
			minY = Mathf.Min(minY, s.y);
			maxX = Mathf.Max(maxX, s.x);
			maxY = Mathf.Max(maxY, s.y);
		}
		float[] fractions = new float[] { 0.15f, 0.5f, 0.85f };
		for (int iy = 0; iy < fractions.Length; iy++)
		{
			for (int ix = 0; ix < fractions.Length; ix++)
			{
				if (ix == 1 && iy == 1)
				{
					continue;
				}
				Vector2 p = new Vector2(Mathf.Lerp(minX, maxX, fractions[ix]), Mathf.Lerp(minY, maxY, fractions[iy]));
				if (IsHitAt(p, go))
				{
					hitPoint = p;
					return true;
				}
			}
		}
		hitPoint = centre;
		return false;
	}

	private static bool ContainsScreenPoint(Vector3[] corners, int layer, Vector2 point)
	{
		Camera camera = NGUITools.FindCameraForLayer(layer);
		if (camera == null || corners == null || corners.Length == 0)
		{
			return false;
		}
		float minX = float.MaxValue;
		float minY = float.MaxValue;
		float maxX = float.MinValue;
		float maxY = float.MinValue;
		for (int i = 0; i < corners.Length; i++)
		{
			Vector3 s = camera.WorldToScreenPoint(corners[i]);
			minX = Mathf.Min(minX, s.x);
			minY = Mathf.Min(minY, s.y);
			maxX = Mathf.Max(maxX, s.x);
			maxY = Mathf.Max(maxY, s.y);
		}
		return point.x >= minX && point.x <= maxX && point.y >= minY && point.y <= maxY;
	}

	// Uses UICamera's own raycast so that the keyboard highlight and the click path agree on what is on top.
	// UICamera keeps some static state that the raycast writes; it is saved and restored here.
	private static GameObject RaycastAt(Vector2 screen)
	{
		Camera savedCamera = UICamera.currentCamera;
		RaycastHit savedHit = UICamera.lastHit;
		Vector3 savedWorld = UICamera.lastWorldPosition;
		Vector2 savedPosition = UICamera.lastTouchPosition;
		_probe.pos = screen;
		UICamera.Raycast(_probe);
		GameObject hit = _probe.current;
		_probe.last = null;
		_probe.current = null;
		UICamera.currentCamera = savedCamera;
		UICamera.lastHit = savedHit;
		UICamera.lastWorldPosition = savedWorld;
		UICamera.lastTouchPosition = savedPosition;
		return hit;
	}

	private static bool IsHitAt(Vector2 screen, GameObject go)
	{
		GameObject hit = RaycastAt(screen);
		return hit != null && (hit == go || hit.transform.IsChildOf(go.transform));
	}

	private static int DepthInHierarchy(Transform t)
	{
		int depth = 0;
		while (t != null)
		{
			depth++;
			t = t.parent;
		}
		return depth;
	}

	private static bool TryGetWorldBounds(GameObject go, out Bounds bounds)
	{
		Collider collider = go.GetComponent<Collider>();
		if (collider != null && collider.enabled)
		{
			bounds = collider.bounds;
			return true;
		}
		Collider2D collider2D = go.GetComponent<Collider2D>();
		if (collider2D != null && collider2D.enabled)
		{
			bounds = collider2D.bounds;
			return true;
		}
		bounds = default(Bounds);
		return false;
	}

	private static Vector3[] BoundsCorners(Bounds b)
	{
		Vector3 min = b.min;
		Vector3 max = b.max;
		return new Vector3[]
		{
			new Vector3(min.x, min.y, min.z),
			new Vector3(max.x, min.y, min.z),
			new Vector3(max.x, max.y, min.z),
			new Vector3(min.x, max.y, min.z),
			new Vector3(min.x, min.y, max.z),
			new Vector3(max.x, min.y, max.z),
			new Vector3(max.x, max.y, max.z),
			new Vector3(min.x, max.y, max.z)
		};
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

	// Press path shared by Enter/Space/gamepad and the mouse workaround. Cards send ScrollClicked(pos) to the
	// screen that owns the swipe bar, which is what a tap does. Other candidates get OnPress, OnPress(release)
	// and OnClick, with a temporary touch at 'screen' for handlers that read UICamera.currentTouch.
	private void Press(Candidate c, Vector2 screen)
	{
		_lastPressFrame = Time.frameCount;
		if (c.scrollTarget != null)
		{
			c.scrollTarget.SendMessage("ScrollClicked", screen, SendMessageOptions.DontRequireReceiver);
			return;
		}
		if (c.go == null)
		{
			return;
		}
		UICamera.MouseOrTouch previous = UICamera.currentTouch;
		_probe.pos = screen;
		_probe.current = c.go;
		UICamera.currentTouch = _probe;
		UICamera.Notify(c.go, "OnPress", true);
		UICamera.Notify(c.go, "OnPress", false);
		UICamera.Notify(c.go, "OnClick", null);
		UICamera.currentTouch = previous;
		_probe.current = null;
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

	// Moves the highlight. For a card, also centres it the way a swipe would, without pressing it.
	private void FocusCandidate(Candidate candidate, bool centreCard)
	{
		SetFocus(candidate);
		if (centreCard && candidate.isCard && candidate.card != null && candidate.card.parent != null)
		{
			CenterOnChild grid = candidate.card.parent.GetComponent<CenterOnChild>();
			if (grid != null)
			{
				grid.CenterOnTransform(candidate.card);
			}
		}
	}

	private void SetFocus(Candidate candidate)
	{
		_focus = candidate;
		_hasFocus = true;
		int rootId = (candidate.root != null) ? candidate.root.GetInstanceID() : 0;
		_rememberedFocus[rootId] = candidate.go;
	}

	private void ClearFocus()
	{
		_focus = default(Candidate);
		_hasFocus = false;
	}

	// Keeps the highlight on its candidate. Cards are re-measured every frame because the grid is still
	// springing into place; other candidates are re-checked every LAYER_RECHECK_INTERVAL.
	private void RefreshFocus()
	{
		Candidate refreshed;
		if (_focus.isCard)
		{
			if (TryMakeCardCandidate(_focus.card, out refreshed))
			{
				refreshed.scrollTarget = _focus.scrollTarget;
				_focus = refreshed;
			}
			else
			{
				ClearFocus();
			}
			return;
		}
		if (Time.unscaledTime < _nextLayerCheck)
		{
			return;
		}
		_nextLayerCheck = Time.unscaledTime + LAYER_RECHECK_INTERVAL;
		if (TryMakeCandidate(_focus.go, out refreshed))
		{
			_focus = refreshed;
		}
		else
		{
			ClearFocus();
		}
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
