using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio;
using GameInput;
using UnityEngine;

namespace Gameplay.Scenes.Credits
{
	public class CreditsSceneController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedExit_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CreditsSceneController _003C_003E4__this;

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
			public _003CDelayedExit_003Ed__26(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CDelayedShowContinueView_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CreditsSceneController _003C_003E4__this;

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
			public _003CDelayedShowContinueView_003Ed__23(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public _003CStart_003Ed__22(int _003C_003E1__state)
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

		[SerializeField]
		private float _decreaseMultiplier;

		[SerializeField]
		private float _increaseMultiplier;

		[SerializeField]
		private RectTransform _content;

		[SerializeField]
		private float _maxScrollYPos;

		[SerializeField]
		private float _scrollSpeedFirstPart;

		[SerializeField]
		private float _delayBeforeScroll;

		[Header("Second Part")]
		[SerializeField]
		private float _secondPartScrollYPos;

		[SerializeField]
		private float _scrollSpeedSecondPart;

		[SerializeField]
		private float _changeSpeed;

		[Header("Completion")]
		[SerializeField]
		private float _timeToAutoShowContinueView;

		[SerializeField]
		private CreditsContinueView _continueView;

		[SerializeField]
		private float _delayBeforeAutoExit;

#if PINWORLD_ENABLE_FMOD
		[Header("Music")]
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private AnimationCurve _volumeCurve;

		[SerializeField]
		private float _distanceToFadeMusic;

		private InputController _inputController;

		private float _timeToScroll;

		private bool _scrollReached;

		private float _speedMultiplier;

		private float _scrollSpeed;

		private float _initialMusicVolume;

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__22))]
		private IEnumerator Start()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayedShowContinueView_003Ed__23))]
		private IEnumerator DelayedShowContinueView()
		{
			return null;
		}

		private void Update()
		{
		}

		private void OnScrollReached()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedExit_003Ed__26))]
		private IEnumerator DelayedExit()
		{
			return null;
		}
	}
}
