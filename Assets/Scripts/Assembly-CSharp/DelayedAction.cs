using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GD.MinMaxSlider;
using Subtitles;
using UnityEngine;
using UnityEngine.Events;

public class DelayedAction : MonoBehaviour
{
	public enum Mode
	{
		OnStart = 0,
		OnEnable = 1
	}

	[CompilerGenerated]
	private sealed class _003CActionCoroutine_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelayedAction _003C_003E4__this;

		private float _003CtimeToAction_003E5__2;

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
		public _003CActionCoroutine_003Ed__10(int _003C_003E1__state)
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

	public bool m_skipOneFrame;

	public bool m_waitForCompleteCaptions;

	[MinMaxSlider(0f, 60f)]
	public Vector2 m_delay;

	public UnityEvent m_action;

	public Mode m_mode;

	private SubtitlesController _subtitlesController;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public void Activate()
	{
	}

	[IteratorStateMachine(typeof(_003CActionCoroutine_003Ed__10))]
	private IEnumerator ActionCoroutine()
	{
		return null;
	}

	protected bool SubtitlesIsPlaying()
	{
		return false;
	}
}
