using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using UnityEngine;

namespace CodexUtils
{
	[AddComponentMenu("Julia Utils/Random Line Animator Player")]
	[DisallowMultipleComponent]
	public sealed class RandomLineAnimatorPlayer : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CPlayRoutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RandomLineAnimatorPlayer _003C_003E4__this;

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
			public _003CPlayRoutine_003Ed__16(int _003C_003E1__state)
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

		[Header("Lines")]
		[Tooltip("Parent containing the LineAnimator components. This object is used when the field is empty.")]
		[SerializeField]
		private Transform _linesParent;

		[Header("Timing")]
		[Min(0f)]
		[SerializeField]
		private float _minimumInterval;

		[Min(0f)]
		[SerializeField]
		private float _maximumInterval;

		[Header("Playback")]
		[Min(1f)]
		[Tooltip("Maximum number of lines that may be playing at the same time.")]
		[SerializeField]
		private int _maxSimultaneousLines;

		[Tooltip("Start random playback when this component becomes active.")]
		[SerializeField]
		private bool _playOnEnable;

		private readonly List<LineAnimator> _availableLines;

		private LineAnimator[] _lines;

		private LineAnimator _lastPlayedLine;

		private Coroutine _playRoutine;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnValidate()
		{
		}

		[ContextMenu("Refresh Lines")]
		public void RefreshLines()
		{
		}

		public void StartPlaying()
		{
		}

		public void StopPlaying()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayRoutine_003Ed__16))]
		private IEnumerator PlayRoutine()
		{
			return null;
		}

		private void TryPlayRandomLine()
		{
		}
	}
}
