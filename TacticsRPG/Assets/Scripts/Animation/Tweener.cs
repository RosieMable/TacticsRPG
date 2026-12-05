using UnityEngine;
using System;
using System.Collections;

public abstract class Tweener : MonoBehaviour
{
	#region Properties
	public static float DefaultDuration = 1f;
	public static Func<float, float, float, float> DefaultEquation = EasingEquations.EaseInOutQuad;
	
	// Created lazily: AddComponent on an inactive GameObject defers Awake,
	// but callers configure easingControl immediately after adding the tweener.
	public EasingControl easingControl
	{
		get
		{
			if (_easingControl == null)
				_easingControl = gameObject.AddComponent<EasingControl>();
			return _easingControl;
		}
	}
	EasingControl _easingControl;
	public bool destroyOnComplete = true;
	#endregion

	#region MonoBehaviour
	protected virtual void Awake ()
	{
		_ = easingControl;
	}
	
	protected virtual void OnEnable ()
	{
		easingControl.updateEvent += OnUpdate;
		easingControl.completedEvent += OnComplete;
	}
	
	protected virtual void OnDisable ()
	{
		easingControl.updateEvent -= OnUpdate;
		easingControl.completedEvent -= OnComplete;
	}
	
	protected virtual void OnDestroy ()
	{
		if (_easingControl != null)
			Destroy(_easingControl);
	}
	#endregion
	
	#region Event Handlers
	protected abstract void OnUpdate (object sender, EventArgs e);
	
	protected virtual void OnComplete (object sender, EventArgs e)
	{
		if (destroyOnComplete)
			Destroy(this);
	}
	#endregion
}