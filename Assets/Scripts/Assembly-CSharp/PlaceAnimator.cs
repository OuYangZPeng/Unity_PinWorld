using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlaceAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CAnimate_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlaceAnimator _003C_003E4__this;

		private AnimationCurve _003Ccurve_003E5__2;

		private float _003Ctime_003E5__3;

		private float _003Cduration_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CAnimate_003Ed__12(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public PlacingSettings m_settings;

	public bool m_autodestroy;

	private Transform _rootTransform;

	private Transform _transform;

	private Transform _cachedParent;

	private Coroutine _coroutine;

	private bool _needComplete;

	private Vector3 _startPosition;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Play()
	{
	}

	[IteratorStateMachine(typeof(_003CAnimate_003Ed__12))]
	private IEnumerator Animate()
	{
		return null;
	}

	private void Complete()
	{
	}
}
