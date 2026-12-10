using System;
using SYBO.Subway;
using SYBO.Subway.Characters.States;
using SYBO.Subway.Routes.Prototypes;
using UnityEngine;

public class SpeedStripes : MonoBehaviour, IRouteEffectGUIListener
{
	[SerializeField]
	private float _fadeInTime = 0.5f;

	private Color _originalColor;

	[SerializeField]
	private Renderer[] _renderes;

	[SerializeField]
	private Material _OriginalMaterial;

	private Material _material;

	private IRouteEffectGUISubject _subject;

	[SerializeField]
	private Color[] _colorSteps;

	[SerializeField]
	private int _gearActivationThreshold = 1;

	[SerializeField]
	private int _gearSteps = 4;

	private Animator _animator;

	private readonly int id_Active = Animator.StringToHash("Active");

	private void Awake()
	{
		JetpackState instance = JetpackState.Instance;
		instance.OnStart = (JetpackState.OnStartDelegate)Delegate.Combine(instance.OnStart, new JetpackState.OnStartDelegate(OnStartJetpack));
		JetpackState instance2 = JetpackState.Instance;
		instance2.OnStop = (JetpackState.OnStopDelegate)Delegate.Combine(instance2.OnStop, new JetpackState.OnStopDelegate(OnStopJetpack));
		Hoverboard.Instance.OnSpeedStart += OnSpeederBoardStart;
		Hoverboard.Instance.OnSpeedEnd += OnSpeederBoardStop;
		PogoStickState instance3 = PogoStickState.Instance;
		instance3.OnStart = (PogoStickState.OnStartDelegate)Delegate.Combine(instance3.OnStart, new PogoStickState.OnStartDelegate(OnPogoStart));
		PogoStickState instance4 = PogoStickState.Instance;
		instance4.OnStop = (PogoStickState.OnStopDelegate)Delegate.Combine(instance4.OnStop, new PogoStickState.OnStopDelegate(OnPogoStop));
		Game instance5 = Game.Instance;
		instance5.OnStageMenuSequence = (Game.OnStageMenuSequenceDelegate)Delegate.Combine(instance5.OnStageMenuSequence, new Game.OnStageMenuSequenceDelegate(Reset));
		_material = new Material(_OriginalMaterial);
		_originalColor = _material.GetColor("_MainColor");
		_material.SetColor("_MainColor", Color.black);
		_animator = GetComponent<Animator>();
		Renderer[] renderes = _renderes;
		foreach (Renderer renderer in renderes)
		{
			renderer.gameObject.SetActive(true);
			renderer.material = _material;
			renderer.enabled = false;
		}
	}

	public virtual void Initialize(IRouteEffectGUISubject subject)
	{
		_subject = subject;
		subject.OnEnteredTallyScreen += HandleOnEnteredTallyScreen;
		subject.OnGearChanged += HandleOnGearChanged;
		_colorSteps = new Color[_gearSteps + 1];
		for (int num = _colorSteps.Length - 2; num >= 0; num--)
		{
			_colorSteps[num] = new Color((float)num * (_originalColor.r / (float)_colorSteps.Length), (float)num * (_originalColor.g / (float)_colorSteps.Length), (float)num * (_originalColor.b / (float)_colorSteps.Length));
		}
		_colorSteps[_gearSteps] = _originalColor;
	}

	public virtual void DeInitialize()
	{
		if (_subject != null)
		{
			_subject.OnEnteredTallyScreen -= HandleOnEnteredTallyScreen;
			_subject.OnGearChanged -= HandleOnGearChanged;
			_subject = null;
		}
		HandleOnEnteredTallyScreen();
	}

	private void HandleOnEnteredSkatePark()
	{
	}

	private void HandleOnEnteredTallyScreen()
	{
		Deactivate(4.2f, Color.black);
	}

	private void HandleOnGearChanged(int gear)
	{
		if (gear > _gearActivationThreshold)
		{
			int num = gear - _gearActivationThreshold;
			int num2 = ((num > 0) ? Mathf.Min(_colorSteps.Length - 1, num) : 0);
			Color color = _material.GetColor("_MainColor");
			Activate(0.4f, color, _colorSteps[num2]);
		}
	}

	private void OnSpeederBoardStart()
	{
		if (!JetpackState.Instance.isActive || !JetpackState.Instance.IsHeadStart)
		{
			Activate(_fadeInTime, Color.black, _originalColor);
		}
	}

	private void OnSpeederBoardStop()
	{
		if (!PogoStickState.Instance.isActive && !JetpackState.Instance.isActive)
		{
			Deactivate(_fadeInTime, Color.black);
		}
	}

	private void OnPogoStart()
	{
		if ((Hoverboard.Instance.isActive && Hoverboard.Instance.IsHighSpeedBoard) || (Hoverboard.Instance.isActive && Hoverboard.Instance.IsSpeedBoard))
		{
			Deactivate(0.1f, Color.black);
		}
	}

	private void OnPogoStop()
	{
		if ((Hoverboard.Instance.isActive && Hoverboard.Instance.IsHighSpeedBoard) || (Hoverboard.Instance.isActive && Hoverboard.Instance.IsSpeedBoard))
		{
			Activate(0.1f, Color.black, _originalColor);
		}
	}

	private void OnStartJetpack(bool isHeadstart)
	{
		if (!isHeadstart)
		{
			Deactivate(_fadeInTime, Color.black);
		}
		else if ((!Hoverboard.Instance.isActive || !Hoverboard.Instance.IsHighSpeedBoard) && (!Hoverboard.Instance.isActive || !Hoverboard.Instance.IsSpeedBoard))
		{
			Activate(_fadeInTime, Color.black, _originalColor);
		}
	}

	private void OnStopJetpack(bool isHeadstart)
	{
		if (isHeadstart && (!Hoverboard.Instance.isActive || !Hoverboard.Instance.IsHighSpeedBoard) && (!Hoverboard.Instance.isActive || !Hoverboard.Instance.IsSpeedBoard))
		{
			Deactivate(_fadeInTime, Color.black);
		}
	}

	private void Activate(float time, Color currentColor, Color colorTargetColor)
	{
		Renderer[] renderes = _renderes;
		foreach (Renderer renderer in renderes)
		{
			renderer.enabled = true;
		}
		if (!_animator.GetBool(id_Active))
		{
			_animator.SetBool(id_Active, true);
		}
		StartCoroutine(pTween.To(time, delegate(float t)
		{
			_material.SetColor("_MainColor", Color.Lerp(currentColor, colorTargetColor, t));
		}));
	}

	private void Deactivate(float time, Color colorTarget)
	{
		Color currentColor = _material.GetColor("_MainColor");
		StartCoroutine(pTween.To(time, delegate(float t)
		{
			_material.SetColor("_MainColor", Color.Lerp(currentColor, colorTarget, t));
			if (t == 1f)
			{
				Renderer[] renderes = _renderes;
				foreach (Renderer renderer in renderes)
				{
					renderer.enabled = false;
				}
				_animator.SetBool(id_Active, false);
			}
		}));
	}

	private void Reset()
	{
		_animator.SetBool(id_Active, false);
		StopAllCoroutines();
		_material.SetColor("_MainColor", Color.black);
		Renderer[] renderes = _renderes;
		foreach (Renderer renderer in renderes)
		{
			renderer.enabled = false;
		}
	}
}
